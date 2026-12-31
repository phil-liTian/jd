package com.jd.mallcoo.service.core.service.taskz;


import com.jd.mallcoo.enums.info.CouponChangeType;
import com.jd.mallcoo.pojo.info.CardVoucherInfo;
import com.jd.mallcoo.pojo.taskz.CouponUseStateNotifyTask;
import com.jd.mallcoo.service.core.repository.taskz.CouponUseStateNotifyTaskRepository;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.ArrayList;
import java.util.List;

/**
 * 任务service
 */
@Service
public class TaskService {

    // 服务注入
    /**
     * 券状态变更通知任务 - 仓储
     */
    @Autowired
    private CouponUseStateNotifyTaskRepository couponUSNotifyRepo;

    /**
     * 构造函数
     *
     * @param couponUseStateNotifyTaskRepository 券状态变更通知任务 - 仓储
     */
    public TaskService(CouponUseStateNotifyTaskRepository couponUseStateNotifyTaskRepository) {
        this.couponUSNotifyRepo = couponUseStateNotifyTaskRepository;
    }

    /**
     * 将状态变更需要通知的券保存到 券状态变更通知任务表 中
     *
     * @param couponList 需要通知的券基本信息集合
     * @param changeType 变更类型
     */
    public void saveCouponUseStateNotityTask(List<CardVoucherInfo> couponList, int changeType) {
        if (couponList == null || couponList.isEmpty()) {
            return;
        }

        List<CouponUseStateNotifyTask> couponUseStateNotifyList = new ArrayList<>();
        for (CardVoucherInfo cvi : couponList) {
            couponUseStateNotifyList.add(new CouponUseStateNotifyTask() {{
                setMallID(cvi.getMallID());
                setCVIID(cvi.getId());
                setChangeType(changeType);
            }});
        }
        try {
            couponUSNotifyRepo.addBatch(couponUseStateNotifyList);
        } catch (Exception e) {
            // 异常处理（可以根据需要添加日志记录）
        }
    }
}
