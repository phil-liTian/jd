package com.jd.mallcoo.custom.mp.contract.base;

import io.swagger.annotations.ApiModelProperty;

public class ShopInfoV3Dto {
    /**
     * 商户ID
     */
    @ApiModelProperty(value = "商户ID")
    private long id;
    /**
     * 商户名称
     */
    @ApiModelProperty(value = "商户名称")
    private String name;

    @ApiModelProperty(value = "Code")
    private String code;

    @ApiModelProperty(value = "Logo")
    private String logo;

    @ApiModelProperty(value = "TypeID")
    private long typeID;

    @ApiModelProperty(value = "TypeName")
    private String typeName;

    @ApiModelProperty(value = "FloorID")
    private Integer floorID;

    @ApiModelProperty(value = "FloorName")
    private String floorName;

    @ApiModelProperty(value = "DoorNo")
    private String doorNo;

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

    public String getLogo() {
        return logo;
    }

    public void setLogo(String logo) {
        this.logo = logo;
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
