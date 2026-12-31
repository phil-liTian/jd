using ShoppingMall.Entity.Custom;
using ShoppingMall.Repository.Mongo;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using MongoDB.Driver;
using System;
using ShoppingMall.Enum.Custom;
using Mallcoo.Lib.Enum;

namespace ShoppingMall.CMS.Repository.MongoDB.Custom
{
    /// <summary>
    /// 定制活动配置
    /// </summary>
    public class CustomConfigRepository : ShoppingMallCustomBaseRep_Mongo<CustomConfig, long>
    {
        /// <summary>
        /// 获取指定的一批定制配置信息
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="ids"></param>
        /// <returns></returns>
        public List<CustomConfig> GetListByIds(long mallID, IEnumerable<long> ids)
        {
            var filter = Filter.Where(x => ids.Contains(x.ID) && x.MallID == mallID);
            return GetList(filter);
        }

        /// <summary>
        /// 修改寄语
        /// </summary>
        /// <param name="config"></param>
        /// <param name="updateID"></param>
        /// <param name="updateName"></param>
        public void UpdateWishes(CustomConfig config, long updateID, string updateName)
        {
            var filter = Filter.Where(x => x.ID == config.ID);
            var update = Update.Set(x => x.Property1, config.Property1).Set(x => x.Property2, config.Property2)
                .Set(x => x.Photo1, config.Photo1).Set(x => x.Photo2, config.Photo2)
                .Set(x => x.UpdatorID, updateID).Set(x => x.Updator, updateName).Set(x => x.UpdateTime, DateTime.Now);

            UpdateOne(filter, update);
        }

        public long GetCount(long mallId,  CustomConfigType? configType, List<long> excludeActIds)
        {
            var filter = GetFilter(mallId, configType, excludeActIds);
            return this.Count(filter);
        }

        public List<CustomConfig> GetList(long mallId, CustomConfigType? configType, List<long> creationActIds,  int pageIndex = 1, int pageSize = 10)
        {
            var filter = GetFilter(mallId, configType, creationActIds);
            return this.GetPageList(filter, pageIndex, pageSize, Sort.Descending(x => x.ID));
        }

        private FilterDefinition<CustomConfig> GetFilter(long mallId, CustomConfigType? configType, List<long> excludeActIds)
        {
            var filterList = new List<FilterDefinition<CustomConfig>>();
            filterList.Add(Filter.Where(x => x.MallID == mallId && x.Status == Status.Normal));

            if (configType.HasValue)
            {
                filterList.Add(Filter.Where(t => t.Type == configType.Value));
            }
            if (excludeActIds?.Count > 0) {
                filterList.Add(Filter.Where(t => !excludeActIds.Contains(t.ActID)));
            }

            var filter = Filter.And(filterList);
            return filter;
        }
    }
}
