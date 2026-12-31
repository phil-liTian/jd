using Mc.Mall.Service.ContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel
{
    public class CouponDomain
    {

        //
        // 摘要:
        //     微信审核状态描述
        [Obsolete("废弃，如果直接删除可能导致后台业务出问题")]
        public string StatuName { get; set; }
        //
        // 摘要:
        //     微信审核状态
        [Obsolete("废弃，如果直接删除可能导致后台业务出问题")]
        public int WXCheckState { get; set; }
        //
        // 摘要:
        //     最后修改时间
        public DateTime UpdateTime { get; set; }
        //
        // 摘要:
        //     最后修改人名称
        public string UpdateName { get; set; }
        //
        // 摘要:
        //     参与商家集合（核销商户）
        public List<JoinShop> JoinShopList { get; set; }
        //
        // 摘要:
        //     商场或商家名称
        public string MallOrShopName { get; set; }
        //
        // 摘要:
        //     是否开启口令核销
        public bool IsPwdForVerify { get; set; }
        //
        // 摘要:
        //     是否第三方券
        public bool IsThirdVCode { get; set; }
        //
        // 摘要:
        //     剩余库存
        public int StoreOverCount { get; set; }
        //
        // 摘要:
        //     库存总数(大于等于0)
        public int StoreCount { get; set; }
        //
        // 摘要:
        //     有效期（拼接后的描述）
        public string YXQ { get; set; }
        //
        // 摘要:
        //     如果核销放是商家，此处存储商家名称集合
        public string ShopNameList { get; set; }
        //
        // 摘要:
        //     如果核销放是商家，此处存储商家ID集合
        public List<long> ShopIDList { get; set; }
        //
        // 摘要:
        //     核销方（1:不用核销 2：商场 3：商家）
        public VerificationType Verification { get; set; }
        //
        // 摘要:
        //     类型名称
        public string TypeName { get; set; }
        //
        // 摘要:
        //     卡券类型
        public CardVoucherType Type { get; set; }
        //
        // 摘要:
        //     副标题
        public string Subtitle { get; set; }
        //
        // 摘要:
        //     券名称(标题)
        public string Name { get; set; }
        //
        // 摘要:
        //     商场ID
        public long MallID { get; set; }
        //
        // 摘要:
        //     卡券模板编号(各券平台自己的编号)
        public string PlatformRuleNo { get; set; }
        //
        // 摘要:
        //     卡券模板编号(券中心)
        public string RuleNo { get; set; }
        //
        // 摘要:
        //     券平台名称，如“猫酷券”
        public string PlatformName { get; set; }
        //
        // 摘要:
        //     券平台的券模板ID，由券模块提供
        public long PlatformID { get; set; }
        //
        // 摘要:
        //     卡券模板ID【券中心】
        public long ID { get; set; }
        //
        // 摘要:
        //     券模板有效期开始时间【仅当 IndateType = 2 时有值】
        public DateTime FixedDateBegin { get; set; }
        //
        // 摘要:
        //     券模板有效期结束时间【仅当 IndateType = 2 时有值】
        public DateTime FixedDateEnd { get; set; }

        //
        // 摘要:
        //     集团券模板编号【仅集团券模板分配到商场去的此列有值】
        public string GroupRuleNo { get; set; }
    }

    //
    // 摘要:
    //     核销商家
    public class JoinShop
    {
        //
        // 摘要:
        //     商家ID
        public long ID { get; set; }
        //
        // 摘要:
        //     商家名称
        public string Name { get; set; }
        //
        // 摘要:
        //     商家Logo
        public string Logo { get; set; }
    }
}
