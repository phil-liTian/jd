package com.jd.mallcoo.custom.contract.dto.njgh;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

/**
 * 南京光环来宾楼 - 门票核销响应（对外接口）
 * 成功/失败由 BizResult.bizCode 承载，消息由 BizResult.msg 承载
 *
 * @author liuxiaoqing45
 */
public class VerifyTicketResponse {

    /**
     * 订单号
     */
    @JsonProperty("OrderNo")
    @ApiModelProperty(value = "订单号")
    private String orderNo;

    /**
     * 核销时间（yyyy-MM-dd HH:mm:ss）
     */
    @JsonProperty("VerifyTime")
    @ApiModelProperty(value = "核销时间")
    private String verifyTime;

    public VerifyTicketResponse() {
    }

    public String getOrderNo() { return orderNo; }
    public void setOrderNo(String orderNo) { this.orderNo = orderNo; }

    public String getVerifyTime() { return verifyTime; }
    public void setVerifyTime(String verifyTime) { this.verifyTime = verifyTime; }
}