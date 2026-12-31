package com.jd.mallcoo.settlement.contract.service.request;

import java.time.LocalDateTime;
import java.util.List;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 获取券活动列表接口入参
 */
@ApiModel("获取券活动列表接口入参")
public class GetRuleListRequest {

    /**
     * 主数据项目ID
     */
    @ApiModelProperty(value = "主数据项目ID", required = false)
    private String MallMainID;

    /**
     * 起始时间（不填是今天的0点0分0秒）
     */
    @ApiModelProperty(value = "起始时间（不填是今天的0点0分0秒）", required = false)
    private LocalDateTime StartTime;

    /**
     * 截止时间（不填是当前时间）
     */
    @ApiModelProperty(value = "截止时间（不填是当前时间）", required = false)
    private LocalDateTime EndTime;

    /**
     * 一级渠道ID(活动ID）集合
     */
    @ApiModelProperty(value = "一级渠道ID(活动ID）集合", required = false)
    private List<String> ThirdPartyIDs;

    /**
     * 每页条数（最多可一次查300条）
     */
    @ApiModelProperty(value = "每页条数（最多可一次查300条）", required = false)
    private int PageSize;

    /**
     * 当前页码（从1开始）
     */
    @ApiModelProperty(value = "当前页码（从1开始）", required = false)
    private int PageIndex;

    public String getMallMainID() {
        return MallMainID;
    }

    public void setMallMainID(String MallMainID) {
        this.MallMainID = MallMainID;
    }

    public LocalDateTime getStartTime() {
        return StartTime;
    }

    public void setStartTime(LocalDateTime StartTime) {
        this.StartTime = StartTime;
    }

    public LocalDateTime getEndTime() {
        return EndTime;
    }

    public void setEndTime(LocalDateTime EndTime) {
        this.EndTime = EndTime;
    }

    public List<String> getThirdPartyIDs() {
        return ThirdPartyIDs;
    }

    public void setThirdPartyIDs(List<String> ThirdPartyIDs) {
        this.ThirdPartyIDs = ThirdPartyIDs;
    }

    public int getPageSize() {
        return PageSize;
    }

    public void setPageSize(int PageSize) {
        this.PageSize = PageSize;
    }

    public int getPageIndex() {
        return PageIndex;
    }

    public void setPageIndex(int PageIndex) {
        this.PageIndex = PageIndex;
    }
}
