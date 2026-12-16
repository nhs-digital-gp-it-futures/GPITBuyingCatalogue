using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace NHSD.GPIT.BuyingCatalogue.UI.Components.Views.Shared.Components.ActionLink
{
    public sealed class NhsActionLinkViewComponent : ViewComponent
    {
        public async Task<IViewComponentResult> InvokeAsync(string url, string text, bool removeBottomMargin = false)
        {
            var model = new ActionLinkModel
            {
                Url = url,
                Text = text,
                RemoveBottomMargin = removeBottomMargin,
            };

            return await Task.FromResult(View("ActionLink", model));
        }
    }
}
