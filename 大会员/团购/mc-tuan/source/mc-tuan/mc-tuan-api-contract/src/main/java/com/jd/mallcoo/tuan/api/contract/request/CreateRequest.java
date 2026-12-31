package com.jd.mallcoo.tuan.api.contract.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.tuan.api.contract.base.AntiRepeatRequest;
import io.swagger.v3.oas.annotations.media.Schema;

import java.math.BigDecimal;

@Schema(description = "创建请求")
public class CreateRequest extends AntiRepeatRequest {

    @Schema(description = "购买数量")
    @JsonProperty("Count")
    private int count;

    @Schema(description = "团购编号")
    @JsonProperty("TuanId")
    private long tuanId;

    @Schema(description = "团购版本号")
    @JsonProperty("TuanVersion")
    private int tuanVersion;

    @Schema(description = "团购单价")
    @JsonProperty("TuanPrice")
    private BigDecimal tuanPrice;

    @Schema(description = "支付渠道")
    @JsonProperty("Channel")
    private int channel;

    @Schema(description = "数据来源")
    @JsonProperty("datasource")
    private int datasource;

    @Schema(description = "性能诊断标签")
    @JsonProperty("_diag")
    private boolean diag;

    @Schema(description = "是否启用https")
    @JsonProperty("SSL")
    private boolean ssl;

    @Schema(description = "图形验证码")
    @JsonProperty("Captch")
    private String captch;

    @Schema(description = "图形验证码标识")
    @JsonProperty("CaptchKey")
    private String captchKey;

    @Schema(description = "买家留言")
    @JsonProperty("BuyerMessage")
    private String buyerMessage;

    @Schema(description = "拼团Id")
    @JsonProperty("GroupId")
    private long groupId;

    @Schema(description = "是否使用积分")
    @JsonProperty("IsUseScroe")
    private boolean isUseScroe;

    @Schema(description = "是否拼单")
    @JsonProperty("IsGroupOrder")
    private boolean isGroupOrder;

    @Schema(description = "使用的积分")
    @JsonProperty("UsedScore")
    private long usedScore;

    @Schema(description = "积分抵扣金额")
    @JsonProperty("ScorePrice")
    private String scorePrice;

    @Schema(description = "付费会员等级Id")
    @JsonProperty("PaidMemberCardLevelId")
    private long paidMemberCardLevelId;

    @Schema(description = "会员卡等级Id")
    @JsonProperty("MemberCardLevelId")
    private long memberCardLevelId;

    @Schema(description = "是否支持分账")
    @JsonProperty("IsSupportShareProfit")
    private boolean isSupportShareProfit;

    public int getCount() {
        return count;
    }

    public void setCount(int count) {
        this.count = count;
    }

    public long getTuanId() {
        return tuanId;
    }

    public void setTuanId(long tuanId) {
        this.tuanId = tuanId;
    }

    public int getTuanVersion() {
        return tuanVersion;
    }

    public void setTuanVersion(int tuanVersion) {
        this.tuanVersion = tuanVersion;
    }

    public BigDecimal getTuanPrice() {
        return tuanPrice;
    }

    public void setTuanPrice(BigDecimal tuanPrice) {
        this.tuanPrice = tuanPrice;
    }

    public int getChannel() {
        return channel;
    }

    public void setChannel(int channel) {
        this.channel = channel;
    }

    public int getDatasource() {
        return datasource;
    }

    public void setDatasource(int datasource) {
        this.datasource = datasource;
    }

    public boolean getDiag() {
        return diag;
    }

    public void setDiag(boolean diag) {
        this.diag = diag;
    }

    public boolean getSsl() {
        return ssl;
    }

    public void setSsl(boolean ssl) {
        this.ssl = ssl;
    }

    public String getCaptch() {
        return captch;
    }

    public void setCaptch(String captch) {
        this.captch = captch;
    }

    public String getCaptchKey() {
        return captchKey;
    }

    public void setCaptchKey(String captchKey) {
        this.captchKey = captchKey;
    }

    public String getBuyerMessage() {
        return buyerMessage;
    }

    public void setBuyerMessage(String buyerMessage) {
        this.buyerMessage = buyerMessage;
    }

    public long getGroupId() {
        return groupId;
    }

    public void setGroupId(long groupId) {
        this.groupId = groupId;
    }

    public boolean getIsUseScroe() {
        return isUseScroe;
    }

    public void setIsUseScroe(boolean isUseScroe) {
        this.isUseScroe = isUseScroe;
    }

    public boolean getIsGroupOrder() {
        return isGroupOrder;
    }

    public void setIsGroupOrder(boolean isGroupOrder) {
        this.isGroupOrder = isGroupOrder;
    }

    public long getUsedScore() {
        return usedScore;
    }

    public void setUsedScore(long usedScore) {
        this.usedScore = usedScore;
    }

    public String getScorePrice() {
        return scorePrice;
    }

    public void setScorePrice(String scorePrice) {
        this.scorePrice = scorePrice;
    }

    public long getPaidMemberCardLevelId() {
        return paidMemberCardLevelId;
    }

    public void setPaidMemberCardLevelId(long paidMemberCardLevelId) {
        this.paidMemberCardLevelId = paidMemberCardLevelId;
    }

    public long getMemberCardLevelId() {
        return memberCardLevelId;
    }

    public void setMemberCardLevelId(long memberCardLevelId) {
        this.memberCardLevelId = memberCardLevelId;
    }

    public boolean getIsSupportShareProfit() {
        return isSupportShareProfit;
    }

    public void setIsSupportShareProfit(boolean isSupportShareProfit) {
        this.isSupportShareProfit = isSupportShareProfit;
    }
}
