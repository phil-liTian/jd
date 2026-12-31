package com.jd.mallcoo.custom.pojo.mongo.custom.settlement;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.index.Indexed;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.List;

/**
 * 券核销结算单实体类
 * 用于管理券核销结算单配置信息
 * 
 * @author mallcoo
 * @date 2025-09-24
 */
@Document(collection = "XDGSettlement")
public class XDGSettlement extends BaseMallIdEntity {

    /**
     * 结算单编号 - 唯一标识
     * 格式：SET + YYYYMMDD + 流水号 (如：SET20240131001)
     */
    @Field("SettlementNo")
//    @Indexed(unique = true)
    private String settlementNo;

    /**
     * 结算单名称
     */
    @Field("SettlementName")
    private String settlementName;

    /**
     * 券核销查询开始时间
     */
    @Field("QueryStartTime")
    private LocalDateTime queryStartTime;

    /**
     * 券核销查询结束时间
     */
    @Field("QueryEndTime")
    private LocalDateTime queryEndTime;

    /**
     * 结算单确认截止时间
     */
    @Field("ConfirmDeadline")
    private LocalDateTime confirmDeadline;

    /**
     * 需要结算的券模板编号列表
     */
    @Field("CouponTemplateNos")
    private List<String> couponTemplateNos;

    /**
     * 券模板数量
     */
    @Field("CouponTemplateCount")
    private Integer couponTemplateCount;

    //总结算数据
    /**
     * 参与结算的商户数量
     */
    @Field("MerchantCount")
    private Integer merchantCount;


    /**
     * 总核销数量
     */
    @Field("TotalVerificationCount")
    private Long totalVerificationCount;

    /**
     * 总券成本金额
     */
    @Field("TotalCouponCost")
    private BigDecimal totalCouponCost;

    /**
     * 总券补贴金额
     */
    @Field("TotalCouponSubsidy")
    private BigDecimal totalCouponSubsidy;

    /**
     * 备注信息
     */
    @Field("Remark")
    private String remark;

    /**
     * 结算单状态： SettlementStatusEnum
     * 0-草稿 1-已推送 2-已截止 3-已作废
     */
    @Field("Status")
    private Integer status;

    // Getter和Setter方法
    public String getSettlementNo() {
        return settlementNo;
    }

    public void setSettlementNo(String settlementNo) {
        this.settlementNo = settlementNo;
    }

    public String getSettlementName() {
        return settlementName;
    }

    public void setSettlementName(String settlementName) {
        this.settlementName = settlementName;
    }

    public LocalDateTime getQueryStartTime() {
        return queryStartTime;
    }

    public void setQueryStartTime(LocalDateTime queryStartTime) {
        this.queryStartTime = queryStartTime;
    }

    public LocalDateTime getQueryEndTime() {
        return queryEndTime;
    }

    public void setQueryEndTime(LocalDateTime queryEndTime) {
        this.queryEndTime = queryEndTime;
    }

    public LocalDateTime getConfirmDeadline() {
        return confirmDeadline;
    }

    public void setConfirmDeadline(LocalDateTime confirmDeadline) {
        this.confirmDeadline = confirmDeadline;
    }

    public List<String> getCouponTemplateNos() {
        return couponTemplateNos;
    }

    public void setCouponTemplateNos(List<String> couponTemplateNos) {
        this.couponTemplateNos = couponTemplateNos;
        this.couponTemplateCount = couponTemplateNos != null ? couponTemplateNos.size() : 0;
    }

    public Integer getMerchantCount() {
        return merchantCount;
    }

    public void setMerchantCount(Integer merchantCount) {
        this.merchantCount = merchantCount;
    }

    public Integer getCouponTemplateCount() {
        return couponTemplateCount;
    }

    public void setCouponTemplateCount(Integer couponTemplateCount) {
        this.couponTemplateCount = couponTemplateCount;
    }

    public Long getTotalVerificationCount() {
        return totalVerificationCount;
    }

    public void setTotalVerificationCount(Long totalVerificationCount) {
        this.totalVerificationCount = totalVerificationCount;
    }

    public BigDecimal getTotalCouponCost() {
        return totalCouponCost;
    }

    public void setTotalCouponCost(BigDecimal totalCouponCost) {
        this.totalCouponCost = totalCouponCost;
    }

    public BigDecimal getTotalCouponSubsidy() {
        return totalCouponSubsidy;
    }

    public void setTotalCouponSubsidy(BigDecimal totalCouponSubsidy) {
        this.totalCouponSubsidy = totalCouponSubsidy;
    }

    public String getRemark() {
        return remark;
    }

    public void setRemark(String remark) {
        this.remark = remark;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }
}