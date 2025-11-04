
// Chemin : UserManagement.Data/UnitOfWork/UnitOfWork.cs

using Microsoft.EntityFrameworkCore.Storage;
using UserManagement.Core.Interfaces.Repositories;
using UserManagement.Data.Context;
using UserManagement.Data.Repositories;

namespace UserManagement.Data.UnitOfWork
{
    /// <summary>
    /// Implémentation du pattern Unit of Work
    /// Gère les transactions et coordonne les repositories
    /// </summary>
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _context;
        private IDbContextTransaction? _transaction;

        // Repositories lazy loading
        private IUserRepository? _userRepository;
        private IRoleRepository? _roleRepository;
        private IAuditLogRepository? _auditLogRepository;

        public UnitOfWork(ApplicationDbContext context)
        {
            _context = context;
        }

        public IUserRepository Users
        {
            get
            {
                _userRepository ??= new UserRepository(_context);
                return _userRepository;
            }
        }

        public IRoleRepository Roles
        {
            get
            {
                _roleRepository ??= new RoleRepository(_context);
                return _roleRepository;
            }
        }

        public IAuditLogRepository AuditLogs
        {
            get
            {
                _auditLogRepository ??= new AuditLogRepository(_context);
                return _auditLogRepository;
            }
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public async Task BeginTransactionAsync()
        {
            _transaction = await _context.Database.BeginTransactionAsync();
        }

        public async Task CommitTransactionAsync()
        {
            if (_transaction != null)
            {
                await _transaction.CommitAsync();
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }

        public async Task RollbackTransactionAsync()
        {
            if (_transaction != null)
            {
                await _transaction.RollbackAsync();
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (disposing)
            {
                _transaction?.Dispose();
                _context.Dispose();
            }
        }
    }
}

