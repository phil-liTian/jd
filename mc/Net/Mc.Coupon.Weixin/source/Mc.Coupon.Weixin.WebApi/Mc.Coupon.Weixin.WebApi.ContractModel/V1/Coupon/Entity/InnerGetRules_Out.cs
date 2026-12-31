using Mc.Coupon.Weixin.Entity.WX;
using Mc.Coupon.Weixin.Enum.ConponCenter;
using System;
using System.Collections.Generic;

namespace Mc.Coupon.Weixin.WebApi.ContractModel.V1.Coupon
{
    public class InnerGetRules_Out
    {
        /// <summary>
        /// 卡券规则ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 卡券规则编号
        /// </summary>
        public string RuleNo { get; set; }

        /// <summary>
        /// 券名称(标题)
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 副标题
        /// </summary>
        public string Subtitle { get; set; }

        /// <summary>
        /// 卡券类型
        /// </summary>
        public CardVoucherType Type { get; set; }

        /// <summary>
        /// 核销方（1:不用核销 2：商场 3：商家）
        /// </summary>
        public VerificationType Verification { get; set; }

        /// <summary>
        /// 参与商家集合（核销商户）【有则必填】
        /// </summary>
        public List<JoinShop> JoinShopList { get; set; }
        // <summary>
        /// 参与商场集合（核销商场）
        /// </summary>
        public List<JoinMall> JoinMallList { get; set; }

        /// <summary>
        /// 有效期（拼接后的描述）【需要券模块自己拼接好返回】
        /// </summary>
        public string YXQ { get; set; }

        #region 券模板基本有效期信息
        /// <summary>
        /// 券模板有效期类别
        /// </summary>
        public IndateType IndateType { get; set; }

        /// <summary>
        /// 券模板有效期开始时间【仅当 IndateType = 2 时有值】
        /// </summary>
        public DateTime FixedDateBegin { get; set; }

        /// <summary>
        /// 券模板有效期结束时间【仅当 IndateType = 2 时有值】
        /// </summary>
        public DateTime FixedDateEnd { get; set; }
        #endregion

        /// <summary>
        /// 库存总数(大于等于0)
        /// </summary>
        public long StoreCount { get; set; }

        /// <summary>
        /// 剩余库存
        /// </summary>
        public long StoreOverCount { get; set; }

        /// <summary>
        /// 是否第三方券
        /// </summary>
        public bool IsThirdVCode { get; set; }

        public int LevelType { get; set; }
        public int CreateLevelType { get; set; }
        /// <summary>
        /// 最后修改人名称
        /// </summary>
        public string UpdateName { get; set; }

        /// <summary>
        /// 最后修改时间
        /// </summary>
        public DateTime UpdateTime { get; set; }
    }
}