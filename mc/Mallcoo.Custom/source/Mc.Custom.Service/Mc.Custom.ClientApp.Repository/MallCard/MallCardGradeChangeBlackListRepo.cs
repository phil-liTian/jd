using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.MallCard;
using Mc.Custom.Enum.MallCard;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Repository.MallCard
{
    public class MallCardGradeChangeBlackListRepo : CustomBaseRepository_Mongo<MallCardGradeChangeBlackList, long>
    {
        public async Task<bool> CheckIsBan(long mallId, string mobile)
        {
            return await CountAsync(Filter.Where(o => o.MallID == mallId && o.Mobile == mobile)) > 0;
        }
    }
}
