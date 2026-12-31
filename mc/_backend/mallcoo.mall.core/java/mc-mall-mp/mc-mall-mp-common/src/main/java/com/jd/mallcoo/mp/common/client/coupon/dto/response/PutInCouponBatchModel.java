package com.jd.mallcoo.mp.common.client.coupon.dto.response;

import com.fasterxml.jackson.annotation.JsonIgnoreProperties;
import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;
import lombok.experimental.Accessors;

import java.util.HashMap;
import java.util.Map;

/**
 * 批量投放优惠券响应模型
 * 对应 C#: PutIn.PutInCouponBatchResult
 */
@Data
@Accessors(chain = true)
@JsonIgnoreProperties(ignoreUnknown = true)
public class PutInCouponBatchModel {

    /**
     * 单个券的操作结果,只有在操作成功的时候有值，key为ThirdPartyID+ThirdPartyItemID
     */
    @JsonProperty("ItemResult")
    private Map<String, PutInEntity> itemResult;

    /**
     * 失败的key，只有在失败的时候有值，表示失败的，ThirdPartyID+ThirdPartyItemID
     */
    @JsonProperty("FailKey")
    private String failKey;

    /**
     * 默认构造函数
     */
    public PutInCouponBatchModel() {
        this.itemResult = new HashMap<>();
    }

    /**
     * 投放实体
     */
    @Data
    @Accessors(chain = true)
    @JsonIgnoreProperties(ignoreUnknown = true)
    public static class PutInEntity {

        /**
         * 卡券ID
         */
        @JsonProperty("CardVoucherRuleID")
        private Long cardVoucherRuleID;

        /**
         * 投放ID
         */
        @JsonProperty("PutInID")
        private Long putInID;

        /**
         * 券平台类别
         */
        @JsonProperty("PlatformType")
        private Integer platformType;
    }
}
