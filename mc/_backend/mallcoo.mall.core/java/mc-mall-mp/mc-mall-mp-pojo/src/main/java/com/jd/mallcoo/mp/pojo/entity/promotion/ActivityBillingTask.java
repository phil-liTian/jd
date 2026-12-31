package com.jd.mallcoo.mp.pojo.entity.promotion;

import com.jd.mallcoo.mp.common.entity.IAutoIncr;

import lombok.Data;
import org.springframework.data.annotation.Id;
import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 开票任务【获取开票结果】
 */
@Data
@Document(collection = "ActivityBillingTask")
public class ActivityBillingTask implements IAutoIncr<Long> {

    /**
     * 编号
     */
    @Id
    @AutoIncKey
    private Long id;
    /**
     * 开票记录编号
     */
    @Field("BillingRecordID")
    private Long billingRecordID;

    /**
     * 商场ID
     */
    @Field("MallID")
    private Long mallID;

    /**
     * 用户ID
     */
    @Field("UserID")
    private Long userID;

    /**
     * 发票中心订单号
     */
    @Field("InvoiceOrderNo")
    private String invoiceOrderNo;

    /**
     * 任务状态
     * <p>枚举类型: PromotionTaskStatus</p>
     */
    @Field("Status")
    private Integer status;

    /**
     * 重试次数 执行一次增加1 默认0
     */
    @Field("TryCount")
    private Integer tryCount;

    /**
     * 描述
     */
    @Field("Desc")
    private String desc;

    /**
     * 任务创建时间
     */
    @Field("CreateTime")
    private LocalDateTime createTime;

    /**
     * 任务待执行时间
     */
    @Field("ExecuteTime")
    private LocalDateTime executeTime;

    public ActivityBillingTask() {
        this.createTime = LocalDateTime.now();
        this.executeTime = LocalDateTime.now();
        this.tryCount = 0;
    }
}
