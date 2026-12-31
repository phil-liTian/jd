package com.jd.mallcoo.open.contract.service;

import io.swagger.annotations.ApiModelProperty;

import java.util.List;

/**
 * @author zhangzhiheng19
 */
public class GetDeveloperInfoListRequest {

    /**
     * 状态列表，0-冻结，1-正常
     */
    @ApiModelProperty(value = "状态列表，0-冻结，1-正常")
    private List<Integer> stateList;

    public List<Integer> getStateList() {
        return stateList;
    }

    public void setStateList(List<Integer> stateList) {
        this.stateList = stateList;
    }
}
