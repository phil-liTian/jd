using Mc.Content.BaseRepository.Mongo;
using Mc.Content.ClientApp.Service.ContractModel;
using Mc.Content.Entity;
using Mc.Content.Enum;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Content.ClientApp.Repository
{
    /// <summary>
    /// 推荐位
    /// </summary>
    public class RecommendRepo : ContentBaseRepository_Mongo<Recommend, long>
    {
        /// <summary>
        /// 获取当前模块下所有可用的推荐位信息
        /// </summary>
        /// <param name="mid">商场ID</param>
        /// <param name="moduleID">一级分类ID</param>
        /// <param name="subModuleID">二级分类ID</param>
        /// <param name="refID">推荐位ID</param>
        /// <returns></returns>
        public async Task<List<Recommend>> GetList(long mid, ModuleType moduleID, ModuleType subModuleID, string refID)
        {
            var filter = Filter.Where(x => x.MallID == mid && x.ModuleID == moduleID && x.SubModuleID == subModuleID
                                       && x.Status == Mall.Enum.Status.Normal && ((x.StartTime <= DateTime.Now && x.EndTime >= DateTime.Now) || x.StartTime == DateTime.MinValue));
            if (!string.IsNullOrWhiteSpace(refID))
            {
                //如果有推荐位ID，则查询该模块下对应的单独推荐位和公共推荐位
                var filterAlong = Filter.Where(x => x.RefID == refID && x.RecommendType == RecommendType.Alone);
                var filterCommon = Filter.Where(x => x.RecommendType == RecommendType.Common);
                filter = Filter.And(filter, Filter.Or(filterAlong, filterCommon));
            }
            var projection = Projection.Exclude(nameof(Recommend.UpdateTime)).Exclude(nameof(Recommend.Updator))
                .Exclude(nameof(Recommend.UpdatorID)).Exclude(nameof(Recommend.UpdatorID)).Exclude(nameof(Recommend.CreateTime))
                .Exclude(nameof(Recommend.Creator)).Exclude(nameof(Recommend.CreatorID)).Exclude(nameof(Recommend.Status))
                .Exclude(nameof(Recommend.RefName)).Exclude(nameof(Recommend.RefID)).Exclude(nameof(Recommend.SubModuleName))
                .Exclude(nameof(Recommend.SubModuleID)).Exclude(nameof(Recommend.ModuleName)).Exclude(nameof(Recommend.ModuleID));
            //var sort = Sort.Descending(x => x.CreateTime);
            //return await base.GetListAsync(filter: filter, projection: projection, sort: sort);
            var list = await base.GetListAsync(filter: filter, projection: projection);
            if (list.Any())
            {
                list = list.OrderByDescending(x => x.CreateTime).ToList();
            }
            return list;
        }
    }
}
