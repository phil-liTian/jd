package com.jd.mallcoo.custom.core.client.advertise.dto;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @Description 每日数据DTO
 * @Author qianbingshun.1
 * @Date 2026/1/6 11:48
 **/
public class DailyDataResponse {

    /**
     * 小程序appId
     * 可能存在多个对应的小程序Id 多个用逗号分割。趣实现承诺不会出现此类数据
     */
    @JsonProperty("belongMiniappIds")
    private String miniProgramAppId;

    /**
     * 媒体ID
     */
    private String mediumId;

    /**
     * 广告位ID
     */
    private String advertId;

    /**
     * 曝光PV
     */
    private String exposurePv;

    /**
     * 曝光UV
     */
    private String exposureUv;

    /**
     * 点击PV
     */
    private String clickPv;

    /**
     * 收益（元）
     */
    private String income;

    /**
     * 媒体名称
     */
    private String mediumName;

    /**
     * 广告名称
     */
    private String advertName;

    /**
     * 点击率（%）
     */
    private String clickRate;

    /**
     * eCpm
     */
    private String ecpm;

    public String getMiniProgramAppId() {
        return miniProgramAppId;
    }

    public void setMiniProgramAppId(String miniProgramAppId) {
        this.miniProgramAppId = miniProgramAppId;
    }

    public String getMediumId() {
        return mediumId;
    }

    public void setMediumId(String mediumId) {
        this.mediumId = mediumId;
    }

    public String getAdvertId() {
        return advertId;
    }

    public void setAdvertId(String advertId) {
        this.advertId = advertId;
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

    @Override
    public String toString() {
        return "DailyDataDTO{" +
                "mediumId='" + mediumId + '\'' +
                ", advertId='" + advertId + '\'' +
                ", exposurePv='" + exposurePv + '\'' +
                ", exposureUv='" + exposureUv + '\'' +
                ", clickPv='" + clickPv + '\'' +
                ", income='" + income + '\'' +
                ", mediumName='" + mediumName + '\'' +
                ", advertName='" + advertName + '\'' +
                ", clickRate='" + clickRate + '\'' +
                ", ecpm='" + ecpm + '\'' +
                '}';
    }
}
