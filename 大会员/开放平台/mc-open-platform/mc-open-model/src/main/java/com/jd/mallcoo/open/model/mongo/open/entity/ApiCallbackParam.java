package com.jd.mallcoo.open.model.mongo.open.entity;

import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 回调通知参数
 *
 * @author zhangzhiheng19
 */
@Document(collection = "ApiCallbackParam")
public class ApiCallbackParam extends EntityBase {

    /**
     * 字段名
     */
    @Field("Name")
    private String name;

    /**
     * 说明
     */
    @Field("Desc")
    private String desc;

    /**
     * 数据类型 选择：String、Long、List等等
     */
    @Field("DataType")
    private String dataType;

    /**
     * 是否必填
     */
    @Field("IsRequire")
    private boolean isRequire;

    /**
     * 父级ID
     */
    @Field("ParentID")
    private Long parentId;

    /**
     * 关联配置表ID
     */
    @Field("RefConfigID")
    private Long refConfigId;

    /**
     * 权重
     */
    @Field("SortNum")
    private Integer sortNum;

    /**
     * 热编辑时，如果此字段为true，则可以删除或编辑
     */
    @Field("HotEdit")
    private boolean hotEditFlag;

    public String getName() {
        return this.name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getDataType() {
        return this.dataType;
    }

    public void setDataType(String dataType) {
        this.dataType = dataType;
    }

    public boolean getIsRequire() {
        return this.isRequire;
    }

    public void setIsRequire(boolean require) {
        this.isRequire = require;
    }

    public String getDesc() {
        return this.desc;
    }

    public void setDesc(String desc) {
        this.desc = desc;
    }

    public Long getParentId() {
        return this.parentId;
    }

    public void setParentId(Long parentId) {
        this.parentId = parentId;
    }

    public Long getRefConfigId() {
        return this.refConfigId;
    }

    public void setRefConfigId(Long refConfigId) {
        this.refConfigId = refConfigId;
    }

    public Integer getSortNum() {
        return this.sortNum;
    }

    public void setSortNum(Integer sortNum) {
        this.sortNum = sortNum;
    }

    public boolean getHotEditFlag() {
        return this.hotEditFlag;
    }

    public void setHotEditFlag(boolean hotEditFlag) {
        this.hotEditFlag = hotEditFlag;
    }
}
