package com.jd.mallcoo.custom.mp.contract.request.xtd.park;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

/**
 * 新增/编辑停车场配置请求
 * id=0 时为新增，id>0 时为编辑
 *
 * @author liuxiaoqing45
 */
public class SaveParkExtendRequest extends BaseMallIDRequest {

    @ApiModelProperty("停车场ID（编辑时传入，新增时传0）")
    @JsonProperty("Id")
    private long id;

    @ApiModelProperty(value = "停车场名称", required = true)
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

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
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
}