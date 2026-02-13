# Kinshe AI - Database Migration Commands

## Initial Setup

### 1. Create Initial Migration
```powershell
cd "C:\Users\kolad\source\repos\Kinshe.AIContentFactory"
dotnet ef migrations add InitialKinsheAISetup
```

### 2. Review Migration
Check the generated migration file in `/Migrations` folder to ensure:
- All tables are created correctly
- All indexes are present
- Foreign keys are properly configured
- Identity tables are included

### 3. Apply Migration to Database
```powershell
dotnet ef database update
```

---

## Verify Database Schema

### Connect to Database
```powershell
# Using SQL Server Management Studio (SSMS) or Azure Data Studio
# Connection string: Server=(localdb)\mssqllocaldb;Database=KinsheAI;Trusted_Connection=true
```

### Expected Tables (19 total)

#### Core Content Tables:
1. `Articles` - Main content entity
2. `ContentTopics` - Topic discovery
3. `RevenueMetrics` - Financial tracking
4. `SEOMetadata` - SEO data

#### Safety & Compliance Tables:
5. `FactCheckResults` - Fact verification
6. `PlagiarismCheckResults` - Copyright checks
7. `ContentPolicyViolations` - Policy enforcement

#### Audit & Logging Tables:
8. `ContentAuditLogs` - Audit trail
9. `AIOperationLogs` - AI tracking

#### Performance Tables:
10. `ContentPerformance` - Analytics
11. `ContentCache` - Caching layer

#### Identity Tables (8 total):
12. `AspNetUsers` - Users (ApplicationUser)
13. `AspNetRoles` - Roles
14. `AspNetUserRoles` - User-Role mapping
15. `AspNetUserClaims` - User claims
16. `AspNetUserLogins` - External logins
17. `AspNetUserTokens` - Auth tokens
18. `AspNetRoleClaims` - Role claims
19. `__EFMigrationsHistory` - Migration tracking

---

## Database Seeding

### Create DbInitializer.cs

Create `Data/DbInitializer.cs`:

```csharp
using Kinshe.AIContentFactory.Data;
using Kinshe.AIContentFactory.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Kinshe.AIContentFactory.Data;

public static class DbInitializer
{
    public static async Task InitializeAsync(
        ContentFactoryContext context,
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole> roleManager)
    {
        // Ensure database is created
        await context.Database.MigrateAsync();

        // Seed Roles
        if (!await roleManager.RoleExistsAsync("Admin"))
        {
            await roleManager.CreateAsync(new IdentityRole("Admin"));
            await roleManager.CreateAsync(new IdentityRole("Editor"));
            await roleManager.CreateAsync(new IdentityRole("Guest"));
        }

        // Seed Admin User
        if (await userManager.FindByEmailAsync("admin@kinshe.ai") == null)
        {
            var adminUser = new ApplicationUser
            {
                UserName = "admin@kinshe.ai",
                Email = "admin@kinshe.ai",
                FullName = "Kinshe Admin",
                EmailConfirmed = true,
                IsActive = true
            };

            var result = await userManager.CreateAsync(adminUser, "KinsheAdmin123!");
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(adminUser, "Admin");
            }
        }

        // Seed Sample Content Topics
        if (!await context.ContentTopics.AnyAsync())
        {
            var sampleTopics = new List<ContentTopic>
            {
                new() { Topic = "Best AI Tools for Small Business in 2024", Category = "AI Tools", TrendingScore = 85, EstimatedTrafficPotential = 5000, AffiliateOpportunityScore = 8.5m },
                new() { Topic = "How to Use ChatGPT for Content Marketing", Category = "AI Tutorials", TrendingScore = 92, EstimatedTrafficPotential = 8000, AffiliateOpportunityScore = 7.0m },
                new() { Topic = "AI Image Generators: Midjourney vs Stable Diffusion", Category = "AI Tools", TrendingScore = 88, EstimatedTrafficPotential = 6500, AffiliateOpportunityScore = 9.0m },
                new() { Topic = "Using AI for Resume Writing", Category = "AI Tutorials", TrendingScore = 78, EstimatedTrafficPotential = 4000, AffiliateOpportunityScore = 6.5m },
                new() { Topic = "AI Ethics: What Every Business Owner Needs to Know", Category = "AI News", TrendingScore = 65, EstimatedTrafficPotential = 3000, AffiliateOpportunityScore = 4.0m }
            };

            await context.ContentTopics.AddRangeAsync(sampleTopics);
            await context.SaveChangesAsync();
        }

        // Seed Initial Revenue Metrics (placeholder)
        if (!await context.RevenueMetrics.AnyAsync())
        {
            var today = DateTime.UtcNow.Date;
            var initialMetrics = new RevenueMetrics
            {
                Date = today,
                AdRevenue = 0,
                AffiliateRevenue = 0,
                TotalViews = 0,
                TotalClicks = 0,
                ClickThroughRate = 0
            };

            await context.RevenueMetrics.AddAsync(initialMetrics);
            await context.SaveChangesAsync();
        }
    }
}
```

### Update Program.cs to Call Seeder

Add this to `Program.cs` (after `app` is built):

```csharp
// Seed database
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<ContentFactoryContext>();
        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        
        await DbInitializer.InitializeAsync(context, userManager, roleManager);
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred while seeding the database.");
    }
}
```

---

## Common Issues & Solutions

### Issue 1: Migration Already Exists
```powershell
# Remove last migration
dotnet ef migrations remove

# Then create new one
dotnet ef migrations add NewMigrationName
```

### Issue 2: Database Connection Failed
Check:
- SQL Server LocalDB is installed
- Connection string is correct in appsettings.json
- Windows authentication is enabled

Fix:
```powershell
# Start SQL Server LocalDB
sqllocaldb start mssqllocaldb
```

### Issue 3: "Cannot drop database because it is currently in use"
```powershell
# Stop the application first
# Then drop and recreate:
dotnet ef database drop --force
dotnet ef database update
```

### Issue 4: Column Mismatch After Model Changes
```powershell
# Create new migration for changes
dotnet ef migrations add UpdateModelName
dotnet ef database update
```

---

## Useful Commands

### List All Migrations
```powershell
dotnet ef migrations list
```

### View SQL for Migration
```powershell
dotnet ef migrations script
```

### Generate SQL Script (for production deployment)
```powershell
dotnet ef migrations script -o migration.sql
```

### Update to Specific Migration
```powershell
dotnet ef database update MigrationName
```

### Drop Database
```powershell
dotnet ef database drop
```

---

## Production Deployment

### 1. Generate Production SQL Script
```powershell
dotnet ef migrations script -o KinsheAI_Production_Migration.sql
```

### 2. Update Connection String for Production
In `appsettings.Production.json`:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=your-server.database.windows.net;Database=KinsheAI;User Id=youruser;Password=yourpassword;Encrypt=True;"
  }
}
```

### 3. Run Migration on Production
```powershell
# Option A: Automatic (if safe)
dotnet ef database update --configuration Release

# Option B: Manual (recommended for production)
# Execute the SQL script using SSMS or Azure Data Studio
```

---

## Database Maintenance

### Backup Database
```powershell
# Using SQL Server Management Studio
# Right-click database → Tasks → Back Up

# Or via PowerShell (example)
# Backup-SqlDatabase -ServerInstance "(localdb)\mssqllocaldb" -Database "KinsheAI"
```

### Monitor Database Size
```sql
SELECT 
    DB_NAME() AS DatabaseName,
    SUM(size * 8.0 / 1024) AS SizeMB
FROM sys.master_files
WHERE database_id = DB_ID()
GROUP BY database_id;
```

### Check Index Usage
```sql
SELECT 
    OBJECT_NAME(s.object_id) AS TableName,
    i.name AS IndexName,
    s.user_seeks,
    s.user_scans,
    s.user_lookups
FROM sys.dm_db_index_usage_stats s
INNER JOIN sys.indexes i ON s.object_id = i.object_id AND s.index_id = i.index_id
WHERE database_id = DB_ID()
ORDER BY s.user_seeks + s.user_scans + s.user_lookups DESC;
```

---

## Next Steps After Migration

1. ✅ Verify all tables created successfully
2. ✅ Confirm admin user can log in
3. ✅ Test creating a sample article
4. ✅ Verify foreign key relationships work
5. ✅ Check that audit logging captures actions
6. ✅ Start implementing service layer

---

**Your database is the foundation of Kinshe AI. Take time to verify it's set up correctly!**
