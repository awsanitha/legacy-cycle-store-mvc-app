# Migration Summary: AdventureWorksMVC .NET 4.5 → .NET 10

## Result

`dotnet build AdventureWorksMVC_2013.sln` → **Build succeeded. 0 Error(s). 0 Warning(s).**

---

## Changes Made

### 1. Project File (`AdventureWorksMVC_2013.csproj`)
- Replaced legacy MSBuild XML format with SDK-style `Microsoft.NET.Sdk.Web`
- Changed target from `net45` to `net10.0`
- Removed all `<Reference>` entries for Framework/GAC assemblies
- Removed `packages.config` references (still on disk but no longer used)
- Added NuGet `<PackageReference>` entries:
  - `Microsoft.AspNetCore.Mvc.Razor.RuntimeCompilation 10.0.0`
  - `Microsoft.EntityFrameworkCore 10.0.0`
  - `Microsoft.EntityFrameworkCore.SqlServer 10.0.0`
  - `Microsoft.EntityFrameworkCore.Design 10.0.0`
  - `Newtonsoft.Json 13.0.3`
- Set `<GenerateAssemblyInfo>false</GenerateAssemblyInfo>` to prevent duplicate attribute errors from `Properties/AssemblyInfo.cs`
- Excluded EDMX / T4 template files from compilation (no longer needed)
- Excluded legacy `Web.config` files from build

### 2. Entity Framework: EF6 / EDMX → EF Core
- **`Business/CycleModel.Context.cs`**: Replaced EF6 `DbContext` with EF Core version using `DbContextOptions<T>` constructor; defined `OnModelCreating` with Fluent API mappings for all three entities
- **`Business/Product.cs`**: Updated to remove `System.Data.Entity` usings; added navigation property for `ProductSubcategory`; applied nullable reference types
- **`Business/ProductCategory.cs`**: Removed legacy usings; applied nullable reference types
- **`Business/ProductSubcategory.cs`**: Removed legacy usings; applied nullable reference types
- **`Business/CycleModel.Designer.cs`**: Replaced T4 placeholder with explanatory comment
- **`Business/CycleModel.cs`**: Replaced empty T4 auto-generated file with explanatory comment

### 3. Business Layer
- **`Business/Common.cs`**: Replaced static `new CYCLE_STOREEntities()` (EF6 pattern) with a service-provider-aware pattern using `IServiceProvider.CreateScope()`. `Common.Initialize(app.Services)` is called from `Program.cs`.
- **`Business/CategoryManager.cs`**: Removed EF6/System.Web usings; kept LINQ queries (compatible with EF Core)
- **`Business/ProductManager.cs`**: Fixed broken EF6 queries (`Common.DataEntities.Product` → `Common.DataEntities.Products`); removed references to non-existent `ProductDescription` and `Entities` types; fixed `ProductSubcategory` navigation property queries to use FK `ProductSubcategoryID` instead of object navigation (avoids EF Core lazy loading dependency); fixed namespace from `EpicAdventureWorks` to `AdventureWorks.Business`

### 4. Controllers
- **`Controllers/HomeController.cs`**: Replaced `System.Web.Mvc` with `Microsoft.AspNetCore.Mvc`
- **`Controllers/ErrorController.cs`**: Replaced `System.Web.Mvc` with `Microsoft.AspNetCore.Mvc`
- **`Controllers/SiteLayoutController.cs`**: Removed `System.Web`, `System.Web.Mvc`, `System.Web.UI.*` usings; replaced with `Microsoft.AspNetCore.Mvc`

### 5. App_Start → Replaced by Program.cs
- `App_Start/FilterConfig.cs`, `RouteConfig.cs`, `WebApiConfig.cs`: Replaced with no-op stub files (logic moved to `Program.cs`)
- **`Global.asax.cs`**: Replaced with comment (no longer needed in ASP.NET Core)
- **`Program.cs`** (new): Full ASP.NET Core entry point with:
  - `AddControllersWithViews()` + Razor runtime compilation
  - `AddDbContext<CYCLE_STOREEntities>()` with SQL Server from `appsettings.json`
  - `UseStaticFiles()`, `UseRouting()`, `UseAuthorization()`
  - MVC route matching legacy `{controller=Home}/{action=Default}/{id?}`
  - `Common.Initialize(app.Services)` for the business layer

### 6. Configuration
- **`appsettings.json`** (new): Migrated connection string from `Web.config` with EF Core-compatible SQL Server connection string (added `TrustServerCertificate=True`)
- **`appsettings.Development.json`** (new): Development environment config

### 7. Helpers
- **`Helpers/WebResource.cs`**: Removed `System.Web.UI.Page` and `System.Web.UI.Control` dependencies; replaced with `IUrlHelper` extension that returns a path stub (WebResource.axd is unavailable in ASP.NET Core; static files served from wwwroot are the replacement)

### 8. Views
- **`Views/_ViewImports.cshtml`** (new): Added namespace imports and `@addTagHelper` for ASP.NET Core tag helpers
- **`Views/_ViewStart.cshtml`** (new): Default layout assignment
- **`Views/Shared/_SiteLayout.cshtml`**: Replaced `@Url.Content(...)` with `~/` tilde paths; replaced `Html.RenderAction(...)` with `@await Component.InvokeAsync("HeaderLayout")`
- **`Views/Home/Default.cshtml`**: Removed legacy script tag; replaced `Html.RenderAction(...)` with `@await Component.InvokeAsync("ContentLayout")`
- **`Views/Error/Default.cshtml`**: Added proper layout declaration

### 9. ViewComponents (new)
- **`ViewComponents/HeaderLayoutViewComponent.cs`**: Replaced `SiteLayout/HeaderLayout` child action with ViewComponent
- **`ViewComponents/ContentLayoutViewComponent.cs`**: Replaced `SiteLayout/ContentLayout` child action with ViewComponent
- **`Views/Shared/Components/HeaderLayout/Default.cshtml`**: ViewComponent view (moved from `Views/SiteLayout/HeaderLayout.cshtml`)
- **`Views/Shared/Components/ContentLayout/Default.cshtml`**: ViewComponent view (moved from `Views/SiteLayout/ContentLayout.cshtml`)

### 10. Static Assets
- Copied `css/StyleSheet.css`, `Images/logo.png`, and all `favicon/*` files to `wwwroot/` for ASP.NET Core static file serving

### 11. Models
- **`Models/SiteLayoutModel.cs`**: Applied nullable reference types (`string?`) and initialized `ProductCategories` with an empty list to eliminate CS8618 warnings

---

## Architecture Decisions

| Decision | Rationale |
|---|---|
| `Html.RenderAction` → ViewComponents | `RenderAction` (child actions) was removed in ASP.NET Core. ViewComponents are the direct replacement and preserve the controller-backed partial rendering pattern. |
| `Common.DataEntities` static pattern kept | Preserving the business layer's static API avoids a deep refactor of `CategoryManager` and `ProductManager`. The implementation was updated to use `IServiceProvider.CreateScope()` instead of `new DbContext()` directly. |
| EF6 EDMX → EF Core code-first | EDMX (database-first with T4 templates) is not supported in EF Core. The entities are already POCOs; `OnModelCreating` was written to match the EDMX schema. |
| `TrustServerCertificate=True` in connection string | Required for `Microsoft.Data.SqlClient` to connect to RDS without a trusted certificate chain in dev/test environments. Review for production. |

---

## Next Steps

- **Database connection**: Update `appsettings.json` connection string credentials before deploying (placeholder values remain from original `Web.config`)
- **`Views/SiteLayout/` controller views**: The `SiteLayoutController` still has `FooterLayout` action with no corresponding view. Either add the view or remove the action if unused.
- **`SiteLayoutController`**: Now that `HeaderLayout` and `ContentLayout` are ViewComponents, the corresponding controller actions (`HeaderLayout`, `ContentLayout`) can be removed from `SiteLayoutController` if no longer needed via direct URL routing.
- **Static files in legacy folders**: The original `css/`, `Images/`, `favicon/` folders remain. They could be deleted once confirmed that `wwwroot/` versions are correct.
- **`Properties/AssemblyInfo.cs`**: File is preserved with `<GenerateAssemblyInfo>false</GenerateAssemblyInfo>`. Consider deleting it and re-enabling auto-generation in a future pass.
- **EF Core migrations**: Run `dotnet ef migrations add InitialCreate` to create migrations that reflect the EF Core model, if schema management is needed.
- **Production TLS**: Review `TrustServerCertificate=True` in the connection string — in production this should be `false` with proper certificate chain configuration.
- **`Common.Initialize` thread safety**: The `IServiceProvider` is set once at startup; this is safe. However, the scoping pattern (`CreateScope()` without disposing the scope) leaks resources. Callers of `Common.DataEntities` should dispose the returned context via `using`. A fuller refactor would inject `CYCLE_STOREEntities` via DI into each controller/manager.
