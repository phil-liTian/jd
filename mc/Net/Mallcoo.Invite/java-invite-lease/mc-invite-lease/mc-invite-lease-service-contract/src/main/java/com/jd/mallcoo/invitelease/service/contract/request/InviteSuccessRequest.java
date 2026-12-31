package com.jd.mallcoo.invitelease.service.contract.request;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import com.fasterxml.jackson.databind.annotation.JsonDeserialize;
import com.jd.mallcoo.invitelease.common.utils.MultiFormatLocalDateTimeDeserializer;

import java.time.LocalDateTime;

/**
 * 邀请成功请求模型
 */
public class InviteSuccessRequest {
    
    /**
     * 商场id
     */
    @JsonProperty("MallID")
    private Long mallId;
    
    /**
     * 用户UID
     */
    @JsonProperty("UID")
    private Long uid;
    
    /**
     * 卡号（会员卡卡号）
     */
    @JsonProperty("CardNo")
    private String cardNo;
    
    /**
     * 开卡时间
     */
    @JsonProperty("ApplyTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    @JsonDeserialize(using = MultiFormatLocalDateTimeDeserializer.class)
    private LocalDateTime applyTime;
    
    /**
     * 手机号
     */
    @JsonProperty("Mobile")
    private String mobile;
    
    /**
     * 外部关联编号
     */
    @JsonProperty("RefID")
    private String refId;
    
    /**
     * 姓名
     */
    @JsonProperty("UserName")
    private String userName;
    
    /**
     * 创建时间
     */
    @JsonProperty("CreateTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    @JsonDeserialize(using = MultiFormatLocalDateTimeDeserializer.class)
    private LocalDateTime createTime;
    
    /**
     * 邀请人UID
     */
    @JsonProperty("InvitedUID")
    private Long invitedUid;
    
    /**
     * 开卡来源商场ID
     */
    @JsonProperty("SourceMallID")
    private Long sourceMallId;
    
    /**
     * 开卡来源商场名称
     */
    @JsonProperty("SourceMallName")
    private String sourceMallName;

    public Long getMallId() {
        return mallId;
    }

    public void setMallId(Long mallId) {
        this.mallId = mallId;
    }

    public Long getUid() {
        return uid;
    }

    public void setUid(Long uid) {
        this.uid = uid;
    }

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }

    public LocalDateTime getApplyTime() {
        return applyTime;
    }

    public void setApplyTime(LocalDateTime applyTime) {
        this.applyTime = applyTime;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public String getRefId() {
        return refId;
    }

    public void setRefId(String refId) {
        this.refId = refId;
    }

    public String getUserName() {
        return userName;
    }

    public void setUserName(String userName) {
        this.userName = userName;
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }

    public Long getInvitedUid() {
        return invitedUid;
    }

    public void setInvitedUid(Long invitedUid) {
        this.invitedUid = invitedUid;
    }

    public Long getSourceMallId() {
        return sourceMallId;
    }

    public void setSourceMallId(Long sourceMallId) {
        this.sourceMallId = sourceMallId;
    }

    public String getSourceMallName() {
        return sourceMallName;
    }

    public void setSourceMallName(String sourceMallName) {
        this.sourceMallName = sourceMallName;
    }

}