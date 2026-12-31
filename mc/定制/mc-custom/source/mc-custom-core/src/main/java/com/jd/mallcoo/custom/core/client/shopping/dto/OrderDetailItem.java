package com.jd.mallcoo.custom.core.client.shopping.dto;

public class OrderDetailItem {
    //
    // 摘要:
    //     自增主键
    public Long ID ;

    //
    // 摘要:
    //     订单ID
    public Long OrderID ;

    //
    // 摘要:
    //     订单编号
    public String OrderNo ;

    //
    // 摘要:
    //     下单人ID
    public Long UID ;

    //
    // 摘要:
    //     下单人
    public String UserName ;

    //
    // 摘要:
    //     商品ID
    public Long ProductID ;

    //
    // 摘要:
    //     商品编码
    public String ProductCode ;

    //
    // 摘要:
    //     商品名称
    public String ProductName ;

    //
    // 摘要:
    //     商品Sku编码
    public String ProductSpecCode ;

    //
    // 摘要:
    //     属性Ids | 2,3
    public String PropertyIds ;

    //
    // 摘要:
    //     属性名称 | 颜色,尺码
    public String PropertyNames ;

    //
    // 摘要:
    //     属性值Ids | 2,3
    public String PropertyValueIds ;

    //
    // 摘要:
    //     属性值名称 | 红色,170
    public String PropertyValueNames ;

    //
    // 摘要:
    //     市场价
    public Double MarketPrice ;

    //
    // 摘要:
    //     售价（sku的总金额）
    public Double Price ;

    public Double CostPrice ;

    //
    // 摘要:
    //     销售价；最终售卖的单价
    public Double SalePrice ;

    //
    // 摘要:
    //     原销售价；没有打折之前的价格
    public Double OrlSalePrice ;

    //
    // 摘要:
    //     原商品的积分：没有折扣之前的积分
    public Double OrlSalePoint ;

    //
    // 摘要:
    //     销售积分：最终售卖的积分
    public Double Points ;

    //
    // 摘要:
    //     购买数量
    public Integer Quantity ;

    //
    // 摘要:
    //     小计1；SalePrice(销售价) x Quantity(购买数量)
    public Double SubTotalPrice ;

    //
    // 摘要:
    //     小计总抵扣积分；Points(抵扣积分) x Quantity(购买数量)
    public Double SubTotalPoints ;

    //
    // 摘要:
    //     小计2；SubTotalPrice(小计) - BackPrice(退款金额)
    public Double SubTotalPrice2 ;

    //
    // 摘要:
    //     小计总折扣积分2；小计总抵扣积分1(SubTotalPoints) - BackPoints(退还抵扣积分)
    public Double SubTotalPoints2 ;

    //
    // 摘要:
    //     退款数量
    public Integer BackQuantity ;

    //
    // 摘要:
    //     退款金额；SalePrice(销售价) × BackQuantity(退款数量)
    public Double BackPrice ;

    //
    // 摘要:
    //     退还兑换积分；Points(单品抵扣积分) × BackQuantity(退款数量)
    public Double BackPoints ;

    //
    // 摘要:
    //     计费方式
    public Integer ExpensesType ;

    //
    // 摘要:
    //     订单类别
    public Integer OrderMode ;

    //
    // 摘要:
    //     明细订单状态
    public Integer OrderDetailStatus ;

    //
    // 摘要:
    //     商场ID
    public Long MallID ;

    //
    // 摘要:
    //     商户ID
    public Long ShopID ;

    //
    // 摘要:
    //     商户第三方编码
    public String ShopCode ;

    //
    // 摘要:
    //     创建时间
    public String CreateTime ;

    //
    // 摘要:
    //     商场名称
    public String MallName ;

    //
    // 摘要:
    //     商户名称
    public String ShopName ;

    //
    // 摘要:
    //     渠道名称
    public String ChannelName ;

    //
    // 摘要:
    //     商品备用字段1
    public String Remark1 ;

    //
    // 摘要:
    //     商品备用字段2
    public String Remark2 ;
    /**
     * 积分抵扣金额
     */
    public Double PointsDeductionPrice;
}
