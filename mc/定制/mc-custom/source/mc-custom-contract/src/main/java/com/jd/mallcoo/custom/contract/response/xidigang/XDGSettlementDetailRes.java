package com.jd.mallcoo.custom.contract.response.xidigang;

import com.fasterxml.jackson.annotation.JsonFormat;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 熙地港结算单详情页
 * 
 * @author mallcoo
 * @date 2025-09-25
 */
@ApiModel("熙地港结算单详情响应")
public class XDGSettlementDetailRes {

    @ApiModelProperty("结算单编号")
    private String settlementNo;

    @ApiModelProperty("结算单名称")
    private String settlementName;

    @ApiModelProperty("确认状态：1-待确认 2-已确认 3-已作废 4-已完成")
    private Integer status;

    @ApiModelProperty("商户备注")
    private String merchantRemark;

    @ApiModelProperty("结算单确认截止时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime confirmDeadline;

    @ApiModelProperty("结算单券核销记录")
    private List<XDGCouponRecordDetailRes> couponRecordDetailList;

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

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public String getMerchantRemark() {
        return merchantRemark;
    }

    public void setMerchantRemark(String merchantRemark) {
        this.merchantRemark = merchantRemark;
    }


    public LocalDateTime getConfirmDeadline() {
        return confirmDeadline;
    }

    public void setConfirmDeadline(LocalDateTime confirmDeadline) {
        this.confirmDeadline = confirmDeadline;
    }

    public List<XDGCouponRecordDetailRes> getCouponRecordDetailList() {
        return couponRecordDetailList;
    }

    public void setCouponRecordDetailList(List<XDGCouponRecordDetailRes> couponRecordDetailList) {
        this.couponRecordDetailList = couponRecordDetailList;
    }
}