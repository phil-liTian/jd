package com.jd.mallcoo.custom.pojo.mongo.custom.wuyue;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import com.jd.mallcoo.custom.pojo.mongo.base.Position;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 吾悦车场信息
 */
@Document(collection = "WYParkInfo")
public class WYParkInfo extends BaseMallIdEntity {
    /**
     * 车场Id
     */
    @Field(value = "ParkId")
    private String parkId;

    /**
     * 车场名称
     */
    @Field(value = "ParkName")
    private String parkName;
    /**
     * 车场编号
     */
    @Field(value = "ParkNum")
    private String parkNum;
    /**
     * 车场中心坐标
     */
    @Field(value = "ParkCoordinate")
    private Position position;
    /**
     * 车场供应商
     */
    @Field(value = "ParkSupplier")
    private String parkSupplier;

    public String getParkId() {
        return parkId;
    }

    public void setParkId(String parkId) {
        this.parkId = parkId;
    }

    public String getParkName() {
        return parkName;
    }

    public void setParkName(String parkName) {
        this.parkName = parkName;
    }

    public String getParkNum() {
        return parkNum;
    }

    public void setParkNum(String parkNum) {
        this.parkNum = parkNum;
    }

    public Position getPosition() {
        return position;
    }

    public void setPosition(Position position) {
        this.position = position;
    }

    public String getParkSupplier() {
        return parkSupplier;
    }

    public void setParkSupplier(String parkSupplier) {
        this.parkSupplier = parkSupplier;
    }
}
