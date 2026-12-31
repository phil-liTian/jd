using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.BIAPIClient.ContractModel
{
    public class TaikooLiOpenOrBindingMallCardTotalRequest : BIRequest
    {
        public TaikooLiOpenOrBindingMallCardTotalRequest()
        {
            ProjectId = 690;
            Action = "query/GetBookmarkEventResult";
            APIKey = "TaikooLiOpenOrBindingMallCardTotal";
            SelectedGroups = null;
            ConditionGroup = null;
        }
    }

    public class TaikooLiMallCardGradeChangeRequest : BIRequest
    {
        public TaikooLiMallCardGradeChangeRequest()
        {
            ProjectId = 690;
            Action = "query/GetBookmarkEventResult";
            APIKey = "TaikooLiMallCardGradeChange";
            SelectedGroups = null;
            ConditionGroup = null;
        }
    }

    public class TaikooLiOpenOrBindingMallCardTotalResponse : BIResponse<TaikooLiOpenOrBindingMallCardTotalTable>
    {

    }
    public class TaikooLiOpenOrBindingMallCardTotalTable
    {
        public long distinct_totalcount_25003 { get; set; }
    }

    public class TaikooLiMallCardGradeChangeResponse : BIResponse<TaikooLiMallCardGradeChangeTable>
    {

    }
    public class TaikooLiMallCardGradeChangeTable
    {
        public long distinct_totalcount_25004 { get; set; }
        public string card_type_before_dim { get; set; }
        public string card_type_dim { get; set; }
    }

    public class IMSSendCouponItemModel
    {
        /// <summary>
        /// 会员卡号（扩展）
        /// </summary>
        public string _membercard_id_dim { get; set; }
        /// <summary>
        /// 卡券ID
        /// </summary>
        public long coupon_id_dim { get; set; }
        /// <summary>
        /// 卡券名称（扩展）
        /// </summary>
        public string coupon_name_extend_dim { get; set; }
        /// <summary>
        /// 领取券的总人数
        /// </summary>
        public int distinct_totalcount_21001 { get; set; }
    }
}
