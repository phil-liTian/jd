package com.jd.mallcoo.tuan.pojo.mongo.model;

import lombok.Data;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 发券失败记录
 */
@Data
public class DeliveryErrorRecord {

    /**
     * Code值
     */
    @Field("ErrorCode")
    private Integer errorCode;

    /**
     * 失败原因
     */
    @Field("ErrorMsg")
    private String errorMsg;

    /**
     * 投放ID
     */
    @Field("PICMID")
    private Long pICMID;

    /**
     * 事务ID
     */
    @Field("BussinessID")
    private String bussinessID;

    /**
     * 发券结果状态
     */
    @Field("SendResult")
    private Integer sendResult;
}
