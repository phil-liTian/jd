package com.jd.mallcoo.custom.mp.contract.dto.rewardcenter;

import com.jd.mallcoo.custom.mp.contract.base.BaseDto;

import java.util.List;

public class CouponChannelListResponse extends BaseDto {
    private String channelName;
    private Long channelId;
    private List<Long> mallIds;

    public String getChannelName() {
        return channelName;
    }

    public void setChannelName(String channelName) {
        this.channelName = channelName;
    }

    public Long getChannelId() {
        return channelId;
    }

    public void setChannelId(Long channelId) {
        this.channelId = channelId;
    }

    public List<Long> getMallIds() {
        return mallIds;
    }

    public void setMallIds(List<Long> mallIds) {
        this.mallIds = mallIds;
    }
}
