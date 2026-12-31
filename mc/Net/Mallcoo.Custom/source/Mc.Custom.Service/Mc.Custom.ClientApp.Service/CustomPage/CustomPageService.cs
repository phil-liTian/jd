using Mc.Custom.ClientApp.Repository.CustomPage;
using Mc.Custom.Entity.CustomPage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.CustomPage
{
    public class CustomPageService
    {
        Lazy<CustomPageDataRepo> customPageDataRepo => new Lazy<CustomPageDataRepo>();

        public async Task<CustomPageData> GetAsync(long mallId, string name)
        {
            return await customPageDataRepo.Value.GetAsync(o => o.MallID == mallId && o.Name == name);
        }
    }
}
