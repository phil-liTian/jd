using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MPUserIdentity.Code
{
    public enum CodeEnum : int
    {
        /// <summary>
        /// 没有权限
        /// </summary>        
        [Description("没有权限")]
        PermissionDenied = -199,

        /// <summary>
        /// 异常
        /// </summary>
        [Description("异常")]
        Error = -1,

        /// <summary>
        /// 暂无数据
        /// </summary>
        [Description("暂无数据")]
        DataIsNull = 0,
        /// <summary>
        /// 成功
        /// </summary>
        [Description("成功")]
        Success = 1,
        /// <summary>
        /// 参数异常
        /// </summary>
        [Description("参数异常")]
        ParamsError = 2,

        /// <summary>
        /// 参数错误
        /// </summary>
        [Description("参数错误.")]
        ParameterError = 5,

        /// <summary>
        /// 菜单XML配置不正确
        /// </summary>
        [Description("菜单XML配置不正确.")]
        MenuXMLError = 6,
        /// <summary>
        /// 商场维保过期
        /// </summary>
        [Description("商场维保过期")]
        MallMaintenanceError = 100,
        /// <summary>
        /// 商场无效
        /// </summary>
        [Description("商场无效")]
        MallError = 101,
        /// <summary>
        /// 商家无效
        /// </summary>
        [Description("商家无效")]
        ShopError = 102,       

        /// <summary>
        /// 请输入正确的手机号
        /// </summary>
        [Description("请输入正确的手机号")]
        UserPhoneIsError = 305,
        /// <summary>
        /// 与绑定手机号不匹配
        /// </summary>
        [Description("与绑定手机号不匹配")]
        UserPhoneNotMatch = 306,
        /// <summary>
        /// 用户token错误或已过期
        /// </summary>
        [Description("用户token错误或已过期")]
        UserTokenError = 320,

    }
}
