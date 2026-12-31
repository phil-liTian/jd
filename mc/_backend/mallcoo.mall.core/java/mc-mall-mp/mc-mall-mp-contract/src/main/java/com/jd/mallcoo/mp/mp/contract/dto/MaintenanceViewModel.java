package com.jd.mallcoo.mp.mp.contract.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 维保列表实体
 */
@Data
@Schema(description = "维保列表实体")
public class MaintenanceViewModel {

    /**
     * 维保ID
     */
    @JsonProperty("ID")
    @Schema(description = "维保ID")
    private Long id;

    /**
     * 商场ID
     */
    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long mallID;

    /**
     * 历史记录ID
     */
    @JsonProperty("HistoryID")
    @Schema(description = "历史记录ID")
    private Long historyID;

    /**
     * 商场名称
     */
    @JsonProperty("MallName")
    @Schema(description = "商场名称")
    private String mallName;

    /**
     * 区域ID值[列表时直接对应关系展示]
     */
    @JsonProperty("AreaID")
    @Schema(description = "区域ID值")
    private String areaID;

    /**
     * 城市
     */
    @JsonProperty("City")
    @Schema(description = "城市")
    private String city;

    /**
     * 地址
     */
    @JsonProperty("Address")
    @Schema(description = "地址")
    private String address;

    /**
     * 维保生效时段
     */
    @JsonProperty("MaintenanceTime")
    @Schema(description = "维保生效时段")
    private String maintenanceTime;

    /**
     * 维保实开始时间
     */
    @JsonProperty("StartTime")
    @Schema(description = "维保实开始时间")
    private String startTime;

    /**
     * 维保结束时间
     */
    @JsonProperty("EndTime")
    @Schema(description = "维保结束时间")
    private String endTime;

    /**
     * 维保实际结束时间
     */
    @JsonProperty("ActualEndTime")
    @Schema(description = "维保实际结束时间")
    private String actualEndTime;

    /**
     * 维保上线时间
     */
    @JsonProperty("OnlineTime")
    @Schema(description = "维保上线时间")
    private String onlineTime;

    /**
     * 维保周期【手动填写】
     */
    @JsonProperty("Period")
    @Schema(description = "维保周期")
    private Long period;

    /**
     * 联系人
     */
    @JsonProperty("LinkMan")
    @Schema(description = "联系人")
    private String linkMan;

    /**
     * 联系人手机号
     */
    @JsonProperty("Mobile")
    @Schema(description = "联系人手机号")
    private String mobile;

    /**
     * 联系人邮箱
     */
    @JsonProperty("Email")
    @Schema(description = "联系人邮箱")
    private String email;

    /**
     * 项目等级
     */
    @JsonProperty("Grade")
    @Schema(description = "项目等级")
    private String grade;

    /**
     * 续费情况
     */
    @JsonProperty("Renewal")
    @Schema(description = "续费情况")
    private String renewal;

    /**
     * 维保金额
     */
    @JsonProperty("Amount")
    @Schema(description = "维保金额")
    private Long amount;

    /**
     * 运维人员
     */
    @JsonProperty("Maintenancer")
    @Schema(description = "运维人员")
    private String maintenancer;

    /**
     * 运营人员
     */
    @JsonProperty("Operator")
    @Schema(description = "运营人员")
    private String operator;

    /**
     * 商场总用户数(从BI取)
     */
    @JsonProperty("TotalUsers")
    @Schema(description = "商场总用户数")
    private Long totalUsers;

    /**
     * 是否开启紧急延期
     */
    @JsonProperty("IsEmergencyDelay")
    @Schema(description = "是否开启紧急延期")
    private boolean isEmergencyDelay;

    /**
     * 是否强制停用
     */
    @JsonProperty("IsForcedDisuse")
    @Schema(description = "是否强制停用")
    private boolean isForcedDisuse;

    /**
     * 维保状态
     * <p>枚举类型: MaintenanceStatus</p>
     */
    @JsonProperty("Status")
    @Schema(description = "维保状态")
    private Integer status;

    /**
     * 审核类型【1、续保审核;2、延期审核】
     */
    @JsonProperty("AuditType")
    @Schema(description = "审核类型")
    private int auditType;

    /**
     * 商场状态
     * <p>枚举类型: Status</p>
     */
    @JsonProperty("MallStatus")
    @Schema(description = "商场状态")
    private Integer mallStatus;

    /**
     * 商场类型（1.正式，2.测试）
     */
    @JsonProperty("MallType")
    @Schema(description = "商场类型")
    private int mallType;

    // Setter方法（用于MaintenanceBusiness）
    
    public void setId(Long id) {
        this.id = id;
    }

    public void setMallId(Long mallId) {
        this.mallID = mallId;
    }

    public void setHistoryId(Long historyID) {
        this.historyID = historyID;
    }

    public void setHistoryId(long historyID) {
        this.historyID = historyID;
    }

    public void setMallName(String mallName) {
        this.mallName = mallName;
    }

    public void setAreaId(String areaID) {
        this.areaID = areaID;
    }

    public void setCity(String city) {
        this.city = city;
    }

    public void setAddress(String address) {
        this.address = address;
    }

    public void setMaintenanceTime(String maintenanceTime) {
        this.maintenanceTime = maintenanceTime;
    }

    public void setStartTime(String startTime) {
        this.startTime = startTime;
    }

    public void setEndTime(String endTime) {
        this.endTime = endTime;
    }

    public void setActualEndTime(String actualEndTime) {
        this.actualEndTime = actualEndTime;
    }

    public void setOnlineTime(String onlineTime) {
        this.onlineTime = onlineTime;
    }

    public void setPeriod(Long period) {
        this.period = period;
    }

    public void setLinkMan(String linkMan) {
        this.linkMan = linkMan;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public void setEmail(String email) {
        this.email = email;
    }

    public void setGrade(String grade) {
        this.grade = grade;
    }

    public void setRenewal(String renewal) {
        this.renewal = renewal;
    }

    public void setAmount(Long amount) {
        this.amount = amount;
    }

    public void setMaintenancer(String maintenancer) {
        this.maintenancer = maintenancer;
    }

    public void setOperator(String operator) {
        this.operator = operator;
    }

    public void setTotalUsers(Long totalUsers) {
        this.totalUsers = totalUsers;
    }

    public void setEmergencyDelay(boolean isEmergencyDelay) {
        this.isEmergencyDelay = isEmergencyDelay;
    }

    public void setForcedDisuse(boolean isForcedDisuse) {
        this.isForcedDisuse = isForcedDisuse;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public void setAuditType(int auditType) {
        this.auditType = auditType;
    }

    public void setMallStatus(Integer mallStatus) {
        this.mallStatus = mallStatus;
    }

    public void setMallType(int mallType) {
        this.mallType = mallType;
    }
}
