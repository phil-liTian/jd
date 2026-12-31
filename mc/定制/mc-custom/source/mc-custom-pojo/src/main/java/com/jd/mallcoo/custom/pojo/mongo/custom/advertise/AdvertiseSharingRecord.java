package com.jd.mallcoo.custom.pojo.mongo.custom.advertise;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDate;

/**
 * @Description 广告收益分成记录表
 * @Author qianbingshun.1
 * @Date 2026/1/4 15:03
 **/
@Document(value = "AdvertiseSharingRecord")
public class AdvertiseSharingRecord extends BaseEntity {

    @Field("MallId")
    private Long mallId;

    @Field("MallName")
    private String mallName;

    @Field("SharingDate")
    private LocalDate sharingDate;

    @Field("MiniProgramName")
    private String miniProgramName;

    @Field("MiniProgramAppId")
    private String miniProgramAppId;

    /**
     * 曝光PV
     */
    @Field("ExposurePv")
    private String exposurePv;

    /**
     * 曝光UV
     */
    @Field("ExposureUv")
    private String exposureUv;

    /**
     * 点击PV
     */
    @Field("ClickPv")
    private String clickPv;

    /**
     * 总收益（元）
     */
    @Field("Income")
    private String income;

    /**
     * 项目分成比例
     */
    @Field("ProjectSharingRatio")
    private Integer projectSharingRatio;

    /**
     * 项目收益（元）
     */
    @Field("ProjectIncome")
    private String projectIncome;

    /**
     * 猫酷收益（元）
     */
    @Field("MallcooIncome")
    private String mallcooIncome;

    /**
     * 点击率
     */
    @Field("ClickRate")
    private String clickRate;

    /**
     * 总ecpm
     */
    @Field("Ecpm")
    private String ecpm;

    /**
     * 项目ecpm
     */
    @Field("ProjectEcpm")
    private String projectEcpm;

    /**
     * 猫酷ecpm
     */
    @Field("MallcooEcpm")
    private String mallcooEcpm;

    /**
     * 广告类型
     */
    @Field("Type")
    private String type;

    /**
     * 广告位ID，来自趣实现
     */
    @Field("AdvertiseId")
    private String advertId;

    /**
     * 广告位code
     */
    @Field("AdvertiseCode")
    private String advertiseCode;

    /**
     * 媒体名称
     */
    @Field("MediumName")
    private String mediumName;

    /**
     * 广告名称
     */
    @Field("AdvertName")
    private String advertName;

    /**
     * 是否有效
     */
    @Field("ValidFlag")
    private Boolean validFlag;

    /**
     * 有效性描述
     */
    @Field("ValidDesc")
    private String validDesc;

    public Long getMallId() {
        return mallId;
    }

    public void setMallId(Long mallId) {
        this.mallId = mallId;
    }

    public String getMallName() {
        return mallName;
    }

    public void setMallName(String mallName) {
        this.mallName = mallName;
    }

    public LocalDate getSharingDate() {
        return sharingDate;
    }

    public void setSharingDate(LocalDate sharingDate) {
        this.sharingDate = sharingDate;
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

    public String getIncome() {
        return income;
    }

    public void setIncome(String income) {
        this.income = income;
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

    public String getEcpm() {
        return ecpm;
    }

    public void setEcpm(String ecpm) {
        this.ecpm = ecpm;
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

    public Boolean getValidFlag() {
        return validFlag;
    }

    public void setValidFlag(Boolean validFlag) {
        this.validFlag = validFlag;
    }

    public String getValidDesc() {
        return validDesc;
    }

    public void setValidDesc(String validDesc) {
        this.validDesc = validDesc;
    }

    public String getAdvertId() {
        return advertId;
    }

    public void setAdvertId(String advertId) {
        this.advertId = advertId;
    }

}
