package com.jd.mallcoo.cardvoucher.coupon.model;

import io.swagger.v3.oas.annotations.media.Schema;
import io.swagger.v3.oas.annotations.tags.Tag;

/**
 * 跳转按钮
 */
@Tag(name = "跳转按钮")
public class JumpButtonDto {

    @Schema(description = "显示按钮（true：显示，false：不显示）", required = false)
    private boolean Show;

    @Schema(description = "按钮名字", required = false)
    private String Name;

    @Schema(description = "系统资源ID", required = false)
    private long SysResID;

    @Schema(description = "跳转url", required = false)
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
