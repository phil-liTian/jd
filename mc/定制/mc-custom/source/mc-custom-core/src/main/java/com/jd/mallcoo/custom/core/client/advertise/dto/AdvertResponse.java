package com.jd.mallcoo.custom.core.client.advertise.dto;

/**
 * @Description 广告位响应DTO
 * @Author qianbingshun.1
 * @Date 2026/1/6 13:00
 **/
public class AdvertResponse {

    /**
     * 广告位Id
     */
    private Integer id;

    /**
     * 广告位code
     */
    private String resourceChannelCode;

    /**
     * 广告位名称
     */
    private String resourceChannelName;

    /**
     * 渠道类型 1.H5 2.小程序
     */
    private String resourceChannelType;

    /**
     * 接入形式 1.banner 2.插屏 3.开屏 4.悬浮 5.激励视频
     */
    private String accessType;

    public Integer getId() {
        return id;
    }

    public void setId(Integer id) {
        this.id = id;
    }

    public String getResourceChannelCode() {
        return resourceChannelCode;
    }

    public void setResourceChannelCode(String resourceChannelCode) {
        this.resourceChannelCode = resourceChannelCode;
    }

    public String getResourceChannelName() {
        return resourceChannelName;
    }

    public void setResourceChannelName(String resourceChannelName) {
        this.resourceChannelName = resourceChannelName;
    }

    public String getResourceChannelType() {
        return resourceChannelType;
    }

    public void setResourceChannelType(String resourceChannelType) {
        this.resourceChannelType = resourceChannelType;
    }

    public String getAccessType() {
        return accessType;
    }

    public void setAccessType(String accessType) {
        this.accessType = accessType;
    }

    @Override
    public String toString() {
        return "AdvertiseResourceChannelResponseDTO{" +
                "id=" + id +
                ", resourceChannelCode='" + resourceChannelCode + '\'' +
                ", resourceChannelName='" + resourceChannelName + '\'' +
                ", resourceChannelType='" + resourceChannelType + '\'' +
                ", accessType='" + accessType + '\'' +
                '}';
    }
}