using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.YDYun;
using Mc.Mall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Repository.YDYun
{
    public class EquipmentRepo : CustomBaseRepository_Mongo<Equipment, long>
    {
        public async Task<Equipment> GetEquipmentIntroductionById(long mallID, long id)
        {
            return await base.GetAsync(Filter.Where(x => x.MallID == mallID && x.ID == id && x.Status == Status.Normal));
        }

    }
}
