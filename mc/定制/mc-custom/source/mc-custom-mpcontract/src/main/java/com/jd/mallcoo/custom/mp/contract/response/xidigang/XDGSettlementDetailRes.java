package com.jd.mallcoo.custom.mp.contract.response.xidigang;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.custom.mp.contract.base.BaseDto;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.List;

/**
 * 熙地港结算单详情页
 * 
 * @author mallcoo
 * @date 2025-09-25
 */
@ApiModel("熙地港结算单列表响应")
public class XDGSettlementDetailRes extends BaseDto {

    @ApiModelProperty("结算单编号")
    private String settlementNo;

    @ApiModelProperty("结算单名称")
    private String settlementName;

    @ApiModelProperty("券核销查询开始时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime queryStartTime;

    @ApiModelProperty("券核销查询结束时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime queryEndTime;

    @ApiModelProperty("结算单确认截止时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime confirmDeadline;

    @ApiModelProperty("需要结算的券模板编号列表")
    private List<String> couponTemplateNos;

    @ApiModelProperty("券模板数量")
    private Integer couponTemplateCount;

    @ApiModelProperty("参与结算的商户数量")
    private Integer merchantCount;

    @ApiModelProperty("总核销数量")
    private Long totalVerificationCount;

    @ApiModelProperty("总券成本金额")
    private BigDecimal totalCouponCost;

    @ApiModelProperty("总券补贴金额")
    private BigDecimal totalCouponSubsidy;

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
    }

    public Integer getCouponTemplateCount() {
        return couponTemplateCount;
    }

    public void setCouponTemplateCount(Integer couponTemplateCount) {
        this.couponTemplateCount = couponTemplateCount;
    }

    public Integer getMerchantCount() {
        return merchantCount;
    }

    public void setMerchantCount(Integer merchantCount) {
        this.merchantCount = merchantCount;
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

}