package com.jd.mallcoo.open.contract.mpapi.pojo;

import com.fasterxml.jackson.annotation.JsonProperty;

import java.util.List;

/**
 * 请求/返回 参数
 */
public class Param {

    private Long id;

    private Integer paramType;

    // 参数类型	1：入参；2：返回值
    private Integer type;

    // 字段名
    private String name;

    // 数据类型 选择：String、Long、List、Enum
    private String dataType;

    // 是否必填
    @JsonProperty("isRequire")
    private boolean isRequire;

    //  说明
    private String desc;

    //  字段名（内部接口）
    private String innerName;

    // 是否是公共字段
    @JsonProperty("isPublic")
    private boolean isPublic;

    // 是否是敏感字段
    @JsonProperty("isSensitive")
    private boolean isSensitive;

    // 是否需转换图片路径
    private boolean needConvertImgPath;

    // 字段默认值
    private String defaultVal;

    // 多次热编辑时，如果此字段为true，则可以删除或编辑，否则代表是原接口字段
    private boolean hotEditFlag;

    // 字符串转码
    private boolean needUrlDecoder;

    // 嵌套参数
    List<Param> children;

    // 枚举
    List<EnumData> enumData;

    // 是否有枚举
    private boolean hasEnum;

    public Param() {

    }

    public Param(String name, String innerName, int type, String desc, String dataType) {

        this.name = name;
        this.innerName = innerName;
        this.type = type;
        this.desc = desc;
        this.dataType = dataType;
        this.isPublic = false;
        this.isSensitive = false;
        this.needConvertImgPath = false;
        this.hasEnum = false;
        this.hotEditFlag = false;
        this.needUrlDecoder = false;
    }

    public Integer getParamType() {
        return paramType;
    }

    public void setParamType(Integer paramType) {
        this.paramType = paramType;
    }

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public Integer getType() {
        return type;
    }

    public void setType(Integer type) {
        this.type = type;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getDataType() {
        return dataType;
    }

    public void setDataType(String dataType) {
        this.dataType = dataType;
    }

    public boolean getIsRequire() {
        return isRequire;
    }

    public void setIsRequire(boolean require) {
        isRequire = require;
    }

    public String getDesc() {
        return desc;
    }

    public void setDesc(String desc) {
        this.desc = desc;
    }

    public String getInnerName() {
        return innerName;
    }

    public void setInnerName(String innerName) {
        this.innerName = innerName;
    }

    public boolean getIsPublic() {
        return isPublic;
    }

    public void setIsPublic(boolean aPublic) {
        this.isPublic = aPublic;
    }

    public boolean getIsSensitive() {
        return isSensitive;
    }

    public void setIsSensitive(boolean sensitive) {
        this.isSensitive = sensitive;
    }

    public List<Param> getChildren() {
        return children;
    }

    public void setChildren(List<Param> children) {
        this.children = children;
    }

    public List<EnumData> getEnumData() {
        return enumData;
    }

    public void setEnumData(List<EnumData> enumData) {
        this.enumData = enumData;
    }

    public boolean getNeedConvertImgPath() {
        return needConvertImgPath;
    }

    public void setNeedConvertImgPath(boolean needConvertImgPath) {
        this.needConvertImgPath = needConvertImgPath;
    }

    public String getDefaultVal() {
        return defaultVal;
    }

    public void setDefaultVal(String defaultVal) {
        this.defaultVal = defaultVal;
    }

    public boolean getHasEnum() {
        return hasEnum;
    }

    public void setHasEnum(boolean hasEnum) {
        this.hasEnum = hasEnum;
    }

    public boolean getHotEditFlag() {
        return hotEditFlag;
    }

    public void setHotEditFlag(boolean hotEditFlag) {
        this.hotEditFlag = hotEditFlag;
    }

    public boolean getNeedUrlDecoder() {
        return needUrlDecoder;
    }

    public void setNeedUrlDecoder(boolean needUrlDecoder) {
        this.needUrlDecoder = needUrlDecoder;
    }
}
