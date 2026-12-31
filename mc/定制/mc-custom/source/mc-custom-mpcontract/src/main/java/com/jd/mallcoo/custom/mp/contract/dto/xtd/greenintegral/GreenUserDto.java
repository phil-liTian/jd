package com.jd.mallcoo.custom.mp.contract.dto.xtd.greenintegral;

import com.fasterxml.jackson.annotation.JsonProperty;

import java.time.LocalDateTime;

/**
 * @author liuxiaoqing45
 * @date 2023-08-23
 */
public class GreenUserDto {

    /**
     * 集团ID
     */
    @JsonProperty(value = "GroupId")
    private Long groupId;
    //region 底层数据
    /**
     * 加入的时候的商场
     */
    @JsonProperty(value = "MallID")
    private long mallId;
    /**
     * 商场名称
     */
    @JsonProperty(value = "MallName")
    private String mallName;

    /**
     * 记录创建时间
     */
    @JsonProperty("CreateTime")
    private LocalDateTime createTime;

    /**
     * 记录更新时间
     */
    @JsonProperty("UpdateTime")
    private LocalDateTime updateTime;

    /**
     * 是否删除
     */
    @JsonProperty(value = "IsDel")
    private Boolean isDel;
    //region 用户信息
    /**
     * 用户ID
     */
    @JsonProperty(value = "UserId")
    private long userId;
    /**
     * 头像
     */
    @JsonProperty("Avatar")
    private String avatar;
    /**
     * 用户昵称
     */
    @JsonProperty(value = "NickName")
    private String nickName;
    /**
     * 更新用户信息
     */
    @JsonProperty(value = "UpdateUserInfoTime")
    private LocalDateTime updateUserInfoTime;

    /**
     * 手机号
     */
    @JsonProperty(value = "Mobile")
    private  String mobile;

    /**
     * 会员卡号
     */
    @JsonProperty(value = "CardNo")
    private  String cardNo;
    //endregion
    /**
     * 总积分
     */
    @JsonProperty(value = "Integral")
    private long integral;
    /**
     * 可用积分
     */
    @JsonProperty(value = "UsableIntegral")
    private long usableIntegral;
    /**
     * 证书
     */
    @JsonProperty(value = "Certificate")
    private long certificate;
    /**
     * 贡献积分
     */
    @JsonProperty(value = "DonateIntegral")
    private long donateIntegral;

    public Long getGroupId() {
        return groupId;
    }

    public void setGroupId(Long groupId) {
        this.groupId = groupId;
    }

    public long getMallId() {
        return mallId;
    }

    public void setMallId(long mallId) {
        this.mallId = mallId;
    }

    public String getMallName() {
        return mallName;
    }

    public void setMallName(String mallName) {
        this.mallName = mallName;
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }

    public LocalDateTime getUpdateTime() {
        return updateTime;
    }

    public void setUpdateTime(LocalDateTime updateTime) {
        this.updateTime = updateTime;
    }

    public Boolean getDel() {
        return isDel;
    }

    public void setDel(Boolean del) {
        isDel = del;
    }

    public long getUserId() {
        return userId;
    }

    public void setUserId(long userId) {
        this.userId = userId;
    }

    public String getAvatar() {
        return avatar;
    }

    public void setAvatar(String avatar) {
        this.avatar = avatar;
    }

    public String getNickName() {
        return nickName;
    }

    public void setNickName(String nickName) {
        this.nickName = nickName;
    }

    public LocalDateTime getUpdateUserInfoTime() {
        return updateUserInfoTime;
    }

    public void setUpdateUserInfoTime(LocalDateTime updateUserInfoTime) {
        this.updateUserInfoTime = updateUserInfoTime;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }

    public long getIntegral() {
        return integral;
    }

    public void setIntegral(long integral) {
        this.integral = integral;
    }

    public long getUsableIntegral() {
        return usableIntegral;
    }

    public void setUsableIntegral(long usableIntegral) {
        this.usableIntegral = usableIntegral;
    }

    public long getCertificate() {
        return certificate;
    }

    public void setCertificate(long certificate) {
        this.certificate = certificate;
    }

    public long getDonateIntegral() {
        return donateIntegral;
    }

    public void setDonateIntegral(long donateIntegral) {
        this.donateIntegral = donateIntegral;
    }
}
