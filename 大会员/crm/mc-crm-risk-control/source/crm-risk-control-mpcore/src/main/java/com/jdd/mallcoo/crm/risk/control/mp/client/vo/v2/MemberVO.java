package com.jdd.mallcoo.crm.risk.control.mp.client.vo.v2;

import com.fasterxml.jackson.annotation.JsonProperty;

import java.time.LocalDateTime;

/**
 * @author yuanchengman
 * @date 2020-12-18
 */
public class MemberVO {
    @JsonProperty("UserID")
    private Long userId;
    @JsonProperty("GroupID")
    private Long groupId;
    @JsonProperty("SubGroupID")
    private Long subGroupId;
    @JsonProperty("MallID")
    private Long mallId;
    @JsonProperty("Mobile")
    private String mobile;
    @JsonProperty("NickName")
    private String nickName;
    @JsonProperty("CardTitle")
    private String cardTitle;
    @JsonProperty("CardLevel")
    private int cardLevel;
    @JsonProperty("CardNO")
    private String cardNo;
    @JsonProperty("MemberCardTypeID")
    private int memberCardTypeId;
    @JsonProperty("Code")
    private String code;
    @JsonProperty("UserInfo")
    private String userInfo;
    @JsonProperty("Bonus")
    private int bonus;
    @JsonProperty("ApplyTime")
    private LocalDateTime applyTime;
    @JsonProperty("Status")
    private int status;
    @JsonProperty("UserAccessType")
    private int userAccessType;
    @JsonProperty("MallCardID")
    private Long memberId;

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public Long getGroupId() {
        return groupId;
    }

    public void setGroupId(Long groupId) {
        this.groupId = groupId;
    }

    public Long getSubGroupId() {
        return subGroupId;
    }

    public void setSubGroupId(Long subGroupId) {
        this.subGroupId = subGroupId;
    }

    public Long getMallId() {
        return mallId;
    }

    public void setMallId(Long mallId) {
        this.mallId = mallId;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public String getNickName() {
        return nickName;
    }

    public void setNickName(String nickName) {
        this.nickName = nickName;
    }

    public String getCardTitle() {
        return cardTitle;
    }

    public void setCardTitle(String cardTitle) {
        this.cardTitle = cardTitle;
    }

    public int getCardLevel() {
        return cardLevel;
    }

    public void setCardLevel(int cardLevel) {
        this.cardLevel = cardLevel;
    }

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }

    public int getMemberCardTypeId() {
        return memberCardTypeId;
    }

    public void setMemberCardTypeId(int memberCardTypeId) {
        this.memberCardTypeId = memberCardTypeId;
    }

    public String getCode() {
        return code;
    }

    public void setCode(String code) {
        this.code = code;
    }

    public String getUserInfo() {
        return userInfo;
    }

    public void setUserInfo(String userInfo) {
        this.userInfo = userInfo;
    }

    public int getBonus() {
        return bonus;
    }

    public void setBonus(int bonus) {
        this.bonus = bonus;
    }

    public LocalDateTime getApplyTime() {
        return applyTime;
    }

    public void setApplyTime(LocalDateTime applyTime) {
        this.applyTime = applyTime;
    }

    public int getStatus() {
        return status;
    }

    public void setStatus(int status) {
        this.status = status;
    }

    public int getUserAccessType() {
        return userAccessType;
    }

    public void setUserAccessType(int userAccessType) {
        this.userAccessType = userAccessType;
    }

    public Long getMemberId() {
        return memberId;
    }

    public void setMemberId(Long memberId) {
        this.memberId = memberId;
    }
}
