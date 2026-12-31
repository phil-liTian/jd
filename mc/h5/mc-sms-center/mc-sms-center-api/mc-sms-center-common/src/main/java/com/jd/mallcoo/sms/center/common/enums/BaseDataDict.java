package com.jd.mallcoo.sms.center.common.enums;

import com.jd.mallcoo.sms.center.common.enums.setting.ThirdPushMethodEnum;

import java.util.Map;

/**
 * @author lxq
 * @date 2023-05-19
 */
public class BaseDataDict {
    /**
     * 枚举Map
     */
    public static Map<String, Class> AllDataDict =Map.ofEntries(
            Map.entry("MMSType",MMSType.class),
            Map.entry("Owner",Owner.class),
            Map.entry("SMSInterfaceType",SMSInterfaceType.class),
            Map.entry("SmsSendTypeEnum",SmsSendTypeEnum.class),
            Map.entry("SmsState",SmsState.class),
            Map.entry("SmsType",SmsType.class),
            Map.entry("SmsBalanceNoticeStatus",SmsBalanceNoticeStatus.class),
            Map.entry("ThirdPushMethodEnum", ThirdPushMethodEnum.class),
            Map.entry("SettingType",SettingType.class)
    );
}
