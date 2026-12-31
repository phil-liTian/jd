package com.jd.mallcoo.open.contract.mpapi.pojo;

import java.util.List;

/**
 * @author zhangzhiheng19
 */
public class CallbackParam {

    /**
     * 主键id
     */
    private Long id;

    /**
     * 字段名
     */
    private String name;

    /**
     * 说明
     */
    private String desc;

    /**
     * 数据类型 选择：String、Long、List等等
     */
    private String dataType;

    /**
     * 是否必填
     */
    private boolean isRequire;

    /**
     * 父级ID
     */
    private Long parentId;

    /**
     * 嵌套参数
     */
    private List<CallbackParam> children;

    /**
     * 权重
     */
    private Integer sortNum;

    /**
     * 热编辑时，如果此字段为true，则可以删除或编辑
     */
    private boolean hotEditFlag;

    public Long getId() {
        return this.id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public String getName() {
        return this.name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getDesc() {
        return this.desc;
    }

    public void setDesc(String desc) {
        this.desc = desc;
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

    public Long getParentId() {
        return this.parentId;
    }

    public void setParentId(Long parentId) {
        this.parentId = parentId;
    }

    public List<CallbackParam> getChildren() {
        return this.children;
    }

    public void setChildren(List<CallbackParam> children) {
        this.children = children;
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
