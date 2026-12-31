using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Protocol.Responses
{
    /// <summary>
    /// 获取支付渠道配置参数
    /// </summary>
    public class GetChannelConfigResponse
    {
        /// <summary>
        /// 旧使用方式
        /// </summary>
        public bool UseNewExcuteType { get; set; }

        /// <summary>
        /// 客户端拉起支付的方式：1、Url跳转 2、页面提交 3、微信JDK 4、支付宝JDK
        /// 注意每种拉起方式都有点差异，需要单独去开发，jdk类型需要跳转到不通的页面去操作
        /// 使用页面提交的方式也是不能进行当前页面的自动提交，也是使用中转页面进行提交
        /// </summary>
        public int ClientParamsExecuteType { get; set; }

        /// <summary>
        /// 需要跳转的地址，如果拉起来是jdk的时候需要添加
        /// todo:这边思考是否需要进行拉起方式的分类
        /// </summary>
        public string RedirectUrl { get; set; }
    }
}
