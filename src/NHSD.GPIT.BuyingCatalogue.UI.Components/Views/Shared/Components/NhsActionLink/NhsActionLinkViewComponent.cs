using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace NHSD.GPIT.BuyingCatalogue.UI.Components.Views.Shared.Components.ActionLink
{
    public sealed class NhsActionLinkViewComponent : ViewComponent
    {
        public async Task<IViewComponentResult> InvokeAsync(string url, string text, bool removeBottomMargin = false, bool removeTopMargin = false)
        {
            var model = new ActionLinkModel
            {
                Url = url,
                Text = text,
                AddTopMargin = removeTopMargin,
            };

            return await Task.FromResult(View("ActionLink", model));
        }
    }
}
