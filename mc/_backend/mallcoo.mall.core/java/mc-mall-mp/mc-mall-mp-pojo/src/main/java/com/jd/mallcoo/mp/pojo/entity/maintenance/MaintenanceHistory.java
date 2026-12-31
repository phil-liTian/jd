package com.jd.mallcoo.mp.pojo.entity.maintenance;

import com.jd.mallcoo.mp.common.entity.IAutoIncr;

import lombok.Data;
import org.springframework.data.annotation.Id;
import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.math.BigDecimal;
import java.time.LocalDateTime;

/**
 * 维保历史
 * 对应C#: Mc.Mall.Entity.MaintenanceHistory
 */
@Data
@Document(collection = "MaintenanceHistory")
public class MaintenanceHistory implements IAutoIncr<Long> {

    /**
     * 主键ID
     */
    @Id
    @AutoIncKey
    private Long id;

    /**
     * 维保ID
     */
    @Field("MaintenanceID")
    private Long maintenanceID;

    /**
     * 商场ID
     */
    @Field("MallID")
    private Long mallID;

    /**
     * 商场名称
     */
    @Field("MallName")
    private String mallName;

    /**
     * 维保开始日期
     */
    @Field("StartTime")
    private LocalDateTime startTime;

    /**
     * 维保到期日期
     */
    @Field("EndTime")
    private LocalDateTime endTime;

    /**
     * 类型【1:续保；2:延期；3:修改维保时间；4:强制停用；5:强制启用】
     */
    @Field("OperationType")
    private Integer operationType;

    /**
     * 续保年限Or紧急延期天数
     */
    @Field("UnitCount")
    private Integer unitCount;

    /**
     * 支付费用
     */
    @Field("PayCost")
    private BigDecimal payCost;

    /**
     * 联系人
     */
    @Field("LinkMan")
    private String linkMan;

    /**
     * 联系人手机号
     */
    @Field("Mobile")
    private String mobile;

    /**
     * 审批状态
     */
    @Field("AuditStatus")
    private Integer auditStatus;

    /**
     * 审批人ID
     */
    @Field("AuditorID")
    private Long auditorID;

    /**
     * 审核人
     */
    @Field("Auditor")
    private String auditor;

    /**
     * 审核时间
     */
    @Field("AuditTime")
    private LocalDateTime auditTime;

    /**
     * 审核意见
     */
    @Field("Opinion")
    private String opinion;

    /**
     * 创建人ID
     */
    @Field("CreaterID")
    private Long createrID;

    /**
     * 创建人
     */
    @Field("Creater")
    private String creater;

    /**
     * 备注
     */
    @Field("Remark")
    private String remark;

    /**
     * 创建时间【即申请时间】
     */
    @Field("CreateTime")
    private LocalDateTime createTime;

    /**
     * 构造函数
     */
    public MaintenanceHistory() {
        this.createTime = LocalDateTime.now();
    }

    /**
     * 获取维保ID
     * @return 维保ID
     */
    public Long getMaintenanceId() {
        return maintenanceID;
    }

    /**
     * 设置维保ID
     * @param maintenanceId 维保ID
     */
    public void setMaintenanceId(Long maintenanceId) {
        this.maintenanceID = maintenanceId;
    }

    /**
     * 获取商场ID
     * @return 商场ID
     */
    public Long getMallId() {
        return mallID;
    }

    /**
     * 设置商场ID
     * @param mallId 商场ID
     */
    public void setMallId(Long mallId) {
        this.mallID = mallId;
    }

    /**
     * 获取创建人ID
     * @return 创建人ID
     */
    public Long getCreaterId() {
        return createrID;
    }

    /**
     * 设置创建人ID
     * @param createrId 创建人ID
     */
    public void setCreaterId(Long createrId) {
        this.createrID = createrId;
    }

    /**
     * 获取创建人ID（大写版本）
     * @return 创建人ID
     */
    public Long getCreaterID() {
        return createrID;
    }

    /**
     * 设置创建人ID（大写版本）
     * @param createrID 创建人ID
     */
    public void setCreaterID(Long createrID) {
        this.createrID = createrID;
    }

    /**
     * 获取创建人
     * @return 创建人
     */
    public String getCreater() {
        return creater;
    }

    /**
     * 设置创建人
     * @param creater 创建人
     */
    public void setCreater(String creater) {
        this.creater = creater;
    }

    /**
     * 获取维保开始日期
     * @return 开始日期
     */
    public LocalDateTime getStartTime() {
        return startTime;
    }

    /**
     * 设置维保开始日期
     * @param startTime 开始日期
     */
    public void setStartTime(LocalDateTime startTime) {
        this.startTime = startTime;
    }

    /**
     * 获取维保到期日期
     * @return 到期日期
     */
    public LocalDateTime getEndTime() {
        return endTime;
    }

    /**
     * 设置维保到期日期
     * @param endTime 到期日期
     */
    public void setEndTime(LocalDateTime endTime) {
        this.endTime = endTime;
    }

    /**
     * 获取操作类型
     * @return 操作类型
     */
    public Integer getOperationType() {
        return operationType;
    }

    /**
     * 设置操作类型
     * @param operationType 操作类型
     */
    public void setOperationType(Integer operationType) {
        this.operationType = operationType;
    }

    /**
     * 获取续保年限或紧急延期天数
     * @return 单位数
     */
    public Integer getUnitCount() {
        return unitCount;
    }

    /**
     * 设置续保年限或紧急延期天数
     * @param unitCount 单位数
     */
    public void setUnitCount(Integer unitCount) {
        this.unitCount = unitCount;
    }

    /**
     * 获取联系人
     * @return 联系人
     */
    public String getLinkMan() {
        return linkMan;
    }

    /**
     * 设置联系人
     * @param linkMan 联系人
     */
    public void setLinkMan(String linkMan) {
        this.linkMan = linkMan;
    }

    /**
     * 获取联系人手机号
     * @return 手机号
     */
    public String getMobile() {
        return mobile;
    }

    /**
     * 设置联系人手机号
     * @param mobile 手机号
     */
    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    /**
     * 获取审批状态
     * @return 审批状态
     */
    public Integer getAuditStatus() {
        return auditStatus;
    }

    /**
     * 设置审批状态
     * @param auditStatus 审批状态
     */
    public void setAuditStatus(Integer auditStatus) {
        this.auditStatus = auditStatus;
    }

    /**
     * 获取创建时间
     * @return 创建时间
     */
    public LocalDateTime getCreateTime() {
        return createTime;
    }

    /**
     * 设置创建时间
     * @param createTime 创建时间
     */
    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }

    /**
     * 获取备注
     * @return 备注
     */
    public String getRemark() {
        return remark;
    }

    /**
     * 设置备注
     * @param remark 备注
     */
    public void setRemark(String remark) {
        this.remark = remark;
    }

    /**
     * 获取商场名称
     * @return 商场名称
     */
    public String getMallName() {
        return mallName;
    }

    /**
     * 设置商场名称
     * @param mallName 商场名称
     */
    public void setMallName(String mallName) {
        this.mallName = mallName;
    }
}
