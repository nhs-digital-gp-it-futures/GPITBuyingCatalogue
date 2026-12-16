using System;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewEngines;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using NHSD.GPIT.BuyingCatalogue.Framework.Extensions;
using NSubstitute;
using Xunit;

namespace NHSD.GPIT.BuyingCatalogue.Framework.UnitTests.Extensions
{
    public sealed class ControllerExtensionsTests
    {
        private static readonly string[] SearchedLocations = ["Views/Test/MissingView.cshtml"];

        [Fact]
        public async Task RenderViewAsync_NullController_ThrowsArgumentNullException()
        {
            Controller controller = null;

            var act = () => controller.RenderViewAsync("View", new object());

            await act.Should().ThrowAsync<ArgumentNullException>()
                .WithParameterName("controller");
        }

        [Fact]
        public async Task RenderViewAsync_ViewNotFound_ReturnsErrorMessage()
        {
            const string viewName = "MissingView";
            var controller = CreateController(out var services);
            var viewEngine = Substitute.For<ICompositeViewEngine>();
            viewEngine.FindView(controller.ControllerContext, viewName, true)
                .Returns(ViewEngineResult.NotFound(viewName, SearchedLocations));
            RegisterViewEngine(controller, services, viewEngine);

            var result = await controller.RenderViewAsync(viewName, new object());

            result.Should().Be($"A view with the name {viewName} could not be found");
        }

        [Fact]
        public async Task RenderViewAsync_ViewEngineServiceMissing_ThrowsInvalidOperationException()
        {
            var controller = CreateController(out _);

            var act = () => controller.RenderViewAsync("View", new object());

            await act.Should().ThrowAsync<InvalidOperationException>()
                .WithMessage("ICompositeViewEngine service is not available");
        }

        [Fact]
        public async Task RenderViewAsync_EmptyViewName_UsesActionNameAndRendersModel()
        {
            const string actionName = "TestAction";
            var model = new { Name = "Test model" };
            var controller = CreateController(out var services, actionName);
            var view = new RenderingView();
            var viewEngine = Substitute.For<ICompositeViewEngine>();
            viewEngine.FindView(controller.ControllerContext, actionName, true)
                .Returns(ViewEngineResult.Found(actionName, view));
            RegisterViewEngine(controller, services, viewEngine);

            var result = await controller.RenderViewAsync(string.Empty, model);

            result.Should().Be("Rendered view");
            controller.ViewData.Model.Should().BeSameAs(model);
            viewEngine.Received(1).FindView(controller.ControllerContext, actionName, true);
        }

        [Fact]
        public async Task RenderViewAsync_PartialView_UsesExplicitNameAndDisablesMainPageLookup()
        {
            const string viewName = "PartialView";
            var controller = CreateController(out var services);
            var viewEngine = Substitute.For<ICompositeViewEngine>();
            viewEngine.FindView(controller.ControllerContext, viewName, false)
                .Returns(ViewEngineResult.NotFound(viewName, Array.Empty<string>()));
            RegisterViewEngine(controller, services, viewEngine);

            await controller.RenderViewAsync(viewName, new object(), partial: true);

            viewEngine.Received(1).FindView(controller.ControllerContext, viewName, false);
        }

        private static TestController CreateController(out ServiceCollection services, string actionName = "TestAction")
        {
            var httpContext = new DefaultHttpContext();
            services = new ServiceCollection();
            httpContext.RequestServices = services.BuildServiceProvider();

            var controller = new TestController
            {
                ControllerContext = new ControllerContext
                {
                    HttpContext = httpContext,
                    RouteData = new RouteData(),
                    ActionDescriptor = new ControllerActionDescriptor { ActionName = actionName },
                },
            };
            controller.TempData = new TempDataDictionary(httpContext, Substitute.For<ITempDataProvider>());

            return controller;
        }

        private static void RegisterViewEngine(TestController controller, ServiceCollection services, ICompositeViewEngine viewEngine)
        {
            services.AddSingleton(viewEngine);
            controller.HttpContext.RequestServices = services.BuildServiceProvider();
        }

        private sealed class TestController : Controller
        {
        }

        private sealed class RenderingView : IView
        {
            public string Path => "TestView";

            public Task RenderAsync(ViewContext context)
            {
                return context.Writer.WriteAsync("Rendered view");
            }
        }
    }
}
