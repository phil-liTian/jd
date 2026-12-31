package com.jd.mallcoo.open.model.mongo.open.entity;

import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

@Document(collection = "ApiParam")
public class ApiParam extends EntityBase {

    // 参数类型	1：入参；2：返回值
    @Field("Type")
    private Integer type;
    //0body 1header 2url
    @Field("ParamType")
    private Integer paramType;
    // 字段名
    @Field("Name")
    private String name;

    // 数据类型 选择：String、Long、List、Enum
    @Field("DataType")
    private String dataType;

    // 是否必填
    @Field("IsRequire")
    private boolean isRequire;

    //  说明
    @Field("Desc")
    private String desc;

    //  字段名（内部接口）	关系映射
    @Field("InnerName")
    private String innerName;

    // 是否是公共字段
    @Field("IsPublic")
    private boolean isPublic;

    // 是否是敏感字段
    @Field("IsSensitive")
    private boolean isSensitive;

    // 是否有枚举数据
    @Field("HasEnum")
    private boolean hasEnum;

    // 枚举名称
    @Field("EnumName")
    private String enumName;

    // 父级ID
    @Field("ParentID")
    private Long parentID;

    // 关联配置表ID
    @Field("RefConfigID")
    private Long refConfigID;

    // 是否需转换图片路径
    @Field("NeedConvertImgPath")
    private boolean needConvertImgPath;

    // 字段默认值
    @Field("DefaultVal")
    private String defaultVal;

    // 多次热编辑时，如果此字段为true，则可以删除或编辑，否则代表是原接口字段
    @Field("HotEdit")
    private Boolean hotEditFlag;

    // 字符串转码
    @Field("NeedUrlDecoder")
    private boolean needUrlDecoder;

    public Integer getParamType() {
        return paramType;
    }

    public void setParamType(Integer paramType) {
        this.paramType = paramType;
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
        isPublic = aPublic;
    }

    public boolean getIsSensitive() {
        return isSensitive;
    }

    public void setIsSensitive(boolean sensitive) {
        isSensitive = sensitive;
    }

    public boolean getHasEnum() {
        return hasEnum;
    }

    public void setHasEnum(boolean hasEnum) {
        this.hasEnum = hasEnum;
    }

    public String getEnumName() {
        return enumName;
    }

    public void setEnumName(String enumName) {
        this.enumName = enumName;
    }

    public Long getParentID() {
        return parentID;
    }

    public void setParentID(Long parentID) {
        this.parentID = parentID;
    }

    public Long getRefConfigID() {
        return refConfigID;
    }

    public void setRefConfigID(Long refConfigID) {
        this.refConfigID = refConfigID;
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

    public Boolean getHotEditFlag() {
        return hotEditFlag;
    }

    public void setHotEditFlag(Boolean hotEditFlag) {
        this.hotEditFlag = hotEditFlag;
    }

    public boolean getNeedUrlDecoder() {
        return needUrlDecoder;
    }

    public void setNeedUrlDecoder(boolean needUrlDecoder) {
        this.needUrlDecoder = needUrlDecoder;
    }
}
