using Mc.CatCoupon.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CatCoupon.API.ContractModel.DTO
{
    /// <summary>
    /// 获取猫管家可以进行发券你的券列表Entity
    /// </summary>
    public class GetCouponListEntity
    {
        /// <summary>
        /// 主键ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 卡券规则ID
        /// </summary>
        public long CVRID { get; set; }

        /// <summary>
        /// 卡券规则名称
        /// </summary>
        public string CVRName { get; set; }

        /// <summary>
        /// 副标题
        /// </summary>
        public string SubTitle { get; set; }

        /// <summary>
        /// 投放ID
        /// </summary>
        public long PICMID { get; set; }

        /// <summary>
        /// 卡券类型
        /// </summary>
        public CardVoucherType Type { get; set; }

        /// <summary>
        /// 投放券状态(1正常券、2无库存券、3过期券)
        /// </summary>
        public int PutCouponStatus { get; set; }

        /// <summary>
        /// 剩余库存
        /// </summary>
        public int StoreOverCount { get; set; }

        /// <summary>
        /// 有效期描述(拼接)
        /// </summary>
        public string CVRValidity { get; set; }

        /// <summary>
        /// 是否上次选择（根据入参传入的上次opId，优先返回上次被选择的券）
        /// </summary>
        public bool LastSelected { get; set; }

        #region 每日发放数量限制
        /// <summary>
        /// 开启每日发放限制（true：开启，false：不开启）
        /// </summary>
        public bool OpenEDMaxSendLimit { get; set; }

        /// <summary>
        /// 本日剩余数量
        /// </summary>
        public int TodayOverCount { get; set; }
        #endregion

    }
}
