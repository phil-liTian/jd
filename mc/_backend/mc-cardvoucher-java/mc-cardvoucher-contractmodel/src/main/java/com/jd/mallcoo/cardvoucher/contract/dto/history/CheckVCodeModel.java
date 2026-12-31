package com.jd.mallcoo.cardvoucher.contract.dto.history;

import com.jd.mallcoo.cardvoucher.contract.entity.MallCommercialType;
import com.jd.mallcoo.cardvoucher.contract.entity.Shop;
import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.io.Serializable;
import java.util.List;

/**
 * 校验VCode返回结果
 */
@Data
@Schema(description = "校验VCode返回结果")
public class CheckVCodeModel implements Serializable {

    private static final long serialVersionUID = 1L;

    /**
     * 卡券信息实体
     */
    @JsonProperty("CouponInfo")
    @Schema(description = "卡券信息实体")
    private CouponInfoModel couponInfo;

    /**
     * 商户相关信息
     */
    @JsonProperty("ShopInfo")
    @Schema(description = "商户相关信息")
    private ShopInfoWrapper shopInfo;

    /**
     * 构造函数
     */
    public CheckVCodeModel() {
        this.couponInfo = new CouponInfoModel();
        this.shopInfo = new ShopInfoWrapper();
    }

    /**
     * 商户信息包装类（替代C# Tuple）
     * item1:商户信息列表
     * item2:业态信息列表
     * item3:是否开启口令验证
     */
    @Data
    @Schema(description = "商户信息包装类")
    public static class ShopInfoWrapper implements Serializable {

        private static final long serialVersionUID = 1L;

        /**
         * 商户信息列表
         */
        @JsonProperty("ShopList")
        @Schema(description = "商户信息列表")
        private List<Shop> shopList;

        /**
         * 业态信息列表
         */
        @JsonProperty("CommercialTypeList")
        @Schema(description = "业态信息列表")
        private List<MallCommercialType> commercialTypeList;

        /**
         * 是否开启口令验证
         */
        @JsonProperty("HasPasswordVerify")
        @Schema(description = "是否开启口令验证")
        private Boolean hasPasswordVerify;

        public ShopInfoWrapper() {
        }

        public ShopInfoWrapper(List<Shop> shopList, List<MallCommercialType> commercialTypeList, Boolean hasPasswordVerify) {
            this.shopList = shopList;
            this.commercialTypeList = commercialTypeList;
            this.hasPasswordVerify = hasPasswordVerify;
        }
    }
}
