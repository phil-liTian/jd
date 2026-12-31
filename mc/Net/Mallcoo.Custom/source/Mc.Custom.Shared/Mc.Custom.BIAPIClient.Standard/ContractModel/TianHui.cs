using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.BIAPIClient.ContractModel
{
  public class TianHuiShopMemberConsumeRequest : BIRequest
    {
        public TianHuiShopMemberConsumeRequest()
        {
            ProjectId = 736;
            Action = "query/GetBookmarkEventResult";
            APIKey = "ShopMemberConsume";
            SelectedGroups = null;
            ConditionGroup = null;
        }
   }

    public class TianHuiShopSubMemberConsumeRequest : BIRequest
    {
        public TianHuiShopSubMemberConsumeRequest()
        {
            ProjectId = 736;
            Action = "query/GetBookmarkEventResult";
            APIKey = "ShopSubMemberConsume";
            SelectedGroups = null;
            ConditionGroup = null;
        }
    }
    public class TianHuiShopSubMemberConsumeResponse : BIResponse<TianHuiShopMemberConsumeModel>
    { 
    }
    public class TianHuiShopMemberConsumeResponse : BIResponse<TianHuiShopMemberConsumeModel>
    { 
    
    }

    public class TianHuiShopMemberConsumeModel
    {

        /// <summary>
        /// 店铺名
        /// </summary>
        public string shop_shopname_dim { get; set; }

        /// <summary>
        /// CRM会员消费的实收金额的总和
        /// </summary>
        public decimal payment_amount_sum_25001 { get; set; }

        /// <summary>
        /// 付款总额占比
        /// </summary>
        public decimal payment_amount_sum_25001_occ { get; set; }
        /// <summary>
        /// CRM会员消费的总次数
        /// </summary>
        public long   totalcount_25001 { get; set; }
        /// <summary>
        /// CRM会员消费次数占比
        /// </summary>
        public decimal totalcount_25001_occ { get; set; }
        /// <summary>
        /// CRM会员消费的会员客单价
        /// </summary>
        public decimal custommeasure51_25001 { get; set; }
        /// <summary>
        /// CRM会员客单价占比
        /// </summary>
         public decimal custommeasure51_25001_occ { get; set; }
        /// <summary>
        /// 排序
        /// </summary>
        public int idx { get; set; }
        /// <summary>
        /// 排名对比
        /// </summary>
        public int rank { get; set; }

    }
}
