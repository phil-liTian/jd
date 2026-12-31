package com.jd.mallcoo.custom.pojo.mongo.custom.TJYiShiDan;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.math.BigDecimal;
import java.time.LocalDate;
import java.time.LocalDateTime;

/**
 * 天津 伊势丹
 * 会员停车权益使用记录
 */
@Document(collection = "TJYSDMemberBenefitUsage")
public class TJYSDMemberBenefitUsage extends BaseIDEntity {
    /**
     * 用户ID
      */
    @Field("UserId")
    private Long userId;
    /**
     * 姓名
     */
    @Field("UserName")
    private String userName;

    /**
     * 手机号
     */
    @Field("Mobile")
    private String mobile;
    /**
     * 会员卡号
     */
    @Field("CardNo")
    private String cardNo;

    @Field("CardTypeID")
    private Integer cardTypeID;

    @Field("CardTitle")
    private String cardTitle;

    @Field("CardLevel")
    private Integer cardLevel;           // 卡等级

    @Field("BenefitConfigId")
    private long benefitConfigId;      // 权益配置ID

    @Field("DiscountAmount")
    private BigDecimal discountAmount;   // 优惠金额

    /**
     * 可用日期
     * 当日有效
     */
    @Field("UsageDate")
    private LocalDate usageDate;


    /**
     * 权益核销唯一码
     * 查询时 自动生成
     */
    @Field("VCode")
    private String vCode;

    /**
     * 权益使用
     * 具体使用时间
     */
    @Field("UsageTime")
    private LocalDateTime usageTime;

    /**
     * 记录状态
     * -2： 回退失败
     * -1： 使用失败
     *  0： 待使用
     *  1： 已使用
     *  2： 回退成功
     */
    @Field(value = "Status")
    private int status;

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public Integer getCardTypeID() {
        return cardTypeID;
    }

    public void setCardTypeID(Integer cardTypeID) {
        this.cardTypeID = cardTypeID;
    }

    public String getCardTitle() {
        return cardTitle;
    }

    public void setCardTitle(String cardTitle) {
        this.cardTitle = cardTitle;
    }

    public Integer getCardLevel() {
        return cardLevel;
    }

    public void setCardLevel(Integer cardLevel) {
        this.cardLevel = cardLevel;
    }

    public long getBenefitConfigId() {
        return benefitConfigId;
    }

    public void setBenefitConfigId(long benefitConfigId) {
        this.benefitConfigId = benefitConfigId;
    }

    public BigDecimal getDiscountAmount() {
        return discountAmount;
    }

    public void setDiscountAmount(BigDecimal discountAmount) {
        this.discountAmount = discountAmount;
    }

    public LocalDate getUsageDate() {
        return usageDate;
    }

    public void setUsageDate(LocalDate usageDate) {
        this.usageDate = usageDate;
    }

    public String getvCode() {
        return vCode;
    }

    public void setvCode(String vCode) {
        this.vCode = vCode;
    }

    public LocalDateTime getUsageTime() {
        return usageTime;
    }

    public void setUsageTime(LocalDateTime usageTime) {
        this.usageTime = usageTime;
    }

    public int getStatus() {
        return status;
    }

    public void setStatus(int status) {
        this.status = status;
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

    public String getUserName() {
        return userName;
    }

    public void setUserName(String userName) {
        this.userName = userName;
    }

}
