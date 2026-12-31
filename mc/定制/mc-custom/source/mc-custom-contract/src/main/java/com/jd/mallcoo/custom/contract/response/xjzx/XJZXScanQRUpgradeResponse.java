package com.jd.mallcoo.custom.contract.response.xjzx;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

/**
 * 新嘉中心 - C 端扫码升级会员等级响应
 */
public class XJZXScanQRUpgradeResponse {

    /**
     * 业务结果状态：
     * 1 = 升级成功
     * 2 = 已记录，未调整（活动卡级 ≤ 用户卡级）
     * 3 = 待升级（用户未开卡成功，已标记二维码使用）
     */
    @ApiModelProperty("业务结果：1升级成功 / 2已记录未调整 / 3待升级")
    @JsonProperty("ResultType")
    private int resultType;

    /**
     * 文案
     */
    @ApiModelProperty("提示文案")
    @JsonProperty("Message")
    private String message;

    /**
     * 活动名称
     */
    @ApiModelProperty("活动名称")
    @JsonProperty("ActivityName")
    private String activityName;

    /**
     * 升级前卡等级名称
     */
    @ApiModelProperty("升级前卡等级名称")
    @JsonProperty("CardTypeNameBefore")
    private String cardTypeNameBefore;

    /**
     * 升级后卡等级名称
     */
    @ApiModelProperty("升级后卡等级名称")
    @JsonProperty("CardTypeNameAfter")
    private String cardTypeNameAfter;

    /**
     * 赠送积分值（活动配置的积分值；为 null 或 0 表示活动未配置赠送）
     */
    @ApiModelProperty("赠送积分值")
    @JsonProperty("PointValue")
    private Integer pointValue;

    /**
     * 加积分状态：-1=不加积分 0=待加积分，1=已加积分，2=加积分失败
     */
    @ApiModelProperty("加积分状态:-1=不加积分,0=待加积分,1=已加积分,2=加积分失败")
    @JsonProperty("PointStatus")
    private Integer pointStatus;

    public XJZXScanQRUpgradeResponse() {
    }

    public XJZXScanQRUpgradeResponse(int resultType, String message) {
        this.resultType = resultType;
        this.message = message;
    }

    public int getResultType() {
        return resultType;
    }

    public void setResultType(int resultType) {
        this.resultType = resultType;
    }

    public String getMessage() {
        return message;
    }

    public void setMessage(String message) {
        this.message = message;
    }

    public String getActivityName() {
        return activityName;
    }

    public void setActivityName(String activityName) {
        this.activityName = activityName;
    }

    public String getCardTypeNameBefore() {
        return cardTypeNameBefore;
    }

    public void setCardTypeNameBefore(String cardTypeNameBefore) {
        this.cardTypeNameBefore = cardTypeNameBefore;
    }

    public String getCardTypeNameAfter() {
        return cardTypeNameAfter;
    }

    public void setCardTypeNameAfter(String cardTypeNameAfter) {
        this.cardTypeNameAfter = cardTypeNameAfter;
    }

    public Integer getPointValue() {
        return pointValue;
    }

    public void setPointValue(Integer pointValue) {
        this.pointValue = pointValue;
    }

    public Integer getPointStatus() {
        return pointStatus;
    }

    public void setPointStatus(Integer pointStatus) {
        this.pointStatus = pointStatus;
    }
}