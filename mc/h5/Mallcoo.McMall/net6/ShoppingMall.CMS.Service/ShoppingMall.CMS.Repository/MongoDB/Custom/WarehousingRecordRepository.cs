using ShoppingMall.Entity.Custom.ERP;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Repository.MongoDB.Custom
{
    /// <summary>
    /// 
    /// </summary>
    public class WarehousingRecordRepository : ShoppingMallCustomBaseRep_Mongo<WarehousingRecord, long>
    {
        #region 查找所有已发货的酒数据

        public List<WarehousingRecord> GetSendWineList(long mallID,long shopID)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.MallID, mallID),
                                Filter.Eq(x => x.ShopID, shopID),
                                Filter.Eq(x => x.WarehousingStatus,45)
                );
            return base.GetList(filter);
        }

        #endregion
    }
}
