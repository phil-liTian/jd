using Mc.Custom.Entity.CustomPage;
using Mc.Custom.MP.Repository.CustomPage;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Business.CustomPage
{
    public class CustomPageBusiness
    {
        CustomPageDataRepository customPageDataRepository => RepositoryContainer.Resolve<CustomPageDataRepository>();

        public async Task<CustomPageData> GetPageData(long mallId, string name)
        {
            return await customPageDataRepository.GetAsync(o => o.MallID == mallId && o.Name == name);
        }

        public async Task SavePageData(CustomPageData entity)
        {
            await customPageDataRepository.Save(entity);
        }
    }
}
