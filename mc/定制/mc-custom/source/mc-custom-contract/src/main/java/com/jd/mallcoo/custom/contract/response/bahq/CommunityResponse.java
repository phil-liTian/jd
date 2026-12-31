package com.jd.mallcoo.custom.contract.response.bahq;

import io.swagger.annotations.ApiModelProperty;

/**
 * @Description 小区信息
 * @Author qianbingshun.1
 * @Date 2025/10/17 14:26
 **/
public class CommunityResponse {

    @ApiModelProperty("小区名称")
    private String communityName;

    @ApiModelProperty("小区编码")
    private String communityCode;

    @ApiModelProperty("小区排序")
    private Integer communitySort;

    public String getCommunityName() {
        return communityName;
    }

    public void setCommunityName(String communityName) {
        this.communityName = communityName;
    }

    public String getCommunityCode() {
        return communityCode;
    }

    public void setCommunityCode(String communityCode) {
        this.communityCode = communityCode;
    }

    public Integer getCommunitySort() {
        return communitySort;
    }

    public void setCommunitySort(Integer communitySort) {
        this.communitySort = communitySort;
    }
}
