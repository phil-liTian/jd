package com.jd.mallcoo.mp.contract.vo.dashboard;

import io.swagger.v3.oas.annotations.media.Schema;

import java.util.List;

/**
 * ① 配置概览返回体
 *
 * @author mallcoo
 */
public class ConfigOverviewVo {

    /** 能力域总数 */
    @Schema(description = "能力域总数")
    private Integer capabilityTotal;

    /** 能力域在线数（status=ENABLED） */
    @Schema(description = "能力域在线数")
    private Integer capabilityOnline;

    /** 正式方案上线数（type=FORMAL & status=ONLINE） */
    @Schema(description = "正式方案上线数")
    private Integer planFormalOnline;

    /** 正式方案草稿数（type=FORMAL & status=DRAFT） */
    @Schema(description = "正式方案草稿数")
    private Integer planFormalDraft;

    /** 正式方案停用数（type=FORMAL & status=OFFLINE） */
    @Schema(description = "正式方案停用数")
    private Integer planFormalOffline;

    /** 测试方案总数（type=TEST） */
    @Schema(description = "测试方案总数")
    private Integer planTestTotal;

    /** 默认方案 ID */
    @Schema(description = "默认方案 ID")
    private Long defaultPlanId;

    /** 默认方案名称 */
    @Schema(description = "默认方案名称")
    private String defaultPlanName;

    /** 路由模板总数 */
    @Schema(description = "路由模板总数")
    private Integer routeTotal;

    /** 路由模板在线数（status=ONLINE） */
    @Schema(description = "路由模板在线数")
    private Integer routeOnline;

    /** 空字段路由数（fields 为空，数据质量告警） */
    @Schema(description = "空字段路由数")
    private Integer routeEmptyFields;

    /** 模型版本总数 */
    @Schema(description = "模型版本总数")
    private Integer versionTotal;

    /** 按 apiClientType 分组的版本分布 */
    @Schema(description = "按协议类型分组的版本分布")
    private List<KeyCountVo> versionByApiClientType;

    /** 业务字段总数 */
    @Schema(description = "业务字段总数")
    private Integer fieldTotal;

    /** 生效订阅数（status=EFFECTIVE） */
    @Schema(description = "生效订阅数")
    private Integer subscriptionActive;

    public Integer getCapabilityTotal() {
        return capabilityTotal;
    }

    public void setCapabilityTotal(Integer capabilityTotal) {
        this.capabilityTotal = capabilityTotal;
    }

    public Integer getCapabilityOnline() {
        return capabilityOnline;
    }

    public void setCapabilityOnline(Integer capabilityOnline) {
        this.capabilityOnline = capabilityOnline;
    }

    public Integer getPlanFormalOnline() {
        return planFormalOnline;
    }

    public void setPlanFormalOnline(Integer planFormalOnline) {
        this.planFormalOnline = planFormalOnline;
    }

    public Integer getPlanFormalDraft() {
        return planFormalDraft;
    }

    public void setPlanFormalDraft(Integer planFormalDraft) {
        this.planFormalDraft = planFormalDraft;
    }

    public Integer getPlanFormalOffline() {
        return planFormalOffline;
    }

    public void setPlanFormalOffline(Integer planFormalOffline) {
        this.planFormalOffline = planFormalOffline;
    }

    public Integer getPlanTestTotal() {
        return planTestTotal;
    }

    public void setPlanTestTotal(Integer planTestTotal) {
        this.planTestTotal = planTestTotal;
    }

    public Long getDefaultPlanId() {
        return defaultPlanId;
    }

    public void setDefaultPlanId(Long defaultPlanId) {
        this.defaultPlanId = defaultPlanId;
    }

    public String getDefaultPlanName() {
        return defaultPlanName;
    }

    public void setDefaultPlanName(String defaultPlanName) {
        this.defaultPlanName = defaultPlanName;
    }

    public Integer getRouteTotal() {
        return routeTotal;
    }

    public void setRouteTotal(Integer routeTotal) {
        this.routeTotal = routeTotal;
    }

    public Integer getRouteOnline() {
        return routeOnline;
    }

    public void setRouteOnline(Integer routeOnline) {
        this.routeOnline = routeOnline;
    }

    public Integer getRouteEmptyFields() {
        return routeEmptyFields;
    }

    public void setRouteEmptyFields(Integer routeEmptyFields) {
        this.routeEmptyFields = routeEmptyFields;
    }

    public Integer getVersionTotal() {
        return versionTotal;
    }

    public void setVersionTotal(Integer versionTotal) {
        this.versionTotal = versionTotal;
    }

    public List<KeyCountVo> getVersionByApiClientType() {
        return versionByApiClientType;
    }

    public void setVersionByApiClientType(List<KeyCountVo> versionByApiClientType) {
        this.versionByApiClientType = versionByApiClientType;
    }

    public Integer getFieldTotal() {
        return fieldTotal;
    }

    public void setFieldTotal(Integer fieldTotal) {
        this.fieldTotal = fieldTotal;
    }

    public Integer getSubscriptionActive() {
        return subscriptionActive;
    }

    public void setSubscriptionActive(Integer subscriptionActive) {
        this.subscriptionActive = subscriptionActive;
    }
}
