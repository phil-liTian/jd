package com.jd.mallcoo.custom.mpcore.client.custom.dto.customv3.xtd;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author liuxiaoqing45
 * @date 2023-08-23
 */
public class ModifyGreenIntegralRequest {
    /**
     * 手机号
     */
    @JsonProperty("UserId")
    @ApiModelProperty(value = "用户Id",name = "用户Id")
    private Long userId;
    /**
     * 手机号
     */
    @JsonProperty("Mobile")
    @ApiModelProperty(value = "手机号",name = "Mobile")
    private String mobile;
    /**
     * 会员卡号
     */
    @JsonProperty("CardNo")
    @ApiModelProperty(value = "会员卡号", name = "CardNo")
    private String cardNo;
    /**
     * 变更的积分(正数表示增加，负数表示减少)
     */
    @JsonProperty("Integral")
    @ApiModelProperty(value = "变更的积分",name = "Integral")
    private  long integral;
    /**
     * 唯一标识
     */
    @JsonProperty("RefId")
    @ApiModelProperty(value = "唯一标识",name = "RefId")
    private  String refId;
    /**
     * 操作原因
     */
    @JsonProperty("Reason")
    @ApiModelProperty(value = "操作原因",name = "Reason")
    private  String reason;
    /**
     * 唯一标识的前缀
     */
    @JsonProperty("RefPrefix")
    @ApiModelProperty(value = "唯一标识的前缀",name = "RefPrefix")
    private String refPrefix;
    /**
     * 类型
     */
    @JsonProperty("Type")
    @ApiModelProperty(value = "类型",name = "Type")
    private int type;
    /**
     * 操作人ID
     * 人工调整才需要传
     */
    @JsonProperty(value = "OperatorID")
    @ApiModelProperty(value = "操作人ID",name = "OperatorID")
    private Long operatorID ;
    /**
     * 操作人名称
     * 人工调整才需要传
     */
    @JsonProperty(value = "OperatorName")
    @ApiModelProperty(value = "操作人名称",name = "OperatorName")
    private String operatorName;
    /**
     * 商场ID
     */
    @ApiModelProperty(value = "商场ID")
    @JsonProperty("MallID")
    private long mallID ;

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }

    public long getIntegral() {
        return integral;
    }

    public void setIntegral(long integral) {
        this.integral = integral;
    }

    public String getRefId() {
        return refId;
    }

    public void setRefId(String refId) {
        this.refId = refId;
    }

    public String getReason() {
        return reason;
    }

    public void setReason(String reason) {
        this.reason = reason;
    }

    public String getRefPrefix() {
        return refPrefix;
    }

    public void setRefPrefix(String refPrefix) {
        this.refPrefix = refPrefix;
    }

    public int getType() {
        return type;
    }

    public void setType(int type) {
        this.type = type;
    }

    public Long getOperatorID() {
        return operatorID;
    }

    public void setOperatorID(Long operatorID) {
        this.operatorID = operatorID;
    }

    public String getOperatorName() {
        return operatorName;
    }

    public void setOperatorName(String operatorName) {
        this.operatorName = operatorName;
    }

    public long getMallID() {
        return mallID;
    }

    public void setMallID(long mallID) {
        this.mallID = mallID;
    }
}
