package com.jd.mallcoo.invoicecenter.common.enums;

/**
 * @author : penghaiqing3
 * @date : 2023/7/26 17:25
 * @desc : 文件描述
 */
public enum OrderLogEventEnum implements CommonEnum{
    /**
     * 服务异常
     */
    Exception(-1, "服务异常"),
    /**
     * 无意义
     */
    None(0, "无意义"),
    /**
     * 订单创建
     */
    Create(1, "订单创建"),
    /**
     * 开票中
     */
    Opening(2, "开票中"),
    /**
     * 开票成功
     */
    OpenSuccess(3, "开票申请成功"),
    /**
     * 重复开票
     */
    RepeatOpen(4, "重复开票"),
    /**
     * 预开票订单超时
     */
    OrderTimeout(5, "预开票订单超时"),
    /**
     * 开票失败
     */
    OpenFail(6, "开票失败"),
    /**
     * 出票成功
     */
    InvoiceSuccess(7, "出票成功"),

    /**
     * 出票失败
     */
    InvoiceFail(8, "出票失败"),

    /**
     * 开票超时
     */
    OpenTimeout(9, "开票超时"),

    /**
     * 发票配置无效
     */
    InvalidInvoiceConfig(10, "发票配置无效"),

    /**
     * 获取发票电子文件失败
     */
    QueryPDFFail(11, "获取发票电子文件失败"),

    /**
     * 邮件发送成功
     */
    SendEmailSuccess(12, "邮件发送成功"),

    /**
     * 邮件发送失败
     */
    SendEmailFail(13, "邮件发送失败"),

    /**
     * 邮件发送失败-无有效邮箱
     */
    SendEmailFail_NotEmail(14, "邮件发送失败-无有效邮箱"),

    /**
     * 上传发票PDF文件成功
     */
    UploadInvoicPDFToWxSuccess(15, "上传发票PDF文件成功"),

    /**
     * 上传发票PDF文件失败
     */
    UploadInvoicPDFToWxFail(16, "上传发票PDF文件失败"),

    /**
     * 获取微信开票平台标识失败
     */
    GetWxInvoiceS_PappidFail(17, "获取微信开票平台标识失败"),

    /**
     * 设置商户联系方式失败
     */
    SetWxContractFail(18, "设置商户联系方式失败"),
    /**
     * 上传商家Logo失败
     */
    UploadLogoFail(19, "上传商家Logo失败"),
    /**
     * 创建商户发票模板失败
     */
    CreateInvoiceTemplateFail(20, "创建商户发票模板失败"),
    /**
     * 微信插卡成功
     */
    InsertInvoiceToWxSuccess(21, "微信插卡成功"),
    /**
     * 微信插卡失败
     */
    InsertInvoiceToWxFail(22, "微信插卡失败"),
    /**
     * 微信插卡授权失败
     */
    WxAuthFail(23, "微信插卡授权失败"),
    /**
     * 微信插卡授权成功
     */
    WxAuthSuccess(24, "微信插卡授权成功"),
    /**
     * 上传发票至文件服务器成功
     */
    UploadInvoicPDFToMcSuccess(25, "上传发票至文件服务器成功"),
    /**
     * 上传发票PDF文件至猫酷OSS服务器
     */
    UploadInvoicPDFToMcFail(26, "上传发票PDF文件至猫酷OSS服务器"),
    /**
     * 支付宝插卡成功
     */
    InsertInvoiceToAliPaySuccess(27, "支付宝插卡成功"),
    /**
     * 支付宝插卡失败
     */
    InsertInvoiceToAliPayFail(28, "支付宝插卡失败"),

    /**
     * 邮件发送中
     */
    SendEmailing(29, "邮件发送中");

    private final int code;
    private final String desc;

    OrderLogEventEnum(int code, String desc) {
        this.code = code;
        this.desc = desc;
    }

    @Override
    public int getCode() {
        return code;
    }

    @Override
    public String getDesc() {
        return desc;
    }
}
