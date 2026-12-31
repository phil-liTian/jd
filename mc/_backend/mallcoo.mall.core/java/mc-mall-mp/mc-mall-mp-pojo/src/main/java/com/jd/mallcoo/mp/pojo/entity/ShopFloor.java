package com.jd.mallcoo.mp.pojo.entity;

import lombok.Data;
import org.springframework.data.mongodb.core.mapping.Field;

import java.io.Serializable;

/**
 * 商户楼层关系
 */
@Data
public class ShopFloor implements Serializable {

    private static final long serialVersionUID = 1L;

    /**
     * 楼层系统id
     */
    @Field("FloorID")
    private Integer floorID;

    /**
     * 所在楼层
     */
    @Field("FloorName")
    private String floorName;

    /**
     * 铺位号
     */
    @Field("DoorNo")
    private String doorNo;

    /**
     * 室内定位坐标X
     */
    @Field("InnerLocationX")
    private Double innerLocationX;

    /**
     * 室内定位坐标Y
     */
    @Field("InnerLocationY")
    private Double innerLocationY;

    /**
     * 平面图中区域ID
     */
    @Field("MapAreaID")
    private String mapAreaID;

    /**
     * 是否删除
     */
    @Field("DelLoc")
    private Boolean delLoc;

    public ShopFloor() {
        this.innerLocationX = 0.0;
        this.innerLocationY = 0.0;
        this.delLoc = false;
    }
}
