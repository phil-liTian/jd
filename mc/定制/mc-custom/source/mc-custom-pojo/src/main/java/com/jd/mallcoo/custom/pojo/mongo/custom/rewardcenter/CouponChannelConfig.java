package com.jd.mallcoo.custom.pojo.mongo.custom.rewardcenter;

import com.jd.mallcoo.auto.annotation.AutoRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.BusinessLongEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.util.List;

@Document(collection = "CouponChannelConfig")
@AutoRepository
public class CouponChannelConfig extends BusinessLongEntity {
    @Field("ChannelName")
    private String channelName;
    @Field("ChannelId")
    private Long channelId;
    @Field("MallIds")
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
