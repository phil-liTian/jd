package com.jd.mallcoo.mp.common.client.coupon.dto.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;
import lombok.experimental.Accessors;

import java.util.ArrayList;
import java.util.List;

/**
 * 批量投放优惠券请求
 * 对应 C#: PutIn.PutInCouponsParam
 */
@Data
@Accessors(chain = true)
public class PutInCouponBatchRequest {

    /**
     * 集团ID【集团业务必填，否则请勿传入】
     */
    @JsonProperty("GroupID")
    private Long groupID;

    /**
     * 商场ID【商场业务必填，集团业务请勿传入】
     */
    @JsonProperty("MallID")
    private Long mallID;

    /**
     * 商户ID【商户业务必填，其它业务请勿传入】
     */
    @JsonProperty("ShopID")
    private Long shopID;

    /**
     * 操作人ID【必填】
     */
    @JsonProperty("UserID")
    private Long userID;

    /**
     * 操作人姓名【必填】
     */
    @JsonProperty("UserName")
    private String userName;

    /**
     * 新增的卡券投放【新增必填】
     */
    @JsonProperty("AddPutInCoupon")
    private List<PutInCouponItem> addPutInCoupon;

    /**
     * 修改的卡券投放信息【修改必填】
     */
    @JsonProperty("UpdatePutInCoupon")
    private List<PutInCouponItem> updatePutInCoupon;

    /**
     * 删除的卡券投放信息，回收此投放的库存，并且将库存状态置为删除【删除必填】
     */
    @JsonProperty("DeletePutInCoupon")
    private List<PutInCouponItem> deletePutInCoupon;

    /**
     * 默认构造函数
     */
    public PutInCouponBatchRequest() {
        this.addPutInCoupon = new ArrayList<>();
        this.updatePutInCoupon = new ArrayList<>();
        this.deletePutInCoupon = new ArrayList<>();
    }

    /**
     * 投放优惠券项
     */
    @Data
    @Accessors(chain = true)
    public static class PutInCouponItem {

        /**
         * 投放ID【新增不填】【修改、删除必填】
         */
        @JsonProperty("ID")
        private Long id;

        /**
         * 卡券模板ID【新增必填】【修改、删除不填】
         */
        @JsonProperty("CardVoucherRuleID")
        private Long cardVoucherRuleID;

        /**
         * 卡券类型
         */
        @JsonProperty("Type")
        private Integer type;

        /**
         * 投放渠道ID
         */
        @JsonProperty("PutInChannelID")
        private Long putInChannelID;

        /**
         * 新增时传投放库存，修改的时候传修改库存量（+为加，-为减），删除的时候不需要传入
         */
        @JsonProperty("StoreCount")
        private Integer storeCount;

        /**
         * 每人最多领取数量（输入数字正整数）
         */
        @JsonProperty("EPMaxGet")
        private Integer epMaxGet;

        /**
         * 是否开启每人无限领取
         */
        @JsonProperty("IsEPMaxGetInfinite")
        private Boolean isEPMaxGetInfinite;

        /**
         * 每日最多领取数量（输入数字正整数）
         */
        @JsonProperty("EDMaxGet")
        private Integer edMaxGet;

        /**
         * 是否开启每日无限领取
         */
        @JsonProperty("IsEDMaxGetInfinite")
        private Boolean isEDMaxGetInfinite;

        /**
         * 每人每日最多领取数量（输入数字正整数）
         */
        @JsonProperty("EPEDMaxGet")
        private Integer epedMaxGet;

        /**
         * 是否开启每人每日无限领取
         */
        @JsonProperty("IsEPEDMaxGetInfinite")
        private Boolean isEPEDMaxGetInfinite;

        /**
         * 第三方ID【各个子系统唯一ID】
         */
        @JsonProperty("ThirdPartyID")
        private Object thirdPartyID;

        /**
         * 第三方名称
         */
        @JsonProperty("ThirdPartyName")
        private String thirdPartyName;

        /**
         * 第三方ID子项ID(比如优惠的奖励计划ID)
         */
        @JsonProperty("ThirdPartyItemID")
        private Object thirdPartyItemID;

        /**
         * 默认构造函数
         */
        public PutInCouponItem() {
            this.isEDMaxGetInfinite = false;
            this.isEPMaxGetInfinite = false;
        }
    }
}
