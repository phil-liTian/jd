using Mallcoo.BzLog.AOP;
using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.InnerAuth;
using Mc.Custom.Entity.XC;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Repository.InnerAuth
{
    public class WYOrganizationRepository : CustomBaseRepository_Mongo<WYOrganization, long>
    {
        /// <summary>
        ///更新
        /// </summary>
        /// <param name="id"></param>
        /// <param name="package"></param>
        /// <returns></returns>
        public async Task<bool> UpdateOrgAsync( WYOrganization update)
        {
            return await base.FindOneAndUpdateAsync(o => o.OrgID == update.OrgID, Builders<WYOrganization>.Update.Set(x=>x.OrgID,update.OrgID).Set(x=>x.OrgName,update.OrgName).Set(x=>x.OrgLevel,update.OrgLevel).Set(x=>x.MallID,update.MallID).Set(x=>x.MallName,update.MallName).Set(x=>x.UpdateTime,update.UpdateTime).Set(x=>x.Updator,update.Updator).Set(x=>x.UpdatorID,update.UpdatorID)) != null;
        }
    }

    /// <summary>
    /// 首页定制
    /// </summary>
    public class WYHomeCustomRepository : CustomBaseRepository_Mongo<WYHomeCustom, long>
    {
       
    }
    /// <summary>
    /// 热门搜索
    /// </summary>
    public class WYHotSearchCustomRepository : CustomBaseRepository_Mongo<WYHotSearchCustom, long>
    {

    }
    /// <summary>
    /// 吾悦精选定制
    /// </summary>
    public class WYSelectionCustomRepository : CustomBaseRepository_Mongo<WYSelectionCustom, long>
    {

    }


}
