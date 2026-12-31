package com.jd.mallcoo.mp.pojo.entity.activity;

import com.jd.mallcoo.mp.common.entity.IEntity;

import lombok.Data;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 活动支付通知任务记录
 */
@Data
@Document(collection = "ActNotifyTaskRecord")
public class ActNotifyTaskRecord implements IEntity<String> {

    /**
     * ID
     */
    @Id
    private String id;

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
     * 描述
     */
    @Field("Remark")
    private String remark;

    /**
     * 创建时间【任务执行完成时间】
     */
    @Field("CreateTime")
    private LocalDateTime createTime;
}
