using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Enum
{
    /// <summary>
    /// 京东聚合支付进件附件类型
    /// </summary>
    public enum JdAAttachType : int
    {
        /// <summary>
        /// 无意义的，防止某些序列化工具在序列化时报错
        /// </summary>
        [Description("无意义的，防止某些序列化工具在序列化时报错")]
        None = 0,
        /// <summary>
        /// 收银台
        /// </summary>
        [Description("收银台")]
        CASHIERDESK = 1,
        /// <summary>
        /// 店内照
        /// </summary>
        [Description("店内照")]
        SHOP = 2,
        /// <summary>
        /// 门头照
        /// </summary>
        [Description("门头照")]
        IDENTITYDOOR = 3,
        /// <summary>
        /// 法人身份证（正）
        /// </summary>
        [Description("法人身份证（正）")]
        IDENTITYFRONT = 4,

        /// <summary>
        /// 法人身份证（反）
        /// </summary>
        [Description("法人身份证（反）")]
        IDENTITYOPPOSITE = 5,
        /// <summary>
        /// 商务合作协议照
        /// </summary>
        [Description("商务合作协议照")]
        PROTOCAL = 6,
        /// <summary>
        /// 授权书照片
        /// </summary>
        [Description("授权书照片")]
        AUTHORIZATION = 7,
        /// <summary>
        /// 开户许可证
        /// </summary>
        [Description("开户许可证")]
        PERMIT = 8,
        /// <summary>
        /// 税务登记证
        /// </summary>
        [Description("税务登记证")]
        TAXREGISTRATION = 9,
        /// <summary>
        /// 组织机构代码
        /// </summary>
        [Description("组织机构代码")]
        ORGANIZATIONCODE = 10,
        /// <summary>
        /// 营业执照
        /// </summary>
        [Description("营业执照")]
        LICENCE = 11,
        /// <summary>
        /// 统一社会信用代码
        /// </summary>
        [Description("统一社会信用代码")]
        UNIFIEDSOCIALCREDITCODE = 12,
        /// <summary>
        /// 特殊资质证书
        /// </summary>
        [Description("特殊资质证书")]
        SPECIAL_QUALIFICATION = 13,
        /// <summary>
        /// 手持身份证
        /// </summary>
        [Description("手持身份证")]
        IDENTIFYHANDHOLD = 14,
        /// <summary>
        /// 结算银行卡（正面）
        /// </summary>
        [Description("结算银行卡（正面）")]
        BANKFRONT = 15,
        /// <summary>
        /// 结算账户指定书
        /// </summary>
        [Description("结算账户指定书")]
        AUTHORIZATIONFORSETTLEMENT = 16,
        /// <summary>
        /// 结算人手持结算卡
        /// </summary>
        [Description("结算人手持结算卡")]
        BANKFRONTHOLD = 17,
        /// <summary>
        /// 结算人手持身份证
        /// </summary>
        [Description("结算人手持身份证")]
        HANDHELD_OF_ID_CARD = 18,
        /// <summary>
        /// 结算人身份证（正）
        /// </summary>
        [Description("结算人身份证（正）")]
        SETTLEIDENTITYFRONT = 19,
        /// <summary>
        /// 结算人身份证（反）
        /// </summary>
        [Description("结算人身份证（反）")]
        SETTLEIDENTITYOPPOSITE = 20,
        /// <summary>
        /// 事业单位证明函
        /// </summary>
        [Description("事业单位证明函")]
        CERTIFICATE_FILE =21,
        /// <summary>
        /// 基本存款账户信息
        /// </summary>
        [Description("基本存款账户信息")]
        JdBasicDepositAccount = 22,
        /// <summary>
        /// 特殊资质
        /// </summary>
        [Description("特殊资质")]
        SpecialQualifications = 23,
        /// <summary>
        /// 补充材料
        /// </summary>
        [Description("补充材料")]
        BusinessAdditionPics = 24
    }
}
