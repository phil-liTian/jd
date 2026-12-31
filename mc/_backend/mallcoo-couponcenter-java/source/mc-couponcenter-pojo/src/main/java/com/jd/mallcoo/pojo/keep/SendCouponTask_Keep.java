package com.jd.mallcoo.pojo.keep;

import com.jd.mallcoo.pojo.taskz.SendCouponTask;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Field;
import java.time.LocalDateTime;

/**
 * 异步发券任务表 历史记录表
 */
@Document(collection = "SendCouponTask_Keep")
public class SendCouponTask_Keep extends SendCouponTask {
    // 继承自 SendCouponTask 的所有字段和方法
}
