package com.jd.mallcoo.open.core.mongo.open.service;

import com.jd.mallcoo.open.contract.openapi.pojo.BasicInfo;
import org.springframework.stereotype.Service;

@Service
public class SensitiveHandelService {

    // 手机号
    private static final String Mobile = "Mobile";

    // 微信号
    private static final String WXOpenID = "WXOpenID";

    // 车牌号
    private static final String PlateNo = "PlateNo";

    // 邮箱
    private static final String Email = "Email";

    // 地址
    private static final String Address = "Address";

    // QQ号
    private static final String QQ = "QQ";

    /**
     * 敏感数据处理
     */
    public Object handle(String name, Object value, BasicInfo basicInfo) {

        if (basicInfo.getCheckSensitiveInfo()) {
            if (Mobile.equals(name) && basicInfo.getDisableOutputMobile()) {
                return null;
            } else if (WXOpenID.equals(name) && basicInfo.getDisableOutputWXID()) {
                return null;
            } else if (PlateNo.equals(name) && basicInfo.getDisableOutputPlateNumber()) {
                return null;
            } else if (Email.equals(name) && basicInfo.getDisableOutputEmail()) {
                return null;
            } else if (Address.equals(name) && basicInfo.getDisableOutputAddress()) {
                return null;
            } else if (QQ.equals(name) && basicInfo.getDisableOutputQQ()) {
                return null;
            }
        }

        return value;
    }

}
