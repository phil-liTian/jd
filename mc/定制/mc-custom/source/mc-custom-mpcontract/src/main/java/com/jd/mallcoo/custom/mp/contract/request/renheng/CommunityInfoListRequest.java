package com.jd.mallcoo.custom.mp.contract.request.renheng;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BasePageRequest;

/**
 * @author liuxiaoqing45
 * @date 2023-10-20
 */
public class CommunityInfoListRequest extends BasePageRequest {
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
