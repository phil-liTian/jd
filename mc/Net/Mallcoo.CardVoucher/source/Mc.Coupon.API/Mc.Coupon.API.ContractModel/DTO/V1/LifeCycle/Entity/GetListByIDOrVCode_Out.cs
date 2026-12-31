using Mc.CardVoucher.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.ContractModel.DTO.V1.LifeCycle
{
    /// <summary>
    /// 根据券ID或VCode获取其对应的所有生命周期的列表 实体
    /// </summary>
    public class GetListByIDOrVCode_Out
    {
        /// <summary>
        /// 主键
        /// </summary>
        public string ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户ID（没值是0）
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 商户Name
        /// </summary>
        public string ShopName { get; set; }

        /// <summary>
        /// 操作方
        /// </summary>
        public OperationMethod OperationType { get; set; }

        /// <summary>
        /// 卡券模板ID（新增）
        /// </summary>
        public long CardVoucherRuleID { get; set; }

        /// <summary>
        /// 卡券ID
        /// </summary>
        public long CardVoucherInfoID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 之前的用户ID
        /// </summary>
        public long UserIDOld { get; set; }

        /// <summary>
        /// 撤销原因状态（1：其他;2：由于服务人员失误，多核销了一张；3：核销错了，应该核销其他的券；）
        /// </summary>
        public List<CancelType> CancelTypeList { get; set; }

        /// <summary>
        /// 撤销核销原因描述
        /// </summary>
        public string CancelDesc { get; set; }

        /// <summary>
        /// 变更类型 领取/核销/过期/撤销核销/退回/冻结/删除
        /// </summary>
        public CouponChangeType ChangeType { get; set; }

        /// <summary>
        /// 变更时间
        /// </summary>
        public DateTime ChangeTime { get; set; }

        /// <summary>
        /// 变更渠道
        /// </summary>
        public CouponChangeChannelV2 ChangeChannel { get; set; }

        /// <summary>
        /// 变更人ID
        /// </summary>
        public long ChangePeopleID { get; set; }

        /// <summary>
        /// 变更人
        /// </summary>
        public string ChangePeople { get; set; }

        /// <summary>
        /// 变更平台 Web/IOS/Adnroid
        /// </summary>
        public CouponChangePlatformV2 ChangePlatform { get; set; }
    }
}
