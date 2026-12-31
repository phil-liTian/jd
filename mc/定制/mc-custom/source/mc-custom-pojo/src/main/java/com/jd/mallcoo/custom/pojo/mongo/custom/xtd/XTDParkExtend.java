package com.jd.mallcoo.custom.pojo.mongo.custom.xtd;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 新天地停车场扩展配置表
 *
 * @author liuxiaoqing45
 */
@Document(collection = "XTDParkExtend")
public class XTDParkExtend extends BaseMallIdEntity {

    /**
     * 停车场名称
     */
    @Field("ParkName")
    private String parkName;

    /**
     * 外部编号（第三方系统编号）
     */
    @Field("ParkCode")
    private String parkCode;

    /**
     * 纬度
     */
    @Field("Latitude")
    private Double latitude;

    /**
     * 经度
     */
    @Field("Longitude")
    private Double longitude;

    /**
     * 封面图片
     */
    @Field("CoverImage")
    private String coverImage;

    /**
     * 状态：0=禁用，1=启用
     */
    @Field("Status")
    private Integer status;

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