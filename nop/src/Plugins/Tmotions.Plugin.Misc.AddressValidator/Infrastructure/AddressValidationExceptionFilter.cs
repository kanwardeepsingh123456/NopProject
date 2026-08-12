using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Nop.Services.Messages;
using Tmotions.Plugin.Misc.AddressValidator.Services;

namespace Tmotions.Plugin.Misc.AddressValidator.Infrastructure
{
    /// <summary>
    /// Catches AddressValidationException thrown from ValidatingAddressService (Layer 2) so it
    /// never surfaces as a raw 500 error page. Redirects back to the referring page with a
    /// friendly error notification instead. Registered globally in AddressValidatorStartup.
    /// </summary>
    public class AddressValidationExceptionFilter : IAsyncExceptionFilter
    {
        #region Fields

        private readonly INotificationService _notificationService;

        #endregion

        #region Ctor
        public AddressValidationExceptionFilter(INotificationService notificationService)
        {
            _notificationService = notificationService;
        }
        #endregion

        #region Methods

        /// <summary>
        /// Handles <see cref="AddressValidationException"/> exceptions by displaying an error
        /// notification to the user, redirecting them back to the previous page (or the home page
        /// if no referrer is available), and marking the exception as handled to prevent further
        /// processing by the ASP.NET Core exception pipeline.
        /// </summary>
        public Task OnExceptionAsync(ExceptionContext context)
        {
            if (context.Exception is not AddressValidationException validationException)
                return Task.CompletedTask;

            _notificationService.ErrorNotification(validationException.Message);

            var referer = context.HttpContext.Request.Headers["Referer"].ToString();
            context.Result = new RedirectResult(!string.IsNullOrEmpty(referer) ? referer : "/");
            context.ExceptionHandled = true;

            return Task.CompletedTask;
        }
        #endregion
    }
}
