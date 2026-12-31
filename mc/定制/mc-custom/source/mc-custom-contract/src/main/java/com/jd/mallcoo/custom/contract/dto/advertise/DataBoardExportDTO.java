package com.jd.mallcoo.custom.contract.dto.advertise;

import com.jd.mallcoo.custom.common.annotations.ExcelAttribute;
import io.swagger.annotations.ApiModelProperty;


/**
 * @Description 数据看板导出DTO
 * @Author qianbingshun.1
 * @Date 2026/1/5 16:00
 **/
public class DataBoardExportDTO {

    @ExcelAttribute(order = 1, headerName = "日期")
    @ApiModelProperty("日期")
    private String sharingDate;

    @ExcelAttribute(order = 2, headerName = "项目ID")
    @ApiModelProperty("项目ID")
    private String mallID;

    @ExcelAttribute(order = 3, headerName = "项目名称")
    @ApiModelProperty("项目名称")
    private String mallName;

    @ExcelAttribute(order = 4, headerName = "小程序APPID")
    @ApiModelProperty("小程序APPID")
    private String miniProgramAppId;

    @ExcelAttribute(order = 5, headerName = "小程序名称")
    @ApiModelProperty("小程序名称")
    private String miniProgramName;

    @ExcelAttribute(order = 6, headerName = "曝光PV")
    @ApiModelProperty("曝光PV")
    private String exposurePv;

    @ExcelAttribute(order = 7, headerName = "曝光UV")
    @ApiModelProperty("曝光UV")
    private String exposureUv;

    @ExcelAttribute(order = 8, headerName = "点击PV")
    @ApiModelProperty("点击PV")
    private String clickPv;

    @ExcelAttribute(order = 9, headerName = "项目分成比例")
    @ApiModelProperty("项目分成比例")
    private Integer projectSharingRatio;

    @ExcelAttribute(order = 10, headerName = "项目收益（元）")
    @ApiModelProperty("项目收益（元）")
    private String projectIncome;

    @ExcelAttribute(order = 11, headerName = "猫酷收益（元）")
    @ApiModelProperty("猫酷收益（元）")
    private String mallcooIncome;

    @ExcelAttribute(order = 12, headerName = "点击率")
    @ApiModelProperty("点击率")
    private String clickRate;

    @ExcelAttribute(order = 13, headerName = "项目ecpm")
    @ApiModelProperty("项目ecpm")
    private String projectEcpm;

    @ExcelAttribute(order = 14, headerName = "猫酷ecpm")
    @ApiModelProperty("猫酷ecpm")
    private String mallcooEcpm;

    @ExcelAttribute(order = 15, headerName = "广告类型")
    @ApiModelProperty("广告类型")
    private String type;

    @ExcelAttribute(order = 16, headerName = "广告位code")
    @ApiModelProperty("广告位code")
    private String advertiseCode;

    @ExcelAttribute(order = 17, headerName = "媒体名称")
    @ApiModelProperty("媒体名称")
    private String mediumName;

    @ExcelAttribute(order = 18, headerName = "广告名称")
    @ApiModelProperty("广告名称")
    private String advertName;

    public String getSharingDate() {
        return sharingDate;
    }

    public void setSharingDate(String sharingDate) {
        this.sharingDate = sharingDate;
    }

    public String getMallID() {
        return mallID;
    }

    public void setMallID(String mallID) {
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