using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using UserManagement.Core.Entities;
using UserManagement.Core.Interfaces.Repositories;
using UserManagement.Data.Context;

namespace UserManagement.Data.Repositories
{
    public class AuditLogRepository : GenericRepository<AuditLog>, IAuditLogRepository
    {
        private readonly ApplicationDbContext _context;

        public AuditLogRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<IEnumerable<AuditLog>> GetByUserIdAsync(int userId)
        {
            return await _context.AuditLogs
                .Where(log => log.UserId == userId)
                .OrderByDescending(log => log.Timestamp)
                .ToListAsync();
        }

        public async Task<IEnumerable<AuditLog>> GetByEntityAsync(string entityName, int entityId)
        {
            return await _context.AuditLogs
                .Where(log => log.EntityName == entityName && log.EntityId == entityId)
                .OrderByDescending(log => log.Timestamp)
                .ToListAsync();
        }

        public async Task<IEnumerable<AuditLog>> GetByDateRangeAsync(DateTime startDate, DateTime endDate)
        {
            return await _context.AuditLogs
                .Where(log => log.Timestamp >= startDate && log.Timestamp <= endDate)
                .OrderByDescending(log => log.Timestamp)
                .ToListAsync();
        }

        public async Task<IEnumerable<AuditLog>> GetRecentLogsAsync(int count = 100)
        {
            return await _context.AuditLogs
                .Include(log => log.User)
                .OrderByDescending(log => log.Timestamp)
                .Take(count)
                .ToListAsync();
        }

        public async Task LogActionAsync(
            string action,
            string entityName,
            int entityId,
            int? userId,
            string? oldValues,
            string? newValues,
            string? ipAddress)
        {
            var auditLog = new AuditLog
            {
                Action = action,
                EntityName = entityName,
                EntityId = entityId,
                UserId = userId,
                OldValues = oldValues,
                NewValues = newValues,
                IpAddress = ipAddress,
                Timestamp = DateTime.UtcNow
            };

            await _context.AuditLogs.AddAsync(auditLog);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<AuditLog>> GetByActionAsync(string action, int limit = 100)
        {
            return await _context.AuditLogs
                .Where(log => log.Action == action)
                .OrderByDescending(log => log.Timestamp)
                .Take(limit)
                .ToListAsync();
        }

        public async Task<int> GetUserLogCountAsync(int userId)
        {
            return await _context.AuditLogs
                .CountAsync(log => log.UserId == userId);
        }

        public async Task<int> DeleteOldLogsAsync(DateTime beforeDate)
        {
            var oldLogs = await _context.AuditLogs
                .Where(log => log.Timestamp < beforeDate)
                .ToListAsync();

            _context.AuditLogs.RemoveRange(oldLogs);
            await _context.SaveChangesAsync();

            return oldLogs.Count;
        }

        public async Task<IEnumerable<AuditLog>> SearchLogsAsync(string searchTerm, int limit = 100)
        {
            searchTerm = searchTerm.ToLower();

            return await _context.AuditLogs
                .Where(log =>
                    log.Action.ToLower().Contains(searchTerm) ||
                    log.EntityName.ToLower().Contains(searchTerm) ||
                    (log.OldValues != null && log.OldValues.ToLower().Contains(searchTerm)) ||
                    (log.NewValues != null && log.NewValues.ToLower().Contains(searchTerm)))
                .OrderByDescending(log => log.Timestamp)
                .Take(limit)
                .ToListAsync();
        }
    }
}