package com.jd.mallcoo.custom.pojo.mongo.base;

import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 商户信息
 * @author liuxiaoqing45
 * @date 2022-09-08
 * @description 商户信息
 */
public class ShopInfoV3 {
    /**
     * 商户ID
     */
    @Field(value = "Id")
    private long id;
    /**
     * 商户名称
     */
    @Field(value = "Name")
    private String name;

    @Field(value = "Code")
    private String code;


    @Field(value = "Logo")
    private String logo;

    @Field(value = "TypeID")
    private long typeID;

    @Field(value = "TypeName")
    private String typeName;

    @Field(value = "FloorID")
    private Integer floorID;

    @Field(value = "FloorName")
    private String floorName;

    @Field(value = "PinYin")
    private String pinYin;

    @Field(value = "DoorNo")
    private String doorNo;

    public ShopInfoV3(long id, String name, String code, String logo, Integer fID, String fName ) {
        this.id = id;
        this.name = name;
        this.code = code;
        this.logo = logo;
        this.floorID = fID;
        this.floorName = fName;
    }

    public ShopInfoV3() {
    }

    public String getPinYin() {
        return pinYin;
    }

    public void setPinYin(String pinYin) {
        this.pinYin = pinYin;
    }

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getCode() {
        return code;
    }

    public void setCode(String code) {
        this.code = code;
    }

    public long getTypeID() {
        return typeID;
    }

    public void setTypeID(long typeID) {
        this.typeID = typeID;
    }

    public String getTypeName() {
        return typeName;
    }

    public void setTypeName(String typeName) {
        this.typeName = typeName;
    }

    public String getLogo() {
        return logo;
    }

    public void setLogo(String logo) {
        this.logo = logo;
    }

    public Integer getFloorID() {
        return floorID;
    }

    public void setFloorID(Integer floorID) {
        this.floorID = floorID;
    }

    public String getFloorName() {
        return floorName;
    }

    public void setFloorName(String floorName) {
        this.floorName = floorName;
    }

    public String getDoorNo() {
        return doorNo;
    }

    public void setDoorNo(String doorNo) {
        this.doorNo = doorNo;
    }
}
