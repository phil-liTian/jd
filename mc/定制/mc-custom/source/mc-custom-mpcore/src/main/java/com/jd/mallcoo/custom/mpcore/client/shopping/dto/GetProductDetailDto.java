package com.jd.mallcoo.custom.mpcore.client.shopping.dto;

/**
 * @author liuxiaoqing45
 * @date 2022-09-22
 */
public class GetProductDetailDto {
    /**
     * 商品Id
     */
    public long ID ;

    /**
     * 商品名称
     */
    public String Name ;

    /**
     * 商品编码
     */
    public String Code ;

    /**
     * 商品sku属性值
     */
    public String PropertyValueNames ;

    /**
     * 商品sku属性值Id
     */
    public String PropertyValueIds ;

    /**
     * 商品sku编码
     */
    public String SkuCode ;

    /**
     * 商品SKU图片
     */
    public String Photo ;

    /**
     * 商品SKU划线价
     */
    public double MarketPrice ;

    /**
     * 商品SKU销售价
     */
    public double SumPrice ;

    /**
     * 商品SKU需支付金额
     */
    public double Price ;

    /**
     * 商品SKU需支付积分
     */
    public double Bonus ;

    /**
     * 是否含有库存（商品总库存）
     */
    public Boolean HaveStock ;
}
