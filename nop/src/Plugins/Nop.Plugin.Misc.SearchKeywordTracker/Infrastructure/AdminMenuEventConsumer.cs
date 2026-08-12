using Nop.Services.Events;
using Nop.Web.Framework.Events;
using Nop.Web.Framework.Menu;

namespace Nop.Plugin.Misc.SearchKeywordTracker.Infrastructure
{
    /// <summary>
    /// Handles the admin menu creation event and adds the Search Keyword Tracker
    /// menu item to the administration menu.
    /// </summary>
    public class AdminMenuEventConsumer : IConsumer<AdminMenuCreatedEvent>
    {
        /// <summary>
        /// Adds the Search Keyword Tracker configuration menu item to the admin menu.
        /// </summary>
        /// <param name="eventMessage">The event message containing the root admin menu item.</param>
        /// <returns>A task that represents the asynchronous event handling operation.</returns>
        public Task HandleEventAsync(AdminMenuCreatedEvent eventMessage)
        {
            var menuItem = new AdminMenuItem
            {
                SystemName = "SearchKeywordTracker",
                Title = "Search Keyword Tracker",
                Url = "/Admin/SearchKeywordTracker/Configure",
                IconClass = "fas fa-search",
                Visible = true,
            };

           eventMessage.RootMenuItem.ChildNodes.Add(menuItem);

            return Task.CompletedTask;
        }
    }
}