package com.jd.mallcoo.crm.mp.contract.response.dto;

import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;

public class DownloadRecordDTO {
    /**
     * 下载记录id
     */
    @ApiModelProperty(value = "下载记录id")
    private Long id;
    /**
     * 下载ip
     */
    @ApiModelProperty(value = "下载ip")
    private String downloadIp;
    /**
     * 下载设备
     */
    @ApiModelProperty(value = "下载设备")
    private String downloadDevice;
    /**
     * 下载时间
     */
    @ApiModelProperty(value = "下载时间")
    private LocalDateTime createTime;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public String getDownloadIp() {
        return downloadIp;
    }

    public void setDownloadIp(String downloadIp) {
        this.downloadIp = downloadIp;
    }

    public String getDownloadDevice() {
        return downloadDevice;
    }

    public void setDownloadDevice(String downloadDevice) {
        this.downloadDevice = downloadDevice;
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }
}
