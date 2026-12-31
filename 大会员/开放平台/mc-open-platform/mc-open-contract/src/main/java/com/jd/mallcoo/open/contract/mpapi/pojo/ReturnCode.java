package com.jd.mallcoo.open.contract.mpapi.pojo;

import com.fasterxml.jackson.annotation.JsonProperty;

public class ReturnCode {

    // 自增
    private Long id;

    // 返回值
    private String code;

    // 接口描述
    private String desc;

    // 内部返回值
    private String innerCode;

    // 是否公共
    @JsonProperty("isPublic")
    private boolean isPublic;

    // 多次热编辑时，如果此字段为true，则可以删除或编辑，否则代表是原接口字段
    private boolean hotEditFlag;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public String getCode() {
        return code;
    }

    public void setCode(String code) {
        this.code = code;
    }

    public String getDesc() {
        return desc;
    }

    public void setDesc(String desc) {
        this.desc = desc;
    }

    public String getInnerCode() {
        return innerCode;
    }

    public void setInnerCode(String innerCode) {
        this.innerCode = innerCode;
    }

    public boolean getIsPublic() {
        return isPublic;
    }

    public void setIsPublic(boolean aPublic) {
        this.isPublic = aPublic;
    }

    public boolean getHotEditFlag() {
        return hotEditFlag;
    }

    public void setHotEditFlag(boolean hotEditFlag) {
        this.hotEditFlag = hotEditFlag;
    }
}
