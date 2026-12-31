using System;
using System.Collections.Generic;
using System.Text;

namespace Mallcoo.MVip.InterfaceHttpEntity.XingHe_CZK
{
    public class QryBindCardListRequest
    {
        /// <summary>
        /// 登录ID，用户登录ID视登录类型而定
        /// </summary>
        public string LoginId { get; set; }

        /// <summary>
        /// 登录ID类型，用户登录类型，可选值为openId, mobile, email, mtaobao, uid3rd
        /// </summary>
        public string LoginIdType { get; set; }

        /// <summary>
        /// 注册渠道，用户注册渠道，可选值为WeChat, ALIPAY, App, WEB, MTAOBAO
        /// </summary>
        public string ReChannel { get; set; }

        /// <summary>
        /// 钱包类型
        /// </summary>
        public string CpType { get; set; }

        /// <summary>
        /// 是否分页
        /// </summary>
        public string IsPager { get; set; }

        /// <summary>
        /// 页码
        /// </summary>
        public string PageNo { get; set; }

        /// <summary>
        /// 每页大小
        /// </summary>
        public string PageSize { get; set; }

        /// <summary>
        /// 是否查询过期红包、券
        /// </summary>
        public string Expired { get; set; }

        /// <summary>
        /// 券使用次数比较方向
        /// </summary>
        public string TimesDir { get; set; }

        /// <summary>
        /// 券使用次数
        /// </summary>
        public string Times { get; set; }

        /// <summary>
        /// 失效卡
        /// </summary>
        public string InvalidCard { get; set; }
    }

}
