package com.jd.mallcoo.open.contract.service;

import com.jd.mallcoo.open.contract.mpapi.BasePageRequest;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;

/**
 * @author zhangzhiheng19
 */
public class GetDeveloperInfoListPageRequest extends BasePageRequest {

    /**
     * 开发者名称
     */
    @ApiModelProperty(value = "开发者名称")
    private String name;

    /**
     * 开发者id
     */
    @ApiModelProperty(value = "开发者id")
    private Long id;

    /**
     * 状态列表，0-冻结，1-正常
     */
    @ApiModelProperty(value = "状态列表，0-冻结，1-正常")
    private List<Integer> stateList;

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public List<Integer> getStateList() {
        return stateList;
    }

    public void setStateList(List<Integer> stateList) {
        this.stateList = stateList;
    }
}
