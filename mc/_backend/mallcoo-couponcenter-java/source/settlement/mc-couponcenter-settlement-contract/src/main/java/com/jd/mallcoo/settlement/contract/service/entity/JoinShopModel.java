package com.jd.mallcoo.settlement.contract.service.entity;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 核销商家Model
 */
@ApiModel("核销商家Model")
public class JoinShopModel {
    @ApiModelProperty(value = "商场ID（商家对应的商场ID）", required = false)
    private long MallID;

    @ApiModelProperty(value = "商家ID", required = false)
    private long ID;

    @ApiModelProperty(value = "主数据商户ID", required = false)
    private String MainID;

    @ApiModelProperty(value = "商家名称", required = false)
    private String Name;

    public long getMallID() {
        return MallID;
    }

    public void setMallID(long MallID) {
        this.MallID = MallID;
    }

    public long getID() {
        return ID;
    }

    public void setID(long ID) {
        this.ID = ID;
    }

    public String getMainID() {
        return MainID;
    }

    public void setMainID(String MainID) {
        this.MainID = MainID;
    }

    public String getName() {
        return Name;
    }

    public void setName(String Name) {
        this.Name = Name;
    }
}
