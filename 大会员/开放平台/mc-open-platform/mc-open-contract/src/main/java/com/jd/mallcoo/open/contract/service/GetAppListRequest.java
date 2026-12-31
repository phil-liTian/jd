package com.jd.mallcoo.open.contract.service;

import io.swagger.annotations.ApiModelProperty;

import java.util.List;

/**
 * @author zhangzhiheng19
 */
public class GetAppListRequest {

    /**
     * 状态列表，0-冻结，1-正常
     */
    @ApiModelProperty(value = "状态列表，0-冻结，1-正常")
    private List<Integer> stateList;

    /**
     * 应用类型 1-集团 2-项目 3-内部
     */
    @ApiModelProperty("应用类型")
    private Integer orgType;

    /**
     * 开发者id
     */
    @ApiModelProperty("开发者id")
    private Long devId;

    /**
     * 项目id
     */
    @ApiModelProperty("项目id")
    private Long mallId;

    /**
     * 集团id
     */
    @ApiModelProperty("集团id")
    private Long mallGroupId;

    public Integer getOrgType() {
        return orgType;
    }

    public void setOrgType(Integer orgType) {
        this.orgType = orgType;
    }

    public List<Integer> getStateList() {
        return stateList;
    }

    public void setStateList(List<Integer> stateList) {
        this.stateList = stateList;
    }

    public Long getDevId() {
        return devId;
    }

    public void setDevId(Long devId) {
        this.devId = devId;
    }

    public Long getMallId() {
        return mallId;
    }

    public void setMallId(Long mallId) {
        this.mallId = mallId;
    }

    public Long getMallGroupId() {
        return mallGroupId;
    }

    public void setMallGroupId(Long mallGroupId) {
        this.mallGroupId = mallGroupId;
    }

}
