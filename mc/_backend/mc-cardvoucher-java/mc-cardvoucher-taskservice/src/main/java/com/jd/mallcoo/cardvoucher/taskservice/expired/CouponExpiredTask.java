//package com.jd.mallcoo.cardvoucher.taskservice.expired;
//
//import com.jd.mallcoo.cardvoucher.coupon.api.repository.taskr.CouponExpiredNoticeTaskRepository;
//import com.jd.mallcoo.cardvoucher.entity.*;
//import com.jd.mallcoo.cardvoucher.enums.*;
//import com.jd.mallcoo.cardvoucher.mp.repository.*;
//import com.jd.mallcoo.cardvoucher.mp.repository.info.CardVoucherInfoRepository;
//import com.jd.mallcoo.cardvoucher.mp.repository.record.CouponLifeCycleRepository;
//import com.jd.mallcoo.cardvoucher.mp.repository.task.CouponExpireTaskRepository;
//import com.jd.mallcoo.cardvoucher.mp.repository.task.CouponUseStateNotifyTaskRepository;
//import com.jd.mallcoo.cardvoucher.mp.service.basic.CardVoucherInfoService;
//import org.springframework.beans.factory.annotation.Autowired;
//import org.springframework.stereotype.Service;
//
//import java.time.LocalDateTime;
//import java.util.*;
//import java.util.stream.Collectors;
//
///**
// * 券过期服务
// */
//@Service
//public class CouponExpiredTask {
//
//
//
//    @Autowired
//    private CardVoucherInfoService cviService;
//
//    @Autowired
//    private CardVoucherInfoRepository couponRep;
//
//    @Autowired
//    private CouponExpireTaskRepository couponExpireTaskRep;
//
//    @Autowired
//    private CouponExpiredNoticeTaskRepository expiredNoticeTaskRep;
//
//    @Autowired
//    private CouponLifeCycleRepository couponLifeRep;
//
//    @Autowired
//    private CouponUseStateNotifyTaskRepository couponUSNTaskRep;
//
//    private static final int LIMIT = 200;
//
//    /**
//     * 批量过期卡券
//     *
//     * @param id 任务ID
//     */
//    public  Task expire(int id) {
//        // 过期时间
//        LocalDateTime overdueTime = LocalDateTime.now();
//        // 过期卡券
//        for (int i = 0; i < 50000; i++) {
//            boolean isAgain = await batchExpire(overdueTime);
//            if (!isAgain) {
//                break;
//            }
//        }
//    }
//
//    /**
//     * 按批次过期卡券
//     *
//     * @param overdueTime 过期时间
//     * @param pageSize    页大小
//     * @return 是否需要再次执行（true：需要，false：不需要）
//     */
//    private  Task<Boolean> batchExpire(LocalDateTime overdueTime, int pageSize) {
//        var taskList = await couponExpireTaskRep.getPending(overdueTime, pageSize, LIMIT);
//        if (taskList == null || taskList.isEmpty()) {
//            return false;
//        }
//
//        var cviIdList = taskList.stream().map(CouponExpireTask::getCviId).collect(Collectors.toList());
//
//        /**
//         * 过期任务对应的卡券在执行过期操作时，分成以下几种情况：
//         * 1. 已被当前任务过期掉的卡券
//         * 2. 当前任务过期前就已经过期了的卡券
//         * 3. 当前任务过期时，对应卡券处于不能过期的状态（冻结、作废 等）
//         * 注：已过期的、已经超过了过期时间且未过期且不处于冻结状态的卡券，都不需要重复作过期任务了，直接将过期任务删除就行
//         */
//
//        // 过期指定卡券
//        await expireCoupon(cviIdList, overdueTime);
//
//        // 将不需要再执行的任务全部处理掉
//        // 成功过期卡券的任务ID集合（不需要再次执行了）
//        List<Long> taskOkIdList = new ArrayList<>();
//        // 执行失败的任务ID集合（之后可能还会有执行的时候）
//        List<Long> taskNoIdList = new ArrayList<>();
//
//        await taskResultHandle(taskOkIdList, taskNoIdList, taskList, cviIdList, overdueTime);
//
//        // 完成本批次的过期任务
//        await finishTask(taskOkIdList, taskNoIdList);
//
//        Thread.sleep(400);
//
//        return taskList.size() >= LIMIT;
//    }
//
//    /**
//     * 过期指定卡券
//     *
//     * @param cviIdList   卡券ID集合
//     * @param overdueTime 过期时间
//     */
//    private  Task expireCoupon(List<Long> cviIdList, LocalDateTime overdueTime) {
//        var cviList = await couponRep.getExpiredCouponByIds(cviIdList, overdueTime);
//        if (cviList == null || cviList.isEmpty()) {
//            return;
//        }
//
//        var cviIdExpireList = cviList.stream().map(CardVoucherInfo::getId).collect(Collectors.toList());
//        // 将卡券过期掉
//        await couponRep.expiredCoupon(cviIdExpireList, overdueTime);
//
//        // 将已过期的券保存在任务表中，有部分业务系统需要推送通知
//        await saveExpiredCoupon(cviList);
//
//        // 将过期成功的券生成对应的生命周期并保存
//        await saveCouponLife(cviList);
//
//        // 保存券过期状态变更的通知任务
//        await couponUSNTaskRep.saveCouponUseStateNotifyTask(cviList, CouponChangeType.EXPIRE);
//    }
//
//    /**
//     * 任务执行结果分类
//     *
//     * @param taskOkIdList  成功的任务ID集合
//     * @param taskNoIdList  失败的任务ID集合
//     * @param taskList      本批次任务集合
//     * @param cviIdList     本批次任务对应的所有券ID集合
//     * @param overdueTime   券过期时间
//     */
//    private  Task taskResultHandle(List<Long> taskOkIdList, List<Long> taskNoIdList,
//                                       List<CouponExpireTask> taskList, List<Long> cviIdList,
//                                       LocalDateTime overdueTime) {
//        var cviAllList = await couponRep.findByIdIn(cviIdList);
//        var cviAllDic = cviAllList.stream().collect(Collectors.toMap(CardVoucherInfo::getId, x -> x));
//
//        for (var task : taskList) {
//            // 防止券表中有券数据被删除了，过期任务表中数据对不上
//            if (!cviAllDic.containsKey(task.getCviId())) {
//                taskOkIdList.add(task.getId());
//                continue;
//            }
//
//            var cvi = cviAllDic.get(task.getCviId());
//            if (cvi.getOverdueTime().isBefore(overdueTime) || cvi.getOverdueTime().isEqual(overdueTime)) {
//                if (cvi.getUseState() == UseCouponState.USED ||
//                    cvi.getUseState() == UseCouponState.ABANDONED ||
//                    cvi.getUseState() == UseCouponState.EXPIRE ||
//                    cvi.getUseState() == UseCouponState.GROUPBUY_CANCEL) {
//                    taskOkIdList.add(task.getId());
//                } else {
//                    taskNoIdList.add(task.getId());
//                }
//            } else {
//                taskNoIdList.add(task.getId());
//            }
//        }
//    }
//
//    /**
//     * 完成本批次的过期任务
//     *
//     * @param taskOkIdList 执行成功的任务
//     * @param taskNoIdList 执行失败的任务
//     */
//    private  Task finishTask(List<Long> taskOkIdList, List<Long> taskNoIdList) {
//        // 将执行完成的任务删除
//        if (taskOkIdList != null && !taskOkIdList.isEmpty()) {
//            await couponExpireTaskRep.deleteByIds(taskOkIdList);
//        }
//        // 将可能还要执行的任务打上标记
//        if (taskNoIdList != null && !taskNoIdList.isEmpty()) {
//            await couponExpireTaskRep.updateProcessed(taskNoIdList);
//        }
//    }
//
//    /**
//     * 将已过期的券保存在任务表中，有部分业务系统需要推送通知
//     *
//     * @param couponList 已过期的券实体
//     */
//    private  Task saveExpiredCoupon(List<CardVoucherInfo> couponList) {
//        if (couponList == null || couponList.isEmpty()) {
//            return;
//        }
//
//        List<CouponExpiredNoticeTask> cenTaskList = new ArrayList<>();
//        try {
//            for (var coupon : couponList) {
//                CouponExpiredNoticeTask task = new CouponExpiredNoticeTask();
//                task.setMallId(coupon.getMallId());
//                task.setBusinessId(coupon.getBusinessId());
//                task.setCviId(coupon.getId());
//                task.setPutInChannelId(coupon.getPutInChannelId());
//                task.setTraceId(coupon.getTraceId());
//                task.setOverdueTime(coupon.getOverdueTime());
//                cenTaskList.add(task);
//            }
//            await expiredNoticeTaskRep.addBatch(cenTaskList);
//        } catch (Exception e) {
//            // 忽略异常
//        }
//    }
//
//    /**
//     * 生成过期成功的券的生命周期并保存
//     *
//     * @param couponList 券列表
//     */
//    private  Task saveCouponLife(List<CardVoucherInfo> couponList) {
//        if (couponList == null || couponList.isEmpty()) {
//            return;
//        }
//
//        var nowTime = LocalDateTime.now();
//        List<CouponLifeCycle> couponLifeList = new ArrayList<>();
//        try {
//            for (var coupon : couponList) {
//                CouponLifeCycle lifeCycle = new CouponLifeCycle();
//                lifeCycle.setMallId(coupon.getMallId());
//                lifeCycle.setUserId(coupon.getUserId());
//                lifeCycle.setChangeType(CouponChangeType.EXPIRE);
//                lifeCycle.setChangeTime(nowTime);
//                lifeCycle.setChangePlatform(CouponChangePlatformV2.OTHER);
//                lifeCycle.setCardVoucherInfoId(coupon.getId());
//                lifeCycle.setCardVoucherRuleId(coupon.getCardVoucherRuleId());
//                lifeCycle.setChangePeople("自动过期");
//                couponLifeList.add(lifeCycle);
//            }
//            await couponLifeRep.addBatch(couponLifeList);
//        } catch (Exception e) {
//            // 忽略异常
//        }
//    }
//}
