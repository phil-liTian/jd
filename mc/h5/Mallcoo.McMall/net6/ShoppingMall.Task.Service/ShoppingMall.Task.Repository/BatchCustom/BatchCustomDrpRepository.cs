using ShoppingMall.Entity.BatchCustom;
using ShoppingMall.Entity.Custom;
using ShoppingMall.Entity.Custom.YOD.TaskEntity;
using ShoppingMall.Repository.Mongo;

namespace ShoppingMall.Task.Repository.BatchCustom
{
    /// <summary>
    /// 批量定制分销信息
    /// </summary>
    public class BatchCustomDrpRepository : ShoppingMallCustomBaseRep_Mongo<BatchCustomDrp, long>
    {
    }
}
