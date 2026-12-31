using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.GHHL;
using Mc.Custom.ClientApp.Service.ContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Repository.GHHL
{
    public class MemberCarNoRepo : CustomBaseRepository_Mongo<MemberCarNo, long>
    {
        /// <summary>
        /// 当前手机号，绑定车牌
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="mobile"></param>
        /// <returns></returns>
        public async Task<MemberCarNo> GetMemberCarNoAsync(long mallID, long uid)
        {
            var filter = Filter.Where(o => o.MallID == mallID && o.UID == uid && !o.IsDel);

            return await GetAsync(filter);
        }


    }

}
