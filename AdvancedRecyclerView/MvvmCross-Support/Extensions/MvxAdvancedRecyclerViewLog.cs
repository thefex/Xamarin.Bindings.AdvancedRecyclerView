using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using MvvmCross.Hosting;

namespace MvvmCross.AdvancedRecyclerView.Extensions
{
    internal static class MvxAdvancedRecyclerViewLog
    {
        private const string CategoryName = "MvvmCross.AdvancedRecyclerView";

        /// <summary>
        /// Returns a logger from the running host, or null when no host has started
        /// (MvxHost.Current is null until MvxHost.Start() ends) or logging is not registered.
        /// </summary>
        public static ILogger TryGetLogger()
            => MvxHost.Current?.Services?.GetService<ILoggerFactory>()?.CreateLogger(CategoryName);
    }
}
