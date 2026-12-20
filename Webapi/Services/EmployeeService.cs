using ClosedXML.Excel;
using FluentValidation;
using FluentValidation.Results;
using WebApi.DTOs;
using WebApi.Models;
using WebApi.Repositories;

namespace WebApi.Services;

public class EmployeeService : IEmployeeService
{
    private readonly IEmployeeRepository _employeeRepository;
    private readonly IUnitRepository _unitRepository;
    private readonly IValidator<CreateEmployeeDto> _createValidator;
    private readonly ILogger<EmployeeService> _logger;

    public EmployeeService(IEmployeeRepository employeeRepository, IUnitRepository unitRepository, IValidator<CreateEmployeeDto> createValidator, ILogger<EmployeeService> logger)
    {
        _employeeRepository = employeeRepository;
        _unitRepository = unitRepository;
        _createValidator = createValidator;
        _logger = logger;
    }

    public async Task<EmployeeDto> CreateAsync(CreateEmployeeDto dto, CancellationToken cancellationToken = default)
    {
        // The validator already rejects an unknown/inactive UnitId with a field
        // error; this is the business-rule backstop (e.g. the unit was
        // deactivated between validation and save). Loading the Unit also
        // lets the response include UnitName.
        Unit? unit = await _unitRepository.GetByIdAsync(dto.UnitId, cancellationToken);
        if (unit == null || !unit.IsActive)
        {
            throw new ArgumentException("Unit " + dto.UnitId + " does not exist or is inactive.");
        }

        string employeeCode = await GenerateNextEmployeeCodeAsync(cancellationToken);

        Employee employee = new Employee();
        employee.EmployeeCode = employeeCode;
        employee.FirstName = dto.FirstName;
        employee.LastName = dto.LastName;
        employee.Email = dto.Email;
        employee.Mobile = dto.Mobile;
        employee.Gender = dto.Gender;
        employee.DateOfBirth = dto.DateOfBirth;
        employee.DateOfJoining = dto.DateOfJoining;
        employee.Designation = dto.Designation;
        employee.UnitId = unit.UnitId;
        employee.Unit = unit;
        employee.IsActive = true;
        employee.CreatedDate = DateTime.UtcNow;

        await _employeeRepository.AddAsync(employee, cancellationToken);
        await _employeeRepository.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Created employee {EmployeeId} ({EmployeeCode})", employee.EmployeeId, employee.EmployeeCode);
        return MapToDto(employee);
    }

    public async Task<EmployeeImportResultDto> ImportAsync(Stream fileStream, CancellationToken cancellationToken = default)
    {
        List<EmployeeImportRowErrorDto> errors = new List<EmployeeImportRowErrorDto>();
        int totalRows = 0;
        int successCount = 0;

        using (XLWorkbook workbook = new XLWorkbook(fileStream))
        {
            IXLWorksheet worksheet = workbook.Worksheet(1);
            IXLRow? lastUsedRow = worksheet.LastRowUsed();
            int lastRowNumber = lastUsedRow == null ? 1 : lastUsedRow.RowNumber();

            // Row 1 is the header row (FirstName, LastName, Email, ...), so data starts at row 2.
            for (int rowNumber = 2; rowNumber <= lastRowNumber; rowNumber++)
            {
                IXLRow row = worksheet.Row(rowNumber);
                bool isRowEmpty = row.IsEmpty();
                if (isRowEmpty)
                {
                    continue;
                }

                totalRows++;

                try
                {
                    CreateEmployeeDto dto = ReadRowAsDto(row);

                    ValidationResult validationResult = await _createValidator.ValidateAsync(dto, cancellationToken);
                    if (!validationResult.IsValid)
                    {
                        string reason = BuildValidationErrorMessage(validationResult);
                        errors.Add(new EmployeeImportRowErrorDto { RowNumber = rowNumber, Reason = reason });
                        continue;
                    }

                    await CreateAsync(dto, cancellationToken);
                    successCount++;
                }
                catch (Exception ex)
                {
                    // A single bad row (a broken date, a corrupt cell, an unexpected
                    // database error) must never stop the rest of the file from being
                    // processed, so every possible failure for this row is caught here
                    // and recorded, instead of being allowed to bubble up.
                    errors.Add(new EmployeeImportRowErrorDto { RowNumber = rowNumber, Reason = ex.Message });
                }
            }
        }

        int failedCount = totalRows - successCount;

        EmployeeImportResultDto result = new EmployeeImportResultDto
        {
            TotalRows = totalRows,
            SuccessCount = successCount,
            FailedCount = failedCount,
            Errors = errors
        };

        _logger.LogInformation(
            "Employee import finished: {TotalRows} rows, {SuccessCount} succeeded, {FailedCount} failed",
            totalRows, successCount, failedCount);

        return result;
    }

    public byte[] GenerateImportTemplate()
    {
        using (XLWorkbook workbook = new XLWorkbook())
        {
            IXLWorksheet worksheet = workbook.Worksheets.Add("Employees");

            worksheet.Cell(1, 1).Value = "FirstName";
            worksheet.Cell(1, 2).Value = "LastName";
            worksheet.Cell(1, 3).Value = "Email";
            worksheet.Cell(1, 4).Value = "Mobile";
            worksheet.Cell(1, 5).Value = "Gender";
            worksheet.Cell(1, 6).Value = "DateOfBirth";
            worksheet.Cell(1, 7).Value = "DateOfJoining";
            worksheet.Cell(1, 8).Value = "Designation";
            worksheet.Cell(1, 9).Value = "UnitId";

            IXLRange headerRow = worksheet.Range(1, 1, 1, 9);
            headerRow.Style.Font.Bold = true;

            // One example row, so the user can see the expected format
            // (especially for the two date columns) before filling in real data.
            worksheet.Cell(2, 1).Value = "John";
            worksheet.Cell(2, 2).Value = "Doe";
            worksheet.Cell(2, 3).Value = "john.doe@example.com";
            worksheet.Cell(2, 4).Value = "9876543210";
            worksheet.Cell(2, 5).Value = "Male";
            worksheet.Cell(2, 6).Value = new DateTime(1995, 5, 15);
            worksheet.Cell(2, 7).Value = new DateTime(2024, 1, 10);
            worksheet.Cell(2, 8).Value = "Software Engineer";
            worksheet.Cell(2, 9).Value = 1;

            worksheet.Cell(2, 6).Style.DateFormat.Format = "yyyy-mm-dd";
            worksheet.Cell(2, 7).Style.DateFormat.Format = "yyyy-mm-dd";

            worksheet.Columns().AdjustToContents();

            using (MemoryStream memoryStream = new MemoryStream())
            {
                workbook.SaveAs(memoryStream);
                byte[] fileContent = memoryStream.ToArray();
                return fileContent;
            }
        }
    }
//                         EMPLOYEE IMPORT TEMPLATE

// Angular User
//      │
//      │ Click Download Template
//      ▼
// GET /api/employees/import-template
//      │
//      ▼
// EmployeesController
//      │
//      │
//      ▼
// _employeeService.GenerateImportTemplate()
//      │
//      ▼
// EmployeeService
//      │
//      ├── Create XLWorkbook
//      │
//      ├── Create Worksheet
//      │
//      ├── Add Headers
//      │
//      ├── Add Example Row
//      │
//      ├── Format Excel
//      │
//      ├── Save to MemoryStream
//      │
//      └── Convert to byte[]
//               │
//               ▼
//         Return byte[]
//               │
//               ▼
// Controller
//      │
//      ▼
// return File(fileContent, contentType, fileName)
//      │
//      ▼
// Browser
//      │
//      ▼
// EmployeeImportTemplate.xlsx

    public async Task<PagedResult<EmployeeDto>> GetPagedAsync(string? search, string? designation, bool? isActive, int? unitId, string? sortBy, string? sortOrder, int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        // "  Kumar  " → "Kumar"; "", "   " or no search at all → null (no filter).
        string? validatedSearch = null;
        if (!string.IsNullOrWhiteSpace(search))
        {
            validatedSearch = search.Trim();
        }

        // Same rule for the Designation dropdown: blank means "All".
        string? validatedDesignation = null;
        if (!string.IsNullOrWhiteSpace(designation))
        {
            validatedDesignation = designation.Trim();
        }

        // "EmployeeName" / "employeename" → "employeename"; the repository
        // decides which names are allowed. Blank → null (default order).
        string? validatedSortBy = null;
        if (!string.IsNullOrWhiteSpace(sortBy))
        {
            validatedSortBy = sortBy.Trim().ToLowerInvariant();
        }

        // Only an explicit "desc" means descending; anything else is ascending.
        bool isDescending = string.Equals(sortOrder?.Trim(), "desc", StringComparison.OrdinalIgnoreCase);

        int validatedPageNumber = pageNumber;
        if (validatedPageNumber < 1)
        {
            validatedPageNumber = 1;
        }

        int validatedPageSize = pageSize;
        if (validatedPageSize < 1)
        {
            validatedPageSize = 20;
        }
        else if (validatedPageSize > 100)
        {
            validatedPageSize = 100;
        }

        var pagedEmployees = await _employeeRepository.GetPagedAsync(validatedSearch, validatedDesignation, isActive, unitId, validatedSortBy, isDescending, validatedPageNumber, validatedPageSize, cancellationToken);

        List<EmployeeDto> employeeDtos = new List<EmployeeDto>();
        foreach (Employee employee in pagedEmployees.Employees)
        {
            employeeDtos.Add(MapToDto(employee));
        }

        PagedResult<EmployeeDto> result = new PagedResult<EmployeeDto>
        {
            Items = employeeDtos,
            Page = validatedPageNumber,
            PageSize = validatedPageSize,
            TotalCount = pagedEmployees.TotalCount
        };

        return result;
    }

    /* PRACTICE COPY (commented out so the project builds — unfinished, and it
       duplicates the GetPagedAsync signature above, which C# doesn't allow):
    public async Task<PagedResult<EmployeeDto>> GetPagedAsync(string? search,string? designation,bool? isActive, string? sortBy, string? sortOrder,int pageNumber,int pageSize,CancellationToken cancellationToken= default){

        string? validatedSearch = null;
        if(!string.IsNullOrWhiteSpace(search)){
            validatedSearch=search.Trim();
        }
        string?validatedDesignation=null;
        if(!string.IsNullOrWhiteSpace(designation)){
            validatedDesignation=designation.Trim();
        }
        string? validatedSortBy=null;
        if(!string.ISNullOrSortBy(sortBy)){
            validatedSortBy=sortyBy.Trim().ToLowerInVarient();
        }
        int validatedPageNumber=pageNumber;
        if(validatedPageNumber<1){
            validatedPageNumber=1;
        }
        int validatedPageSize=pageSize<1?20:pageSize>100?100:pageSize;
       

        var pagedEmployees=await  _employeeRepository.GetPagedAsync()
    }
    */

    /// <summary>
    /// Fixed column order expected in the uploaded file:
    /// A=FirstName, B=LastName, C=Email, D=Mobile, E=Gender,
    /// F=DateOfBirth, G=DateOfJoining, H=Designation, I=UnitId.
    /// </summary>
    private static CreateEmployeeDto ReadRowAsDto(IXLRow row)
    {
        string firstName = row.Cell(1).GetString().Trim();
        string lastName = row.Cell(2).GetString().Trim();
        string email = row.Cell(3).GetString().Trim();
        string mobile = row.Cell(4).GetString().Trim();

        string genderText = row.Cell(5).GetString().Trim();
        string? gender = genderText == string.Empty ? null : genderText;

        DateTime? dateOfBirth = null;
        bool dateOfBirthCellIsEmpty = row.Cell(6).IsEmpty();
        if (!dateOfBirthCellIsEmpty)
        {
            dateOfBirth = row.Cell(6).GetDateTime();
        }

        DateTime dateOfJoining = default;
        bool dateOfJoiningCellIsEmpty = row.Cell(7).IsEmpty();
        if (!dateOfJoiningCellIsEmpty)
        {
            dateOfJoining = row.Cell(7).GetDateTime();
        }

        string designationText = row.Cell(8).GetString().Trim();
        string? designation = designationText == string.Empty ? null : designationText;

        // Empty → 0, which the validator reports as "Unit is required." for this row.
        int unitId = 0;
        bool unitIdCellIsEmpty = row.Cell(9).IsEmpty();
        if (!unitIdCellIsEmpty)
        {
            unitId = row.Cell(9).GetValue<int>();
        }

        CreateEmployeeDto dto = new CreateEmployeeDto
        {
            FirstName = firstName,
            LastName = lastName,
            Email = email,
            Mobile = mobile,
            Gender = gender,
            DateOfBirth = dateOfBirth,
            DateOfJoining = dateOfJoining,
            Designation = designation,
            UnitId = unitId
        };

        return dto;
    }

    private static string BuildValidationErrorMessage(ValidationResult validationResult)
    {
        List<string> messages = new List<string>();
        foreach (ValidationFailure error in validationResult.Errors)
        {
            messages.Add(error.ErrorMessage);
        }

        string combinedMessage = string.Join(" ", messages);
        return combinedMessage;
    }

    private async Task<string> GenerateNextEmployeeCodeAsync(CancellationToken cancellationToken)
    {
        int lastEmployeeId = await _employeeRepository.GetMaxEmployeeIdAsync(cancellationToken);
        int nextEmployeeNumber = lastEmployeeId + 1;
        string employeeCode = "EMP" + nextEmployeeNumber.ToString("D4");
        return employeeCode;
    }

    private static EmployeeDto MapToDto(Employee employee)
    {
        EmployeeDto dto = new EmployeeDto
        {
            EmployeeId = employee.EmployeeId,
            EmployeeCode = employee.EmployeeCode,
            FirstName = employee.FirstName,
            LastName = employee.LastName,
            Email = employee.Email,
            Mobile = employee.Mobile,
            Gender = employee.Gender,
            DateOfBirth = employee.DateOfBirth,
            DateOfJoining = employee.DateOfJoining,
            Designation = employee.Designation,
            UnitId = employee.UnitId,
            // Unit is only populated when it was loaded (Include() in the list
            // query, or set explicitly in CreateAsync) — hence the null check.
            UnitName = employee.Unit != null ? employee.Unit.UnitName : string.Empty,
            IsActive = employee.IsActive,
            CreatedDate = employee.CreatedDate
        };

        return dto;
    }
}
