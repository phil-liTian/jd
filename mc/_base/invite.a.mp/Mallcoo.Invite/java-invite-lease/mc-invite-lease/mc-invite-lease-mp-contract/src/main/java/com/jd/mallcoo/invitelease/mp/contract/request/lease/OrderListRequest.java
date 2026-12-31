package com.jd.mallcoo.invitelease.mp.contract.request.lease;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonIgnore;
import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.invitelease.mp.contract.base.BaseMallIdRequest;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import lombok.EqualsAndHashCode;

import java.time.LocalDateTime;

 /**
  * 订单列表请求
  */
@Data
@EqualsAndHashCode(callSuper = true)
@Schema(description = "订单列表请求")
public class OrderListRequest extends BaseMallIdRequest {

    /**
     * 页码
     */
    @JsonProperty("pageIndex")
    @Schema(description = "页码")
    private Integer pageIndex;

    /**
     * 页大小
     */
    @JsonProperty("pageSize")
    @Schema(description = "页大小")
    private Integer pageSize;

    /**
     * 租借时间开始
     */
    @JsonProperty("leaseTimeStart")
    @Schema(description = "租借时间开始")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    private LocalDateTime leaseTimeStart;

    /**
     * 租借时间结束
     */
    @JsonProperty("leaseTimeEnd")
    @Schema(description = "租借时间结束")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    private LocalDateTime leaseTimeEnd;

    /**
     * 支付时间开始
     */
    @JsonProperty("payTimeStart")
    @Schema(description = "支付时间开始")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    private LocalDateTime payTimeStart;

    /**
     * 支付时间结束
     */
    @JsonProperty("payTimeEnd")
    @Schema(description = "支付时间结束")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    private LocalDateTime payTimeEnd;

    /**
     * 归还时间开始
     */
    @JsonProperty("remandTimeStart")
    @Schema(description = "归还时间开始")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    private LocalDateTime remandTimeStart;

    /**
     * 归还时间结束
     */
    @JsonProperty("remandTimeEnd")
    @Schema(description = "归还时间结束")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    private LocalDateTime remandTimeEnd;

    /**
     * 预约时间开始
     */
    @JsonProperty("reservationTimeStart")
    @Schema(description = "预约时间开始")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    private LocalDateTime reservationTimeStart;

    /**
     * 预约时间结束
     */
    @JsonProperty("reservationTimeEnd")
    @Schema(description = "预约时间结束")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    private LocalDateTime reservationTimeEnd;

    /**
     * 状态
     */
    @JsonProperty("status")
    @Schema(description = "状态")
    private Integer status;

    /**
     * 会员卡号
     */
    @JsonProperty("cardNo")
    @Schema(description = "会员卡号")
    private String cardNo;

    /**
     * 用户姓名
     */
    @JsonProperty("lName")
    @Schema(description = "用户姓名")
    private String lName;

    /**
     * 手机号
     */
    @JsonProperty("mobile")
    @Schema(description = "手机号")
    private String mobile;

    /**
     * 订单号
     */
    @JsonProperty("orderNo")
    @Schema(description = "订单号")
    private String orderNo;

    /**
     * 支付类型
     */
    @JsonProperty("payType")
    @Schema(description = "支付类型")
    private Integer payType;

    /**
     * 领取地址
     */
    @JsonProperty("receivekAddress")
    @Schema(description = "领取地址")
    private String receivekAddress;

    @JsonIgnore
    private String receiveAddress;

    /**
     * receivekAddress 别名 setter，用于 GET 请求 Query 参数绑定
     */
    public void setReceivekAddress(String receivekAddress) {
        this.receivekAddress = receivekAddress;
        this.receiveAddress = receivekAddress;
    }

    /**
     * 归还地址
     */
    @JsonProperty("remandAddress")
    @Schema(description = "归还地址")
    private String remandAddress;
}