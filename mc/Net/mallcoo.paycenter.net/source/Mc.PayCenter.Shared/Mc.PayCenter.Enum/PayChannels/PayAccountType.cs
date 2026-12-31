using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Enum.PayChannels
{
    /// <summary>
    /// 支付账号类型
    /// </summary>
    public enum PayAccountType
    {
        [Description("支付宝账号")]
        AliAccount=10,        
        [Description("支付宝开放平台")]
        AliOpen=89,            
        [Description("微信公众账号")]
        WxMp=8,                 
        [Description("微信开放平台")]
        WxOpen=9,              
        [Description("平安付账号")]
        PaPay=18,                
        [Description("银联全渠道")]
        Union=13,
        [Description("银联微信账号")]
        UmsWxPay =19,
        [Description("威富通微信账号")]
        WftWxPay=22,
        [Description("微信小程序账号")]
        WxMin = 23,
        [Description("招行一网通账号")]
        CmbPay = 26,
        [Description("京东白条账号")]
        JdPay = 32,
    }
}
