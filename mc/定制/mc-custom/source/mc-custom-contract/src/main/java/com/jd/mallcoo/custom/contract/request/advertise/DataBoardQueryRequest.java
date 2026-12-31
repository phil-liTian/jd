package com.jd.mallcoo.custom.contract.request.advertise;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.BasePageRequest;
import com.jdd.mallcoo.user.login.BaseRequest;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDate;

/**
 * @Description 广告投放收益数据看板查询入参
 * @Author qianbingshun.1
 * @Date 2026/1/5 14:38
 **/
public class DataBoardQueryRequest extends BasePageRequest {

    @ApiModelProperty("日期-开始")
    private LocalDate startDate;

    @ApiModelProperty("日期-结束")
    private LocalDate endDate;

    @JsonProperty("MallID")
    @ApiModelProperty("项目ID")
    private Long mallId;

    @ApiModelProperty("小程序名称")
    private String miniProgramName;

    @ApiModelProperty("小程序APPID")
    private String miniProgramAppId;

    @ApiModelProperty("广告类型")
    private String advertiseType;

    @ApiModelProperty("广告Code")
    private String advertiseCode;

    /**
     * 是否为项目层看板
     */
    private Boolean projectView = false;

    public LocalDate getStartDate() {
        return startDate;
    }

    public void setStartDate(LocalDate startDate) {
        this.startDate = startDate;
    }

    public LocalDate getEndDate() {
        return endDate;
    }

    public void setEndDate(LocalDate endDate) {
        this.endDate = endDate;
    }

    public Long getMallId() {
        return mallId;
    }

    public void setMallId(Long mallId) {
        this.mallId = mallId;
    }

    public String getMiniProgramName() {
        return miniProgramName;
    }

    public void setMiniProgramName(String miniProgramName) {
        this.miniProgramName = miniProgramName;
    }

    public String getMiniProgramAppId() {
        return miniProgramAppId;
    }

    public void setMiniProgramAppId(String miniProgramAppId) {
        this.miniProgramAppId = miniProgramAppId;
    }

    public String getAdvertiseType() {
        return advertiseType;
    }

    public void setAdvertiseType(String advertiseType) {
        this.advertiseType = advertiseType;
    }

    public String getAdvertiseCode() {
        return advertiseCode;
    }

    public void setAdvertiseCode(String advertiseCode) {
        this.advertiseCode = advertiseCode;
    }

    public Boolean getProjectView() {
        return projectView;
    }

    public void setProjectView(Boolean projectView) {
        this.projectView = projectView;
    }

}
