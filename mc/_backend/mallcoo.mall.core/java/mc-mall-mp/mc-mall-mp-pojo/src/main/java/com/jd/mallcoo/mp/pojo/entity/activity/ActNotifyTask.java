package com.jd.mallcoo.mp.pojo.entity.activity;

import com.jd.mallcoo.mp.common.entity.IAutoIncr;

import lombok.Data;
import org.springframework.data.annotation.Id;
import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 活动支付通知任务
 */
@Data
@Document(collection = "ActNotifyTask")
public class ActNotifyTask implements IAutoIncr<Long> {

    /**
     * 自增主键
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
     * 通知类型【1、支付通知；2、退款回调通知】
     */
    @Field("NotifyType")
    private Integer notifyType;

    /**
     * 支付中心单号
     */
    @Field("PayCenterOrderID")
    private String payCenterOrderID;

    /**
     * 订单编号
     */
    @Field("OrderNo")
    private String orderNo;

    /**
     * 执行状态【0、初始化；1、排队中；2、执行中；3、成功；4、失败；5、完成】
     */
    @Field("ExecuteStatus")
    private Integer executeStatus;

    /**
     * 重试次数剩余次数【默认3次】
     */
    @Field("RetryOverCount")
    private Integer retryOverCount;

    /**
     * 描述
     */
    @Field("Remark")
    private String remark;

    /**
     * 预计执行时间
     */
    @Field("ExecuteTime")
    private LocalDateTime executeTime;

    /**
     * 任务创建时间
     */
    @Field("CreateTime")
    private LocalDateTime createTime;

    /**
     * 构造
     */
    public ActNotifyTask() {
        this.executeStatus = 1;
        this.retryOverCount = 3;
        this.createTime = LocalDateTime.now();
    }
}
