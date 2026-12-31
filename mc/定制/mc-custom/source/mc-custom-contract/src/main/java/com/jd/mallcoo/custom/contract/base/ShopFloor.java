package com.jd.mallcoo.custom.contract.base;

public class ShopFloor {
    //@ApiModelProperty("楼层系统id")
    private String floorCode;
    public String doorNo;

    public String getFloorCode() {
        return floorCode;
    }

    public void setFloorCode(String floorCode) {
        this.floorCode = floorCode;
    }

    public String getDoorNo() {
        return doorNo;
    }

    public void setDoorNo(String doorNo) {
        this.doorNo = doorNo;
    }
}
