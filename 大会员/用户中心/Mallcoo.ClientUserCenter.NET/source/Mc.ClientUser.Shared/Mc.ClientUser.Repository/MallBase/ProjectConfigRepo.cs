using Mc.ClientUser.BaseRepository.Mongo;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Repository
{
    /// <summary>
    /// App配置信息
    /// </summary>
    public class ProjectConfigRepo : MallSPBaseRepository_Mongo<Mc.Mall.Entity.ProjectConfig, long>
    {
        ///// <summary>
        ///// 是否集团会员
        ///// </summary>
        ///// <returns></returns>
        //public async Task<bool> IsGroupMember(long projectConfigID)
        //{
        //    var mallsubgrouplist = await mallSubGroupRepo.GetListAsync(t => t.ProjectConfigID == projectConfigID);
        //    if (mallsubgrouplist != null && mallsubgrouplist.Count > 0)
        //    {
        //        if (mallsubgrouplist.Count == 1)
        //        {
        //            return true;
        //        }
        //        else
        //        {
        //            return false;
        //        }
        //    }
        //    return false;
        //}
    }
}
