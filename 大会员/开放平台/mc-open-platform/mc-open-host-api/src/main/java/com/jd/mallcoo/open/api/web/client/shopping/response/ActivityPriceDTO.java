package com.jd.mallcoo.open.api.web.client.shopping.response;

import lombok.Data;

import java.math.BigDecimal;
import java.util.List;

/**
 * 商品活动价格DTO (API返回)
 */
@Data
public class ActivityPriceDTO {
    /**
     * 商品ID
     */
    private Long productId;

    /**
     * 价格列表
     */
    private List<PriceDTO> priceList;

    /**
     * 参与的活动类型列表
     */
    private List<PromotionTypeDTO> joinTypeList;

    /**
     * 价格DTO
     */
    @Data
    public static class PriceDTO {
        /**
         * 活动类型
         */
        private Integer type;

        /**
         * 属性值ID列表
         */
        private String propertyValueIds;

        /**
         * 需支付金额
         */
        private BigDecimal price;

        /**
         * 需支付积分
         */
        private BigDecimal bonus;

        /**
         * 活动销售价
         */
        private BigDecimal sumPrice;

        /**
         * 原销售价
         */
        private BigDecimal orlSumPrice;
    }

    /**
     * 促销类型DTO
     */
    @Data
    public static class PromotionTypeDTO {
        /**
         * 促销类型
         */
        private Integer promotionType;
    }
}