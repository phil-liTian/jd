package com.jd.mallcoo.custom.pojo.mongo.custom.renheng;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * @author liuxiaoqing45
 * @date 2023-10-20
 * 用户选择的社区
 */
@Document(collection = "RenHengUserCommunity")
public class UserCommunity  extends BaseMallIdEntity {
    /**
     *用户id
     */
    @Field(value = "UserId")
    private long userId;
    /**
     * 城市名称
     */
    @Field(value = "CityName")
    private  String cityName;
    /**
     *社区名称
     */
    @Field(value = "CommunityName")
    private String communityName;

    public long getUserId() {
        return userId;
    }

    public void setUserId(long userId) {
        this.userId = userId;
    }

    public String getCityName() {
        return cityName;
    }

    public void setCityName(String cityName) {
        this.cityName = cityName;
    }

    public String getCommunityName() {
        return communityName;
    }

    public void setCommunityName(String communityName) {
        this.communityName = communityName;
    }
}
