using Mc.CardVoucher.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon
{
    /// <summary>
    /// 查询券模板 实体
    /// </summary>
    public class GetRules_Out
    {
        /// <summary>
        /// 卡券模板ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 卡券模板编号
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
        /// 单张成本[元]
        /// </summary>
        public double SingleCosts { get; set; }

        /// <summary>
        /// 单张补贴【元】
        /// </summary>
        public double Subsidy { get; set; }

        /// <summary>
        /// 减免金额【代金券专用】
        /// </summary>
        public double? ReduceMoney { get; set; }

        /// <summary>
        /// 抵扣条件(消费满多少元可用。如不写则默认：消费满任意金额可用)[元]【代金券专用】
        /// </summary>
        public double? Deductible { get; set; }

        /// <summary>
        /// 折扣额度【折扣券专用】
        /// </summary>
        public double? DiscountAmount { get; set; }

        /// <summary>
        /// 核销方（1:不用核销 2：商场 3：商家）
        /// </summary>
        public VerificationType Verification { get; set; }

        /// <summary>
        /// 有效期（拼接后的描述）【需要券模块自己拼接好返回】
        /// </summary>
        public string YXQ { get; set; }

        /// <summary>
        /// 优惠内容
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        /// 库存总数(大于等于0)
        /// </summary>
        public int StoreCount { get; set; }

        /// <summary>
        /// 剩余库存
        /// </summary>
        public int StoreOverCount { get; set; }

        /// <summary>
        /// 是否第三方券
        /// </summary>
        public bool IsThirdVCode { get; set; }

        /// <summary>
        /// 是否开启口令核销
        /// </summary>
        public bool IsPwdForVerify { get; set; }

        /// <summary>
        /// 参与商场集合（核销商场）
        /// </summary>
        public List<JoinMall> JoinMallList { get; set; }

        /// <summary>
        /// 参与商家集合（核销商户）
        /// </summary>
        public List<JoinShop> JoinShopList { get; set; }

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

        #region 停车券专用字段

        /// <summary>
        /// 抵用金额(元)
        /// </summary>
        public double InsteadMoney { get; set; }

        /// <summary>
        /// 抵消时常(分钟)
        /// </summary>
        public long InsteadTime { get; set; }
        #endregion

        /// <summary>
        /// 最后修改人名称
        /// </summary>
        public string UpdateName { get; set; }

        /// <summary>
        /// 最后修改时间
        /// </summary>
        public DateTime UpdateTime { get; set; }

        #region 集团相关信息
        /// <summary>
        /// 集团ID【集团券有值】
        /// </summary>
        public long GroupID { get; set; }

        /// <summary>
        /// 集团券模板ID【仅集团券模板分配到商场去的此列有值】
        /// </summary>
        public long GroupRuleID { get; set; }

        /// <summary>
        /// 集团券模板编号【仅集团券模板分配到商场去的此列有值】
        /// </summary>
        public string GroupRuleNo { get; set; }
        #endregion

        /// <summary>
        /// 券所属层级
        /// </summary>
        public LevelType LevelType { get; set; }

        /// <summary>
        /// 券层级创建类别
        /// </summary>
        public CreateLevelType CreateLevelType { get; set; }

        /// <summary>
        /// 商户ID（商户券有值）
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }
    }
}
