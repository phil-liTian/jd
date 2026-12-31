package com.jd.mallcoo.cardvoucher.ts.service.expired;

import com.jd.mallcoo.cardvoucher.entity.basic.PutInChannel;
import com.jd.mallcoo.cardvoucher.entity.info.CardVoucherInfoV2;
import com.jd.mallcoo.cardvoucher.entity.info.CouponLifeCycle;
import com.jd.mallcoo.cardvoucher.entity.task.CouponExpireTask;
import com.jd.mallcoo.cardvoucher.entity.task.CouponExpiredNoticeTask;
import com.jd.mallcoo.cardvoucher.enums.Basic.CouponChangeChannelV2;
import com.jd.mallcoo.cardvoucher.enums.Basic.CouponChangePlatformV2;
import com.jd.mallcoo.cardvoucher.enums.Basic.CouponChangeType;
import com.jd.mallcoo.cardvoucher.enums.Basic.UseCouponState;
import com.jd.mallcoo.cardvoucher.common.JobResponse;
import com.jd.mallcoo.cardvoucher.repository.util.CouponBusiness;
import com.jd.mallcoo.cardvoucher.ts.repository.basic.PutInChannelRepository;
import com.jd.mallcoo.cardvoucher.ts.repository.coupon.CardVoucherInfoV2Repository;
import com.jd.mallcoo.cardvoucher.ts.repository.coupon.CouponLifeCycleRepository;
import com.jd.mallcoo.cardvoucher.ts.repository.taskr.CouponExpireTaskRepository;
import com.jd.mallcoo.cardvoucher.ts.repository.taskr.CouponExpiredNoticeTaskRepository;
import com.jd.mallcoo.cardvoucher.ts.service.taskr.TaskService;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;
import java.util.Map;
import java.util.concurrent.ConcurrentHashMap;
import java.util.stream.Collectors;

/**
 * 券过期服务
 */
@Service
public class CouponExpiredTask {

    private static volatile CouponExpiredTask instance;

    @Autowired
    private CardVoucherInfoV2Repository cardVoucherInfoRepositoryAsync;

    @Autowired
    private CouponExpireTaskRepository couponExpireTaskRepository;

    @Autowired
    private CouponExpiredNoticeTaskRepository couponExpiredNoticeTaskRepositoryAsync;

    @Autowired
    private CouponLifeCycleRepository couponLifeCycleRepositoryAsync;

    @Autowired
    private TaskService taskService;

    @Autowired
    private PutInChannelRepository putInChannelRepositoryAsync;

    private CouponExpiredTask() {
    }


    /**
     * 每批次获取的数据量
     */
    private static final int LIMIT = 1000;

    private final Map<String, List<Long>> putInChannelCacheValues = new ConcurrentHashMap<>();
    private LocalDateTime putInChannelCacheTime = LocalDateTime.now();

    /**
     * 批量过期卡券（无参版本）
     *
     * @return 任务响应
     */
    public JobResponse<String> expire() {
        int taskCount = batchExpire(LocalDateTime.now());
        return JobResponse.ok(null, String.format("处理完成，本批次共处理 %d 条任务", taskCount));
    }

    /**
     * 批量过期卡券
     *
     * @param useFastPipeline 是否使用快速通道（true：快速通道-团购，false：普通-非团购）
     * @return 任务响应
     */
    public JobResponse<String> expire(boolean useFastPipeline) {
        var picids = getPutInChannelIdsAsync(useFastPipeline);
        int taskCount = batchExpire(LocalDateTime.now(), picids);
        return JobResponse.ok(null, String.format("处理完成，本批次共处理 %d 条任务", taskCount));
    }

    /**
     * 获取快慢通道的发券业务ID
     *
     * @param useFastPipeline 是否使用快速通道
     * @return 渠道ID列表
     */
    private List<Long> getPutInChannelIdsAsync(boolean useFastPipeline) {
        // 增加缓存
        String cacheKey = "PutInChannelIdsCacheKey_" + useFastPipeline;
        if (putInChannelCacheTime.isAfter(LocalDateTime.now()) && putInChannelCacheValues.containsKey(cacheKey)) {
            var cachedIds = putInChannelCacheValues.get(cacheKey);
            if (cachedIds != null && !cachedIds.isEmpty()) {
                return cachedIds;
            }
        }
        var channels = putInChannelRepositoryAsync.getList();
        // 快速通道的枚举：团购、电商
        var fastChannelEnumValues = List.of(CouponChangeChannelV2.Groupbuy.getCode(), CouponChangeChannelV2.ShoppingMall.getCode());
        List<Long> ids;
        if (useFastPipeline) {
            ids = channels.stream()
                    .filter(x -> fastChannelEnumValues.contains(x.getChannelEnumValue()))
                    .map(PutInChannel::getId)
                    .collect(Collectors.toList());
        } else {
            ids = channels.stream()
                    .filter(x -> !fastChannelEnumValues.contains(x.getChannelEnumValue()))
                    .map(PutInChannel::getId)
                    .collect(Collectors.toList());
            if (ids != null && !ids.contains(0L)) {
                ids.add(0L);
            }
        }
        putInChannelCacheValues.put(cacheKey, ids);
        putInChannelCacheTime = LocalDateTime.now().plusHours(1);
        return ids;
    }

    /**
     * 按批次过期卡券
     *
     * @param overdueTime 过期时间
     * @param picids      发券业务ID列表
     * @return 处理的任务数量
     */
    private int batchExpire(LocalDateTime overdueTime, List<Long> picids) {
        return batchExpire(overdueTime, picids, 1);
    }

    /**
     * 按批次过期卡券
     *
     * @param overdueTime 过期时间
     * @return 处理的任务数量
     */
    private int batchExpire(LocalDateTime overdueTime) {
        return batchExpire(overdueTime, null, 1);
    }

    /**
     * 按批次过期卡券
     *
     * @param overdueTime 过期时间
     * @param picids      发券业务ID列表
     * @param pageSize    页大小
     * @return 处理的任务数量
     */
    private int batchExpire(LocalDateTime overdueTime, List<Long> picids, int pageSize) {
        var taskList = picids != null
                ? couponExpireTaskRepository.getPending(overdueTime, picids, pageSize, LIMIT)
                : couponExpireTaskRepository.getPending(overdueTime, pageSize, LIMIT);
        if (taskList == null || taskList.isEmpty()) {
            return 0;
        }

        var cviIDList = taskList.stream().map(CouponExpireTask::getCviiD).collect(Collectors.toList());

        /**
         * 过期任务对应的卡券在执行过期操作时，分成以下几种情况：
         * 1. 已被当前任务过期掉的卡券
         * 2. 当前任务过期前就已经过期了的卡券
         * 3. 当前任务过期时，对应卡券处于不能过期的状态（冻结、作废 等）
         * 注：已过期的、已经超过了过期时间且未过期且不处于冻结状态的卡券，都不需要重复作过期任务了，直接将过期任务删除就行
         */

        // 过期指定卡券
        expireCoupon(cviIDList, overdueTime);

        // 将不需要再执行的任务全部处理掉
        // 成功过期卡券的任务ID集合（不需要再次执行了）
        List<Long> taskOkIDList = new ArrayList<>();
        // 执行失败的任务ID集合（之后可能还会有执行的时候）
        List<Long> taskNoIDList = new ArrayList<>();

        taskResultHandle(taskOkIDList, taskNoIDList, taskList, cviIDList, overdueTime);

        // 完成本批次的过期任务
        finishTask(taskOkIDList, taskNoIDList);

        return taskList.size();
    }

    /**
     * 过期指定卡券
     *
     * @param cviIDList   卡券ID集合
     * @param overdueTime 过期时间
     */
    private void expireCoupon(List<Long> cviIDList, LocalDateTime overdueTime) {
        var cviList = cardVoucherInfoRepositoryAsync.getExpiredCouponByIds(cviIDList, overdueTime);
        if (cviList == null || cviList.isEmpty()) {
            return;
        }

        var cviIDExpireList = cviList.stream().map(CardVoucherInfoV2::getId).collect(Collectors.toList());
        // 将卡券过期掉
        cardVoucherInfoRepositoryAsync.expiredCoupon(cviIDExpireList, overdueTime);

        // 券过期后续处理
        couponExpireFollowHandle(cviList);
    }

    /**
     * 券过期后续处理
     *
     * @param cviList 券表信息
     */
    public void couponExpireFollowHandle(List<CardVoucherInfoV2> cviList) {
        // 将已过期的券保存在任务表中，有部分业务系统需要推送通知
        saveExpiredCoupon(cviList);

        // 将过期成功的券生成对应的生命周期并保存
        saveCouponLife(cviList);

        // 保存券过期状态变更的通知任务
        taskService.saveCouponUseStateNotifyTaskV2(cviList, CouponChangeType.Expire);
    }

    /**
     * 任务执行结果分类
     *
     * @param taskOkIDList 成功的任务ID集合
     * @param taskNoIDList 失败的任务ID集合
     * @param taskList     本批次任务集合
     * @param cviIDList    本批次任务对应的所有券ID集合
     * @param overdueTime  券过期时间
     */
    private void taskResultHandle(List<Long> taskOkIDList, List<Long> taskNoIDList,
                                  List<CouponExpireTask> taskList, List<Long> cviIDList, LocalDateTime overdueTime) {
        var cviAllList = cardVoucherInfoRepositoryAsync.getListByIdsExpire(cviIDList);
        var cviAllDic = cviAllList.stream().collect(Collectors.toMap(CardVoucherInfoV2::getId, x -> x));
        for (CouponExpireTask task : taskList) {
            // 防止券表中有券数据被删除了，过期任务表中数据对不上
            if (!cviAllDic.containsKey(task.getCviiD())) {
                taskOkIDList.add(task.getId());
                continue;
            }

            var cvi = cviAllDic.get(task.getCviiD());
            var useState = CouponBusiness.getExpireState(cvi.getUseState(), cvi.getOverdueTime());
            if (cvi.getOverdueTime().isBefore(overdueTime) || cvi.getOverdueTime().isEqual(overdueTime) &&
                    (useState == UseCouponState.Used.getCode() || useState == UseCouponState.Abandoned.getCode()
                            || useState == UseCouponState.Expire.getCode() || useState == UseCouponState.GroupbuyCancel.getCode())) {
                taskOkIDList.add(task.getId());
            } else {
                taskNoIDList.add(task.getId());
            }
        }
    }

    /**
     * 完成本批次的过期任务
     *
     * @param taskOkIDList 执行成功的任务
     * @param taskNoIDList 执行失败的任务
     */
    private void finishTask(List<Long> taskOkIDList, List<Long> taskNoIDList) {
        // 将执行完成的任务删除
        if (taskOkIDList != null && !taskOkIDList.isEmpty()) {
            couponExpireTaskRepository.deleteByIds(taskOkIDList);
        }
        // 将可能还要执行的任务打上标记
        if (taskNoIDList != null && !taskNoIDList.isEmpty()) {
            couponExpireTaskRepository.updateProcessed(taskNoIDList);
        }
    }

    /**
     * 券过期通知业务需排除的发券渠道
     * 因为此业务目前是专供团购使用，其他大批量发券渠道也会大批量过期券，导致团购发的券过期调用慢了，所以需要排除掉
     * 9： 后台发券（CouponChangeChannelV2.MPSendCoupon）
     * 22：后台发券（CouponChangeChannelV2.MarketingAutomationActive）
     * 28：后台发券（CouponChangeChannelV2.MarketingAutomationActive_Group）
     */
    private final List<Long> expireNoticeExcludeList = List.of(9L, 22L, 28L);

    /**
     * 需要券过期通知业务的发券渠道
     */
    private final List<Long> expireNoticeIncludeList = List.of(4L);

    /**
     * 将已过期的券保存在任务表中，有部分业务系统需要推送通知
     * 4 团购 CouponChangeChannelV2.Groupbuy
     *
     * @param couponList 已过期的券实体
     */
    private void saveExpiredCoupon(List<CardVoucherInfoV2> couponList) {
        if (couponList == null || couponList.isEmpty()) {
            return;
        }

        List<CouponExpiredNoticeTask> cenTaskList = new ArrayList<>();
        try {
            for (CardVoucherInfoV2 coupon : couponList) {
                if (!expireNoticeIncludeList.contains(coupon.getPutInChannelID())) {
                    continue;
                }

                var task = new CouponExpiredNoticeTask();
                task.setNodeID(coupon.getSendNodeId());
                task.setBussinessID(coupon.getBussinessID());
                task.setCviiD(coupon.getId());
                task.setPutInChannelID(coupon.getPutInChannelID());
                task.setTraceID(coupon.getTraceID());
                task.setOverdueTime(coupon.getOverdueTime());
                cenTaskList.add(task);
            }
            couponExpiredNoticeTaskRepositoryAsync.addBatch(cenTaskList);
        } catch (Exception ignored) {
        }
    }

    /**
     * 生成过期成功的券的生命周期并保存
     *
     * @param couponList 券列表
     */
    private void saveCouponLife(List<CardVoucherInfoV2> couponList) {
        if (couponList == null || couponList.isEmpty()) {
            return;
        }

        var nowTime = LocalDateTime.now();
        List<CouponLifeCycle> couponyLifeList = new ArrayList<>();
        try {
            for (CardVoucherInfoV2 coupon : couponList) {
                var lifeCycle = new CouponLifeCycle();
                // 过期取发放方节点
                lifeCycle.setOperateNodeType(coupon.getSendNodeType());
                lifeCycle.setOperateNodeId(coupon.getSendNodeId());
                lifeCycle.setOperateNodeName(coupon.getSendNodeName());
                lifeCycle.setUserID(coupon.getUserID());
                lifeCycle.setChangeType(CouponChangeType.Expire.getCode());
                lifeCycle.setChangeTime(nowTime);
                lifeCycle.setChangePlatform(CouponChangePlatformV2.Other.getCode());
                lifeCycle.setCardVoucherInfoID(coupon.getId());
                lifeCycle.setCardVoucherRuleID(coupon.getCardVoucherRuleID());
                lifeCycle.setChangePeople("自动过期");
                couponyLifeList.add(lifeCycle);
            }
            couponLifeCycleRepositoryAsync.addList(couponyLifeList);
        } catch (Exception ignored) {
        }
    }
}
