package com.jd.mallcoo.custom.mp.contract.request.xtd.greenintegral;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BasePageRequest;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;

public class GreenIntegralChangeRecordRequest extends BasePageRequest {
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
    /**
     * 状态
     * -2:回滚
     * -1：领取失败
     * 0:待领取
     * 1：用户领取成功
     * 2：自动礼品成功
     * 3:扣减成功
     */
    @JsonProperty(value = "Status")
    private Integer status;
    /**
     * 积分类型
     * 1：消费绿心，
     * 2：iTiandi积分兑换，
     * 3:公益捐赠
     *
     */
    @JsonProperty(value = "Type")
    private Integer type;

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

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public Integer getType() {
        return type;
    }

    public void setType(Integer type) {
        this.type = type;
    }
}
