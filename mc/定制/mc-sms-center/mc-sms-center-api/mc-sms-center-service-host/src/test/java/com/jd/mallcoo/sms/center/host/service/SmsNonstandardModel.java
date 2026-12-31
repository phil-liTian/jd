package com.jd.mallcoo.sms.center.host.service;

import java.util.ArrayList;
import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2023-12-01
 */
public class SmsNonstandardModel {
    /// <summary>
    /// 最大帧
    /// </summary>
    public int MaxFrame ;
    /// <summary>
    /// 最大播放时长
    /// </summary>
    public int MaxDur ;
    /// <summary>
    /// 群发间隔符号 默认英文逗号(,)
    /// </summary>
    public String MobileSpit ;

    /// <summary>
    /// 最大发送手机数量
    /// </summary>
    public int MaxMobiles ;

    /// <summary>
    /// 短信内容模板
    /// </summary>
    public String SMSContentTemplate ;

    /// <summary>
    /// 彩信内容
    /// </summary>
    public String MMSContentTemplate ;

    /// <summary>
    /// 帧
    /// </summary>
    public String MMSFrameTemplate ;

    /// <summary>
    /// 第三方接口类型
    /// </summary>
    public Integer SMSInterfaceType ;
    /// <summary>
    /// 提取结果路径
    /// </summary>
    public String ResposePath ;
    /// <summary>
    /// 结果路径
    /// </summary>
    public String ResultPath ;

    /// <summary>
    /// 正确结果
    /// </summary>
    public String TrueResult ;

    /// <summary>
    /// 正确结果包含判断
    /// </summary>
    public String TrueResultContain ;

    /// <summary>
    /// 异常路径
    /// </summary>
    public String ExceptionPath ;

    /// <summary>
    /// WebService内容模板
    /// </summary>
    public String WebServiceTemplate ;

    /// <summary>
    /// 内容类型
    /// </summary>
    public String ContentType ;

    /// <summary>
    /// http内容编码方式
    /// </summary>
    public String ContentEncoding ;

    /// <summary>
    /// 特殊内容编码
    /// </summary>
    public String ContentEncodingOther ;

    /// <summary>
    /// Http UserAgent
    /// </summary>
    public String UserAgent ;

    /// <summary>
    /// 自定义头
    /// </summary>
    public String Headers ;

    /// <summary>
    /// Http协议编码
    /// </summary>
    public String HttpEncoding ;

    /// <summary>
    /// 短信第三方接口参数
    /// </summary>
    public List<SmsNonstandardArgModel> SmsNonstandardArgs ;
    /// <summary>
    /// 彩信第三方接口参数
    /// </summary>
    public List<SmsNonstandardArgModel> MMSNonstandardArgs ;


    /// <summary>
    /// 短信第三方接口异常返回参数
    /// </summary>
    public List<SmsNonstandardArgModel> WsExcepitons ;

    /// <summary>
    /// 异常返回值判断方式
    /// </summary>
    public String WSExceptionType;


    /// <summary>
    /// 
    /// </summary>
    public SmsNonstandardModel()
    {
        this.SmsNonstandardArgs =new ArrayList<>();
        this.WsExcepitons = new ArrayList<>();
        this.MMSNonstandardArgs = new ArrayList<>();
    }
    
}
