using System.Collections.Generic;
using System.Threading.Tasks;
using Mc.Incentive.Entity;
using Mc.Incentive.MP.Service;

namespace Mc.Incentive.MP.WebSite.Core
{
    public static class CheckMallPluginUtil
    {
        /// <summary>
        /// 插件正常启用状态
        /// </summary>
        private static readonly int PluginNormalState = 2;

        /// <summary>
        /// 获取集团下有满赠插件权限的商场列表
        /// </summary>
        /// <param name="mGroupID"></param>
        /// <returns></returns>
        public static async Task<List<MallLookupEntry>> GetCheckedMallLookupListAsync(long mGroupID)
        {
            var groupMallList = await MallService.GetInstance.GetLookupAsync(mGroupID);
            //集团层 不做过滤 2021.11.10
            return groupMallList;
        }
    }
}