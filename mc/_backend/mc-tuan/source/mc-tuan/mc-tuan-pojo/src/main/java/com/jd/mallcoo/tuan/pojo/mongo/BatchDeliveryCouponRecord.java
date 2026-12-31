package com.jd.mallcoo.tuan.pojo.mongo;

import com.jd.mallcoo.tuan.pojo.mongo.base.NoIncBaseEntity;
import com.jd.mallcoo.tuan.pojo.mongo.model.DeliveryErrorRecord;
import lombok.Data;
import lombok.EqualsAndHashCode;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 批次发券记录
 */
@EqualsAndHashCode(callSuper = true)
@Data
@Document(collection = "BatchDeliveryCouponRecord")
public class BatchDeliveryCouponRecord extends NoIncBaseEntity{

    /**
     * 猫酷Mallid
     */
    @Field("MallId")
    private Long mallId;

    /**
     * 订单项Id
     */
    @Field("OrderItemID")
    private String orderItemID;

    /**
     * 批次Id
     */
    @Field("BatchId")
    private Integer batchId;

    /**
     * 订单Id
     */
    @Field("OrderID")
    private String orderID;

    /**
     * 发券结果状态
     */
    @Field("Status")
    private Integer status;

    /**
     * 发券失败记录
     */
    @Field("ErrorRecords")
    private List<DeliveryErrorRecord> errorRecords;
}
