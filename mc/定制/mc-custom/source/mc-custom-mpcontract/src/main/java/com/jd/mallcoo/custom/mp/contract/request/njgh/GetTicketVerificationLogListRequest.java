package com.jd.mallcoo.custom.mp.contract.request.njgh;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;

/**
 * 南京光环来宾楼 - 门票核销记录列表查询请求（B端）
 *
 * @author liuxiaoqing45
 */
public class GetTicketVerificationLogListRequest extends BaseMallIDRequest {

    @JsonProperty("OrderNo")
    @ApiModelProperty(value = "预约编号/订单号（精确，可选）")
    private String orderNo;

    @JsonProperty("Result")
    @ApiModelProperty(value = "核销结果：1成功/0失败，可选")
    private Integer result;

    @JsonProperty("VerifyTimeStart")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    @ApiModelProperty(value = "核销时间起（yyyy-MM-dd HH:mm:ss，可选）")
    private LocalDateTime verifyTimeStart;

    @JsonProperty("VerifyTimeEnd")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    @ApiModelProperty(value = "核销时间止（yyyy-MM-dd HH:mm:ss，可选）")
    private LocalDateTime verifyTimeEnd;

    @JsonProperty("PageIndex")
    @ApiModelProperty(value = "页码，从1开始")
    private Integer pageIndex;

    @JsonProperty("PageSize")
    @ApiModelProperty(value = "每页条数")
    private Integer pageSize;

    public String getOrderNo() { return orderNo; }
    public void setOrderNo(String orderNo) { this.orderNo = orderNo; }
    public Integer getResult() { return result; }
    public void setResult(Integer result) { this.result = result; }
    public LocalDateTime getVerifyTimeStart() { return verifyTimeStart; }
    public void setVerifyTimeStart(LocalDateTime verifyTimeStart) { this.verifyTimeStart = verifyTimeStart; }
    public LocalDateTime getVerifyTimeEnd() { return verifyTimeEnd; }
    public void setVerifyTimeEnd(LocalDateTime verifyTimeEnd) { this.verifyTimeEnd = verifyTimeEnd; }
    public Integer getPageIndex() { return pageIndex; }
    public void setPageIndex(Integer pageIndex) { this.pageIndex = pageIndex; }
    public Integer getPageSize() { return pageSize; }
    public void setPageSize(Integer pageSize) { this.pageSize = pageSize; }
}