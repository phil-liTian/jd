package com.jd.mallcoo.custom.contract.dto.xtd.styleinvitenew;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author liuxiaoqing45
 * @date 2022-11-15
 */
public class BaseInviteNewActivityDto {
    /**
     * 项目名称
     */
    @ApiModelProperty(value = "Id",name = "Id")
    @JsonProperty(value = "Id")
    private String id;
    /**
     * 活动名称
     */
    @JsonProperty(value = "Name")
    @ApiModelProperty(value = "活动名称",name = "Name")
    private String name;

    /**
     * 列表图
     */
    @JsonProperty(value = "MainPicture")
    @ApiModelProperty(value = "列表图",name = "MainPicture")
    private String mainPicture;

    public String getId() {
        return id;
    }

    public void setId(String id) {
        this.id = id;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getMainPicture() {
        return mainPicture;
    }

    public void setMainPicture(String mainPicture) {
        this.mainPicture = mainPicture;
    }
}
