package com.jd.mallcoo.pojo.entity;

import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 跳转按钮
 */
public class JumpButton {
    /**
     * 显示按钮（true：显示，false：不显示）
     */
    @Field("Show")
    private boolean show;

    /**
     * 按钮名字
     */
    @Field("Name")
    private String name;

    /**
     * 系统资源ID
     */
    @Field("SysResID")
    private long sysResID;

    // Getters and Setters

    public boolean getShow() {
        return show;
    }

    public void setShow(boolean show) {
        this.show = show;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public long getSysResID() {
        return this.sysResID;
    }

    public void setSysResID(long sysResID) {
        this.sysResID = sysResID;
    }
}
