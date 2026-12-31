package com.jd.mallcoo.pojo.mongo.eval;

import com.jd.mallcoo.pojo.mongo.base.BaseEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.util.List;

/**
 * 评测集元数据。
 */
@Document(collection = "model_eval_set")
public class EvaluationSet extends BaseEntity {

    /** 评测集名称。 */
    @Field("name")
    private String name;

    /** 评测集说明。 */
    @Field("description")
    private String description;

    /** 评估类型；评测集下的所有评估任务均继承此类型。 */
    @Field("evaluation_type")
    private Integer evaluationType;

    /** 数据来源类型。 */
    @Field("source_type")
    private Integer sourceType;

    /** 原始上传文件的 OSS 地址，非文件来源可以为空。 */
    @Field("oss_url")
    private String ossUrl;

    /** 源文件生成状态，仅供后台防重和排查，不影响评测集可用状态。 */
    @Field("source_file_status")
    private Integer sourceFileStatus;

    /** 最近一次源文件生成失败原因。 */
    @Field("source_file_error")
    private String sourceFileError;

    /** 当前有效样本数。 */
    @Field("sample_count")
    private Long sampleCount;

    /** 异步导入状态；迭代评测集创建后直接为可使用。 */
    @Field("import_status")
    private Integer importStatus;

    /** 导入失败原因摘要。 */
    @Field("import_error")
    private String importError;

    /** 迭代来源任务 ID；非迭代评测集为空。 */
    @Field("source_task_id")
    private Long sourceTaskId;

    /** 迭代来源评测集 ID；非迭代评测集为空。 */
    @Field("source_set_id")
    private Long sourceSetId;

    /** 迭代基线生成方式编码；非迭代评测集为空。 */
    @Field("baseline_derivation_type")
    private Integer baselineDerivationType;

    /** 导入时选择的基线模型版本 ID；离线导入可为空。 */
    @Field("baseline_model_id")
    private Long baselineModelId;

    /** 导入文件中包含的业务字段编码。 */
    @Field("field_code_list")
    private List<Integer> fieldCodeList;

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

    public Integer getSourceFileStatus() {
        return sourceFileStatus;
    }

    public void setSourceFileStatus(Integer sourceFileStatus) {
        this.sourceFileStatus = sourceFileStatus;
    }

    public String getSourceFileError() {
        return sourceFileError;
    }

    public void setSourceFileError(String sourceFileError) {
        this.sourceFileError = sourceFileError;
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
