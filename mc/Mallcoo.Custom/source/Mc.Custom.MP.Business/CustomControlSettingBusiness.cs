using Mc.Custom.Entity.CustomControl;
using Mc.Custom.MP.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Business
{
    public class CustomControlSettingBusiness
    {
        private static CustomControlSettingRepository repository => MongoDB.Repository.RepositoryContainer.Resolve<CustomControlSettingRepository>();

        public async static Task<CustomControlSetting> FindAsync(long mallid)
        {
            return await repository.GetAsync(o => o.MallID == mallid);
        }

        public async static Task Save(CustomControlSetting entity)
        {
            await repository.UpdateOneAsync(o => o.MallID == entity.MallID, entity, true);
        }
    }
}
