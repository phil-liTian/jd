package com.jd.mallcoo.cardvoucher.ts.service;

import com.jd.mallcoo.boot.starter.tsp.models.TaskScheduleRequest;
import com.jd.mallcoo.boot.starter.tsp.models.TaskScheduleRequestItem;
import com.jd.mallcoo.cardvoucher.client.hangfire.TSPService;
import com.jd.mallcoo.cardvoucher.client.hangfire.request.JobRequestString;
import com.jd.mallcoo.cardvoucher.common.JobResponse;
import com.jd.mallcoo.cardvoucher.entity.couponcenter.CouponAffiliate;
import com.jd.mallcoo.cardvoucher.entity.couponcenter.CouponBeToExpireTimeRecord;
import com.jd.mallcoo.cardvoucher.entity.info.CardVoucherInfo;
import com.jd.mallcoo.cardvoucher.entity.info.CouponLifeCycle;
import com.jd.mallcoo.cardvoucher.entity.rule.MsgTime;
import com.jd.mallcoo.cardvoucher.entity.task.SendCouponFollowUpTask;
import com.jd.mallcoo.cardvoucher.entity.task.SendCouponNoticeTask;
import com.jd.mallcoo.cardvoucher.enums.Basic.CouponChangeType;
import com.jd.mallcoo.cardvoucher.enums.Basic.UseCouponState;
import com.jd.mallcoo.cardvoucher.repository.util.CouponBusiness;
import com.jd.mallcoo.cardvoucher.ts.repository.coupon.CardVoucherInfoRepository;
import com.jd.mallcoo.cardvoucher.ts.repository.coupon.CardVoucherInfoV2Repository;
import com.jd.mallcoo.cardvoucher.ts.repository.coupon.CouponLifeCycleRepository;
import com.jd.mallcoo.cardvoucher.ts.repository.couponcenter.CouponAffiliateRepository;
import com.jd.mallcoo.cardvoucher.ts.repository.couponcenter.CouponBeToExpireTimeRecordRepository;
import com.jd.mallcoo.cardvoucher.ts.repository.statistics.UserGetRuleStatisticsRepository;
import com.jd.mallcoo.cardvoucher.ts.repository.taskr.SendCouponFollowUpTaskRepository;
import com.jd.mallcoo.cardvoucher.ts.repository.taskr.SendCouponNoticeTaskRepository;
import com.jd.mallcoo.cardvoucher.ts.service.expired.CouponExpiredTask;
import com.jd.mallcoo.cardvoucher.ts.service.taskr.TaskService;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.stereotype.Service;

import java.time.LocalDateTime;
import java.time.LocalTime;
import java.util.ArrayList;
import java.util.Arrays;
import java.util.List;
import java.util.Map;
import java.util.stream.Collectors;

/**
 * 发券相关service
 */
@Service
public class SendCouponService {

    @Autowired
    private CardVoucherInfoRepository cardVoucherInfoRepositoryAsync;

    @Autowired
    private CardVoucherInfoV2Repository cardVoucherInfoV2RepositoryAsync;

    @Autowired
    private CouponLifeCycleRepository couponLifeCycleRepositoryAsync;

    @Autowired
    private SendCouponNoticeTaskRepository sendCouponNoticeTaskRepositoryAsync;

    @Autowired
    private SendCouponFollowUpTaskRepository sendCouponFollowUpTaskRepositoryAsync;

    @Autowired
    private CouponBeToExpireTimeRecordRepository couponBeToExpireTimeRecordRepository;

    @Autowired
    private CouponAffiliateRepository couponAffiliateRepositoryAsync;

    @Autowired
    private UserGetRuleStatisticsRepository userGetRuleStatisticsRepository;

    @Autowired
    private StatisticsService statisticsService;

    @Autowired
    private TaskService taskService;

    @Autowired
    private CouponExpiredTask couponExpiredTask;

    @Autowired
    private TSPService hangfireApi;


    @Value("${hangfire.appid.sendcouponfollowuptask:9204005ffde44dd1}")
    private String Hangfire_AppID_SendCouponFollowUpTask;

    @Value("${hangfire.route.sendcouponfollowuptask:Coupon/v1/SendCoupon/FollowUp}")
    private String Hangfire_Route_SendCouponFollowUpTask;

    /**
     * 发券接口后续流程塞入Hangfire的周期性任务 每批次获取的任务数据条数
     */
    private static final int SEND_COUPON_SYNC_HANGFIRE_LIMIT = 500;

    /**
     * 发券接口后续流程塞入Hangfire的周期性任务
     *
     * @return 任务响应
     */
    public JobResponse<String> sendCouponSyncHangfire() {
        // 获取一批待执行的任务
        var taskList = sendCouponFollowUpTaskRepositoryAsync.getWait(SEND_COUPON_SYNC_HANGFIRE_LIMIT);
        if (taskList == null || taskList.isEmpty()) {
            return JobResponse.ok(null, "暂无待处理任务");
        }

        // 将任务推入hangfire
        List<SendCouponFollowUpTask> successTaskList = sendToHangfire(taskList);

        // 标记已处理的任务数据
        if (!successTaskList.isEmpty()) {
            sendCouponFollowUpTaskRepositoryAsync.pressIn(successTaskList.stream().map(SendCouponFollowUpTask::getId).collect(Collectors.toList()));
        }

        return JobResponse.ok(null, String.format("任务处理完成，本次共处理%d条", successTaskList.size()));
    }

    /**
     * 将任务压入hangfire
     *
     * @param taskList 待处理任务集合
     * @return 成功处理的任务集合
     */
    private List<SendCouponFollowUpTask> sendToHangfire(List<SendCouponFollowUpTask> taskList) {
        // 推入hangfire成功的任务集合
        List<SendCouponFollowUpTask> successTaskList = new ArrayList<>(taskList.size());

        // 将任务推入hangfire
        for (SendCouponFollowUpTask task : taskList) {
            TaskScheduleRequest request = new TaskScheduleRequest();
            request.setAppId(Hangfire_AppID_SendCouponFollowUpTask);
            request.setRouteUrl(Hangfire_Route_SendCouponFollowUpTask);
            TaskScheduleRequestItem item = new TaskScheduleRequestItem();
            item.setMallId(0L);
            item.setData(String.valueOf(task.getId()));
            request.setData(Arrays.asList(item));

            var result = hangfireApi.enqueue(request);
            if (result.code==1) {
                successTaskList.add(task);
            }
        }

        return successTaskList;
    }

    /**
     * 发券接口后续步骤补全
     *
     * @param request 请求参数
     * @return 任务响应
     */
    public JobResponse<String> sendCouponFollowUp(JobRequestString request) {
        // 获取对应任务数据
        Long taskId = Long.valueOf(request.getData());
        var task = sendCouponFollowUpTaskRepositoryAsync.getByLock(taskId);
        if (task == null) {
            return taskExistsHandle(taskId);
        }

        // 获取对应批次的券集合数据
        List<CardVoucherInfo> couponList = cardVoucherInfoRepositoryAsync.getListByFollowUp(task.getCouponIDList());
        if (couponList.isEmpty()) {
            return JobResponse.bad(request.getData(), "未获取到对应券数据");
        }

        // 做发券接口后续流程补全
        // 增加发券统计，创建券生命周期
        saveStatistics(couponList, task.getChangeChannel(), task.getChangePlatform(), task.getChangePeopleID(), task.getChangePeople());
        // 领券成功推送消息任务保存
        saveSendNoticeTask(couponList, task.getChangeChannel());
        // 将状态变更需要通知的券保存到 券状态变更通知任务表 中
        taskService.saveCouponUseStateNotifyTask(couponList, CouponChangeType.Receive);

        // 保存券即将过期时间记录
        saveBeToExpireTimeRecord(couponList);

        // 如果发放就过期的券，则直接按照已过期券处理
        couponExpireFollowHandle(task, couponList);

        // 用户领取券数量统计（券模板维度）
        userGetRuleStatistics(couponList);

        // 完成任务
        sendCouponFollowUpTaskRepositoryAsync.finish(task.getId());

        // 返回任务执行成功结果
        return JobResponse.ok(String.valueOf(task.getId()), String.format("任务执行成功，共处理%d条券数据", couponList.size()));
    }

    /**
     * 发券已过期的后续流程处理
     *
     * @param task       任务实体
     * @param couponList 券列表
     */
    private void couponExpireFollowHandle(SendCouponFollowUpTask task, List<CardVoucherInfo> couponList) {
        // 注：此种情况下，已过期服务不会再处理该券的过期后续流程，所以需要在此处手动处理
        List<CardVoucherInfo> couponExpireList = couponList.stream()
                .filter(x -> x.getUseState() == UseCouponState.Expire.getCode() && (x.getOverdueTime().isBefore(task.getCreateTime()) || x.getOverdueTime().isEqual(task.getCreateTime())))
                .collect(Collectors.toList());
        if (couponExpireList.isEmpty()) {
            return;
        }

        // 过期后续流程已迁移至 V2，按券ID重新以 V2 加载后处理
        List<Long> expireIDs = couponExpireList.stream().map(CardVoucherInfo::getId).collect(Collectors.toList());
        var couponExpireV2List = cardVoucherInfoV2RepositoryAsync.getListByIdsExpire(expireIDs);
        couponExpiredTask.couponExpireFollowHandle(couponExpireV2List);
    }

    /**
     * 没有锁定到的任务返回结果处理
     *
     * @param taskID 任务ID
     * @return 任务响应
     */
    private JobResponse<String> taskExistsHandle(Long taskID) {
        boolean taskExists = sendCouponFollowUpTaskRepositoryAsync.existsById(taskID);
        if (taskExists) {
            // 如果任务还存在，则表示已经被锁住了，本次无法执行
            return JobResponse.bad(String.valueOf(taskID), "任务已锁住，本次无法执行");
        } else {
            return JobResponse.ok(String.valueOf(taskID), "未找到到对应任务，直接完成");
        }
    }

    /**
     * 增加发券统计，创建券生命周期
     *
     * @param couponList     发成功的券集合
     * @param changeChannel  发券渠道
     * @param changePlatform 发券平台
     * @param changePeopleID 发券用户ID
     * @param changePeople   发券用户名
     */
    private void saveStatistics(List<CardVoucherInfo> couponList, int changeChannel, int changePlatform,
                                Long changePeopleID, String changePeople) {
        if (couponList == null || couponList.isEmpty()) {
            return;
        }

        List<CouponLifeCycle> coList = new ArrayList<>();
        for (CardVoucherInfo coupon : couponList) {
            // 发券统计（如果有发券方则需要统计）
            statisticsService.sendStatistics(coupon.getMallID(), coupon.getSendShopID(), coupon.getCouponCenterRuleID(), coupon.getSendType());

            // 创建券生命周期
            CouponLifeCycle co = new CouponLifeCycle();
            co.setCardVoucherInfoID(coupon.getId());
            co.setCardVoucherRuleID(coupon.getCouponCenterRuleID());
            co.setChangeChannel(changeChannel);
            co.setChangePeople(changePeople);
            co.setUserID(coupon.getUserID());
            co.setChangePeopleID(changePeopleID);
            co.setChangePlatform(changePlatform);
            co.setChangeTime(coupon.getCreateTime());
            co.setChangeType(CouponChangeType.Receive.getCode());
            co.setMallID(coupon.getMallID());
            co.setOperatMallID(coupon.getMallID());
            co.setOperatMallName(coupon.getMallName());
            co.setGroupID(coupon.getGroupID());
            // 发券方记录（如果有的话）
            co.setOperationType(coupon.getSendType());
            co.setShopID(coupon.getSendShopID());
            coList.add(co);
        }
        // 新增券操作记录
        couponLifeCycleRepositoryAsync.addList(coList);
    }

    /**
     * 领券成功推送消息任务保存
     *
     * @param couponList    发放成功的券列表
     * @param changeChannel 发券渠道
     */
    private void saveSendNoticeTask(List<CardVoucherInfo> couponList, int changeChannel) {
        if (couponList == null || couponList.isEmpty()) {
            return;
        }

        // 无用户券（UserID<=0）没有可推送对象，剔除后不生成领券通知任务
        List<CardVoucherInfo> userCouponList = couponList.stream()
                .filter(x -> x.getUserID() > 0)
                .collect(Collectors.toList());
        if (userCouponList.isEmpty()) {
            return;
        }

        // 同一次发券接口中的MallID肯定是同一个
        Long mallID = userCouponList.get(0).getMallID();

        var couponDic = userCouponList.stream().collect(Collectors.groupingBy(CardVoucherInfo::getUserID));
        List<SendCouponNoticeTask> sendTaskList = new ArrayList<>();
        for (var entry : couponDic.entrySet()) {
            SendCouponNoticeTask model = new SendCouponNoticeTask();
            model.setUserID(entry.getKey());
            model.setMallID(mallID);
            model.setChangeChannel(changeChannel);
            model.setCviList(entry.getValue().stream().map(CardVoucherInfo::getId).collect(Collectors.toList()));
            sendTaskList.add(model);
        }

        sendCouponNoticeTaskRepositoryAsync.addBatch(sendTaskList);
    }

    /**
     * 保存券即将过期时间记录
     *
     * @param couponList 券列表
     */
    private void saveBeToExpireTimeRecord(List<CardVoucherInfo> couponList) {
        List<Long> couponIDs = couponList.stream()
                .filter(CardVoucherInfo::getIsExpireMsg)
                .map(CardVoucherInfo::getId)
                .collect(Collectors.toList());
        if (couponIDs.isEmpty()) {
            return;
        }

        List<CouponAffiliate> affiliateList = couponAffiliateRepositoryAsync.getListForBeToExpireRecord(couponIDs);

        List<CouponBeToExpireTimeRecord> btetRecordList = new ArrayList<>(couponList.size());
        for (CardVoucherInfo coupon : couponList) {
            // 无用户券（UserID<=0）没有可推送对象，不生成过期前推送记录
            if (coupon.getUserID() <= 0) {
                continue;
            }

            CouponAffiliate affiliate = affiliateList.stream()
                    .filter(x -> x.getCouponID()==(coupon.getId()))
                    .findFirst()
                    .orElse(null);
            if (affiliate == null) {
                continue;
            }

            // 获取券过期推送通知的时间配置
            MsgTime expireMsgTime = getExpireMsgTime(affiliate.getExpireMsgTime());

            // 发送时间
            LocalDateTime sendTime = coupon.getOverdueTime().minusDays(expireMsgTime.getAhead()).toLocalDate()
                    .atTime(expireMsgTime.getNoticeTime());
            // 如果已经过了发送时间，则不需要再去推送
            if (sendTime.isBefore(LocalDateTime.now()) || sendTime.isEqual(LocalDateTime.now())) {
                continue;
            }

            CouponBeToExpireTimeRecord btetRecord = new CouponBeToExpireTimeRecord();
            btetRecord.setCouponID(coupon.getId());
            btetRecord.setMallID(coupon.getMallID());
            btetRecord.setUserID(coupon.getUserID());
            btetRecord.setSendTime(sendTime);
            btetRecord.setCreateTime(LocalDateTime.now());
            btetRecordList.add(btetRecord);
        }

        if (!btetRecordList.isEmpty()) {
            couponBeToExpireTimeRecordRepository.addBatch(btetRecordList);
        }
    }

    /**
     * 获取券过期推送通知的时间配置
     *
     * @param expireMsgTime 过期消息时间
     * @return 消息时间配置
     */
    private MsgTime getExpireMsgTime(MsgTime expireMsgTime) {
        if (expireMsgTime != null && expireMsgTime.getNoticeTime() != null) {
            return expireMsgTime;
        }

        // 没有配置通知时间的，则统一按照老逻辑，在固定提前1天的10点通知
        MsgTime defaultTime = new MsgTime();
        defaultTime.setAhead(1);
            defaultTime.setNoticeTime(LocalTime.of(10, 0));
        return defaultTime;
    }

    /**
     * 用户领取券数量统计（券模板维度）
     *
     * @param couponList 券列表
     */
    private void userGetRuleStatistics(List<CardVoucherInfo> couponList) {
        if (couponList == null || couponList.isEmpty()) {
            return;
        }

        // 提前分组聚合保存（无用户券 UserID<=0 不计入用户领取统计）
        var couponGroup = couponList.stream()
                .filter(x -> x.getUserID() > 0)
                .collect(Collectors.groupingBy(x -> new CouponGroupKey(x.getMallID(), x.getCouponCenterRuleID(), x.getUserID())))
                .entrySet()
                .stream()
                .collect(Collectors.toMap(
                        Map.Entry::getKey,
                        e -> e.getValue()
                ));

        // 遍历分组结果
        for (var entry : couponGroup.entrySet()) {
            var key = entry.getKey();
            var vouchers = entry.getValue();
            // 这里的肯定都是猫酷券渠道，所以PlatformType直接传CouponBusiness.PLATFORMTYPE_VALUE
            userGetRuleStatisticsRepository.statistics(key.getMallID(), key.getCouponCenterRuleID(), key.getUserID(),
                    CouponBusiness.PLATFORMTYPE_VALUE, vouchers.size());
        }
    }

    /**
     * 券分组键
     */
    private static class CouponGroupKey {
        private final long mallID;
        private final long couponCenterRuleID;
        private final long userID;

        public CouponGroupKey(long mallID, long couponCenterRuleID, long userID) {
            this.mallID = mallID;
            this.couponCenterRuleID = couponCenterRuleID;
            this.userID = userID;
        }

        public long getMallID() {
            return mallID;
        }

        public long getCouponCenterRuleID() {
            return couponCenterRuleID;
        }

        public long getUserID() {
            return userID;
        }

        @Override
        public boolean equals(Object o) {
            if (this == o) {
                return true;
            }
            if (!(o instanceof CouponGroupKey)) {
                return false;
            }
            CouponGroupKey that = (CouponGroupKey) o;
            return mallID == that.mallID
                    && couponCenterRuleID == that.couponCenterRuleID
                    && userID == that.userID;
        }

        @Override
        public int hashCode() {
            int result = Long.hashCode(mallID);
            result = 31 * result + Long.hashCode(couponCenterRuleID);
            result = 31 * result + Long.hashCode(userID);
            return result;
        }
    }


}
