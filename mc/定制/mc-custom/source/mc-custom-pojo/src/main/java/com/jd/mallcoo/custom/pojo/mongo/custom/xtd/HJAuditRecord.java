package com.jd.mallcoo.custom.pojo.mongo.custom.xtd;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import com.jd.mallcoo.custom.pojo.mongo.base.ConciseOperateLog;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * @author liuxiaoqing45
 * @date 2026-04-01
 */
@Document(collection = "XTDHJAuditRecord")
public class HJAuditRecord extends BaseIDEntity {
    /**
     * 集团ID
     */
    @Field("GroupId")
    private long groupId;

    /**
     * 集团ID
     */
    @Field("UserId")
    private long userId;
    /**
     * 用户昵称
     */
    @Field("NickName")
    private String nickName;
    
    /**
     * 会员手机号
     */
    @Field("Mobile")
    private String mobile;
    
    /**
     * 卡等级
     */
    @Field("CardLevel")
    private int cardLevel;
    
    /**
     * 卡等级名称
     */
    @Field("CardTitle")
    private String cardTitle;
    
    /**
     * 卡类型ID
     */
    @Field("CardTypeId")
    private Integer cardTypeId;
    
    /**
     * 卡编码
     */
    @Field("CardCode")
    private String cardCode;
    
    /**
     * 原会籍名称
     */
    @Field("OriginalHJMallName")
    private String originalHJMallName;
    
    /**
     * 原会籍ID
     */
    @Field("OriginalHJMallId")
    private Long originalHJMallId;

    /**
     * 修改后会籍名称
     */
    @Field("HJMallName")
    private String hjMallName;

    /**
     * 修改后会籍ID
     */
    @Field("HJMallId")
    private Long hjMallId;
    /**
     * 申请时间
     */
    @Field("ApplyTime")
    private LocalDateTime applyTime;
    
    /**
     * 审核状态
     * -1：审核不通过
     * 0:待审核
     * 1：审核通过
     */
    @Field("AuditStatus")
    private Integer auditStatus;
    
    /**
     * 处理人账号
     */
    @Field("AuditInfo")
    private ConciseOperateLog auditInfo;

    public String getHjMallName() {
        return hjMallName;
    }

    public void setHjMallName(String hjMallName) {
        this.hjMallName = hjMallName;
    }

    public Long getHjMallId() {
        return hjMallId;
    }

    public void setHjMallId(Long hjMallId) {
        this.hjMallId = hjMallId;
    }

    public long getUserId() {
        return userId;
    }

    public void setUserId(long userId) {
        this.userId = userId;
    }

    public long getGroupId() {
        return groupId;
    }

    public void setGroupId(long groupId) {
        this.groupId = groupId;
    }

    public ConciseOperateLog getAuditInfo() {
        return auditInfo;
    }

    public void setAuditInfo(ConciseOperateLog auditInfo) {
        this.auditInfo = auditInfo;
    }

    // Getters and Setters
    public String getNickName() {
        return nickName;
    }

    public void setNickName(String nickName) {
        this.nickName = nickName;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public int getCardLevel() {
        return cardLevel;
    }

    public void setCardLevel(int cardLevel) {
        this.cardLevel = cardLevel;
    }

    public String getCardTitle() {
        return cardTitle;
    }

    public void setCardTitle(String cardTitle) {
        this.cardTitle = cardTitle;
    }

    public Integer getCardTypeId() {
        return cardTypeId;
    }

    public void setCardTypeId(Integer cardTypeId) {
        this.cardTypeId = cardTypeId;
    }

    public String getCardCode() {
        return cardCode;
    }

    public void setCardCode(String cardCode) {
        this.cardCode = cardCode;
    }

    public String getOriginalHJMallName() {
        return originalHJMallName;
    }

    public void setOriginalHJMallName(String originalHJMallName) {
        this.originalHJMallName = originalHJMallName;
    }

    public Long getOriginalHJMallId() {
        return originalHJMallId;
    }

    public void setOriginalHJMallId(Long originalHJMallId) {
        this.originalHJMallId = originalHJMallId;
    }

    public LocalDateTime getApplyTime() {
        return applyTime;
    }

    public void setApplyTime(LocalDateTime applyTime) {
        this.applyTime = applyTime;
    }

    public Integer getAuditStatus() {
        return auditStatus;
    }

    public void setAuditStatus(Integer auditStatus) {
        this.auditStatus = auditStatus;
    }
}
