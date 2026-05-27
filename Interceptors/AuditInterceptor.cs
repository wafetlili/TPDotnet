using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using TP1.Models;

namespace TP1.Interceptors
{
    public class AuditInterceptor : SaveChangesInterceptor
    {
        public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
        {
            var context = eventData.Context;
            if (context == null) return result;

            foreach (var entry in context.ChangeTracker.Entries())
            {
                if (entry.Entity is AuditLog) continue;
                
                if (entry.State == EntityState.Added || 
                    entry.State == EntityState.Modified || 
                    entry.State == EntityState.Deleted)
                {
                    var audit = new AuditLog
                    {
                        TableName = entry.Entity.GetType().Name,
                        Action = entry.State.ToString(),
                        EntityKey = GetId(entry),
                        Date = DateTime.Now,
                        Changes = "Changement enregistré"  // Message simple
                    };
                    
                    context.Set<AuditLog>().Add(audit);
                }
            }

            return base.SavingChanges(eventData, result);
        }

        private string GetId(Microsoft.EntityFrameworkCore.ChangeTracking.EntityEntry entry)
        {
            var idProp = entry.Properties.FirstOrDefault(p => p.Metadata.Name == "Id");
            return idProp?.CurrentValue?.ToString() ?? "0";
        }
    }
}