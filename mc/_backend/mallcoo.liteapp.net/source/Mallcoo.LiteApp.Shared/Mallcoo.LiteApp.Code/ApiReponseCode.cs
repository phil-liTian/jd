using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.Code
{
    public enum ApiReponseCode
    {
        /// <summary>
        /// 成功
        /// </summary>
        [Description("成功")]
        Success = 1,
        /// <summary>
        /// 失败
        /// </summary>
        [Description("失败")]
        Fail = 0,
        /// <summary>
        /// 未知异常
        /// </summary>
        [Description("未知异常")]
        Error = -1,

        /// <summary>
        /// 参数错误
        /// </summary>
        [Description("参数错误")]
        ParameterError = 2,

        /// <summary>
        /// 配置文件异常
        /// </summary>
        [Description("配置文件异常")]
        GetConfigError = 3,

        /// <summary>
        /// 暂无数据
        /// </summary>
        [Description("暂无数据")]
        DataIsNull = 4,

        #region 小程序

        /// <summary>
        /// 开放平台接口异常
        /// </summary>
        [Description("开放平台接口异常")]
        OPServiceException = 100,

        /// <summary>
        /// 微信接口调用异常
        /// </summary>
        [Description("微信接口调用异常")]
        WxInvokeFail = 101,

        /// <summary>
        /// 获取开放平平台模板列表失败
        /// </summary>
        [Description("获取开放平平台模板列表失败")]
        GetOpTemplateListFail = 102,

        /// <summary>
        /// 获取体验者列表失败
        /// </summary>
        [Description("获取体验者列表失败")]
        GetExpListFail = 103,

        /// <summary>
        /// 小程序体验版提交失败
        /// </summary>
        [Description("小程序体验版提交失败")]
        SubmitExpFail = 104,

        /// <summary>
        /// 获取小程序提交代码的页面配置出错
        /// </summary>
        [Description("获取小程序提交代码的页面配置出错")]
        GetPageConfigFail = 105,

        /// <summary>
        /// 获取小程序提交代码的可选类目出错
        /// </summary>
        [Description("获取小程序提交代码的可选类目出错")]
        GetCategoryFail = 106,


        /// <summary>
        /// 小程序未找到或当前状态不对
        /// </summary>
        [Description("小程序未找到或当前状态不对")]
        GetLiteAppFail = 107,
        /// <summary>
        /// 小程序提交审核失败
        /// </summary>
        [Description("小程序提交审核失败")]
        WxaSubmitAuditFail = 108,

        /// <summary>
        /// 小程序获取最新的审核状态失败
        /// </summary>
        [Description("小程序获取最新的审核状态失败")]
        WxaGetLatestAuditStatusFail = 109,
        /// <summary>
        /// 审核异常
        /// </summary>
        [Description("审核异常")]
        SubmitAuditException = 110,

        /// <summary>
        /// 发布小程序失败
        /// </summary>
        [Description("发布小程序失败")]
        WxaReleseFail = 111,

        /// <summary>
        /// 小程序未找到或代码未发布
        /// </summary>
        [Description("小程序未找到或代码未发布")]
        IsNotExistOrNotRelaseError = 112,

        /// <summary>
        /// 获取校验文件名称及内容出错
        /// </summary>
        [Description("获取校验文件名称及内容出错")]
        GetAuthFileFail = 113,

        /// <summary>
        /// 添加二维码规则失败
        /// </summary>
        [Description("添加二维码规则失败")]
        QRCodeJumpAddFail = 114,

        /// <summary>
        /// 发布二维码规则失败
        /// </summary>
        [Description("发布二维码规则失败")]
        QRCodeJumpPublishFail = 115,

        /// <summary>
        /// 绑定用户失败
        /// </summary>
        [Description("绑定用户失败")]
        BindTesterFail = 116,

        /// <summary>
        /// 解绑用户失败
        /// </summary>
        [Description("解绑用户失败")]
        UnBindTesterFail = 117,

        /// <summary>
        /// 获取小程序提交代码的页面配置出错
        /// </summary>
        [Description("获取小程序提交代码的页面配置出错")]
        SubmitAuditFail = 118,
        /// <summary>
        /// 删除二维码规则失败
        /// </summary>
        [Description("删除二维码规则失败")]
        QRCodeJumpDeleteFail = 119,

        /// <summary>
        /// 撤销小程序审核失败
        /// </summary>
        [Description("撤销审核失败")]
        WxaUndoCodeAuditFail = 120,

        /// <summary>
        /// 修改可见性失败
        /// </summary>
        [Description("修改可见性失败")]
        WxaChangeVisitStatusFail = 121,

        /// <summary>
        /// 删除开放平台模板失败
        /// </summary>
        [Description("删除开放平台模板失败")]
        DeleteOpTemplateFail = 122,
        /// <summary>
        /// 草稿选为小程序代码模版失败
        /// </summary>
        [Description("草稿选为小程序代码模版失败")]
        AddDraftToTemplateFail = 123,

        /// <summary>
        /// 小程序未找到
        /// </summary>
        [Description("小程序未找到")]
        IsNotExistFail = 124,
        /// <summary>
        /// 一键升级失败
        /// </summary>
        [Description("一键升级失败")]
        OneClickUpgradeMiniAppFail = 125,

        [Description("加急审核失败")]
        SpeedupAuditFail = 126,

        [Description("小程序导出失败")]
        ExportFail = 129,

        [Description("小程序提交构建失败")]
        SubmitBuildFail = 130,

        #endregion

        /// <summary>
        /// 小程序可以跳转第三方的appid列表超过限制
        /// </summary>
        [Description("小程序可以跳转第三方的appid列表超过限制")]
        AppIdListExceedLimit = 1001,

        /// <summary>
        /// 小程序生成码失败
        /// </summary>
        [Description("小程序生成码失败")]
        WxMiniAppGetWxaCodeFailt = 2001,

        /// <summary>
        /// 未绑定小程序
        /// </summary>
        [Description("未绑定小程序")]
        WxMiniAppGetWxaCodeNoBind = 2002,

        /// <summary>
        /// 小程序未发布
        /// </summary>
        [Description("小程序未发布")]
        WxMiniAppGetWxaCodeNoRelease = 2003,

        /// <summary>
        /// 保存失败
        /// </summary>
        [Description("保存失败：当前有正在审核的版本!")]
        MiniAppUpdateSaveFailt = 3001,

        /// <summary>
        /// 查询限额失败
        /// </summary>
        [Description("查询限额失败")]
        WxaQueryQuotaFail = 4001,

        #region 实时日志功能

        /// <summary>
        /// 查询实时日志失败
        /// </summary>
        [Description("查询实时日志失败")]
        WxaQueryUserLogFail = 5001, 

        #endregion

        #region 敏感词检测

        /// <summary>
        /// 内容检测失败
        /// </summary>
        [Description("内容检测失败")]
        WxSecCheckFailt = 6001,

        #endregion

        #region 小程序发布

        /// <summary>
        /// 获取小程序设置服务器域名列表失败
        /// </summary>
        [Description("获取小程序设置的服务器域名列表失败")]
        WxGetDomainFail = 7001,

        /// <summary>
        /// 设置小程序设置服务器域名失败
        /// </summary>
        [Description("设置小程序设置服务器域名失败")]
        WxAddDomainFail = 7002,

        /// <summary>
        /// 获取小程序设置业务域名列表失败
        /// </summary>
        [Description("获取小程序设置业务域名列表失败")]
        WxGetWebWiewDomainFail = 7003,

        /// <summary>
        /// 设置小程序设置业务域名失败
        /// </summary>
        [Description("设置小程序设置业务域名失败")]
        WxAddWebWiewDomainFail = 7004,
        
        #endregion

        #region OCR功能

        /// <summary>
        /// 银行卡OCR识别失败
        /// </summary>
        [Description("银行卡OCR识别失败")]
        OcrBankCardFailt = 8001,

        /// <summary>
        /// 身份证OCR识别失败
        /// </summary>
        [Description("身份证OCR识别失败")]
        OcrIdCardFailt = 8002,

        /// <summary>
        /// 营业执照OCR识别失败
        /// </summary>
        [Description("营业执照OCR识别失败")]
        OcrBusinessLicenseFailt = 8003,

        #endregion

        #region 直播功能

        /// <summary>
        /// 没有有效的AppId
        /// </summary>
        [Description("没有有效的AppId")]
        NotFoundAppId = 9001,

        /// <summary>
        /// 直播商品添加失败
        /// </summary>
        [Description("直播商品添加失败")]
        WxaApiGoodsAddFailt = 9002,

        /// <summary>
        /// 直播商品更新失败
        /// </summary>
        [Description("直播商品更新失败")]
        WxaApiGoodsUpdateFailt = 9003,

        /// <summary>
        /// 直播商品撤回审核失败
        /// </summary>
        [Description("直播商品撤回审核失败")]
        WxaApiGoodsResetAduitFailt = 9004,

        /// <summary>
        /// 直播商品重新发起审核失败
        /// </summary>
        [Description("直播商品重新发起审核失败")]
        WxaApiGoodsAduitFailt = 9005,

        /// <summary>
        /// 直播商品删除失败
        /// </summary>
        [Description("直播商品删除失败")]
        WxaApiGoodsDeleteFailt = 9006,

        /// <summary>
        /// 添加直播房间商品失败
        /// </summary>
        [Description("添加直播房间商品失败")]
        WxaApiGoodsAddRoomGoodsFailt = 9007, 
        #endregion

        /// <summary>
        /// 用户隐私保护指引未配置或者状态不对
        /// </summary>
        [Description("用户隐私保护指引未配置或者状态不对")]

        UserPrivacyStateNotRight = 9008,


        #region 通用码的功能 10001-11000

        /// <summary>
        /// 业务小程序未设置
        /// </summary>
        [Description("业务小程序未设置")]
        BusinessAppNotSet = 10001,

        /// <summary>
        /// 设置普通二维码数量达到上限
        /// </summary>
        [Description("设置普通二维码数量达到上限")]
        CodeSetLimit = 10002,

        /// <summary>
        /// 上传隐私协议失败
        /// </summary>
        [Description("上传隐私协议失败")]
        UploadPrivacyFail = 10003,

        /// <summary>
        /// 上传隐私协议失败
        /// </summary>
        [Description("小程序隐私协议获取失败！")]
        PrivacyGetFail = 10004,

        #endregion

        #region 支付宝小程序 11001-12000

        /// <summary>
        /// 支付宝小程序回退失败
        /// </summary>
        [Description("支付宝小程序回退失败")]
        AliMiniAppRevertFail = 11001,

        #endregion


    }
}
