package com.jd.mallcoo.cardvoucher.entity.rule;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

/**
 * 跳转按钮
 */
@Data
public class JumpButton {

    /**
     * 显示按钮（true：显示，false：不显示）
     */
    @JsonProperty("Show")
    private boolean show;

    /**
     * 按钮名字
     */
    @JsonProperty("Name")
    private String name;

    /**
     * 系统资源ID
     */
    @JsonProperty("SysResID")
    private long sysResID;

    public boolean getShow() {
        return show;
    }

    public void setShow(boolean show) {
        this.show = show;
    }

    public boolean isShow() {
        return show;
    }
}