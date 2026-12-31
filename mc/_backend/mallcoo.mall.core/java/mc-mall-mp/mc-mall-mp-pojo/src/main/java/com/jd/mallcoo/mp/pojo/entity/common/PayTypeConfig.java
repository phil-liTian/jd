package com.jd.mallcoo.mp.pojo.entity.common;

import lombok.Data;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.io.Serializable;
import java.util.List;

/**
 * 商场、商户支付方式配置表
 *
 * @author mallcoo
 */
@Data
@Document(collection = "PayTypeConfig")
public class PayTypeConfig implements Serializable {

    private static final long serialVersionUID = 1L;

    /**
     * ID
     */
    @Id
    private String id;

    /**
     * 配置类型,1|商场，2|商家
     */
    @Field("ConfigType")
    private Integer configType;

    /**
     * 商场ID
     */
    @Field("MallID")
    private Long mallID;

    /**
     * 商户ID
     */
    @Field("ShopID")
    private Long shopID;

    /**
     * 商场名称
     */
    @Field("MallName")
    private String mallName;

    /**
     * 商家名称
     */
    @Field("ShopName")
    private String shopName;

    /**
     * 支付对象列表
     */
    @Field("PayTargetPayTypeList")
    private List<PayTargetPayType> payTargetPayTypeList;

    /**
     * 支付对象支付方式
     */
    @Data
    public static class PayTargetPayType implements Serializable {
        private static final long serialVersionUID = 1L;

        /**
         * 支付对象
         */
        @Field("PayTarget")
        private Integer payTarget;

        /**
         * app支付方式列表
         */
        @Field("AppPayTypeList")
        private List<Integer> appPayTypeList;

        /**
         * Web支付方式列表
         */
        @Field("WebPayTypeList")
        private List<Integer> webPayTypeList;
    }
}
