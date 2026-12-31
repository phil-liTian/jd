using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.MP.Code
{
    /// <summary>
    /// 接口客户端代码
    /// </summary>
    [Description("接口客户端代码")]
    public enum MPCode : int
    {
        #region 公用

        /// <summary>
        /// 未知异常
        /// </summary>
        [Description("未知异常")]
        Error = -1,

        /// <summary>
        /// 失败
        /// </summary>
        [Description("失败")]
        Fail = 0,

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
        /// 重复提交数据
        /// </summary>
        [Description("重复提交数据")]
        RepeatSubmit = 3,

        /// <summary>
        /// 请填写完整信息
        /// </summary>
        [Description("请填写完整信息")]
        MessageIsNotFull = 4,

        /// <summary>
        /// 配置错误
        /// </summary>
        [Description("配置错误")]
        ConfigIsError = 5,

        /// <summary>
        /// 暂无数据
        /// </summary>
        [Description("暂无数据")]
        DataIsNull = 6,

        #endregion

        #region 开放平台后台 (5001 - 6000)

        /// <summary>
        /// 没有登录
        /// </summary>
        [Description("没有登录")]
        NotLogin = 5001,

        /// <summary>
        /// 权限分类名称不能为空
        /// </summary>
        [Description("权限分类名称不能为空")]
        NotEmptyAuthorityClassifyName = 5002,

        /// <summary>
        /// 权限分类名称已经存在
        /// </summary>
        [Description("权限分类名称已经存在")]
        AuthorityClassifyNameExist = 5003,

        /// <summary>
        /// 权限名称不能为空
        /// </summary>
        [Description("权限名称不能为空")]
        NotEmptyAuthorityName = 5004,

        /// <summary>
        /// 接口名称不能为空
        /// </summary>
        [Description("接口名称不能为空")]
        NotEmptyAPIName = 5005,

        /// <summary>
        /// 接口名称已经存在
        /// </summary>
        [Description("接口名称已经存在")]
        APINameExist = 5006,

        /// <summary>
        /// 简介不能为空
        /// </summary>
        [Description("简介不能为空")]
        NotEmptyDesc = 5007,

        /// <summary>
        /// 名称不能为空
        /// </summary>
        [Description("名称不能为空")]
        NotEmptyName = 5008,

        /// <summary>
        /// 邮箱不能为空
        /// </summary>
        [Description("邮箱不能为空")]
        NotEmptyEmail = 5009,

        /// <summary>
        /// 接口权限不能为空，请选择接口权限！
        /// </summary>
        [Description("接口权限不能为空，请选择接口权限！")]
        NotEmptyAuthList = 5010,

        /// <summary>
        /// 邮箱格式错误
        /// </summary>
        [Description("邮箱格式错误")]
        EmailError = 5011,

        /// <summary>
        /// 券投放数据异常，券投放信息加载失败
        /// </summary>
        [Description("券投放数据异常，券投放信息加载失败")]
        CouponPutInError = 5012,

        /// <summary>
        /// 角色不能为空，请选择角色！
        /// </summary>
        [Description("角色不能为空，请选择角色！")]
        NotEmptyRoleList = 5013,

        /// <summary>
        /// 角色名称已经存在
        /// </summary>
        [Description("角色名称已经存在")]
        RoleNameExist = 5014,

        /// <summary>
        /// 应用类型名称已经存在
        /// </summary>
        [Description("应用类型名称已经存在")]
        APPTypeNameExist = 5015,

        /// <summary>
        /// 上传的文件没有数据
        /// </summary>
        [Description("上传的文件没有数据")]
        FileNotEmpty = 5016,

        /// <summary>
        /// 该开发者账号已被冻结或删除
        /// </summary>
        [Description("该开发者账号已被冻结或删除")]
        DevelopIsNotAtRightState = 5017,

        #endregion
    }
}
