using Mc.Mall.Enum;
using MongoDB.Driver;
using ShoppingMall.Entity.Custom;
using ShoppingMall.Repository.Mongo;


namespace ShoppingMall.Task.Repository.Custom
{
    /// <summary>
    /// 定制单定制明细
    /// </summary>
    public class OrderCustomizeDetailRepository : ShoppingMallCustomBaseRep_Mongo<OrderCustomizeDetail, long>
    {
        /// <summary>
        /// 根据 定制单IDs 获取定制信息
        /// </summary>
        /// <param name="corderIds"></param>
        /// <returns></returns>
        public List<OrderCustomizeDetail> GetList(List<long> corderIds, Enum.Custom.CustomConfigType configType)
        {
            var filter = Filter.Where(x => corderIds.Contains(x.COrderID)&&x.Type== configType && x.Status == Status.Normal);
            var project = Projection.Include(x => x.ID).Include(x=>x.COrderID).Include(x=>x.COrderDetailID).Include(x=>x.TitleConfigID)
                .Include(x=>x.TitleTemplateID).Include(x=>x.Type);
            return GetList(filter: filter, projection: project,readPreference:ReadPreference.PrimaryPreferred);
        }
    }
}
