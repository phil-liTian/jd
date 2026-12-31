using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel
{
    public class MallConfigResponse
    {

    }
    public class MallConfigSModel
    {
        /// <summary>
        /// 主键
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        ///商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 是否需要商品审核上下架
        /// </summary>
        public bool? IsProductChangeOnSale { get; set; }

        /// <summary>
        /// 订单流水号前缀
        /// </summary>
        public string OrderNoPrefix { get; set; }

        /// <summary>
        /// 积分兑换说明
        /// </summary>
        public string BonusText { get; set; }

        /// <summary>
        /// 搜索预设文案
        /// </summary>
        public string SearchDefault { get; set; }

        /// <summary>
        /// 商场活动公告文案
        /// </summary>
        public string NoticeText { get; set; }

        /// <summary>
        /// 兑换码说明
        /// </summary>
        public string RedeemCodeText { get; set; }

        /// <summary>
        /// 商场自定义编码
        /// </summary>
        public string MallCode { get; set; }

        /// <summary>
        /// 是否停止部分相关接口服务（True：停止，默认是False：不停止）
        /// 目前受此开关管控的是兑良票和下订单流程
        /// 此开关打开时，会停止兑良票和下订单流程并返回用户相关提示
        /// </summary>
        public bool IsStopService { get; set; }

        /// <summary>
        /// 七鱼云客服网站接入代码
        /// </summary>
        public string QiyukfCode { get; set; }

        /// <summary>
        /// 客服暂不开通提示文本
        /// </summary>
        public string QiyukfCode2 { get; set; }

        /// <summary>
        /// 是否隐藏评论入口
        /// </summary>
        public bool IsHideCommont { get; set; }

        /// <summary>
        /// 客服开启状态
        /// The status of customer service. Open:0  Close:1
        /// </summary>
        public ShoppingMall.Enum.CustomerServiceStatus? CustServiceStatus { get; set; }

        #region 商户客服

        /// <summary>
        /// 是否开启商户客服（true：开启，false：关闭）
        /// </summary>
        public bool OpenShopService { get; set; }

        /// <summary>
        /// 商户客服电话
        /// </summary>
        public string ServiceTel { get; set; }

        /// <summary>
        /// 客服图片
        /// </summary>
        public string ServicePhoto { get; set; }

        /// <summary>
        /// 客服标题
        /// </summary>
        public string ServiceTitle { get; set; }
        #endregion

        /// <summary>
        /// 购物车引导跳转地址
        /// 当购物车清空时，点击去购物按钮后的跳转页面（建议跳转电商首页）
        /// </summary>
        public string CartGuideLink { get; set; }

    }
}
