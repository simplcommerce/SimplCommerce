using System.IO;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using SimplCommerce.Infrastructure;
using SimplCommerce.Infrastructure.Data;
using SimplCommerce.Infrastructure.Web;
using SimplCommerce.Module.Core.Models;
using SimplCommerce.Module.SampleData.Areas.SampleData.ViewModels;

namespace SimplCommerce.Module.SampleData.Areas.SampleData.Components
{
    public class SampleDataFormViewComponent : ViewComponent
    {
        private readonly IRepository<Entity> _entityRepository;

        public SampleDataFormViewComponent(IRepository<Entity> entityRepository)
        {
            _entityRepository = entityRepository;
        }

        public IViewComponentResult Invoke()
        {
            var sampleContentFolder = Path.Combine(GlobalConfiguration.ContentRootPath, "Modules", "SimplCommerce.Module.SampleData", "SampleContent");
            var directoryInfo = new DirectoryInfo(sampleContentFolder);
            var industries = directoryInfo.GetDirectories().Select(x => x.Name).ToList();
            var model = new SampleDataOption
            {
                AvailableIndustries = industries,
                HasProducts = _entityRepository.Query().Any(x => x.EntityTypeId == "Product")
            };
            return View(this.GetViewPath(), model);
        }
    }
}
