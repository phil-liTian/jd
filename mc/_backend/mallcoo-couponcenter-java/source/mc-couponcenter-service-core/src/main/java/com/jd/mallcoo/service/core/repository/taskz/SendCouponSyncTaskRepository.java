package com.jd.mallcoo.service.core.repository.taskz;

import com.jd.mallcoo.pojo.taskz.SendCouponSyncTask;
import com.jd.mallcoo.service.core.repository.base.CouponCenterBaseRepository;
import org.springframework.stereotype.Repository;

/**
 * 发券后的券信息同步任务表仓储
 */
@Repository
public class SendCouponSyncTaskRepository extends CouponCenterBaseRepository<SendCouponSyncTask, String> {

}
