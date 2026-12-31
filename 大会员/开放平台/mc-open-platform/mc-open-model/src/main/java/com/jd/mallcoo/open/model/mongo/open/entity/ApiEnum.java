package com.jd.mallcoo.open.model.mongo.open.entity;

import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

@Document(collection = "ApiEnum")
public class ApiEnum extends EntityBase {

    // 枚举
    @Field("Name")
    private String name;

    // 枚举值
    @Field("Value")
    private String value;

    // 描述
    @Field("Desc")
    private String desc;

    // 关联配置表ID
    @Field("RefConfigID")
    private Long refConfigID;

    // 关联参数表ID
    @Field("RefParamID")
    private Long refParamID;

    // 枚举名称
    @Field("EnumName")
    private String enumName;

    // 多次热编辑时，如果此字段为true，则可以删除或编辑，否则代表是原接口字段
    @Field("HotEdit")
    private Boolean hotEditFlag;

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

    public Long getRefConfigID() {
        return refConfigID;
    }

    public void setRefConfigID(Long refConfigID) {
        this.refConfigID = refConfigID;
    }

    public Long getRefParamID() {
        return refParamID;
    }

    public void setRefParamID(Long refParamID) {
        this.refParamID = refParamID;
    }

    public String getEnumName() {
        return enumName;
    }

    public void setEnumName(String enumName) {
        this.enumName = enumName;
    }

    public Boolean getHotEditFlag() {
        return hotEditFlag;
    }

    public void setHotEditFlag(Boolean hotEditFlag) {
        this.hotEditFlag = hotEditFlag;
    }
}
