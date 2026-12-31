package com.jd.mallcoo.mp.contract.vo.dashboard;

import io.swagger.v3.oas.annotations.media.Schema;

import java.math.BigDecimal;
import java.util.List;

/**
 * ③ 单模型版本使用详情
 *
 * @author mallcoo
 */
public class ModelUsageVo {

    /** 模型版本 ID */
    @Schema(description = "模型版本 ID")
    private Long versionId;

    /** 模型名称 */
    @Schema(description = "模型名称")
    private String modelName;

    /** 模型版本号 */
    @Schema(description = "模型版本号")
    private String version;

    /** 接口协议类型描述（如 openai-completions） */
    @Schema(description = "协议类型描述")
    private String apiClientTypeDesc;

    /** 近 7 天被调用次数（字段级） */
    @Schema(description = "近 7 天被调用次数")
    private Long callCount;

    /** 近 7 天失败次数（字段级 status=3） */
    @Schema(description = "近 7 天失败次数")
    private Long failCount;

    /** 失败率（failCount / callCount，保留 4 位小数） */
    @Schema(description = "失败率")
    private BigDecimal failRatio;

    /** 近 7 天失败错误码 Top5 */
    @Schema(description = "近 7 天失败错误码 Top5")
    private List<KeyCountVo> errorCodeTop5;

    /** 引用该版本的路由模板数 */
    @Schema(description = "引用该版本的路由模板数")
    private Integer routeRefCount;

    /** 间接引用该版本的方案数 */
    @Schema(description = "间接引用该版本的方案数")
    private Integer planRefCount;

    public Long getVersionId() {
        return versionId;
    }

    public void setVersionId(Long versionId) {
        this.versionId = versionId;
    }

    public String getModelName() {
        return modelName;
    }

    public void setModelName(String modelName) {
        this.modelName = modelName;
    }

    public String getVersion() {
        return version;
    }

    public void setVersion(String version) {
        this.version = version;
    }

    public String getApiClientTypeDesc() {
        return apiClientTypeDesc;
    }

    public void setApiClientTypeDesc(String apiClientTypeDesc) {
        this.apiClientTypeDesc = apiClientTypeDesc;
    }

    public Long getCallCount() {
        return callCount;
    }

    public void setCallCount(Long callCount) {
        this.callCount = callCount;
    }

    public Long getFailCount() {
        return failCount;
    }

    public void setFailCount(Long failCount) {
        this.failCount = failCount;
    }

    public BigDecimal getFailRatio() {
        return failRatio;
    }

    public void setFailRatio(BigDecimal failRatio) {
        this.failRatio = failRatio;
    }

    public List<KeyCountVo> getErrorCodeTop5() {
        return errorCodeTop5;
    }

    public void setErrorCodeTop5(List<KeyCountVo> errorCodeTop5) {
        this.errorCodeTop5 = errorCodeTop5;
    }

    public Integer getRouteRefCount() {
        return routeRefCount;
    }

    public void setRouteRefCount(Integer routeRefCount) {
        this.routeRefCount = routeRefCount;
    }

    public Integer getPlanRefCount() {
        return planRefCount;
    }

    public void setPlanRefCount(Integer planRefCount) {
        this.planRefCount = planRefCount;
    }
}
