package com.jd.mallcoo.service.contract.dto.v1.rule.entity;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 核销商家 - 业态
 */
@ApiModel("核销商家 - 业态")
public class JoinShop_Commercial {

    @ApiModelProperty(value = "商场ID", required = false)
    private long MallID;

    @ApiModelProperty(value = "商家ID", required = false)
    private long ID;

    @ApiModelProperty(value = "商家名称", required = false)
    private String Name;

    @ApiModelProperty(value = "商家Logo", required = false)
    private String Logo;

    @ApiModelProperty(value = "业态ID", required = false)
    private long CommercialTypeID;

    @ApiModelProperty(value = "业态名称", required = false)
    private String CommercialTypeName;

    public long getMallID() {
        return MallID;
    }

    public void setMallID(long mallID) {
        MallID = mallID;
    }

    public long getID() {
        return ID;
    }

    public void setID(long ID) {
        this.ID = ID;
    }

    public String getName() {
        return Name;
    }

    public void setName(String name) {
        Name = name;
    }

    public String getLogo() {
        return Logo;
    }

    public void setLogo(String logo) {
        Logo = logo;
    }

    public long getCommercialTypeID() {
        return CommercialTypeID;
    }

    public void setCommercialTypeID(long commercialTypeID) {
        CommercialTypeID = commercialTypeID;
    }

    public String getCommercialTypeName() {
        return CommercialTypeName;
    }

    public void setCommercialTypeName(String commercialTypeName) {
        CommercialTypeName = commercialTypeName;
    }
}
