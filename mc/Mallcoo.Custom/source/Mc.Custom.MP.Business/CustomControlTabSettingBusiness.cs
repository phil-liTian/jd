using Mc.Custom.Entity.CustomControl;
using Mc.Custom.MP.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Business
{
    public class CustomControlTabSettingBusiness
    {
        private static CustomControlTabSettingRepository repository => MongoDB.Repository.RepositoryContainer.Resolve<CustomControlTabSettingRepository>();

        public async static Task<CustomControlTabSetting> FindAsync(long mallid)
        {
            return await repository.GetAsync(o => o.MallID == mallid);
        }

        public async static Task Save(CustomControlTabSetting entity)
        {
            await repository.UpdateOneAsync(o => o.MallID == entity.MallID, entity, true);
        }
    }
}
