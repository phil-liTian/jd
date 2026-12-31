package com.jd.mallcoo.service.contract;

import com.fasterxml.jackson.annotation.JsonIgnore;
import io.swagger.v3.oas.annotations.media.Schema;

/**
 * 字段识别结果（携带字段级路由信息）
 *
 * @author mallcoo
 */
public class FieldResult {

    /** 识别值（SCORE 字段为模型原始分数） */
    @Schema(description = "识别值")
    private Object value;

    /** 清洗后的值（applyDataConvert 转换后，如 is_fake 原始"异常/正常"→"是/否"），value 保留模型原始输出 */
    @Schema(description = "清洗后的值")
    private Object cleanValue;

    /** 方案版本快照 */
    @Schema(description = "方案版本")
    private String planVersion;

    /** 路由版本快照 */
    @Schema(description = "路由版本")
    private String routeVersion;

    /** 模型版本快照 */
    @Schema(description = "模型版本")
    private String modelVersion;

    /** 字段识别状态（RecognitionStatusEnum 码：1=SUCCESS/3=FAILED） */
    @Schema(description = "字段识别状态 1-成功 3-失败")
    private Integer status;

    /** 失败错误码（status=FAILED 时填，对应 CodeEnum code） */
    @Schema(description = "失败错误码")
    private String errorCode;

    /** 是否只保存不输出：内部标记，仅落库/状态聚合用，不序列化给调用方 */
    @JsonIgnore
    private boolean saveOnly;

    public Object getValue() {
        return value;
    }

    public void setValue(Object value) {
        this.value = value;
    }

    public Object getCleanValue() {
        return cleanValue;
    }

    public void setCleanValue(Object cleanValue) {
        this.cleanValue = cleanValue;
    }

    public String getPlanVersion() {
        return planVersion;
    }

    public void setPlanVersion(String planVersion) {
        this.planVersion = planVersion;
    }

    public String getRouteVersion() {
        return routeVersion;
    }

    public void setRouteVersion(String routeVersion) {
        this.routeVersion = routeVersion;
    }

    public String getModelVersion() {
        return modelVersion;
    }

    public void setModelVersion(String modelVersion) {
        this.modelVersion = modelVersion;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public String getErrorCode() {
        return errorCode;
    }

    public void setErrorCode(String errorCode) {
        this.errorCode = errorCode;
    }

    public boolean isSaveOnly() {
        return saveOnly;
    }

    public void setSaveOnly(boolean saveOnly) {
        this.saveOnly = saveOnly;
    }
}