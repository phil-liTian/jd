package com.jd.mallcoo.custom.mp.contract.response.xidigang;

import com.alibaba.excel.annotation.ExcelIgnore;
import com.alibaba.excel.annotation.ExcelProperty;
import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.custom.common.utils.DateTimeUtil;
import com.jd.mallcoo.custom.mp.contract.base.BaseDto;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.math.BigDecimal;
import java.time.LocalDateTime;

/**
 * 熙地港券核销记录详情响应
 * 
 * @author mallcoo
 * @date 2025-09-25
 */
@ApiModel("熙地港券核销记录详情响应")
public class XDGCouponRecordDetailRes extends BaseDto {

    @ApiModelProperty("结算单ID")
    @ExcelIgnore
    private Long settlementId;

    @ApiModelProperty("结算单编号")
    @ExcelProperty("结算单编号")
    private String settlementNo;

    @ApiModelProperty("商户ID")
    @ExcelProperty("商户ID")
    private Long shopId;

    @ApiModelProperty("商户名称")
    @ExcelProperty("商户名称")
    private String shopName;

    @ApiModelProperty("券模板编号")
    @ExcelProperty("券模板编号")
    private String couponTemplateNo;

    @ApiModelProperty("券名称")
    @ExcelProperty("券名称")
    private String couponName;

    @ApiModelProperty("核销数量")
    @ExcelProperty("核销数量")
    private Long verificationCount;

    @ApiModelProperty("券成本总金额")
    @ExcelProperty("券成本总金额")
    private BigDecimal couponCostSum;

    @ApiModelProperty("券补贴总金额")
    @ExcelProperty("券补贴总金额")
    private BigDecimal couponSubsidySum;

    @ApiModelProperty("确认状态：0: 待确认 1: 已确认 2：已截止 3: 已作废")
    @ExcelIgnore
    private Integer status;
    @ApiModelProperty("确认状态")
    @ExcelProperty("确认状态")
    private String statusName;

    @ApiModelProperty("商户确认时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    @ExcelIgnore
    private LocalDateTime confirmTime;

    @ExcelProperty("商户确认时间")
    private String confirmTimeStr;

    @ApiModelProperty("商户确认人ID")
    @ExcelProperty("商户确认人ID")
    private Long confirmId;

    @ApiModelProperty("商户确认人姓名")
    @ExcelProperty("商户确认人姓名")
    private String confirmName;

    @ApiModelProperty("商户备注")
    @ExcelProperty("商户备注")
    private String merchantRemark;

    @ApiModelProperty("数据来源标识")
    @ExcelIgnore
    private String dataSource;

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
        String statusStr = "";
        if(status != null){
            switch (status){
                case 0:
                    statusStr = "待确认";
                    break;
                case 1:
                    statusStr = "已确认";
                    break;
                case 2:
                    statusStr = "已截止";
                    break;
                case 3:
                    statusStr = "已作废";
                    break;
                default:
                    break;
            }
        }
        this.statusName = statusStr;
        this.status = status;
    }

    public String getStatusName() {
        return statusName;
    }

    public void setStatusName(String statusName) {
        this.statusName = statusName;
    }

    public LocalDateTime getConfirmTime() {
        return confirmTime;
    }

    public void setConfirmTime(LocalDateTime confirmTime) {
        if(confirmTime != null){
            this.confirmTimeStr = DateTimeUtil.getLocalDateTimeToStr(confirmTime,"");
        }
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

    public String getConfirmTimeStr() {
        return confirmTimeStr;
    }

    public void setConfirmTimeStr(String confirmTimeStr) {
        this.confirmTimeStr = confirmTimeStr;
    }
}