using Mc.CatCoupon.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CatCoupon.ContractModel.DTO.MP
{
    /// <summary>
    /// 查询券规则列表实体对象返回
    /// </summary>
    public class CardVoucherRuleResponse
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
        /// 类型名称
        /// </summary>
        public string TypeName { get; set; }

        /// <summary>
        /// 核销方（1:不用核销 2：商场 3：商家）
        /// </summary>
        public VerificationType Verification { get; set; }

        /// <summary>
        /// 如果核销放是商家，此处存储商家ID集合
        /// </summary>
        public List<long> ShopIDList { get; set;}

        /// <summary>
        /// 如果核销放是商家，此处存储商家名称集合
        /// </summary>
        public string ShopNameList { get; set; }

        /// <summary>
        /// 是否开启口令验证[如果启用了微信券体系，没有此选项]
        /// </summary>
        public bool IsPwdForVerify { get; set; }

        /// <summary>
        /// 封面图片
        /// </summary>
        public string CoverImage { get; set; }

        /// <summary>
        /// 有效期（拼接后的描述）
        /// </summary>
        public string YXQ { get; set; }

        /// <summary>
        /// 有效期是否为空[true:没有有效期;false:有有效期]
        /// </summary>
        public bool IsEmptyValidityDate { get; set; }

        /// <summary>
        /// 是否固定日期
        /// </summary>
        public bool IsFixedDate { get; set; }

        /// <summary>
        /// 固定日期[开始]
        /// </summary>
        public DateTime FixedDateBegin { get; set; }

        /// <summary>
        /// 固定日期[结束]
        /// </summary>
        public DateTime FixedDateEnd { get; set; }

        /// <summary>
        /// 延后生效天数
        /// </summary>
        public int DelayEffectiveDays { get; set; }

        /// <summary>
        /// 延后生效天数的时分秒
        /// </summary>
        public TimeSpan DelayEffectiveTime { get; set; }

        /// <summary>
        /// 有效天数
        /// </summary>
        public int EffectiveDays { get; set; }

        /// <summary>
        /// 有效天数的时分秒
        /// </summary>
        public TimeSpan EffectiveTime { get; set; }

        /// <summary>
        /// 库存总数(大于等于0)
        /// </summary>
        public int StoreCount { get; set; }

        /// <summary>
        /// 剩余库存
        /// </summary>
        public int StoreOverCount { get; set; }

        /// <summary>
        /// 微信审核状态
        /// </summary>
        public CheckState WXCheckState { get; set; }

        /// <summary>
        /// 是否第三方券
        /// </summary>
        public bool IsThirdVCode { get; set; }

        /// <summary>
        /// 微信审核状态名称
        /// </summary>
        public string StatuName { get; set; }

        /// <summary>
        /// 商场火商家名称
        /// </summary>
        public string MallOrShopName { get; set; }

        /// <summary>
        /// 参与商家集合（核销商户）
        /// </summary>
        public List<Entity.JoinShop> JoinShopList { get; set; }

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
