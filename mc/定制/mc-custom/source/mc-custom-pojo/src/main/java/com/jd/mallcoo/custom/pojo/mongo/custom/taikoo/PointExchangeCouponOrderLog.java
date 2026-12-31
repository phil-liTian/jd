package com.jd.mallcoo.custom.pojo.mongo.custom.taikoo;

import com.jd.mallcoo.custom.pojo.mongo.base.OperateLog;
import org.springframework.data.mongodb.core.mapping.Document;

/**
 * @Author penghaiqing3
 * @Date 2024/12/30 14:37
 * @Desc 订单日志(业务ID+业务单号 全局唯一)
 */
@Document(collection = "PointExchangeCouponOrderLog")
public class PointExchangeCouponOrderLog extends OperateLog {

    /**
     * 关联业务ID
     */
    private Long refId;

    /**
     * 关联业务单号
     */
    private String refNo;
}
