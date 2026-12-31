package com.jd.mallcoo.cardvoucher.ts.service.historydatakeep.keepprovider;

import com.jd.mallcoo.cardvoucher.entity.task.SendCouponNoticeTask;
import com.jd.mallcoo.cardvoucher.ts.repository.taskr.SendCouponNoticeTaskRepository;
import com.jd.mallcoo.cardvoucher.ts.service.historydatakeep.IKeep;
import com.jd.mallcoo.cardvoucher.ts.service.historydatakeep.KeepBase;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Component;

import java.time.LocalDateTime;
import java.util.List;

/**
 * SendCouponNoticeTask表数据留存处理
 */
@Component
public class SendCouponNoticeTaskData extends KeepBase implements IKeep<SendCouponNoticeTask> {

    @Autowired
    private SendCouponNoticeTaskRepository sendCouponNoticeTaskRepository;

    @Override
    public List<SendCouponNoticeTask> getList() {
        // 已执行完毕 或者创建超过 10 天的任务
        LocalDateTime nowTime = LocalDateTime.now();
        return sendCouponNoticeTaskRepository.findByIsProcessTrueOrCreateTimeBefore(true, nowTime.minusDays(10));
    }

    @Override
    public void keep(List<SendCouponNoticeTask> list) {
        throw new UnsupportedOperationException("Not implemented");
    }

    @Override
    public void remove(List<SendCouponNoticeTask> list) {
        List<Long> ids = list.stream()
                .map(SendCouponNoticeTask::getId)
                .toList();
        sendCouponNoticeTaskRepository.deleteAllById(ids);
    }

    @Override
    public void doit() {
        IKeep<SendCouponNoticeTask> k = this;
        List<SendCouponNoticeTask> list = k.getList();
        if (list == null || list.isEmpty()) {
            return;
        }
        // 不需要留存了，直接删除
        k.remove(list);
    }
}
