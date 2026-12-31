package com.jd.mallcoo.custom.pojo.mongo.custom.xtd3auth;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 新天地V3 社区身份认证实体
 *
 * 存储用户提交的认证申请信息及审核状态。
 * 认证类型：ruianOwner=瑞安业主, ruianOffice=瑞安办公, nearbyOffice=周边办公
 * 审核状态：0=未认证 1=审核中 2=已认证 3=已拒绝
 */
@Document(collection = "Xtd3WhiteCollarAuth")
public class Xtd3WhiteCollarAuth extends BaseMallIdEntity {

    /** 用户ID */
    @Field(value = "UserID")
    private Long userID;

    /** 认证类型：ruianOwner=瑞安业主, ruianOffice=瑞安办公, nearbyOffice=周边办公 */
    @Field(value = "AuthType")
    private String authType;

    /** 用户名 */
    @Field(value = "UserName")
    private String userName;

    /** 手机号 */
    @Field(value = "Mobile")
    private String mobile;

    /** 公司名称 */
    @Field(value = "CompanyName")
    private String companyName;

    /** 办公楼宇 */
    @Field(value = "OfficeBuilding")
    private String officeBuilding;

    /** 名片图片URL */
    @Field(value = "CardImage")
    private String cardImage;

    /** 认证状态：0=未认证 1=审核中 2=已认证 3=已驳回 4=已解除 */
    @Field(value = "Status")
    private Integer status = 0;

    /** 拒绝原因（Status=3 时有值） */
    @Field(value = "RejectReason")
    private String rejectReason;

    /** 申请时间 */
    @Field(value = "ApplyTime")
    private LocalDateTime applyTime;

    /** 审核时间 */
    @Field(value = "AuditTime")
    private LocalDateTime auditTime;

    /** 解除时间（Status=4 时有值） */
    @Field(value = "RevokeTime")
    private LocalDateTime revokeTime;

    public Long getUserID() { return userID; }
    public void setUserID(Long userID) { this.userID = userID; }
    public String getAuthType() { return authType; }
    public void setAuthType(String authType) { this.authType = authType; }
    public String getUserName() { return userName; }
    public void setUserName(String userName) { this.userName = userName; }
    public String getMobile() { return mobile; }
    public void setMobile(String mobile) { this.mobile = mobile; }
    public String getCompanyName() { return companyName; }
    public void setCompanyName(String companyName) { this.companyName = companyName; }
    public String getOfficeBuilding() { return officeBuilding; }
    public void setOfficeBuilding(String officeBuilding) { this.officeBuilding = officeBuilding; }
    public String getCardImage() { return cardImage; }
    public void setCardImage(String cardImage) { this.cardImage = cardImage; }
    public Integer getStatus() { return status; }
    public void setStatus(Integer status) { this.status = status; }
    public String getRejectReason() { return rejectReason; }
    public void setRejectReason(String rejectReason) { this.rejectReason = rejectReason; }
    public LocalDateTime getApplyTime() { return applyTime; }
    public void setApplyTime(LocalDateTime applyTime) { this.applyTime = applyTime; }
    public LocalDateTime getAuditTime() { return auditTime; }
    public void setAuditTime(LocalDateTime auditTime) { this.auditTime = auditTime; }
    public LocalDateTime getRevokeTime() { return revokeTime; }
    public void setRevokeTime(LocalDateTime revokeTime) { this.revokeTime = revokeTime; }
}
