package com.jd.mallcoo.mp.contract.response;

import com.jd.mallcoo.mp.contract.base.BaseDTO;
import io.swagger.v3.oas.annotations.media.Schema;

import java.util.List;

/** 前端模型选择项。 */
@Schema(description = "模型引擎版本选择项")
public class ModelEngineVersionDto extends BaseDTO {
    private Long id;
    private String modelName;
    private String version;

    /** 版本配置的输出字段。 */
    private List<ModelEngineVersionFieldDto> fieldCodes;

    public Long getId() { return id; }
    public void setId(Long id) { this.id = id; }
    public String getModelName() { return modelName; }
    public void setModelName(String modelName) { this.modelName = modelName; }
    public String getVersion() { return version; }
    public void setVersion(String version) { this.version = version; }
    public List<ModelEngineVersionFieldDto> getFieldCodes() { return fieldCodes; }
    public void setFieldCodes(List<ModelEngineVersionFieldDto> fieldCodes) {
        this.fieldCodes = fieldCodes;
    }
}
