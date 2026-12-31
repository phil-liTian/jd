package com.jd.mallcoo.custom.pojo.mongo.custom.xtd3auth;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 新天地V3 社区身份认证 — 操作日志实体
 *
 * 记录认证全流程操作：C端提交申请、MP审核通过/驳回、MP解除认证。
 * 操作类型：1=提交申请 2=审核通过 3=审核驳回 4=解除认证
 * 操作人类型：1=C端用户 2=MP后台用户
 */
@Document(collection = "Xtd3AuthOperationLog")
public class Xtd3AuthOperationLog extends BaseMallIdEntity {

    /** 关联认证记录 ID（Xtd3WhiteCollarAuth._id） */
    @Field(value = "AuthID")
    private Long authId;

    /** C端用户 ID */
    @Field(value = "UserID")
    private Long userId;

    /** C端用户名 */
    @Field(value = "UserName")
    private String userName;

    /** C端用户手机号 */
    @Field(value = "Mobile")
    private String mobile;

    /** 公司名称 */
    @Field(value = "CompanyName")
    private String companyName;

    /** 认证类型 */
    @Field(value = "AuthType")
    private String authType;

    /** 操作类型：1=提交申请 2=审核通过 3=审核驳回 4=解除认证 */
    @Field(value = "OperationType")
    private Integer operationType;

    /** 操作人类型：1=C端用户 2=MP后台用户 */
    @Field(value = "OperatorType")
    private Integer operatorType;

    /** 操作人 ID */
    @Field(value = "OperatorID")
    private Long operatorId;

    /** 操作人名称 */
    @Field(value = "OperatorName")
    private String operatorName;

    /** 备注（如驳回原因） */
    @Field(value = "Remark")
    private String remark;

    /** 操作时间 */
    @Field(value = "OperationTime")
    private LocalDateTime operationTime;

    public Long getAuthId() { return authId; }
    public void setAuthId(Long authId) { this.authId = authId; }
    public Long getUserId() { return userId; }
    public void setUserId(Long userId) { this.userId = userId; }
    public String getUserName() { return userName; }
    public void setUserName(String userName) { this.userName = userName; }
    public String getMobile() { return mobile; }
    public void setMobile(String mobile) { this.mobile = mobile; }
    public String getCompanyName() { return companyName; }
    public void setCompanyName(String companyName) { this.companyName = companyName; }
    public String getAuthType() { return authType; }
    public void setAuthType(String authType) { this.authType = authType; }
    public Integer getOperationType() { return operationType; }
    public void setOperationType(Integer operationType) { this.operationType = operationType; }
    public Integer getOperatorType() { return operatorType; }
    public void setOperatorType(Integer operatorType) { this.operatorType = operatorType; }
    public Long getOperatorId() { return operatorId; }
    public void setOperatorId(Long operatorId) { this.operatorId = operatorId; }
    public String getOperatorName() { return operatorName; }
    public void setOperatorName(String operatorName) { this.operatorName = operatorName; }
    public String getRemark() { return remark; }
    public void setRemark(String remark) { this.remark = remark; }
    public LocalDateTime getOperationTime() { return operationTime; }
    public void setOperationTime(LocalDateTime operationTime) { this.operationTime = operationTime; }
}
