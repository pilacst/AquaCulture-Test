using AquaCulture.CreativeSoftware.Domain.Contracts;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace AquaCulture.CreativeSoftware.Infra
{
    public class AuditInterceptor : SaveChangesInterceptor
    {
        public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
            DbContextEventData eventData,
            InterceptionResult<int> result,
            CancellationToken cancellationToken = default)
        {
            var dbContext = eventData.Context;
            if (dbContext == null) return base.SavingChangesAsync(eventData, result, cancellationToken);

            foreach (var entry in dbContext.ChangeTracker.Entries())
            {
                if (entry.Entity is IEntity auditableEntity)
                {
                    if (entry.State == EntityState.Added)
                    {
                        auditableEntity.CreatedDateTime = DateTime.UtcNow;
                        auditableEntity.CreatedBy = "CurrentUser";
                        auditableEntity.UpdatedDateTime = DateTime.UtcNow;
                        auditableEntity.UpdatedBy = "CurrentUser";// TBD Replace with actual user
                    }
                    else if (entry.State == EntityState.Modified)
                    {
                        auditableEntity.UpdatedDateTime = DateTime.UtcNow;
                        auditableEntity.UpdatedBy = "UpdateUser"; // TBD Replace with actual user
                    }
                }
            }

            return base.SavingChangesAsync(eventData, result, cancellationToken);
        }
    }
}
