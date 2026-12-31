using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Incentive.ClientApp.ContractModel.DTO.V1.Lapp.Order
{
    /// <summary>
    /// 满赠领取记录详情页 参与的消费记录视图实体
    /// </summary>
    public class GetOrderSMTList
    {
        /// <summary>
        /// 内部交易流水ID
        /// </summary>
        public long InnerID { get; set; }

        /// <summary>
        ///业态ID
        /// </summary>
        public int CommercialTypeID { get; set; }

        /// <summary>   
        /// 业态名称
        /// </summary>
        public string CommercialTypeName { get; set; }

        /// <summary>
        /// 消费商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 消费商户名称
        /// </summary>
        public string ShopName { get; set; }

        /// <summary>
        /// 消费金额
        /// </summary>
        public double Money { get; set; }

        /// <summary>
        /// 消费积分
        /// </summary>
        public double Bonus { get; set; }

        /// <summary>
        /// 交易时间
        /// </summary>
        public DateTime TradeTime { get; set; }
    }
    public class GetOrderSMTListModel
    {
        #region 计算方式

        /// <summary>
        /// 按消费额度
        /// </summary>
        public bool IsConsumeQuota { get; set; }

        /// <summary>
        /// 按消费金额
        /// </summary>
        public bool IsConsumeMoney { get; set; }

        /// <summary>
        /// 按消费积分
        /// </summary>
        public bool IsConsumeScore { get; set; }

        /// <summary>
        /// 按消费笔数
        /// </summary>
        public bool IsConsumeNumber { get; set; }

        #endregion

        /// <summary>
        /// 小票列表
        /// </summary>
        public List<GetOrderSMTList> OrderSMTList { get; set; }
    }


    public class GetOrderSMTListResponse : LappResponse<GetOrderSMTListModel> {
        
    }
}
