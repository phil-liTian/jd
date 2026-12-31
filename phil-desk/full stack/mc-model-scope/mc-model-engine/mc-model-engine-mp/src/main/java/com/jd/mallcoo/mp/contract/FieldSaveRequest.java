package com.jd.mallcoo.mp.contract;

import io.swagger.v3.oas.annotations.media.Schema;
import jakarta.validation.constraints.NotBlank;
import jakarta.validation.constraints.NotNull;

/**
 * 字段保存请求
 *
 * @author mallcoo
 */
public class FieldSaveRequest {

    /** ID（更新时必传） */
    @Schema(description = "ID（更新时必传）")
    private Long id;

    /** 字段code */
    @NotNull(message = "字段code不能为空")
    @Schema(description = "字段code", required = true)
    private Integer code;

    /** 字段名称 */
    @NotBlank(message = "字段名称不能为空")
    @Schema(description = "字段名称", required = true)
    private String name;

    /** 数据类型 */
    @NotBlank(message = "数据类型不能为空")
    @Schema(description = "数据类型", required = true)
    private String dataType;

    /** 输出字段名 */
    @NotBlank(message = "输出字段名不能为空")
    @Schema(description = "输出字段名", required = true)
    private String outField;

    /** 映射字段名（模型返回 JSON 中的 key，可空表示取整个 content） */
    @Schema(description = "映射字段名（模型返回 JSON 中的 key，可空表示取整个 content）")
    private String mappingField;

    /** 描述 */
    @Schema(description = "描述")
    private String description;

    /** 是否只保存不输出：true=落库但不返回给调用方，null/false=正常输出 */
    @Schema(description = "是否只保存不输出：true=落库但不返回给调用方，默认false")
    private Boolean saveOnly;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public Integer getCode() {
        return code;
    }

    public void setCode(Integer code) {
        this.code = code;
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

    public String getDescription() {
        return description;
    }

    public void setDescription(String description) {
        this.description = description;
    }

    public Boolean getSaveOnly() {
        return saveOnly;
    }

    public void setSaveOnly(Boolean saveOnly) {
        this.saveOnly = saveOnly;
    }
}
