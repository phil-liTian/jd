package com.jd.mallcoo.cardvoucher.ts.service.historydatakeep.keepprovider;

import com.jd.mallcoo.cardvoucher.entity.task.CouponExpiredNoticeTask;
import com.jd.mallcoo.cardvoucher.ts.repository.taskr.CouponExpiredNoticeTaskRepository;
import com.jd.mallcoo.cardvoucher.ts.service.historydatakeep.IKeep;
import com.jd.mallcoo.cardvoucher.ts.service.historydatakeep.KeepBase;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Component;

import java.time.LocalDateTime;
import java.util.List;

/**
 * CouponExpiredNoticeTask表数据留存处理
 */
@Component
public class CouponExpiredNoticeTaskData extends KeepBase implements IKeep<CouponExpiredNoticeTask> {

    @Autowired
    private CouponExpiredNoticeTaskRepository couponExpiredNoticeTaskRepository;

    @Override
    public List<CouponExpiredNoticeTask> getList() {
        LocalDateTime nowTime = LocalDateTime.now();
        // 已执行完毕 或者创建超过 10 天的任务
        return couponExpiredNoticeTaskRepository.findByIsProcessTrueOrCreateTimeBefore(true, nowTime.minusDays(10));
    }

    @Override
    public void keep(List<CouponExpiredNoticeTask> list) {
        throw new UnsupportedOperationException("Not implemented");
    }

    @Override
    public void remove(List<CouponExpiredNoticeTask> list) {
        List<Long> ids = list.stream()
                .map(CouponExpiredNoticeTask::getId)
                .toList();
        couponExpiredNoticeTaskRepository.deleteAllById(ids);
    }

    @Override
    public void doit() {
        IKeep<CouponExpiredNoticeTask> k = this;
        List<CouponExpiredNoticeTask> list = k.getList();
        if (list == null || list.isEmpty()) {
            return;
        }

        // 不需要留存了，直接删除
        k.remove(list);
    }
}
