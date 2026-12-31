package com.jd.mallcoo.custom.contract.dto.renheng;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author liuxiaoqing45
 * @date 2023-10-20
 */
public class CommunityInfoDto {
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
    /**
     * 父级Id
     * 保存城市的时候id是0
     */
    @JsonProperty(value = "ParentId")
    @ApiModelProperty(name = "CommunityName",value = "社区名称")
    private long parentId;
    /**
     * id
     */
    @JsonProperty(value = "Id")
    @ApiModelProperty(name = "Id",value = "")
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

    public long getParentId() {
        return parentId;
    }

    public void setParentId(long parentId) {
        this.parentId = parentId;
    }

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }
}
