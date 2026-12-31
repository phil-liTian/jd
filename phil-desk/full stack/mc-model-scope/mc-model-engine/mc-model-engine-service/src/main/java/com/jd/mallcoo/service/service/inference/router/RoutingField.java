package com.jd.mallcoo.service.service.inference.router;

/**
 * 路由字段（字段级信息 + 版本级调用配置快照引用）
 *
 * <p>字段级属性（fieldCode/outField/mappingField/saveOnly）每字段不同；
 * 版本级配置统一走 {@link #getSnapshot()}，同一版本组内所有字段共享同一 snapshot 实例。</p>
 *
 * @author mallcoo
 */
public class RoutingField {

    /** 字段code（ModelFieldEnum.code） */
    private Integer fieldCode;

    /** 输出字段名（响应 content 顶层 key） */
    private String outField;

    /** 映射字段名（模型返回 JSON 中的 key，从 FieldDTO 冗余） */
    private String mappingField;

    /** 是否只保存不输出：true=落库但不返回给调用方，默认false */
    private boolean saveOnly;

    /** 版本级调用配置快照（同一版本组内共享） */
    private VersionSnapshot snapshot;

    public Integer getFieldCode() {
        return fieldCode;
    }

    public void setFieldCode(Integer fieldCode) {
        this.fieldCode = fieldCode;
    }

    public String getOutField() {
        return outField;
    }

    public void setOutField(String outField) {
        this.outField = outField;
    }

    public String getMappingField() {
        return mappingField;
    }

    public void setMappingField(String mappingField) {
        this.mappingField = mappingField;
    }

    public boolean isSaveOnly() {
        return saveOnly;
    }

    public void setSaveOnly(boolean saveOnly) {
        this.saveOnly = saveOnly;
    }

    public VersionSnapshot getSnapshot() {
        return snapshot;
    }

    public void setSnapshot(VersionSnapshot snapshot) {
        this.snapshot = snapshot;
    }
}
