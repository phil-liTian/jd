using MongoDB.Driver;
using ShoppingMall.Entity.Custom;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Repository.Mongo.Custom
{
    public class WineBlessActConfigRepository : ShoppingMallCustomBaseRep_Mongo<WineBlessActConfig, long>
    {
        /// <summary>
        /// 获取当前时间所在活动时间内的活动配置
        /// </summary>
        /// <returns></returns>
        public WineBlessActConfig GetEffectActConfig(long mallID)
        {
            var now = DateTime.Now;
            var filter = Filter.Where(x => x.MallID == mallID && x.ActStartTime <= now && x.ActEndTime >= now);
            return Get(filter);
        }

        public WineBlessActConfig GetByRoundNo(long mallID, string roundNo)
        {
            var filter = Filter.Where(x => x.MallID == mallID && x.RoundNo == roundNo);
            return Get(filter);
        }

        /// <summary>
        /// 获取当前时间所在活动时间内的活动配置，若无，则获取最近一期的活动
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public WineBlessActConfig GetEffectOrLastActConfig(long mallID)
        {
            WineBlessActConfig config = GetEffectActConfig(mallID);
            if (config != null)
            {
                return config;
            }

            var now = DateTime.Now;
            var filter = Filter.Where(x => x.MallID == mallID && x.ActEndTime <= now);
            var sort = Sort.Descending(x => x.ActEndTime);
            return Get(filter, sort: sort);
        }

        public List<WineBlessActConfig> GetListByIds(List<long> ids)
        {
            if (ids == null || ids.Count == 0)
            {
                return new List<WineBlessActConfig>();
            }

            var filter = Filter.Where(x => ids.Contains(x.ID));
            return GetList(filter);
        }

        public List<WineBlessActConfig> GetListByMallID(long mallID)
        {
            var filter = Filter.Where(x => x.MallID == mallID);
            return GetList(filter);
        }
    }
}
