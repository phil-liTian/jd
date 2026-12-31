using ShoppingMall.Entity;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;

namespace ShoppingMall.CMS.Repository.MongoDB
{
    public class DeliverTemplateRepository : ShoppingMallBaseRepository_Mongo<DeliverTemplate, long>
    {
        #region 获取公共商品层创建的所有可用运费模板基本信息列表
        /// <summary>
        /// 获取公共商品层创建的所有可用运费模板基本信息列表
        /// </summary>
        /// <returns></returns>
        public List<DeliverTemplate> GetListByTierType(long groupId)
        {
            if (groupId > 0)
            {
                return GetGroupDeliverTemplate(groupId);
            }

            var filter = Filter.Where(x => x.TierType == Enum.TierType.Public && x.Status == Mc.Mall.Enum.Status.Normal);
            var projection = Projection.Include(x => x.ID).Include(x => x.Name).Include(x => x.TransportFormTypeList);

            return GetList(filter: filter, projection: projection);
        }

        /// <summary>
        /// 获取集团 运费模板
        /// </summary>
        /// <param name="groupId"></param>
        /// <returns></returns>
        private List<DeliverTemplate> GetGroupDeliverTemplate(long groupId)
        {
            var filter = Filter.Where(x => x.TierType == Enum.TierType.Group && x.Status == Mc.Mall.Enum.Status.Normal && x.GroupID == groupId);
            var projection = Projection.Include(x => x.ID).Include(x => x.Name).Include(x => x.TransportFormTypeList);

            return GetList(filter: filter, projection: projection);
        }
        #endregion

        #region 根据ID获取其对应的运费模板基本信息
        /// <summary>
        /// 根据ID获取其对应的运费模板基本信息
        /// </summary>
        /// <param name="ids">ID集合</param>
        /// <returns></returns>
        public List<DeliverTemplate> GetListNameByIDs(IEnumerable<long> ids)
        {
            var filter = Filter.Where(x => ids.Contains(x.ID));
            var projection = Projection.Include(x => x.ID).Include(x => x.Name);

            return GetList(filter: filter, projection: projection);
        }
        #endregion
    }
}
