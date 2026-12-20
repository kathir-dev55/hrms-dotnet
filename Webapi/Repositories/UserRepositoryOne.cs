using DocumentFormat.OpenXml.InkML;
using DocumentFormat.OpenXml.Office.CoverPageProps;
using Microsoft.EntityFrameworkCore;
using WebApi.Data;
using WebApi.Models;

namespace WebApi.Repositories
{
    public class UserRepositoryOne : IUserRepository
    {


        private readonly ApplicationDbContext _appDbContext;

        public UserRepositoryOne(ApplicationDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }


        public async Task<User?> GetByIdAsync(int UserId, CancellationToken cancellationToken = default)
        {

            return await _appDbContext.Users.FirstOrDefaultAsync(user => user.UserId == UserId);
        }

        public async Task<User?> GetByUsernameAsync(string username, CancellationToken cancellationToken = default)
        {

            return await _appDbContext.Users.FirstOrDefaultAsync(user => user.Username == username, cancellationToken);
        }

        public async Task<IReadOnlyList<User>> GetAllAsync(CancellationToken cancellationToken = default)
        {

            return await _appDbContext.Users.OrderBy(x => x.UserId).Where(y => y.IsActive).ToListAsync(cancellationToken);


        }
        public async Task AddAsync(User user, CancellationToken cancellationToken = default)
        {
            await _appDbContext.Users.AddAsync(user, cancellationToken);

        }

        public void Update(User user)
        {
            _appDbContext.Users.Update(user);

        }

        public async Task<int> SaveChangesAsync(CancellationToken cancellationToken)
        {

            return await _appDbContext.SaveChangesAsync(cancellationToken);
        }

        public async Task<bool> UsernameExistsAsync(string username,int? excludeUserId=null, CancellationToken cancellationToken = default)
        {

            return await _appDbContext.Users.AnyAsync(user => user.Username == username && (excludeUserId == null || user.UserId != excludeUserId));
        }
        public async Task<bool> EmailExistsAsync(string username, int? excludeUserId = null, CancellationToken cancellationToken = default)
        {

            return await _appDbContext.Users.AnyAsync(user => user.Username == username && (excludeUserId == null || user.UserId != excludeUserId));
        }

    }


}
