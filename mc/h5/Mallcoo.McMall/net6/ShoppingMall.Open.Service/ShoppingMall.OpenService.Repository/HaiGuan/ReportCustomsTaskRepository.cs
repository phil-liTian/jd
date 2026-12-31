using ShoppingMall.Entity.HaiGuan;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.OpenService.Repository.HaiGuan
{
    /// <summary>
    /// 上报海关任务
    /// </summary>
    public class ReportCustomsTaskRepository : ShoppingMallBaseRepository_Mongo<ReportCustomsTask, string>
    {
        /// <summary>
        /// 新增上报海关任务
        /// </summary>
        /// <param name="orderNo"></param>
        /// <param name="mallId"></param>
        /// <param name="sessionID"></param>
        /// <param name="serviceTime"></param>
        public void Add(long mallId, string orderNo, string sessionID,DateTime serviceTime, PayExchangeInfoHeadModel headModel, List<PayExchangeInfo> payExchangeInfos) {
            var entity = new ReportCustomsTask(mallId, orderNo, sessionID, serviceTime);
            entity.PayExchangeInfoHead = headModel;
            entity.PayExchangeInfoList = payExchangeInfos;
            this.Insert(entity);
        }
    }
}
