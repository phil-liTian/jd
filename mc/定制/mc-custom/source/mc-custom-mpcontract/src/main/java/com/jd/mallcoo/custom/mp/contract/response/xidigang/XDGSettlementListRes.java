package com.jd.mallcoo.custom.mp.contract.response.xidigang;

import com.alibaba.excel.annotation.ExcelProperty;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.List;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.custom.mp.contract.base.BaseDto;

/**
 * 熙地港结算单列表响应
 * 
 * @author mallcoo
 * @date 2025-09-25
 */
@ApiModel("熙地港结算单列表响应")
public class XDGSettlementListRes extends BaseDto {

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

    @ApiModelProperty("结算单状态：0-草稿 1-已推送 2-已截止 3-已作废")
    private Integer status;

    @ApiModelProperty("状态名称")
    private String statusName;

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

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public String getStatusName() {
        return statusName;
    }

    public void setStatusName(String statusName) {
        this.statusName = statusName;
    }

}