package com.jd.mallcoo.mp.mp.contract.response;

import io.swagger.v3.oas.annotations.media.Schema;

import java.time.LocalDateTime;

/**
 * 商场概况
 *
 * @author mallcoo
 */
@Schema(description = "商场概况")
public class MallSurveyModel {

    /**
     * 商场图片
     */
    @Schema(description = "商场图片")
    private String mallPhoto;

    /**
     * 微信小程序base64图片
     */
    @Schema(description = "微信小程序base64图片")
    private String weAppImageBASE64Data;

    /**
     * 微信URL
     */
    @Schema(description = "微信URL")
    private String weixinUrl;

    /**
     * 微网站URL
     */
    @Schema(description = "微网站URL")
    private String weSiteUrl;

    /**
     * 维保结束时间
     */
    @Schema(description = "维保结束时间")
    private LocalDateTime maintenanceEndTime;

    public String getMallPhoto() {
        return mallPhoto;
    }

    public void setMallPhoto(String mallPhoto) {
        this.mallPhoto = mallPhoto;
    }

    public String getWeAppImageBASE64Data() {
        return weAppImageBASE64Data;
    }

    public void setWeAppImageBASE64Data(String weAppImageBASE64Data) {
        this.weAppImageBASE64Data = weAppImageBASE64Data;
    }

    public String getWeixinUrl() {
        return weixinUrl;
    }

    public void setWeixinUrl(String weixinUrl) {
        this.weixinUrl = weixinUrl;
    }

    public String getWeSiteUrl() {
        return weSiteUrl;
    }

    public void setWeSiteUrl(String weSiteUrl) {
        this.weSiteUrl = weSiteUrl;
    }

    public LocalDateTime getMaintenanceEndTime() {
        return maintenanceEndTime;
    }

    public void setMaintenanceEndTime(LocalDateTime maintenanceEndTime) {
        this.maintenanceEndTime = maintenanceEndTime;
    }
}
