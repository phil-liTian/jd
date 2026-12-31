package com.jd.mallcoo.custom.mp.contract.request.xtd.greenintegral;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.mp.contract.base.BasePageRequest;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;

public class UserConsumeRecordRequest extends BasePageRequest {
    /**
     * 会员卡号
     */
    @JsonProperty(value = "CardNo")
    private String cardNo;
    /**
     * 手机号
     */
    @JsonProperty(value = "Mobile")
    private String mobile;
    /**
     * 商户名称
     */
    @JsonProperty(value = "ShopName")
    private String shopName;
    /**
     * 交易流水号
     */
    @JsonProperty(value = "TradeSerialNo")
    private String tradeSerialNo;

    /**
     * 状态
     * -1：领取失败
     * 0:待领取
     * 1：用户领取成功
     * 2：自动礼品成功
     */
    @JsonProperty(value = "Status")
    private Integer status;
    /**
     * 捐赠时间
     */
    @ApiModelProperty(value = "起始操作时间",name ="createTimeEnd" )
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    @JsonProperty("CreateTimeStart")
    private LocalDateTime createTimeStart;

    /**
     * 捐赠时间
     */
    @ApiModelProperty(value = "截止操作时间",name ="createTimeEnd" )
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    @JsonProperty("CreateTimeEnd")
    private LocalDateTime createTimeEnd;

    public LocalDateTime getCreateTimeStart() {
        return createTimeStart;
    }

    public void setCreateTimeStart(LocalDateTime createTimeStart) {
        this.createTimeStart = createTimeStart;
    }

    public LocalDateTime getCreateTimeEnd() {
        return createTimeEnd;
    }

    public void setCreateTimeEnd(LocalDateTime createTimeEnd) {
        this.createTimeEnd = createTimeEnd;
    }

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public String getShopName() {
        return shopName;
    }

    public void setShopName(String shopName) {
        this.shopName = shopName;
    }

    public String getTradeSerialNo() {
        return tradeSerialNo;
    }

    public void setTradeSerialNo(String tradeSerialNo) {
        this.tradeSerialNo = tradeSerialNo;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }
}
