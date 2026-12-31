package com.jd.mallcoo.mp.task.core.model;

import java.util.List;

/**
 * Web 区域信息
 */
public class WebRegion {
    private long id;
    private String name;
    private String fullname;
    private List<String> pinyin;
    private WebLocation location;

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getFullname() {
        return fullname;
    }

    public void setFullname(String fullname) {
        this.fullname = fullname;
    }

    public List<String> getPinyin() {
        return pinyin;
    }

    public void setPinyin(List<String> pinyin) {
        this.pinyin = pinyin;
    }

    public WebLocation getLocation() {
        return location;
    }

    public void setLocation(WebLocation location) {
        this.location = location;
    }
}
