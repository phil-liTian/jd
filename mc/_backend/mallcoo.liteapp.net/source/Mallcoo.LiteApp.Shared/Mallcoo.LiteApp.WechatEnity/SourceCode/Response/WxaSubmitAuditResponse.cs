using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.WechatEnity
{
    public class WxaSubmitAuditResponse : BaseResponse
    {
        /// <summary>
        /// 审核编号
        /// </summary>
        public string auditid { get; set; }
    }
}


/*
返回码		说明
-1			系统繁忙
86000		不是由第三方代小程序进行调用
86001		不存在第三方的已经提交的代码
85006		标签格式错误
85007		页面路径错误
85008		类目填写错误
85009		已经有正在审核的版本
85010		item_list有项目为空
85011		标题填写错误
85023		审核列表填写的项目数不在1-5以内
85077		小程序类目信息失效（类目中含有官方下架的类目，请重新选择类目）
86002		小程序还未设置昵称、头像、简介。请先设置完后再重新提交。
85085		近7天提交审核的小程序数量过多，请耐心等待审核完毕后再次提交
85086		提交代码审核之前需提前上传代码
注意：需要先提交体验版后再提交代码包审核。  
*/
