package com.jd.mallcoo.mp.contract.response;

import com.jd.mallcoo.mp.contract.base.BaseDTO;
import io.swagger.v3.oas.annotations.media.Schema;

import java.util.List;

/**
 * 评测集详情。
 */
@Schema(description = "评测集详情")
public class EvaluationSetDto extends BaseDTO {

    /** 评测集 ID。 */
    private Long id;

    /** 评测集名称。 */
    private String name;

    /** 评测集说明。 */
    private String description;

    /** 评估类型。 */
    private Integer evaluationType;

    /** 数据来源类型。 */
    private Integer sourceType;

    /** 原始文件 OSS 地址。 */
    private String ossUrl;

    /** 当前有效样本数。 */
    private Long sampleCount;

    /** 异步导入状态。 */
    private Integer importStatus;

    /** 导入失败原因摘要。 */
    private String importError;

    /** 迭代来源任务 ID。 */
    private Long sourceTaskId;

    /** 迭代来源评测集 ID。 */
    private Long sourceSetId;

    /** 迭代基线生成方式编码。 */
    private Integer baselineDerivationType;

    /** 导入时选择的基线模型版本 ID。 */
    private Long baselineModelId;

    /** 评测集包含的业务字段编码。 */
    private List<Integer> fieldCodeList;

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

    public String getDescription() {
        return description;
    }

    public void setDescription(String description) {
        this.description = description;
    }

    public Integer getEvaluationType() { return evaluationType; }
    public void setEvaluationType(Integer evaluationType) { this.evaluationType = evaluationType; }

    public Integer getSourceType() {
        return sourceType;
    }

    public void setSourceType(Integer sourceType) {
        this.sourceType = sourceType;
    }

    public String getOssUrl() {
        return ossUrl;
    }

    public void setOssUrl(String ossUrl) {
        this.ossUrl = ossUrl;
    }

    public Long getSampleCount() {
        return sampleCount;
    }

    public void setSampleCount(Long sampleCount) {
        this.sampleCount = sampleCount;
    }

    public Integer getImportStatus() { return importStatus; }
    public void setImportStatus(Integer importStatus) { this.importStatus = importStatus; }
    public String getImportError() { return importError; }
    public void setImportError(String importError) { this.importError = importError; }

    public Long getSourceTaskId() { return sourceTaskId; }
    public void setSourceTaskId(Long sourceTaskId) { this.sourceTaskId = sourceTaskId; }
    public Long getSourceSetId() { return sourceSetId; }
    public void setSourceSetId(Long sourceSetId) { this.sourceSetId = sourceSetId; }
    public Integer getBaselineDerivationType() { return baselineDerivationType; }
    public void setBaselineDerivationType(Integer baselineDerivationType) {
        this.baselineDerivationType = baselineDerivationType;
    }
    public Long getBaselineModelId() { return baselineModelId; }
    public void setBaselineModelId(Long baselineModelId) { this.baselineModelId = baselineModelId; }
    public List<Integer> getFieldCodeList() { return fieldCodeList; }
    public void setFieldCodeList(List<Integer> fieldCodeList) { this.fieldCodeList = fieldCodeList; }

}
