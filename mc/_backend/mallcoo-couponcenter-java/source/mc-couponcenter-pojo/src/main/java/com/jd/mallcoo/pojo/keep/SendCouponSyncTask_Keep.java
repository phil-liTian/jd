package com.jd.mallcoo.pojo.keep;

import com.jd.mallcoo.pojo.taskz.SendCouponSyncTask;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Field;
import java.time.LocalDateTime;

/**
 * 发券后的券信息同步任务表 历史记录表
 */
@Document(collection = "SendCouponSyncTask_Keep")
public class SendCouponSyncTask_Keep extends SendCouponSyncTask {
    // 继承自 SendCouponSyncTask 的所有字段和方法
}
