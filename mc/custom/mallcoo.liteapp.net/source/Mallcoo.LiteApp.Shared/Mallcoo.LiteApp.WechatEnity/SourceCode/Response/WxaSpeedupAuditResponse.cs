using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.WechatEnity
{ 
    public class WxaSpeedupAuditResponse : BaseResponse
    {

    }
}

/*
返回码     说明
-1        系统繁忙
0	加急成功，请耐心等待审核结果
89401	系统不稳定，请稍后再试，如多次失败请通过社区反馈
89402	该审核单不在待审核队列，请检查是否已提交审核或已审完
89403	本单属于平台不支持加急种类，请等待正常审核流程
89404	本单已加速成功，请勿重复提交
89405	本月加急额度不足，请提升提审质量以获取更多额度
*/
