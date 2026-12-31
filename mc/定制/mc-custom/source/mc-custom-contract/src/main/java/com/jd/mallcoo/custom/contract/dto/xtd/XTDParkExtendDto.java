package com.jd.mallcoo.custom.contract.dto.xtd;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

/**
 * 新天地停车场配置响应 DTO（C端）
 *
 * @author liuxiaoqing45
 */
public class XTDParkExtendDto {

    @ApiModelProperty("停车场ID")
    @JsonProperty("Id")
    private long id;

    @ApiModelProperty("商场ID")
    @JsonProperty("MallID")
    private long mallID;

    @ApiModelProperty("停车场名称")
    @JsonProperty("ParkName")
    private String parkName;

    @ApiModelProperty("外部编号")
    @JsonProperty("ParkCode")
    private String parkCode;

    @ApiModelProperty("纬度")
    @JsonProperty("Latitude")
    private Double latitude;

    @ApiModelProperty("经度")
    @JsonProperty("Longitude")
    private Double longitude;

    @ApiModelProperty("封面图片")
    @JsonProperty("CoverImage")
    private String coverImage;

    @ApiModelProperty("状态：0=禁用，1=启用")
    @JsonProperty("Status")
    private Integer status;

    @ApiModelProperty("总车位数")
    @JsonProperty("TotalCount")
    private Integer totalCount;

    @ApiModelProperty("剩余车位数")
    @JsonProperty("RemainCount")
    private Integer remainCount;

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public long getMallID() {
        return mallID;
    }

    public void setMallID(long mallID) {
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

    public Integer getTotalCount() {
        return totalCount;
    }

    public void setTotalCount(Integer totalCount) {
        this.totalCount = totalCount;
    }

    public Integer getRemainCount() {
        return remainCount;
    }

    public void setRemainCount(Integer remainCount) {
        this.remainCount = remainCount;
    }
}