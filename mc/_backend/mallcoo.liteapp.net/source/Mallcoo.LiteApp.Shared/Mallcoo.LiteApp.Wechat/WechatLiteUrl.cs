using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.Wechat
{
    public class WechatLiteUrl
    {
        #region 成员管理

        /// <summary>
        /// 绑定微信用户为小程序体验者
        /// </summary>
        public static string BINDTESTER = "https://api.weixin.qq.com/wxa/bind_tester?access_token={0}";

        /// <summary>
        /// 解除绑定小程序的体验者
        /// </summary>
        public static string UNBINDTESTER = "https://api.weixin.qq.com/wxa/unbind_tester?access_token={0}";

        /// <summary>
        /// 获取体验者列表
        /// </summary>
        /// 
        public static string MEMBERAUTH = "https://api.weixin.qq.com/wxa/memberauth?access_token={0}";

        #endregion

        #region 代码管理

        /// <summary>
        /// 为授权的小程序帐号上传小程序代码
        /// </summary>
        public static string WXACOMMIT = "https://api.weixin.qq.com/wxa/commit?access_token={0}";

        /// <summary>

        /// 增加或修改二维码规则
        /// </summary>
        /// POST
        public static string QRCODEJUMPADD = "https://api.weixin.qq.com/cgi-bin/wxopen/qrcodejumpadd?access_token={0}";

        /// <summary>
        /// 获取已设置的二维码规则
        /// </summary>
        /// POST
        public static string QRCODEJUMPGET = "https://api.weixin.qq.com/cgi-bin/wxopen/qrcodejumpget?access_token={0}";

        /// <summary>
        /// 获取校验文件名称及内容
        /// </summary>
        /// POST
        public static string QRCODEJUMPDOWNLOAD = "https://api.weixin.qq.com/cgi-bin/wxopen/qrcodejumpdownload?access_token={0}";


        /// <summary>
        /// 删除已设置的二维码规则
        /// </summary>
        /// POST
        public static string QRCODEJUMPDELETE = "https://api.weixin.qq.com/cgi-bin/wxopen/qrcodejumpdelete?access_token={0}";

        /// <summary>
        /// 发布已设置的二维码规则
        /// </summary>
        /// POST
        public static string QRCODEJUMPPUBLISH = "https://api.weixin.qq.com/cgi-bin/wxopen/qrcodejumppublish?access_token={0}";

        /// 获取体验小程序的体验二维码
        /// </summary>
        public static string WXAGET_QRCODE = "https://api.weixin.qq.com/wxa/get_qrcode?access_token={0}&path={1}";

        /// <summary>
        /// 获取授权小程序帐号的可选类目
        /// </summary>
        public static string WXAGET_CATEGORY = "https://api.weixin.qq.com/wxa/get_category?access_token={0}";

        /// <summary>
        /// 添加类目
        /// </summary>
        public static string WXAADD_CATEGORY = "https://api.weixin.qq.com/cgi-bin/wxopen/addcategory?access_token={0}";

        /// <summary>
        /// 获取小程序的第三方提交代码的页面配置（仅供第三方开发者代小程序调用）
        /// </summary>
        public static string WXAGET_PAGE = "https://api.weixin.qq.com/wxa/get_page?access_token={0}";

        /// <summary>
        /// 将第三方提交的代码包提交审核（仅供第三方开发者代小程序调用）
        /// </summary>
        public static string WXASUBMIT_AUDIT = "https://api.weixin.qq.com/wxa/submit_audit?access_token={0}";

        /// <summary>
        /// 小程序审核撤回（单个帐号每天审核撤回次数最多不超过1次，一个月不超过10次。）
        /// </summary>
        public static string WXAUNDO_CODE_AUDIT = "https://api.weixin.qq.com/wxa/undocodeaudit?access_token={0}";

        /// <summary>
        /// 查询最新一次提交的审核状态（仅供第三方代小程序调用）
        /// </summary>
        public static string WXAGET_LATEST_AUDITSTATUS = "https://api.weixin.qq.com/wxa/get_latest_auditstatus?access_token={0}";

        /// <summary>
        /// 加急审核
        /// </summary>
        public static string WXASPEEDUPAUDIT = "https://api.weixin.qq.com/wxa/speedupaudit?access_token={0}";

        /// <summary>
        /// 发布已通过审核的小程序（仅供第三方代小程序调用）
        /// </summary>
        public static string WXARELEASE = "https://api.weixin.qq.com/wxa/release?access_token={0}";

        /// <summary>
        /// 小程序版本回退（仅供第三方代小程序调用）
        /// </summary>
        public static string WXAREVERTCODERELEASE = "https://api.weixin.qq.com/wxa/revertcoderelease?access_token={0}";

        /// <summary>
        /// 修改小程序可见性
        /// </summary>
        public static string WXACHANGE_VISITSTATUS = "https://api.weixin.qq.com/wxa/change_visitstatus?access_token={0}";
        #endregion

        #region 数据分析

        public static string DATACUBE_GET_APPID_VISIT_DISTRIBUTION = "https://api.weixin.qq.com/datacube/getweanalysisappidvisitdistribution?access_token={0}";

        public static string DATACUBE_GET_APPID_VISIT_Page = "https://api.weixin.qq.com/datacube/getweanalysisappidvisitpage?access_token={0}";

        public static string DATACUBE_GET_APPID_DAILY_SUMMARY = "https://api.weixin.qq.com/datacube/getweanalysisappiddailysummarytrend?access_token={0}";

        public static string DATACUBE_GET_APPID_DAILY_VISIT = "https://api.weixin.qq.com/datacube/getweanalysisappiddailyvisittrend?access_token={0}";

        #endregion

        #region 小程序码

        public static string WXAAPP_CREATEWXAQRCODE = "https://api.weixin.qq.com/cgi-bin/wxaapp/createwxaqrcode?access_token={0}";
        public static string WXA_GETWXACODE = "https://api.weixin.qq.com/wxa/getwxacode?access_token={0}";
        public static string WXA_GETWXACODEUNLIMITED = "https://api.weixin.qq.com/wxa/getwxacodeunlimit?access_token={0}";

        #endregion

        #region 内容安全检测

        /// <summary>
        /// 检查一段文本是否含有违法违规内容
        /// </summary>
        public static string WXA_MSG_SEC_CHECK = "https://api.weixin.qq.com/wxa/msg_sec_check?access_token={0}";

        public static string WXA_IMG_SEC_CHECK = "https://api.weixin.qq.com/wxa/img_sec_check?access_token={0}";
        #endregion

        #region  设置域名

        
        public static string WXA_MODIFY_DOMAIN = "https://api.weixin.qq.com/wxa/modify_domain?access_token={0}";

        public static string WXA_SET_WEBVIEW_DOMAIN = "https://api.weixin.qq.com/wxa/setwebviewdomain?access_token={0}";

        #endregion

        #region  插件

        public static string WXA_PLUGIN = "https://api.weixin.qq.com/wxa/plugin?access_token={0}";

      
        #endregion

        #region

        public static string WXA_SERVICE_MARKET= "https://api.weixin.qq.com/wxa/servicemarket?access_token={0}";

        #endregion

        #region

        public static string GET_APP_ACCESSTOKEN = "https://api.weixin.qq.com/cgi-bin/token?grant_type=client_credential&appid={0}&secret={1}";
        

        #endregion

        #region 模板库管理

        /// <summary>
        /// 获取草稿箱内的所有临时代码草稿
        /// </summary> 
        /// get
        public static string GETTEMPLATEDRAFTLIST = "https://api.weixin.qq.com/wxa/gettemplatedraftlist?access_token={0}";

        /// <summary>
        /// 获取代码模版库中的所有小程序代码模版
        /// </summary>
        /// get
        public static string GETTEMPLATELIST = "https://api.weixin.qq.com/wxa/gettemplatelist?access_token={0}";


        /// <summary>
        /// 将草稿箱的草稿选为小程序代码模版
        /// </summary>
        /// post
        public static string ADDTOTEMPLATE = "https://api.weixin.qq.com/wxa/addtotemplate?access_token={0}";


        /// <summary>
        /// 删除指定小程序代码模版
        /// </summary>
        /// post
        public static string DELETETEMPLATE = "https://api.weixin.qq.com/wxa/deletetemplate?access_token={0}";


        #endregion

        #region 小程序基本信息设置

        public static string GETACCOUNTBASICINFO = "https://api.weixin.qq.com/cgi-bin/account/getaccountbasicinfo?access_token={0}";

        #endregion

        #region QueryQuota

        public static string WXAQUERYQUOTA = "https://api.weixin.qq.com/wxa/queryquota?access_token={0}";

        #endregion

        #region 日志数据
        public static string WXAUSERLOGSEARCH = "https://api.weixin.qq.com/wxaapi/userlog/userlog_search?date={0}&begintime={1}&endtime={2}&start={3}&limit={4}&traceId={5}&id={6}&filterMsg={7}&level={8}&access_token={9}";

        #endregion

        #region Live Goods

        public static string WXA_API_BROADCAST_GOODS_ADD = "https://api.weixin.qq.com/wxaapi/broadcast/goods/add?access_token={0}";

        public static string WXA_API_BROADCAST_GOODS_RESET_AUDIT = "https://api.weixin.qq.com/wxaapi/broadcast/goods/resetaudit?access_token={0}";

        public static string WXA_API_BROADCAST_GOODS_AUDIT = "https://api.weixin.qq.com/wxaapi/broadcast/goods/audit?access_token={0}";

        public static string WXA_API_BROADCAST_GOODS_DELETE = "https://api.weixin.qq.com/wxaapi/broadcast/goods/delete?access_token={0}";

        public static string WXA_API_BROADCAST_GOODS_UPDATE = "https://api.weixin.qq.com/wxaapi/broadcast/goods/update?access_token={0}";

        public static string WXA_API_BROADCAST_GOODS_UPDATESTATUS = "https://api.weixin.qq.com/wxa/business/getgoodswarehouse?access_token={0}";

        public static string WXA_API_BROADCAST_GOODS_MEDIA_IMAGE_UPLOAD = "https://api.weixin.qq.com/cgi-bin/media/upload?access_token={0}&type={1}";

        public static string WXA_API_BROADCAST_ADD_ROOM_GOODS = "https://api.weixin.qq.com/wxaapi/broadcast/room/addgoods?access_token={0}";

        public static string WXA_API_BROADCAST_GET_APPROVED_GOODS = "https://api.weixin.qq.com/wxaapi/broadcast/goods/getapproved?offset={0}&limit={1}&status={2}&access_token={3}";

        #endregion

        #region Session

        public static string SNS_JSCODE2SESSION = "https://api.weixin.qq.com/sns/jscode2session?appid={0}&secret={1}&js_code=123123123&grant_type=authorization_code";

        #endregion

        #region LIVEINFO 直播间
        //创建直播间
        public static string WXAPI_ROOM_CREATE = "https://api.weixin.qq.com/wxaapi/broadcast/room/create?access_token={0}";
        //获取直播间列表
        public static string WXA_GET_LIVEINFO = "https://api.weixin.qq.com/wxa/business/getliveinfo?access_token={0}";
        #endregion

        #region Url_Scheme

        /// <summary>
        /// urlscheme.generate
        /// </summary>
        public static string URLSCHEME_GENERATE = "https://api.weixin.qq.com/wxa/generatescheme?access_token={0}";

        #endregion

        #region 小程序用户隐私保护指引

        /// <summary>
        /// 配置小程序用户隐私保护指引
        /// </summary>
        public static string SETPRIVACYSETTING = "https://api.weixin.qq.com/cgi-bin/component/setprivacysetting?access_token={0}";

        /// <summary>
        /// 查询小程序用户隐私保护指引
        /// </summary>
        public static string GETPRIVACYSETTING = "https://api.weixin.qq.com/cgi-bin/component/getprivacysetting?access_token={0}";

        /// <summary>
        /// 上传小程序用户隐私保护指引
        /// </summary>
        public static string UPLOADPRIVACYEXTFILE= "https://api.weixin.qq.com/cgi-bin/component/uploadprivacyextfile?access_token={0}";

        #endregion

        #region 隐私接口

        /// <summary>
        /// 获取接口列表
        /// </summary>
        public static string GETPRIVACYINTERFACE = "https://api.weixin.qq.com/wxa/security/get_privacy_interface?access_token={0}";

        /// <summary>
        /// 申请接口
        /// </summary>
        public static string APPLYPRIVACY_INTERFACE = "https://api.weixin.qq.com/wxa/security/apply_privacy_interface?access_token={0}";

        #endregion

    }
}
