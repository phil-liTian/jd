package com.jd.mallcoo.service.contract.dto.v1.querycoupon.entity;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 跳转按钮
 */
@ApiModel("跳转按钮")
public class JumpButtonDto {

    @ApiModelProperty(value = "显示按钮（true：显示，false：不显示）", required = false)
    private boolean Show;

    @ApiModelProperty(value = "按钮名字", required = false)
    private String Name;

    @ApiModelProperty(value = "系统资源ID", required = false)
    private long SysResID;

    @ApiModelProperty(value = "跳转url", required = false)
    private String Url;

    public boolean getShow() {
        return Show;
    }

    public void setShow(boolean show) {
        Show = show;
    }

    public String getName() {
        return Name;
    }

    public void setName(String name) {
        Name = name;
    }

    public long getSysResID() {
        return SysResID;
    }

    public void setSysResID(long sysResID) {
        SysResID = sysResID;
    }

    public String getUrl() {
        return Url;
    }

    public void setUrl(String url) {
        Url = url;
    }
}
