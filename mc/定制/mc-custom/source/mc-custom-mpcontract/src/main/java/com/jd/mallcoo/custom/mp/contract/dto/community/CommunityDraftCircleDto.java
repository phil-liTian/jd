package com.jd.mallcoo.custom.mp.contract.dto.community;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseEntityDto;
import com.jd.mallcoo.custom.mp.contract.base.OperateLogDto;

public class CommunityDraftCircleDto extends BaseEntityDto {
    //region 塘主信息
    @JsonProperty(value = "UserId")
    private long userId;
    /**
     * 头像
     */
    @JsonProperty("Avatar")
    private String avatar;
    /**
     * 昵称
     */
    @JsonProperty(value = "NickName")
    private String nickName;
    /**
     * 手机号
     */
    @JsonProperty(value = "Mobile")
    private String mobile;
    /**
     * 会员卡号
     */
    @JsonProperty(value = "CardNo")
    private String cardNo;
    /**
     * 卡等级名称
     */
    @JsonProperty(value = "CardTitle")
    private String cardTitle;
    //endregion
    /**
     * 圈子编号
     */
    @JsonProperty(value = "CircleNo")
    private String circleNo;
    /**
     * 类型
     * 1：个人塘
     * 2：商家塘
     * 3：商家分塘
     */
    @JsonProperty(value = "Type")
    private Integer type;
    /**
     * 审核类型
     * 1：创建申请
     * 2：变更申请
     */
    @JsonProperty(value = "ApplyType")
    private Integer applyType;
    /**
     * 名称
     */
    @JsonProperty(value = "Name")
    private String name;
    /**
     * 简介
     */
    @JsonProperty(value = "BriefIntro")
    private String briefIntro;
    /**
     * 商户信息
     */
    @JsonProperty(value = "ShopInfo")
    private ShopInfoDto shopInfo;
    /**
     * 商户资料
     */
    @JsonProperty(value = "ShopData")
    private String shopData;
    /**
     * 标签信息
     */
    @JsonProperty(value = "TagInfo")
    private CommunityTagInfoDto tagInfo;
    /**
     * 背景图
     */
    @JsonProperty(value = "Background")
    private String background;

    /**
     * 审核状态
     * -1:审核不通过
     * 0:待审核
     * 1:审核通过
     */
    @JsonProperty(value = "AuditStatus")
    private Integer auditStatus;
    /**
     * 申请信息
     */
    @JsonProperty(value = "AuditInfo")
    private OperateLogDto auditInfo;
    /**
     * 备注
     */
    @JsonProperty(value = "Remarks")
    private  String remarks;

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }

    public String getCardTitle() {
        return cardTitle;
    }

    public void setCardTitle(String cardTitle) {
        this.cardTitle = cardTitle;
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

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public String getCircleNo() {
        return circleNo;
    }

    public void setCircleNo(String circleNo) {
        this.circleNo = circleNo;
    }

    public Integer getType() {
        return type;
    }

    public void setType(Integer type) {
        this.type = type;
    }

    public Integer getApplyType() {
        return applyType;
    }

    public void setApplyType(Integer applyType) {
        this.applyType = applyType;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getBriefIntro() {
        return briefIntro;
    }

    public void setBriefIntro(String briefIntro) {
        this.briefIntro = briefIntro;
    }

    public ShopInfoDto getShopInfo() {
        return shopInfo;
    }

    public void setShopInfo(ShopInfoDto shopInfo) {
        this.shopInfo = shopInfo;
    }

    public String getShopData() {
        return shopData;
    }

    public void setShopData(String shopData) {
        this.shopData = shopData;
    }

    public CommunityTagInfoDto getTagInfo() {
        return tagInfo;
    }

    public void setTagInfo(CommunityTagInfoDto tagInfo) {
        this.tagInfo = tagInfo;
    }

    public String getBackground() {
        return background;
    }

    public void setBackground(String background) {
        this.background = background;
    }

    public Integer getAuditStatus() {
        return auditStatus;
    }

    public void setAuditStatus(Integer auditStatus) {
        this.auditStatus = auditStatus;
    }

    public OperateLogDto getAuditInfo() {
        return auditInfo;
    }

    public void setAuditInfo(OperateLogDto auditInfo) {
        this.auditInfo = auditInfo;
    }

    public String getRemarks() {
        return remarks;
    }

    public void setRemarks(String remarks) {
        this.remarks = remarks;
    }
}
