package com.jd.mallcoo.task.core.repository.taskz;

import com.jd.mallcoo.pojo.keep.SendCouponSyncTask_Keep;
import com.jd.mallcoo.task.core.repository.base.CouponCenterBaseRepository;
import org.springframework.stereotype.Repository;

/**
 * 发券后的券信息同步 历史任务任务表仓储
 */
@Repository
public class SendCouponSyncTaskKeepRepository extends CouponCenterBaseRepository<SendCouponSyncTask_Keep, String> {

}