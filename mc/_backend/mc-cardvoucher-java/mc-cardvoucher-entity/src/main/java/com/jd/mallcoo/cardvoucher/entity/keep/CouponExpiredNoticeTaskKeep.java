package com.jd.mallcoo.cardvoucher.entity.keep;

import com.baomidou.mybatisplus.annotation.TableName;
import com.jd.mallcoo.cardvoucher.entity.task.CouponExpiredNoticeTask;
import lombok.Data;
import lombok.EqualsAndHashCode;

/**
 * 券过期通知业务系统任务 - 留存
 */
@Data
@EqualsAndHashCode(callSuper = true)
@TableName("CouponExpiredNoticeTask_Keep")
public class CouponExpiredNoticeTaskKeep extends CouponExpiredNoticeTask {
}