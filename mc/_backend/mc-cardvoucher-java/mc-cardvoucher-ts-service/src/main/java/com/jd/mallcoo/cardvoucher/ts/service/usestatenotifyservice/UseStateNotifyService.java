//package com.jd.mallcoo.cardvoucher.ts.service.usestatenotifyservice;
//
//import com.jd.mallcoo.cardvoucher.entity.CardVoucherInfo;
//import com.jd.mallcoo.cardvoucher.entity.CouponUseStateNotifyTask;
//import com.jd.mallcoo.cardvoucher.entity.PutInChannel;
//import com.jd.mallcoo.cardvoucher.enums.CouponChangeType;
//import com.jd.mallcoo.cardvoucher.ts.repository.basic.PutInChannelRepositoryAsync;
//import com.jd.mallcoo.cardvoucher.ts.repository.coupon.CardVoucherInfoRepositoryAsync;
//import com.jd.mallcoo.cardvoucher.ts.repository.taskr.CouponUseStateNotifyTaskRepositoryAsync;
//import com.jd.mallcoo.cardvoucher.ts.service.config.ServiceConfig;
//import com.jd.mallcoo.hf.contractmodels.JobRequestString;
//import com.jd.mallcoo.hf.contractmodels.JobResponse;
//import com.jd.mallcoo.hf.staging.StagingRequestString;
//import com.jd.mallcoo.hf.staging.client.factories.StagingServiceFactory;
//import org.springframework.beans.factory.annotation.Autowired;
//import org.springframework.stereotype.Service;
//
//import java.util.ArrayList;
//import java.util.List;
//import java.util.stream.Collectors;
//
///**
// * 券状态变更通知
// */
//@Service
//public class UseStateNotifyService {
//
//    @Autowired
//    private CouponUseStateNotifyTaskRepositoryAsync couponUseStateNotifyTaskRepositoryAsync;
//
//    @Autowired
//    private CardVoucherInfoRepositoryAsync cardVoucherInfoRepositoryAsync;
//
//    @Autowired
//    private PutInChannelRepositoryAsync putInChannelRepositoryAsync;
//
//    /**
//     * 每批次获取的数据量
//     */
//    private static final int LIMIT = 2000;
//
//    /**
//     * 每次写入hangfire的任务数量
//     */
//    private static final int TO_HANGFIRE_COUNT = 20;
//
//    /**
//     * 券节点变更通知任务推入Hangfire
//     *
//     * @return 任务响应
//     */
//    public JobResponse<String> toHangfire() {
//        // 获取一批待执行的任务
//        List<CouponUseStateNotifyTask> taskList = couponUseStateNotifyTaskRepositoryAsync.getBatchWait(LIMIT);
//        if (taskList == null || taskList.isEmpty()) {
//            return JobResponse.ok(null, "暂无待处理任务");
//        }
//
//        // 将任务推入hangfire
//        List<CouponUseStateNotifyTask> successTaskList = sendToHangfire(taskList);
//
//        // 标记已处理的任务数据
//        if (!successTaskList.isEmpty()) {
//            couponUseStateNotifyTaskRepositoryAsync.pressIn(successTaskList.stream().map(CouponUseStateNotifyTask::getID).collect(Collectors.toList()));
//        }
//
//        return JobResponse.ok(null, String.format("任务处理完成，本次共处理%d条", successTaskList.size()));
//    }
//
//    /**
//     * 将任务写入hangfire
//     *
//     * @param taskList 待处理任务集合
//     * @return 成功处理的任务集合
//     */
//    private List<CouponUseStateNotifyTask> sendToHangfire(List<CouponUseStateNotifyTask> taskList) {
//        List<CouponUseStateNotifyTask> successTaskList = new ArrayList<>(taskList.size());
//
//        // 按照 CouponChangeType 分组，然后每组中再把任务分批次
//        var taskLookup = taskList.stream().collect(Collectors.groupingBy(CouponUseStateNotifyTask::getChangeType));
//        for (var entry : taskLookup.entrySet()) {
//            List<CouponUseStateNotifyTask> oneBatchList = new ArrayList<>(TO_HANGFIRE_COUNT);
//            List<CouponUseStateNotifyTask> list = entry.getValue();
//            for (int i = 0; i < list.size() - 1; i++) {
//                oneBatchList.add(list.get(i));
//                // 达到指定数量或者已经是最后一批，则将其推入hangfire
//                int lastI = list.size() - 1; // 当前循环中最后一个 i 的值
//                if (oneBatchList.size() >= TO_HANGFIRE_COUNT || i == lastI) {
//                    var result = StagingServiceFactory.getInstance().send(new StagingRequestString() {{
//                        setAppID(ServiceConfig.HANGFIRE_APPID_USESTATENOTIFYTASK);
//                        setRouteUrl(ServiceConfig.HANGFIRE_ROUTE_USESTATENOTIFYTASK);
//                        setData(oneBatchList.stream().map(CouponUseStateNotifyTask::getID).collect(Collectors.joining(";")));
//                        setSuffix(entry.getKey().toString());
//                    }});
//                    if (result) {
//                        successTaskList.addAll(oneBatchList);
//                    }
//
//                    // 重新进行同步
//                    oneBatchList = new ArrayList<>();
//                }
//            }
//        }
//
//        return successTaskList;
//    }
//
//    /**
//     * 发送通知
//     *
//     * @param request 请求参数
//     * @return 任务响应
//     */
//    public JobResponse<String> notify(JobRequestString request) {
//        // 获取对应任务数据
//        CouponUseStateNotifyTask task = couponUseStateNotifyTaskRepositoryAsync.getByLock(request.getData());
//        if (task == null) {
//            return taskExistsHandle(request.getData());
//        }
//
//        // 获取相关数据
//        CardVoucherInfo coupon = cardVoucherInfoRepositoryAsync.getByID(task.getCVIID());
//        CouponChangeChannelV2 changeChannel = getChangeChannel(coupon.getPutInChannelID());
//
//        // 执行任务
//        JobResponse<String> response = UseStateNotifyFactory.get(task.getChangeType()).notify(task, coupon, changeChannel);
//
//        // 完成任务
//        couponUseStateNotifyTaskRepositoryAsync.finish(task.getID());
//
//        // 返回任务执行结果
//        return response;
//    }
//
//    /**
//     * 没有锁定到的任务返回结果处理
//     *
//     * @param taskID 任务ID
//     * @return 任务响应
//     */
//    private JobResponse<String> taskExistsHandle(String taskID) {
//        boolean taskExists = couponUseStateNotifyTaskRepositoryAsync.existsByID(taskID);
//        if (taskExists) {
//            // 如果任务还存在，则表示已经被锁住了，本次无法执行
//            return JobResponse.bad(taskID, "任务已锁住，本次无法执行");
//        } else {
//            return JobResponse.ok(taskID, "未找到到对应任务，直接完成");
//        }
//    }
//
//    /**
//     * 获取券对应渠道
//     *
//     * @param picID 渠道ID
//     * @return 渠道枚举值
//     */
//    private CouponChangeChannelV2 getChangeChannel(Long picID) {
//        PutInChannel pic = putInChannelRepositoryAsync.get(picID);
//        if (pic == null) {
//            return CouponChangeChannelV2.None;
//        }
//
//        return pic.getChannelEnumValue();
//    }
//}
