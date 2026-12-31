using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.MQ
{
    public class MQMarketingTaskRequest : MQBaseRequest<MarketingTaskRequestModel>, ISearchKey
    {

        public override string GetSearchKey()
        {
            return $"mid:{Data.MallID},planid:{Data.PlanID}";
        }
    }

    public class MarketingTaskRequestModel : IMQMessageModel
    {
        public long PlanID { get; set; }
        public long MallID { get; set; }
        public long UserID { get; set; }
        public string Mobile { get; set; }
        /// <summary>
        /// 次数
        /// </summary>
        public int SendCount { get; set; }

        #region 消费信息
        public List<MarketingTaskQueueEventModel> Events { get; set; }

        public long GetMallID()
        {
            return MallID;
        }
        public long GetUID()
        {
            return UserID;
        }
        #endregion
    }

    public class MarketingTaskQueueEventModel
    {
        /// <summary>
        /// 订单号
        /// </summary>
        public string OrderID { get; set; }

        /// <summary>
        /// 消费金额
        /// </summary>
        public decimal ConsumeAmount { get; set; }

        /// <summary>
        /// 店铺ID
        /// </summary>
        public string ShopID { get; set; }

        /// <summary>
        /// 事件发生时间
        /// </summary>
        public string RealEventTime { get; set; }
    }
}
