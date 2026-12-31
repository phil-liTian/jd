package com.jd.mallcoo.custom.contract.dto.shopexcitation;

import java.util.List;


public class PostSaleToMQTaskModel {

    /**
     * 商场ID
     */
    public Long MallID;


    /**
     * 商户ID
     */
    public Long ShopID;

    /**
     * 应收金额
     */
    public Double OrderAmount;


    /**
     * 优惠金额
     */
    public Double Promotion;


    /**
     * 订单ID
     */
    public Long OrderID;


    /**
     * 用户ID
     */
    public Long UserID;


    /**
     * 支付时间（事件发生时间）
     */
    public String PayTime;


    /**
     * 商品详情
     */
    public List<ProductDTO> ProductDTOList;


    /**
     * 物流方式（自提、快递）
     */
    public Integer DeliverType;


    /**
     * 支付方式
     */
    public Integer PayType;


    /**
     * 支付积分（订单总金额积分部分）
     */
    public Double TotalPoints;


    /**
     * 支付金额（订单总金额现金部分，含运费）
     */
    public Double TotalPrice;


    public static class ProductDTO {

        /**
         * 商品ID
         */
        public Long ProductID;


        /**
         * 商品名称
         */
        public String ProductName;


        /**
         * 商品数量
         */
        public Integer Quantity;

        public String DistributionNo;

        public Double SubTotalPrice2;

    }
}
