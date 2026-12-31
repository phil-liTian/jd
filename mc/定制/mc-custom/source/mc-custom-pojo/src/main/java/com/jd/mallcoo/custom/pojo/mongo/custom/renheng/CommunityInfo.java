package com.jd.mallcoo.custom.pojo.mongo.custom.renheng;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * @author liuxiaoqing45
 * @date 2023-10-20
 * 仁恒社区基础数据
 */
@Document(collection = "RenHengCommunityInfo")
public class CommunityInfo extends BaseMallIdEntity {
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
    /**
     * 父级Id
     * 保存城市的时候id是0
     */
    @Field(value = "ParentId")
    private long parentId;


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

    public long getParentId() {
        return parentId;
    }

    public void setParentId(long parentId) {
        this.parentId = parentId;
    }
}
