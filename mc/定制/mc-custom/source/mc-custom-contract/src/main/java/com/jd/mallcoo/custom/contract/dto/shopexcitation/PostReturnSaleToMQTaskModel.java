package com.jd.mallcoo.custom.contract.dto.shopexcitation;


public class PostReturnSaleToMQTaskModel {
    /// <summary>
    /// 商场ID
    /// </summary>
    public Long MallID ;

    /// <summary>
    /// 商户ID
    /// </summary>
    public Long ShopID ;

    /// <summary>
    /// 用户ID
    /// </summary>
    public Long UserID ;

    /// <summary>
    /// 订单ID
    /// </summary>
    public Long OrderID ;

    /// <summary>
    /// 退单号
    /// </summary>
    public Long ReturnOrderID ;

    /// <summary>
    /// 退款完成时间（事件发生时间）
    /// </summary>
    public String ReturnedTime ;

    /// <summary>
    /// 退款编码
    /// </summary>
    public Long ProductID ;

    /// <summary>
    /// 商品名称
    /// </summary>
    public String ProductName ;

    /// <summary>
    ///  退款金额
    /// </summary>
    public Double BackPrice ;

    /// <summary>
    /// 退还积分
    /// </summary>
    public Double BackPoints ;

    /// <summary>
    /// 退款数量
    /// </summary>
    public Integer BackQuantity ;
    /// <summary>
    /// 分销人编码 - 用于新版分销，会存入分销人信息表中生成的唯一码
    /// 每个mp用户只有一个唯一码，用于不直接将mp用户ID暴露在接口中
    /// </summary>
    public String DistributionNo ;
    /**
     * 小计2；SubTotalPrice（小计）-BackPrice(退款金额)
     */
    public Double SubTotalPrice2;


}