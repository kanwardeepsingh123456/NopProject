using Microsoft.AspNetCore.Mvc;
using Nop.Core;
using Nop.Services.Topics;
using Nop.Web.Factories;

namespace Nop.Web.CustomCode.ViewComponents
{
    /// <summary>
    /// Renders the Terms and Conditions
    /// </summary>
     
    public class TermsAndConditionsViewComponent : ViewComponent
    {
        #region Fields 
        private const string TermsTopicSystemName = "CustomTopicConditionsOfUse";

        private readonly ITopicService _topicService;
        private readonly ITopicModelFactory _topicModelFactory;
        private readonly IStoreContext _storeContext;

        #endregion

        #region Ctor

        public TermsAndConditionsViewComponent(
            ITopicService topicService,
            ITopicModelFactory topicModelFactory,
            IStoreContext storeContext)
        {
            _topicService = topicService;
            _topicModelFactory = topicModelFactory;
            _storeContext = storeContext;
        }

        #endregion

        #region Methods

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var store = await _storeContext.GetCurrentStoreAsync();
            var topic = await _topicService.GetTopicBySystemNameAsync(TermsTopicSystemName, store.Id);
                         
            var model = topic != null
                ? await _topicModelFactory.PrepareTopicModelAsync(topic)
                : null;

            return View(model);
        }
        #endregion
    }
}
