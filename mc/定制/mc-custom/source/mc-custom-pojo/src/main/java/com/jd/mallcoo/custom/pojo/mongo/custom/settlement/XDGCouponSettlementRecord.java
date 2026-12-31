package com.jd.mallcoo.custom.pojo.mongo.custom.settlement;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.index.CompoundIndex;
import org.springframework.data.mongodb.core.index.CompoundIndexes;
import org.springframework.data.mongodb.core.index.Indexed;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.math.BigDecimal;
import java.time.LocalDateTime;

/**
 * 券核销结算记录实体类
 * 记录维度：SettlementId + ShopId + CouponTemplateNo
 * 
 * 说明：
 * - 每条记录代表某个结算单下，某个商户的某个券模板的核销明细
 * - 商户确认操作是以 SettlementId + ShopId 为维度进行的
 * - 当商户确认时，会批量更新该商户在该结算单下的所有券模板记录的状态和确认信息
 * 
 * @author mallcoo
 * @date 2025-09-24
 */
@Document(collection = "XDGCouponSettlementRecord")
//@CompoundIndexes({
//    @CompoundIndex(name = "idx_settlement_shop", def = "{'SettlementId': 1, 'ShopId': 1}"),
//    @CompoundIndex(name = "idx_settlement_template", def = "{'SettlementId': 1, 'CouponTemplateNo': 1}"),
//    @CompoundIndex(name = "idx_shop_settlement", def = "{'ShopId': 1, 'SettlementId': 1}"),
//    @CompoundIndex(name = "idx_settlement_status", def = "{'SettlementId': 1, 'Status': 1}"),
//    @CompoundIndex(name = "idx_unique_record", def = "{'SettlementId': 1, 'ShopId': 1, 'CouponTemplateNo': 1}", unique = true)
//})
public class XDGCouponSettlementRecord extends BaseMallIdEntity {

    /**
     * 关联的结算单ID
     */
    @Field("SettlementId")
//    @Indexed
    private Long settlementId;

    /**
     * 结算单编号
     */
    @Field("SettlementNo")
//    @Indexed
    private String settlementNo;

    /**
     * 商户ID (_shop_id_dim)
     */
    @Field("ShopId")
//    @Indexed
    private Long shopId;

    /**
     * 商户名称 (_shop_name_dim)
     */
    @Field("ShopName")
    private String shopName;

    /**
     * 券模板编号 (coupon_rule_no_dim)
     */
    @Field("CouponTemplateNo")
//    @Indexed
    private String couponTemplateNo;

    /**
     * 券名称 (coupon_name_dim)
     */
    @Field("CouponName")
    private String couponName;

    /**
     * 核销数量 (totalcount_21002)
     */
    @Field("VerificationCount")
    private Long verificationCount;

    /**
     * 券成本总金额 (coupon_single_costs_sum_21002)
     */
    @Field("CouponCostSum")
    private BigDecimal couponCostSum;

    /**
     * 券补贴总金额 (coupon_subsidy_sum_21002)
     */
    @Field("CouponSubsidySum")
    private BigDecimal couponSubsidySum;

    /**
     * 商户对该结算单的确认状态
     * 注意：这个状态是按 SettlementId + ShopId 维度管理的
     * 当商户确认时，该商户在该结算单下的所有券模板记录都会被同时更新
     * 0: 待确认 1: 已确认 2：已截止 3: 已作废
     */
    @Field("Status")
//    @Indexed
    private Integer status;

    /**
     * 商户确认时间
     * 注意：同一个商户在同一个结算单下的所有记录的确认时间应该是一致的
     */
    @Field("ConfirmTime")
    private LocalDateTime confirmTime;
    /**
     * 结算单确认截止时间
     */
    @Field("ConfirmDeadline")
    private LocalDateTime confirmDeadline;


    /**
     * 商户确认人ID
     * 注意：同一个商户在同一个结算单下的所有记录的确认人应该是一致的
     */
    @Field("ConfirmId")
    private Long confirmId;

    /**
     * 商户确认人姓名
     * 注意：同一个商户在同一个结算单下的所有记录的确认人姓名应该是一致的
     */
    @Field("ConfirmName")
    private String confirmName;

    /**
     * 商户备注
     * 注意：这是针对该商户在该结算单的整体备注，不是针对单个券模板的
     */
    @Field("MerchantRemark")
    private String merchantRemark;

    /**
     * 数据来源标识
     */
    @Field("DataSource")
    private String dataSource;

    /**
     * 原始数据JSON（用于追溯）
     */
    @Field("OriginalData")
    private String originalData;

    public LocalDateTime getConfirmDeadline() {
        return confirmDeadline;
    }

    public void setConfirmDeadline(LocalDateTime confirmDeadline) {
        this.confirmDeadline = confirmDeadline;
    }

    public Long getSettlementId() {
        return settlementId;
    }

    public void setSettlementId(Long settlementId) {
        this.settlementId = settlementId;
    }

    public String getSettlementNo() {
        return settlementNo;
    }

    public void setSettlementNo(String settlementNo) {
        this.settlementNo = settlementNo;
    }

    public Long getShopId() {
        return shopId;
    }

    public void setShopId(Long shopId) {
        this.shopId = shopId;
    }

    public String getShopName() {
        return shopName;
    }

    public void setShopName(String shopName) {
        this.shopName = shopName;
    }

    public String getCouponTemplateNo() {
        return couponTemplateNo;
    }

    public void setCouponTemplateNo(String couponTemplateNo) {
        this.couponTemplateNo = couponTemplateNo;
    }

    public String getCouponName() {
        return couponName;
    }

    public void setCouponName(String couponName) {
        this.couponName = couponName;
    }

    public Long getVerificationCount() {
        return verificationCount;
    }

    public void setVerificationCount(Long verificationCount) {
        this.verificationCount = verificationCount;
    }

    public BigDecimal getCouponCostSum() {
        return couponCostSum;
    }

    public void setCouponCostSum(BigDecimal couponCostSum) {
        this.couponCostSum = couponCostSum;
    }

    public BigDecimal getCouponSubsidySum() {
        return couponSubsidySum;
    }

    public void setCouponSubsidySum(BigDecimal couponSubsidySum) {
        this.couponSubsidySum = couponSubsidySum;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public LocalDateTime getConfirmTime() {
        return confirmTime;
    }

    public void setConfirmTime(LocalDateTime confirmTime) {
        this.confirmTime = confirmTime;
    }

    public Long getConfirmId() {
        return confirmId;
    }

    public void setConfirmId(Long confirmId) {
        this.confirmId = confirmId;
    }

    public String getConfirmName() {
        return confirmName;
    }

    public void setConfirmName(String confirmName) {
        this.confirmName = confirmName;
    }

    public String getMerchantRemark() {
        return merchantRemark;
    }

    public void setMerchantRemark(String merchantRemark) {
        this.merchantRemark = merchantRemark;
    }

    public String getDataSource() {
        return dataSource;
    }

    public void setDataSource(String dataSource) {
        this.dataSource = dataSource;
    }

    public String getOriginalData() {
        return originalData;
    }

    public void setOriginalData(String originalData) {
        this.originalData = originalData;
    }

    /**
     * 检查记录是否可以确认
     */
    public boolean canConfirm() {
        return this.status != null && this.status == 1; // 只有待确认状态才能确认
    }

    /**
     * 检查记录是否已确认
     */
    public boolean isConfirmed() {
        return this.status != null && this.status == 2;
    }

    /**
     * 检查记录是否已作废
     */
    public boolean isVoided() {
        return this.status != null && this.status == 3;
    }

    /**
     * 检查记录是否已完成
     */
    public boolean isCompleted() {
        return this.status != null && this.status == 4;
    }

    /**
     * 获取业务主键（用于唯一标识一条记录）
     */
    public String getBusinessKey() {
        return settlementId + "_" + shopId + "_" + couponTemplateNo;
    }
}