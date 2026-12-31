using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Service.ContractModel
{
    public class PromotionSignRequest: RequestModel
    {
        /// <summary>
        ///所在商城ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        ///活动ID
        /// </summary>
        public long PromotionID { get; set; }

        /// <summary>
        ///活动名称
        /// </summary>
        public string PromotionName { get; set; }

        /// <summary>
        ///报名人手机
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 活动开始时间
        /// </summary>
        public DateTime PromotionStartTime { get; set; }

        /// <summary>
        ///报名会员卡号
        /// </summary>
        public string CardNo { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 会员卡 卡等级
        /// </summary>
        public long CardTypeID { get; set; }

        /// <summary>
        /// 报名信息
        /// </summary>
        public string SignUpInfo { get; set; }
    }

    public class PromotionSignModel:ResponseModel
    {
        /// <summary>
        /// 是否成功
        /// </summary>
        public bool IsSucess { get; set; }

        /// <summary>
        /// 返回内容
        /// </summary>
        public string Mess { get; set; }
    }

}
