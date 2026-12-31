package com.jd.mallcoo.custom.mp.contract.dto.xtd;

import io.swagger.annotations.ApiModelProperty;

/**
 * 新天地停车场配置响应 DTO（后台管理）
 *
 * @author liuxiaoqing45
 */
public class XTDParkExtendDto {

    @ApiModelProperty("停车场ID")
    private long id;

    @ApiModelProperty("商场ID")
    private Long mallID;

    @ApiModelProperty("停车场名称")
    private String parkName;

    @ApiModelProperty("外部编号")
    private String parkCode;

    @ApiModelProperty("纬度")
    private Double latitude;

    @ApiModelProperty("经度")
    private Double longitude;

    @ApiModelProperty("封面图片")
    private String coverImage;

    @ApiModelProperty("状态：0=禁用，1=启用")
    private Integer status;

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public Long getMallID() {
        return mallID;
    }

    public void setMallID(Long mallID) {
        this.mallID = mallID;
    }

    public String getParkName() {
        return parkName;
    }

    public void setParkName(String parkName) {
        this.parkName = parkName;
    }

    public String getParkCode() {
        return parkCode;
    }

    public void setParkCode(String parkCode) {
        this.parkCode = parkCode;
    }

    public Double getLatitude() {
        return latitude;
    }

    public void setLatitude(Double latitude) {
        this.latitude = latitude;
    }

    public Double getLongitude() {
        return longitude;
    }

    public void setLongitude(Double longitude) {
        this.longitude = longitude;
    }

    public String getCoverImage() {
        return coverImage;
    }

    public void setCoverImage(String coverImage) {
        this.coverImage = coverImage;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }
}