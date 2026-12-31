using Mc.CouponCenter.Enum;
using Mc.Custom.ClientApp.Service.ContractModel.MQ;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.Coupons
{

    
    public class MQCouponCancelUseNotifyRequest : MQ.MQBaseRequest<MQCouponCancelUseNotifyModel>, ISearchKey
    {
        public override string GetSearchKey()
        {
            return $"mid:{Data.MallID},uid:{Data.UserID}";
        }
    }

    /// <summary>
    /// 撤销核销
    /// </summary>
    public class MQCouponCancelUseNotifyModel : MQCouponNotify
    {
        /// <summary>
        /// 券ID
        /// </summary>
        public long CouponID { get; set; }

        /// <summary>
        /// 券模板ID
        /// </summary>
        public long CVRID { get; set; }

        /// <summary>
        /// 撤销核销时间
        /// </summary>
        public DateTime UseCancelTime { get; set; }

        /// <summary>
        /// 撤销核销次数
        /// </summary>
        public int CancelCount { get; set; }

        /// <summary>
        /// 使用状态（单券状态）
        /// </summary>
        public UseCouponState UseState { get; set; }

        /// <summary>
        /// 撤销原因状态（1：其他;2：由于服务人员失误，多核销了一张；3：核销错了，应该核销其他的券；）
        /// </summary>
        public List<CancelType> CancelTypeList { get; set; }

        /// <summary>
        /// 撤销核销原因描述
        /// </summary>
        public string CancelDesc { get; set; }

        /// <summary>
        /// 操作人名称
        /// </summary>
        public string OperatorName { get; set; }
    }
}
