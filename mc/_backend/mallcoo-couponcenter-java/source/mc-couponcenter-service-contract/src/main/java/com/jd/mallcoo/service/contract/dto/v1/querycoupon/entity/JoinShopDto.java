package com.jd.mallcoo.service.contract.dto.v1.querycoupon.entity;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 核销商家
 */
@ApiModel("核销商家")
public class JoinShopDto {

    @ApiModelProperty(value = "商场ID（商家对应的商场ID）", required = false)
    private long MallID;

    @ApiModelProperty(value = "商家ID", required = false)
    private long ID;

    @ApiModelProperty(value = "商家名称", required = false)
    private String Name;

    @ApiModelProperty(value = "商家Logo", required = false)
    private String Logo;

    @ApiModelProperty(value = "补差比例（例：75%在此处值为 75.0）", required = false)
    private double CompenScale;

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

    public double getCompenScale() {
        return CompenScale;
    }

    public void setCompenScale(double compenScale) {
        CompenScale = compenScale;
    }
}
