package com.jd.mallcoo.mp.pojo.entity.promotion;

import com.jd.mallcoo.mp.common.entity.IAutoIncr;

import lombok.Data;
import org.springframework.data.annotation.Id;
import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 开票记录
 */
@Data
@Document(collection = "ActivityBillingRecord")
public class ActivityBillingRecord implements IAutoIncr<Long> {

    /**
     * 编号
     */
    @Id
    @AutoIncKey
    private Long id;
    /**
     * 商场ID
     */
    @Field("MallID")
    private Long mallID;

    /**
     * 订单编号
     */
    @Field("OrderIdList")
    private List<Long> orderIdList;

    /**
     * 发票中心订单号
     */
    @Field("InvoiceOrderNo")
    private String invoiceOrderNo;

    /**
     * 业务订单号
     */
    @Field("BusinessOrderNo")
    private String businessOrderNo;

    /**
     * 跳转URL
     */
    @Field("ReturnUrl")
    private String returnUrl;

    /**
     * 用户ID
     */
    @Field("UserID")
    private Long userID;

    /**
     * 开票结果【1、开票中；2、成功；3；失败】
     */
    @Field("Status")
    private Integer status;

    /**
     * 开票金额
     */
    @Field("InvoiceAmount")
    private Integer invoiceAmount;

    /**
     * 商品分类编码
     */
    @Field("GoodsClassifyNo")
    private String goodsClassifyNo;

    /**
     * 商品编码
     */
    @Field("GoodsNo")
    private Long goodsNo;

    /**
     * 商品名称
     */
    @Field("GoodsName")
    private String goodsName;

    /**
     * 税率
     */
    @Field("GoodsRate")
    private Integer goodsRate;

    /**
     * 规格名称
     */
    @Field("NormsName")
    private String normsName;

    /**
     * 单位
     */
    @Field("Unit")
    private String unit;

    /**
     * 创建时间
     */
    @Field("CreateTime")
    private LocalDateTime createTime;

    public ActivityBillingRecord() {
        this.status = 1;
        this.createTime = LocalDateTime.now();
    }
}
