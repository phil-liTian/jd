package com.jd.mallcoo.open.contract.mpapi.pojo;

public class EnumData {

    private Long id;
    private String name;
    private String value;
    private String desc;
    // 多次热编辑时，如果此字段为true，则可以删除或编辑，否则代表是原接口字段
    private boolean hotEditFlag;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getValue() {
        return value;
    }

    public void setValue(String value) {
        this.value = value;
    }

    public String getDesc() {
        return desc;
    }

    public void setDesc(String desc) {
        this.desc = desc;
    }

    public boolean getHotEditFlag() {
        return hotEditFlag;
    }

    public void setHotEditFlag(boolean hotEditFlag) {
        this.hotEditFlag = hotEditFlag;
    }
}

