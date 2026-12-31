package com.jd.paas.custom.pojo.mongo.pos;

import com.jd.paas.custom.pojo.mongo.base.AutoIncId;
import lombok.Data;
import org.springframework.data.mongodb.core.mapping.Document;

import java.time.LocalDateTime;

/**
 * @Author penghaiqing3
 * @Date 2025/2/8 16:45
 * @Desc 退款补偿订单log
 */
@Document(collection = "RefundCompensateOrderLog")
@Data
public class RefundCompensateOrderLog extends AutoIncId {

    /**
     * 项目ID
     */
    private Long mallId;

    /**
     * 订单号
     */
    private String orderNo;

    /**
     * 关联业务单号
     */
    private String refNo;

    /**
     * 操作信息
     */
    private String message;

    /**
     * 操作人ID
     */
    private long operatorID;
    /**
     * 操作人名称
     */
    private String operatorName;

    /**
     * 操作时间
     */
    private LocalDateTime operatorTime;
}
