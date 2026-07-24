using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace AdventureWorks.Business
{
    /// <summary>
    /// Contains common helper methods and properties used in this application.
    /// </summary>
    public class Common
    {
        private static IServiceProvider? _serviceProvider;

        /// <summary>
        /// Initializes the service provider for resolving DbContext.
        /// Called from Program.cs after building the app.
        /// </summary>
        public static void Initialize(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        /// <summary>
        /// Gets a new data entities context.
        /// Uses a new scope to avoid using a disposed context.
        /// </summary>
        public static CYCLE_STOREEntities DataEntities
        {
            get
            {
                if (_serviceProvider == null)
                    throw new InvalidOperationException("Common.Initialize must be called with a service provider before using DataEntities.");
                var scope = _serviceProvider.CreateScope();
                return scope.ServiceProvider.GetRequiredService<CYCLE_STOREEntities>();
            }
        }
    }
}
