package com.jd.mallcoo.pojo.keep;

import com.jd.mallcoo.pojo.taskz.SendCouponTaskDetail;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Field;
import java.time.LocalDateTime;

/**
 * 异步发券任务明细表 历史记录表
 */
@Document(collection = "SendCouponTaskDetail_Keep")
public class SendCouponTaskDetail_Keep extends SendCouponTaskDetail {
    // 继承自 SendCouponTaskDetail 的所有字段和方法
}
