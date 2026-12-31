using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Enum;
using Mc.CardVoucher.MP.Repository;
using MongoDB.Repository;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.MP.Service
{
    /// <summary>
    /// 券渠道service
    /// </summary>
    public class PlatformService
    {
        #region GetInstance
        private static readonly Lazy<PlatformService> _lazy = new Lazy<PlatformService>(() => { return new PlatformService(); });
        public static PlatformService GetInstance => _lazy.Value;
        private PlatformService() { }
        #endregion

        #region RepositoryInit
        private PlatformConfigRepositoryAsync platformConfigRepAsync => RepositoryContainer.Resolve<PlatformConfigRepositoryAsync>();
        #endregion


        /// <summary>
        /// 获取展示用的渠道数据
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        public async Task<List<object>> GetPTObjShowByMall(long mallID)
        {
            List<PlatformType> ptList = await GetShowPTByMall(mallID);
            List<object> showPTList = new List<object>(10);
            showPTList.Add(new { ID = 0, Name = "全部" });
            foreach (var pt in ptList)
            {
                showPTList.Add(new { ID = (int)pt, Name = pt.Description() });
            }
            return showPTList;
        }

        /// <summary>
        /// 获取指定商场的所有可用渠道枚举
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        public async Task<List<int>> GetPTIntByMall(long mallID)
        {
            List<PlatformType> ptList = await GetShowPTByMall(mallID);
            return ptList.Select(x => (int)x).ToList();
        }


        #region 获取当前商场可展示的券渠道（内存缓存）
        /// <summary>
        /// 当前商场的可用券渠道枚举字典集合
        /// key：商场ID
        /// </summary>
        private ConcurrentDictionary<long, Tuple<DateTime, List<PlatformType>>> ptDicForMall = new ConcurrentDictionary<long, Tuple<DateTime, List<PlatformType>>>();
        /// <summary>
        /// 获取当前商场所有可用的券渠道枚举集合
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<List<PlatformType>> GetShowPTByMall(long mallID)
        {
            if (IsRefresh(mallID))
            {
                Tuple<DateTime, List<PlatformType>> tup = new Tuple<DateTime, List<PlatformType>>(GetNextRefreshTime(), await GetPTByMall(mallID));
                ptDicForMall.AddOrUpdate(mallID, tup, (key, oldValue) => tup);
                return tup.Item2;
            }
            return ptDicForMall[mallID].Item2;
        }

        /// <summary>
        /// 从数据库中获取当前商场的所有可用券渠道枚举集合
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        private async Task<List<PlatformType>> GetPTByMall(long mallID)
        {
            List<PlatformConfig> pConfigList = await platformConfigRepAsync.GetListByMall(mallID);
            return pConfigList.Select(x => x.PlatformType).ToList();
        }

        /// <summary>
        /// 获取下一次数据刷新时间
        /// 注：每个整点去刷新（例：7点刷新、接着是8点刷新，接着9点，以此类推）
        /// </summary>
        /// <returns></returns>
        private DateTime GetNextRefreshTime()
        {
            DateTime nowTime = DateTime.Now;
            return nowTime.AddHours(1).AddMinutes(-nowTime.Minute);
        }

        /// <summary>
        /// 是否需要刷新
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        private bool IsRefresh(long key)
        {
            if (!ptDicForMall.ContainsKey(key))
            {
                return true;
            }

            if (ptDicForMall[key].Item1 <= DateTime.Now)
            {
                return true;
            }

            return false;
        }
        #endregion
    }
}
