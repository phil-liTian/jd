package com.jd.mallcoo.custom.contract.dto.shangjia;

import io.swagger.annotations.ApiModelProperty;

public class ParkBindPlateNoModel{

    @ApiModelProperty(value = "车牌号")
    private String plateNo;

    @ApiModelProperty(value = "车牌号类型： 1:普通车牌（可用户自行解绑）; 2:至尊会员车牌（管理员解绑);")
    private Integer type;

    public String getPlateNo() {
        return plateNo;
    }

    public void setPlateNo(String plateNo) {
        this.plateNo = plateNo;
    }

    public Integer getType() {
        return type;
    }

    public void setType(Integer type) {
        this.type = type;
    }
}