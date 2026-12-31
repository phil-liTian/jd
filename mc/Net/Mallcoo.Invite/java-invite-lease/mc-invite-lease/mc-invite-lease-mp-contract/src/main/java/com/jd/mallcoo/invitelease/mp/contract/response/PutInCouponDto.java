package com.jd.mallcoo.invitelease.mp.contract.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.invitelease.mp.contract.base.BaseDTO;
import io.swagger.v3.oas.annotations.media.Schema;

/**
 * 投放券DTO
 * @author mallcoo
 */
@Schema(description = "投放券DTO")
public class PutInCouponDto extends BaseDTO {

    @Schema(description = "券投放ID")
    @JsonProperty("PutID")
    private Long putId;

    @Schema(description = "券编码")
    @JsonProperty("RuleID")
    private Long ruleId;

    @Schema(description = "券名称")
    @JsonProperty("Name")
    private String name;

    @Schema(description = "库存")
    @JsonProperty("StoreCount")
    private Integer storeCount;

    @Schema(description = "可用")
    @JsonProperty("StoreOverCount")
    private Integer storeOverCount;

    @Schema(description = "投放量")
    @JsonProperty("PutInCount")
    private Integer putInCount;

    @Schema(description = "修改的投放量")
    @JsonProperty("UpdatePutInCount")
    private Integer updatePutInCount;

    @Schema(description = "剩余量")
    @JsonProperty("RemainCount")
    private Integer remainCount;

    @Schema(description = "发放方")
    @JsonProperty("MallOrShopName")
    private String mallOrShopName;

    @Schema(description = "是否支持口令验证")
    @JsonProperty("IsPwdForVerify")
    private Boolean isPwdForVerify;

    @Schema(description = "派发数量")
    @JsonProperty("RewardCount")
    private Integer rewardCount;

    @Schema(description = "有效期")
    @JsonProperty("YXQ")
    private String yxq;

    @Schema(description = "第三方项目ID")
    @JsonProperty("ThirdPartyItemID")
    private Integer thirdPartyItemId;

    public Long getPutId() {
        return putId;
    }

    public void setPutId(Long putId) {
        this.putId = putId;
    }

    public Long getRuleId() {
        return ruleId;
    }

    public void setRuleId(Long ruleId) {
        this.ruleId = ruleId;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public Integer getStoreCount() {
        return storeCount;
    }

    public void setStoreCount(Integer storeCount) {
        this.storeCount = storeCount;
    }

    public Integer getStoreOverCount() {
        return storeOverCount;
    }

    public void setStoreOverCount(Integer storeOverCount) {
        this.storeOverCount = storeOverCount;
    }

    public Integer getPutInCount() {
        return putInCount;
    }

    public void setPutInCount(Integer putInCount) {
        this.putInCount = putInCount;
    }

    public Integer getUpdatePutInCount() {
        return updatePutInCount;
    }

    public void setUpdatePutInCount(Integer updatePutInCount) {
        this.updatePutInCount = updatePutInCount;
    }

    public Integer getRemainCount() {
        return remainCount;
    }

    public void setRemainCount(Integer remainCount) {
        this.remainCount = remainCount;
    }

    public String getMallOrShopName() {
        return mallOrShopName;
    }

    public void setMallOrShopName(String mallOrShopName) {
        this.mallOrShopName = mallOrShopName;
    }

    public Boolean getIsPwdForVerify() {
        return isPwdForVerify;
    }

    public void setIsPwdForVerify(Boolean isPwdForVerify) {
        this.isPwdForVerify = isPwdForVerify;
    }

    public Integer getRewardCount() {
        return rewardCount;
    }

    public void setRewardCount(Integer rewardCount) {
        this.rewardCount = rewardCount;
    }

    public String getYxq() {
        return yxq;
    }

    public void setYxq(String yxq) {
        this.yxq = yxq;
    }

    public Integer getThirdPartyItemId() {
        return thirdPartyItemId;
    }

    public void setThirdPartyItemId(Integer thirdPartyItemId) {
        this.thirdPartyItemId = thirdPartyItemId;
    }
}