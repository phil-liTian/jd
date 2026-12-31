package com.jd.mallcoo.custom.mp.contract.request.renheng;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.common.annotations.ExcelAttribute;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;

/**
 * @author liuxiaoqing45
 * @date 2023-10-20
 */
public class UpdateCommunityInfoRequest extends BaseMallIDRequest {
    /**
     * 城市名称
     */
    @JsonProperty(value = "CityName")
    @ExcelAttribute(order =1,headerName = "城市")
    private  String cityName;
    /**
     *社区名称
     */
    @JsonProperty(value = "CommunityName")
    @ExcelAttribute(order =2,headerName = "社区")
    private String communityName;
    /**
     * 主键Id
     */
    @JsonProperty(value = "Id")
    private long id;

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

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }
}
