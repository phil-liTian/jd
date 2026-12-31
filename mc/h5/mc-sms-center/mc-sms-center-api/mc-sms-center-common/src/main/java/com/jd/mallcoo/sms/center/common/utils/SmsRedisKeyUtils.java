package com.jd.mallcoo.sms.center.common.utils;


import org.apache.commons.lang3.StringUtils;

/**
 * @author lxq
 * @date 2023-05-23
 */
public class SmsRedisKeyUtils {
    /// <summary>
    /// 短信配置相关缓存
    /// </summary>
    public static final String SMS = "SMS:";

    /**
     * 单发营销短信配置列表
     */
    public static final String SingleMulti_Setting = "SingleMultiSetting:";
    /**
     * 验证短信配置列表
     */
    public static final String Single_Setting = "SingleSetting:";

    /**
     * 短信配置缓存过期时间
     */
    public static final long Expire_Time = 60 * 60 * 24 * 7;
    /**
     * 营销短信配置列表
     */
    public static final String Multi_Setting="MultiSetting:";
    /**
     * 彩信短信配置--上传彩信包
     */
    public static final String MMSSubmitPackage_Setting="MMSSetting:SubmitPackage:";
    /**
     * 彩信短信配置--发送彩信
     */
    public static final String MMSSend_Setting = "MMSMultiSetting:SendMMS:";
    /**
     * 视频彩信配置
     */
    public static final  String VideoMMSSend_Setting= "MMSMultiSetting:SendVideoMMS:";

    /**
     * 通知短信配置
     */
    public static final  String Notice_Setting= "NoticeSetting:";

    /**
     * 告警短信配置
     */
    public static final  String Alarm_Setting= "AlarmSetting:";
    /// <summary>
    /// 获取redis的key
    /// </summary>
    /// <param name="resourceId"></param>
    /// <returns></returns>
    public static String GetKey(String resourceId)
    {
        var key = "";
        if (!StringUtils.isEmpty(resourceId))
        {
            key = String.format("%s%s",SMS,resourceId);
        }
        return key;
    }


    /// <summary>
    /// 根据短信类型获取redis的key
    /// </summary>
    /// <param name="mallId"></param>
    /// <param name="smsSendType">0：验证短信，1：营销短信</param>
    /// <param name="smsType">0:国内短信 1：国际短信</param>
    /// <returns></returns>
    public static String GetKey(long mallId, int smsSendType , int smsType , int mmsType)
    {
        switch (smsSendType)
        {
            case 0:
                return SMS+Single_Setting+mallId+"-"+smsType+"-0";
            case 1:
                return SMS+Multi_Setting+mallId+"-"+smsType+"-0";
            case 2:
                return SMS+SingleMulti_Setting+mallId+"-"+smsType+"-2";
            case 3:
                if (mmsType == 0)
                {
                    return SMS+MMSSubmitPackage_Setting+mallId+"-"+smsType+"-3";
                }
                else
                {
                    return SMS+MMSSend_Setting+mallId+"-"+smsType+"-3";
                }
            case 4:
                return SMS+VideoMMSSend_Setting+mallId+"-"+smsType+"-4";
            default:
                return "";
        }
    }

    /**
     * 获取通知key
     * @param mallId
     * @param smsSendType
     * @param user
     * @return
     */
    public static  String GetNoticeKey(long mallId, int smsSendType,String user){
        return SMS+Notice_Setting+mallId+"-"+smsSendType+"-"+user;
    }

    /**
     * 获取告警key
     * @param mallId
     * @return
     */
    public static  String GetAlarmKey(long mallId, int alarmType){
        return SMS+Alarm_Setting+mallId+"-"+alarmType;
    }
}
