package com.jd.mallcoo.sms.center.host.service;


/**
 * @author liuxiaoqing45
 * @date 2023-12-01
 */
public class SmsSettingModel {
    public String ID;

    /// <summary>
    /// 
    /// </summary>
    public long MallID;

    /// <summary>
    /// 
    /// </summary>
    public String MallName;

    /// <summary>
    /// 玖伍二七需要的企业ID
    /// </summary>
    public String CompanyID;

    /// <summary>
    /// 账号
    /// </summary>
    public String UserId;

    /// <summary>
    /// 密码
    /// </summary>
    public String Password;

    /// <summary>
    /// 所属
    /// </summary>
    public Integer Owner;

    /// <summary>
    /// 供应商
    /// </summary>
    public String Supplier;

    /// <summary>
    /// 接口基地址
    /// </summary>
    public String BaseUrl;

    /// <summary>
    /// 发送类型 默认0验证短信 1营销短信 2单发营销 3彩信短信
    /// </summary>
    public int SmsSendType;

    public Integer SmsType;

    /// <summary>
    /// 第三方接口数据
    /// </summary>
    public SmsNonstandardModel SmsNonstandard;
    /// <summary>
    /// 接口状态
    /// </summary>
    public Integer Status;
    /// <summary>
    /// 签名
    /// </summary>
    public String Sign;

    /// <summary>
    /// 最后修改人
    /// </summary>
    public String LastUpdateUser;

    /// <summary>
    /// 最后修改时间
    /// </summary>
    public String LastUpdateTime;
    /// <summary>
    ///创建时间
    /// </summary>
    public String CreateTime;
    /// <summary>
    /// 创建人
    /// </summary>
    public String CreateUser;

    /// <summary>
    /// 彩信类型
    /// </summary>
    public Integer MMSType;
    /// <summary>
    /// 彩信支持类型
    /// </summary>
    public String MMSFileType;

    /// <summary>
    /// 修改人ID bzlog
    /// </summary>
    public long UpdatorID;
    /// <summary>
    /// 修改人 bzlog
    /// </summary>
    public String Updator;
    /// <summary>
    /// 修改时间 bzlog
    /// </summary>
    public String UpdateTime;
}
