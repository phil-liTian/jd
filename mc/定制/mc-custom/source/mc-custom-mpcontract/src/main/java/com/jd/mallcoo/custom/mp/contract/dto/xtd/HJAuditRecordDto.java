package com.jd.mallcoo.custom.mp.contract.dto.xtd;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.OperateLogDto;

import java.time.LocalDateTime;

/**
 * HJ审核记录DTO
 * @author liuxiaoqing45
 * @date 2026-04-01
 */
public class HJAuditRecordDto {


    @JsonProperty("Id")
    private long id;
    /**
     * 集团ID
     */
    @JsonProperty("GroupId")
    private long groupId;

    /**
     * 用户ID
     */
    @JsonProperty("UserId")
    private long userId;
    
    /**
     * 用户昵称
     */
    @JsonProperty("NickName")
    private String nickName;
    
    /**
     * 会员手机号
     */
    @JsonProperty("Mobile")
    private String mobile;
    
    /**
     * 卡等级
     */
    @JsonProperty("CardLevel")
    private String cardLevel;
    
    /**
     * 原会籍名称
     */
    @JsonProperty("OriginalHJMallName")
    private String originalHJMallName;
    
    /**
     * 原会籍ID
     */
    @JsonProperty("OriginalHJMallId")
    private Long originalHJMallId;
    
    /**
     * 申请时间
     */
    @JsonProperty("ApplyTime")
    private LocalDateTime applyTime;
    
    /**
     * 审核状态
     */
    @JsonProperty("AuditStatus")
    private Integer auditStatus;
    
    /**
     * 处理人账号
     */
    @JsonProperty("AuditInfo")
    private OperateLogDto AuditInfo;
    
    /**
     * 卡等级名称
     */
    @JsonProperty("CardTitle")
    private String cardTitle;
    
    /**
     * 卡类型ID
     */
    @JsonProperty("CardTypeId")
    private Long cardTypeId;
    
    /**
     * 卡编码
     */
    @JsonProperty("CardCode")
    private String cardCode;
    
    /**
     * 修改后会籍名称
     */
    @JsonProperty("HJMallName")
    private String hjMallName;

    /**
     * 修改后会籍ID
     */
    @JsonProperty("HJMallId")
    private Long hjMallId;

    // Getters and Setters

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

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

    public String getCardLevel() {
        return cardLevel;
    }

    public void setCardLevel(String cardLevel) {
        this.cardLevel = cardLevel;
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

    public OperateLogDto getAuditInfo() {
        return AuditInfo;
    }

    public void setAuditInfo(OperateLogDto auditInfo) {
        AuditInfo = auditInfo;
    }

    public String getCardTitle() {
        return cardTitle;
    }

    public void setCardTitle(String cardTitle) {
        this.cardTitle = cardTitle;
    }

    public Long getCardTypeId() {
        return cardTypeId;
    }

    public void setCardTypeId(Long cardTypeId) {
        this.cardTypeId = cardTypeId;
    }

    public String getCardCode() {
        return cardCode;
    }

    public void setCardCode(String cardCode) {
        this.cardCode = cardCode;
    }

    public long getGroupId() {
        return groupId;
    }

    public void setGroupId(long groupId) {
        this.groupId = groupId;
    }

    public long getUserId() {
        return userId;
    }

    public void setUserId(long userId) {
        this.userId = userId;
    }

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
}