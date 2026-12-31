package com.jd.mallcoo.service.contract.dto.v1.querycoupon.entity;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 适用商场
 */
@ApiModel("适用商场")
public class JoinMallDto {

    @ApiModelProperty(value = "商场ID", required = false)
    private long ID;

    @ApiModelProperty(value = "商场名称", required = false)
    private String Name;

    @ApiModelProperty(value = "商场Logo", required = false)
    private String Logo;

    public JoinMallDto() {
    }

    public JoinMallDto(long ID) {
        this.ID = ID;
    }

    public JoinMallDto(long ID, String name) {
        this.ID = ID;
        Name = name;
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
}
