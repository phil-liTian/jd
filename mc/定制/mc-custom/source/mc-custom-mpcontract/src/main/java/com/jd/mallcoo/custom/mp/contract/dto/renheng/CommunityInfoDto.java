package com.jd.mallcoo.custom.mp.contract.dto.renheng;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author liuxiaoqing45
 * @date 2023-10-20
 */
public class CommunityInfoDto  {

    @JsonProperty(value = "Id")
    private long id;
    /**
     * 城市名称
     */
    @JsonProperty(value = "CityName")
    private  String cityName;
    /**
     *社区名称
     */
    @JsonProperty(value = "CommunityName")
    private String communityName;

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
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
