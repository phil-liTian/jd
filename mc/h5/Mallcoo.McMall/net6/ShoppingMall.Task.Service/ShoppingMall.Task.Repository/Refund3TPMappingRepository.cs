using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.Repository
{
    public class Refund3TPMappingRepository : ShoppingMallBaseRepository_Mongo<Refund3TPMapping, long>
    {
        /// <summary>
        /// 获取第三方退款单关联数据
        /// </summary>
        /// <param name="returnOrderID"></param>
        /// <returns></returns>
        public List<Refund3TPMapping> GetByReturnOrderID(long returnOrderID)
        {
            return base.GetList(x => x.ReturnOrderID == returnOrderID);
        }

        /// <summary>
        /// 变更指定ID对应的第三方状态
        /// </summary>
        /// <param name="id"></param>
        /// <param name="thirdPartyReturnOrderStatus"></param>
        public void UpdateTPROStatus(long id, ThirdPartyReturnOrderStatus thirdPartyReturnOrderStatus)
        {
            var filter = Filter.Where(x => x.ID == id);
            var update = Update.Set(x => x.ThirdPartyReturnOrderStatus, thirdPartyReturnOrderStatus);
        }
    }
}
