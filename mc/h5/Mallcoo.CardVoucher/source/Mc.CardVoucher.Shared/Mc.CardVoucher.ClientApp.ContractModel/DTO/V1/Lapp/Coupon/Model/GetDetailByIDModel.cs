using Mc.CardVoucher.ClientApp.ContractModel.DTO.V1.Lapp.Mall;
using Mc.CardVoucher.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ClientApp.ContractModel.DTO.V1.Lapp.Coupon
{
    public class GetDetailByIDModel
    {
        public long ID { get; set; }

        /// <summary>
        /// 券Icon图
        /// </summary>
        public string Icon { get; set; }

        /// <summary>
        /// 券类型枚举值
        /// </summary>
        public int TypeID { get; set; }

        /// <summary>
        /// 券类型简称
        /// </summary>
        public string TypeName { get; set; }

        /// <summary>
        /// 券类型描述
        /// </summary>
        public string TypeDesc { get; set; }

        /// <summary>
        /// 副标题
        /// </summary>
        public string Subtitle { get; set; }

        /// <summary>
        /// 券名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 单张成本[元]
        /// </summary>
        public double SingleCosts { get; set; }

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
        /// 有效期描述
        /// </summary>
        public string ValidityPeriodDesc { get; set; }

        /// <summary>
        /// 有效期开始时间描述【老，兼容小程序老版写法】
        /// </summary>
        public string ValidityPeriodStart { get; set; }

        /// <summary>
        /// 有效期截止时间描述【老，兼容小程序老版写法】
        /// </summary>
        public string ValidityPeriodEnd { get; set; }

        /// <summary>
        /// 有效期开始时间描述【新】
        /// </summary>
        public string ValidityPeriodStartNew { get; set; }

        /// <summary>
        /// 有效期截止时间描述【新】
        /// </summary>
        public string ValidityPeriodEndNew { get; set; }

        /// <summary>
        /// 券过期时间描述
        /// </summary>
        public string OverdueTimeDesc { get; set; }

        /// <summary>
        /// 启用时间
        /// </summary>
        public DateTime EnableTime { get; set; }

        /// <summary>
        /// 过期时间
        /// </summary>
        public DateTime OverdueTime { get; set; }

        /// <summary>
        /// 券简介（友好描述）
        /// </summary>
        public string Desc { get; set; }

        public string PartTime { get; set; }

        /// <summary>
        /// 场次信息【场次券专用】
        /// </summary>
        public string EntranceVoucherInfo { get; set; }

        /// <summary>
        /// 适用时段[开始]
        /// </summary>
        public TimeSpan[] TimeBegin { get; set; }
        /// <summary>
        /// 适用时段[结束]
        /// </summary>
        public TimeSpan[] TimeEnd { get; set; }
        /// <summary>
        /// 星期(存储：1 [代表周一]，2 [代表周二]...)
        /// </summary>
        public int[] Week { get; set; }

        /// <summary>
        /// 每日可用时段
        /// </summary>
        public List<DailyPartTime> DPTList { get; set; }

        /// <summary>
        /// 部分时段集合(存储：1 [代表周一]，2 [代表周二]...)
        /// </summary>
        public List<int> PartTimeList { get; set; }

        /// <summary>
        /// 客服电话
        /// </summary>
        public string ConsumerHotline { get; set; }

        /// <summary>
        /// 使用须知
        /// </summary>
        public string UseDesc { get; set; }

        /// <summary>
        /// 使用状态（单券状态）1:已使用 2:已过期 3:未使用
        /// </summary>
        public int UseState { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public CardVoucher.Enum.State State { get; set; }

        /// <summary>
        /// 是否开启口令验证
        /// </summary>
        public bool IsPwdForVerify { get; set; }

        /// <summary>
        /// 操作提示 / 使用提示说明
        /// </summary>
        public string OperationTips { get; set; }

        /// <summary>
        /// 券码
        /// </summary>
        public string VCode { get; set; }

        /// <summary>
        /// 保存分割的码
        /// </summary>
        public string SplitVCode { get; set; }

        /// <summary>
        /// 核销方（1:不用核销 2：商场 3：商家）
        /// </summary>
        public int Verification { get; set; }

        /// <summary>
        /// 二维码or条形码地址
        /// </summary>
        public string imgUrl { get; set; }

        /// <summary>
        /// 规则ID
        /// </summary>
        public long cvrID { get; set; }

        /// <summary>
        /// 核销时间
        /// </summary>
        public string OperatorTime { get; set; }

        /// <summary>
        /// 核销商场名称
        /// </summary>
        public string OperatorMallName { get; set; }

        /// <summary>
        /// 核销商户名称
        /// </summary>
        public string OperatorShopName { get; set; }

        /// <summary>
        /// 核销商户ID
        /// </summary>
        public long OperatorShopID { get; set; }

        /// <summary>
        /// 商户列表
        /// </summary>
        [Obsolete("废弃，改为使用")]
        public string[] ShopListDic { get; set; }

        /// <summary>
        /// 商场及其商户集合
        /// </summary>
        public List<GetShopByCVRIDModel> MallShopList { get; set; }

        /// <summary>
        /// 有效期
        /// </summary>
        public string expDate { get; set; }

        /// <summary>
        /// 券码展示类型
        /// </summary>
        public int ShowType { get; set; }

        #region 券适用业务
        /// <summary>
        /// 是否全部业务都支持（true：全部业务都支持核销）
        /// </summary>
        public bool IsAllApplyBusiness { get; set; }

        /// <summary>
        /// 支持核销的业务渠道集合
        /// </summary>
        public List<CouponChangeChannelV2> ApplyChannelList { get; set; }
        #endregion

        /// <summary>
        /// 券Logo集合
        /// </summary>
        [Obsolete("废弃，改为调用方自己从MallLogo或JoinShopList中拿")]
        public List<string> LogoList { get; set; }

        /// <summary>
        /// 商场Logo
        /// </summary>
        public string MallLogo { get; set; }

        /// <summary>
        /// 是否为部分时段可用（true：部分时段可用，false：所有时段可用）
        /// </summary>
        public bool IsPartTimeUse { get; set; }

        #region 停车券专用字段

        /// <summary>
        /// 抵用金额(元)【停车券专用字段】
        /// </summary>
        public double InsteadMoney { get; set; }

        /// <summary>
        /// 抵消时常(分钟)【停车券专用字段】
        /// </summary>
        public long InsteadTime { get; set; }

        #endregion

        /// <summary>
        /// 单张补贴
        /// </summary>
        public double Subsidy { get; set; }

        /// <summary>
        /// 券平台类别
        /// </summary>
        public int PlatformType { get; set; }

        /// <summary>
        /// 券使用按钮
        /// </summary>
        public UseButton UseButton { get; set; }

        #region 备用字段

        /// <summary>
        /// 备用字段1
        /// </summary>
        public RemarkNodeShow_Out Remark1 { get; set; }

        /// <summary>
        /// 备用字段2
        /// </summary>
        public RemarkNodeShow_Out Remark2 { get; set; }

        /// <summary>
        /// 备用字段3
        /// </summary>
        public RemarkNodeShow_Out Remark3 { get; set; }

        /// <summary>
        /// 备用字段4
        /// </summary>
        public RemarkNodeShow_Out Remark4 { get; set; }

        /// <summary>
        /// 备用字段5
        /// </summary>
        public RemarkNodeShow_Out Remark5 { get; set; }

        /// <summary>
        /// 备用字段6
        /// </summary>
        public RemarkNodeShow_Out Remark6 { get; set; }

        /// <summary>
        /// 备用字段7
        /// </summary>
        public RemarkNodeShow_Out Remark7 { get; set; }

        /// <summary>
        /// 备用字段8
        /// </summary>
        public RemarkNodeShow_Out Remark8 { get; set; }

        /// <summary>
        /// 备用字段9
        /// </summary>
        public RemarkNodeShow_Out Remark9 { get; set; }

        /// <summary>
        /// 备用字段10
        /// </summary>
        public RemarkNodeShow_Out Remark10 { get; set; }

        #endregion

        #region 转赠配置
        /// <summary>
        /// 是否支持转赠（true：支持，false：不支持）
        /// </summary>
        public bool IsDonation { get; set; }
        #endregion

        #region 券使用范围设置
        /// <summary>
        /// 是否开启使用范围（true：开启，false：不开启）
        /// </summary>
        public bool IsUseDist { get; set; }
        #endregion

        /// <summary>
        /// 跳转按钮
        /// </summary>
        public JumpButton JumpButton { get; set; }

        /// <summary>
        /// 服务器时间
        /// </summary>
        public DateTime ServerTime { get; set; }

    }
}
