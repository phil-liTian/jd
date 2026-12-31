package com.jd.mallcoo.custom.contract.request.renheng;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author liuxiaoqing45
 * @date 2023-10-20
 * 选择社区
 */
public class SelectCommunityRequest extends BaseMallIDRequest {
    /**
     * 城市名称
     */
    @JsonProperty(value = "CityName")
    @ApiModelProperty(name = "CityName",value = "城市名称")
    private  String cityName;
    /**
     *社区名称
     */
    @JsonProperty(value = "CommunityName")
    @ApiModelProperty(name = "CommunityName",value = "社区名称")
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
