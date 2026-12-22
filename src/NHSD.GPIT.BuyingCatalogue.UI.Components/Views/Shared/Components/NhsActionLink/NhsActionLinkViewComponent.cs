using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace NHSD.GPIT.BuyingCatalogue.UI.Components.Views.Shared.Components.ActionLink
{
    public sealed class NhsActionLinkViewComponent : ViewComponent
    {
        public async Task<IViewComponentResult> InvokeAsync(string url, string text, bool addTopMargin = false)
        {
            var model = new ActionLinkModel
            {
                Url = url,
                Text = text,
                AddTopMargin = addTopMargin,
            };

            return await Task.FromResult(View("ActionLink", model));
        }
    }
}
