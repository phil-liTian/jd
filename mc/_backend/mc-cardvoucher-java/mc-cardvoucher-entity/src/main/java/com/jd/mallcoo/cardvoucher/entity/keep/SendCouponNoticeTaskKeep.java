package com.jd.mallcoo.cardvoucher.entity.keep;

import com.baomidou.mybatisplus.annotation.TableName;
import com.jd.mallcoo.cardvoucher.entity.task.SendCouponNoticeTask;
import lombok.Data;
import lombok.EqualsAndHashCode;

/**
 * 领券成功发送通知任务 - 存档
 */
@Data
@EqualsAndHashCode(callSuper = true)
@TableName("SendCouponNoticeTask_Keep")
public class SendCouponNoticeTaskKeep extends SendCouponNoticeTask {
}