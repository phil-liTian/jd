using Mc.Mall.ClientApp.Repository;
using Mc.Mall.ClientApp.Service.CacheUtil;

namespace Mc.Mall.ClientApp.API.HostCore
{
    /// <summary>
    /// 商场配置
    /// </summary>
    public class MallFilterUtil
    {
        #region 构造
        private static MallActivityLimitRepo _mallActivityLimitRepo = new MallActivityLimitRepo();
       /* public MallFilterUtil(MallActivityLimitRepo mallActivityLimitRepo)
        {
            _mallActivityLimitRepo = mallActivityLimitRepo;
        }*/
        #endregion

        #region 获取限制商场的数据
        /// <summary>
        /// 获取限制商场的数据【是否被限制】
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        public static async Task<bool> GetMallLimit(long mallID)
        {
            var mallIdListList = await HuiLocalCache<List<long>>.Instance().GetCache($"GetMallLimit", async () =>
            {
                return await _mallActivityLimitRepo.GetMallIDList();
            }, seconds: 120);

            if(mallIdListList == null || mallIdListList.Count < 1)
            {
                return false;
            }
            return mallIdListList.Contains(mallID);
        }

        #endregion


    }
}
