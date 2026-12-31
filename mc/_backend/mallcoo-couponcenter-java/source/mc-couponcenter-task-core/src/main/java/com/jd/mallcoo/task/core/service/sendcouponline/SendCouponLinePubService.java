package com.jd.mallcoo.task.core.service.sendcouponline;


import com.jd.mallcoo.enums.CommonEnum;
import com.jd.mallcoo.enums.basic.CouponChangeChannelV2;
import org.springframework.stereotype.Service;

/**
 * 异步发券通用逻辑
 */
@Service
public class SendCouponLinePubService {
    //IMS临时限流
    private static final String IMS_CHANNEL_SUFFIX = "Ims_Temporary";

    /**
     * 获取渠道类别
     *
     * @param changeChannel
     * @return
     */
    public static String getChannelSuffix(int changeChannel) {
        CouponChangeChannelV2 changeChannelEnum = CommonEnum.getEnum(changeChannel, CouponChangeChannelV2.class);
        switch (changeChannelEnum) {
            case MarketingAutomationActive:
            case MarketingAutomationActive_Group:
            case MarketingAutomationTiming:
            case MarketingAutomationTiming_Group:
                return IMS_CHANNEL_SUFFIX;
            default:
                return changeChannel + "";
        }
    }
}