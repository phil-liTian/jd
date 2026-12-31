package com.jd.mallcoo.open.contract.openapi.pojo;

import java.util.List;

public class ApiParamSim {

    private Long id;
    // 字段名
    private String name;
    //  字段名（内部接口）	关系映射
    private String innerName;
    // 参数类型	1：入参；2：返回值
    private Integer type;
    // 是否是敏感字段
    private boolean isSensitive;
    // 是否是公共字段
    private boolean isPublic;
    // 是否必填
    private boolean isRequire;
    // 是否需转换图片路径
    private boolean needConvertImgPath;
    // 默认值
    private String defaultVal;
    // 数据类型
    private String dataType;
    // 字符串转码
    private boolean needUrlDecoder;
    // 子节点
    private List<ApiParamSim> children;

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

    public String getInnerName() {
        return innerName;
    }

    public void setInnerName(String innerName) {
        this.innerName = innerName;
    }

    public boolean getIsSensitive() {
        return isSensitive;
    }

    public void setIsSensitive(boolean sensitive) {
        isSensitive = sensitive;
    }

    public boolean getIsPublic() {
        return isPublic;
    }

    public void setIsPublic(boolean aPublic) {
        isPublic = aPublic;
    }

    public boolean getIsRequire() {
        return isRequire;
    }

    public void setIsRequire(boolean require) {
        this.isRequire = require;
    }

    public List<ApiParamSim> getChildren() {
        return children;
    }

    public void setChildren(List<ApiParamSim> children) {
        this.children = children;
    }

    public Integer getType() {
        return type;
    }

    public void setType(Integer type) {
        this.type = type;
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

    public String getDataType() {
        return dataType;
    }

    public void setDataType(String dataType) {
        this.dataType = dataType;
    }

    public boolean getNeedUrlDecoder() {
        return needUrlDecoder;
    }

    public void setNeedUrlDecoder(boolean needUrlDecoder) {
        this.needUrlDecoder = needUrlDecoder;
    }
}
