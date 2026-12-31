package com.jd.mallcoo.mp.contract.response;

import io.swagger.v3.oas.annotations.media.Schema;

/** 模型版本的字段配置。 */
@Schema(description = "模型版本字段配置")
public class ModelEngineVersionFieldDto {
    /** 统一字段编码。 */
    private Integer code;

    /** 模型响应映射字段名。 */
    private String mappingField;

    /** Engine 对外输出字段名。 */
    private String outField;

    /** 是否只落库、不返回给调用方。 */
    private Boolean saveOnly;

    public Integer getCode() { return code; }
    public void setCode(Integer code) { this.code = code; }
    public String getMappingField() { return mappingField; }
    public void setMappingField(String mappingField) { this.mappingField = mappingField; }
    public String getOutField() { return outField; }
    public void setOutField(String outField) { this.outField = outField; }
    public Boolean getSaveOnly() { return saveOnly; }
    public void setSaveOnly(Boolean saveOnly) { this.saveOnly = saveOnly; }
}
