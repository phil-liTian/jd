package com.jd.mallcoo.custom.contract.dto.community;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author liuxiaoqing45
 * @date 2022-09-19
 */
public class CommunityCircleInfoDto {
    /**
     * 标签ID
     */
    @JsonProperty(value = "Id")
    @ApiModelProperty(name = "Id",value = "塘ID")
    private long id;
    /**
     * 标签名称
     */
    @JsonProperty(value = "Name")
    @ApiModelProperty(name = "Name",value = "塘名称")
    private String name;

    public CommunityCircleInfoDto(long id, String name) {
        this.id = id;
        this.name = name;
    }

    public CommunityCircleInfoDto() {
    }

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }
}
