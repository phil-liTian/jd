package com.jd.mallcoo.custom.mp.contract.dto.rewardcenter;

import com.jd.mallcoo.custom.mp.contract.base.BasePageRequestV2;

public class CouponChannelListRequest  extends BasePageRequestV2 {
    private String channelName;

    public String getChannelName() {
        return channelName;
    }

    public void setChannelName(String channelName) {
        this.channelName = channelName;
    }
}
