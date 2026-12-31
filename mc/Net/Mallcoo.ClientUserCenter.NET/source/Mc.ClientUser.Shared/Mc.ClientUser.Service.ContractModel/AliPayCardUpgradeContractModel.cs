using System.Collections.Generic;

namespace Mc.ClientUser.Service.ContractModel
{
    /// <summary>
    /// 保存支付宝项目级会员卡模板
    /// </summary>
    public class SaveAliPayProjectTemplateRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 统一背景图 URL
        /// </summary>
        public string UnifiedBackgroundImage { get; set; }
        /// <summary>
        /// 卡号展示方式（二维码|1，条形码|2）
        /// </summary>
        public int CardNoShowWays { get; set; }
        /// <summary>
        /// 是否自定义卡Title
        /// </summary>
        public bool IsDiyCardTitile { get; set; }
        /// <summary>
        /// 自定义卡名称
        /// </summary>
        public string DiyCardTitle { get; set; }
        /// <summary>
        /// 是否显示信息栏
        /// </summary>
        public bool IsShowInfoBar { get; set; }
        /// <summary>
        /// 信息栏展示内容（等级|1，积分|2）
        /// </summary>
        public List<int> InfoShowContent { get; set; }
        /// <summary>
        /// 自定义入口列表
        /// </summary>
        public List<SysFunctionResModel> SysFunctionResList { get; set; }
        /// <summary>
        /// 卡行动点列表
        /// </summary>
        public List<SysFunctionResModel> SysFunctionResActionList { get; set; }
    }

    /// <summary>
    /// 保存支付宝项目级会员卡模板响应
    /// </summary>
    public class SaveAliPayProjectTemplateResponse : ResponseModel
    {
    }
}
