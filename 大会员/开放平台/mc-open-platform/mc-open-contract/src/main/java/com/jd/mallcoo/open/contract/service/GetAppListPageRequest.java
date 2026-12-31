package com.jd.mallcoo.open.contract.service;

import com.jd.mallcoo.open.contract.mpapi.BasePageRequest;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;

/**
 * @author zhangzhiheng19
 */
public class GetAppListPageRequest extends BasePageRequest {

    /**
     * 应用id
     */
    @ApiModelProperty("应用id")
    private String id;

    /**
     * 应用名称
     */
    @ApiModelProperty("应用名称")
    private String name;

    /**
     * 状态列表，0-冻结，1-正常
     */
    @ApiModelProperty(value = "状态列表，0-冻结，1-正常")
    private List<Integer> stateList;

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
