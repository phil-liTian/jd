package com.jd.mallcoo.custom.contract.response.advertise;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDate;

/**
 * @Description 广告收益数据看板
 * @Author qianbingshun.1
 * @Date 2026/1/5 14:42
 **/
public class DataBoardResponse {

    @JsonFormat(pattern = "yyyy-MM-dd", timezone = "GMT+8")
    @ApiModelProperty("日期")
    private LocalDate sharingDate;

    @ApiModelProperty("项目ID")
    @JsonProperty("MallID")
    private long mallID;

    @ApiModelProperty("项目名称")
    private String mallName;

    @ApiModelProperty("小程序APPID")
    private String miniProgramAppId;

    @ApiModelProperty("小程序名称")
    private String miniProgramName;

    @ApiModelProperty("曝光PV")
    private String exposurePv;

    @ApiModelProperty("曝光UV")
    private String exposureUv;

    @ApiModelProperty("点击PV")
    private String clickPv;

    @ApiModelProperty("项目分成比例")
    private Integer projectSharingRatio;

    @ApiModelProperty("项目收益（元）")
    private String projectIncome;

    @ApiModelProperty("猫酷收益（元）")
    private String mallcooIncome;

    @ApiModelProperty("点击率")
    private String clickRate;

    @ApiModelProperty("项目ecpm")
    private String projectEcpm;

    @ApiModelProperty("猫酷ecpm")
    private String mallcooEcpm;

    @ApiModelProperty("广告类型")
    private String type;

    @ApiModelProperty("广告位code")
    private String advertiseCode;

    @ApiModelProperty("媒体名称")
    private String mediumName;

    @ApiModelProperty("广告名称")
    private String advertName;

    public LocalDate getSharingDate() {
        return sharingDate;
    }

    public void setSharingDate(LocalDate sharingDate) {
        this.sharingDate = sharingDate;
    }

    public long getMallID() {
        return mallID;
    }

    public void setMallID(long mallID) {
        this.mallID = mallID;
    }

    public String getMallName() {
        return mallName;
    }

    public void setMallName(String mallName) {
        this.mallName = mallName;
    }

    public String getMiniProgramAppId() {
        return miniProgramAppId;
    }

    public void setMiniProgramAppId(String miniProgramAppId) {
        this.miniProgramAppId = miniProgramAppId;
    }

    public String getMiniProgramName() {
        return miniProgramName;
    }

    public void setMiniProgramName(String miniProgramName) {
        this.miniProgramName = miniProgramName;
    }

    public String getExposurePv() {
        return exposurePv;
    }

    public void setExposurePv(String exposurePv) {
        this.exposurePv = exposurePv;
    }

    public String getExposureUv() {
        return exposureUv;
    }

    public void setExposureUv(String exposureUv) {
        this.exposureUv = exposureUv;
    }

    public String getClickPv() {
        return clickPv;
    }

    public void setClickPv(String clickPv) {
        this.clickPv = clickPv;
    }

    public Integer getProjectSharingRatio() {
        return projectSharingRatio;
    }

    public void setProjectSharingRatio(Integer projectSharingRatio) {
        this.projectSharingRatio = projectSharingRatio;
    }

    public String getProjectIncome() {
        return projectIncome;
    }

    public void setProjectIncome(String projectIncome) {
        this.projectIncome = projectIncome;
    }

    public String getMallcooIncome() {
        return mallcooIncome;
    }

    public void setMallcooIncome(String mallcooIncome) {
        this.mallcooIncome = mallcooIncome;
    }

    public String getClickRate() {
        return clickRate;
    }

    public void setClickRate(String clickRate) {
        this.clickRate = clickRate;
    }

    public String getProjectEcpm() {
        return projectEcpm;
    }

    public void setProjectEcpm(String projectEcpm) {
        this.projectEcpm = projectEcpm;
    }

    public String getMallcooEcpm() {
        return mallcooEcpm;
    }

    public void setMallcooEcpm(String mallcooEcpm) {
        this.mallcooEcpm = mallcooEcpm;
    }

    public String getType() {
        return type;
    }

    public void setType(String type) {
        this.type = type;
    }

    public String getAdvertiseCode() {
        return advertiseCode;
    }

    public void setAdvertiseCode(String advertiseCode) {
        this.advertiseCode = advertiseCode;
    }

    public String getMediumName() {
        return mediumName;
    }

    public void setMediumName(String mediumName) {
        this.mediumName = mediumName;
    }

    public String getAdvertName() {
        return advertName;
    }

    public void setAdvertName(String advertName) {
        this.advertName = advertName;
    }

}
