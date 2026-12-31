package com.jd.mallcoo.task.core.service.sendcouponline;


import com.jd.mallcoo.common.apidto.hangfire.entity.BatchEnqueueInfoIn;
import com.jd.mallcoo.common.apidto.hangfire.request.BatchStagingRequest;
import com.jd.mallcoo.common.apidto.hangfire.request.JobRequestString;
import com.jd.mallcoo.common.apidto.hangfire.request.StagingRequestString;
import com.jd.mallcoo.common.apidto.hangfire.response.hangfire.JobResponse;
import com.jd.mallcoo.enums.CommonEnum;
import com.jd.mallcoo.enums.taskz.SendCouponState;
import com.jd.mallcoo.pojo.keep.SendCouponTaskDetail_Keep;
import com.jd.mallcoo.pojo.keep.SendCouponTask_Keep;
import com.jd.mallcoo.pojo.taskz.SendCouponTask;
import com.jd.mallcoo.pojo.taskz.SendCouponTaskDetail;
import com.jd.mallcoo.service.contract.APIClientCode;
import com.jd.mallcoo.service.contract.APIResponse;
import com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.model.SendCouponModel;
import com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.param.SendCouponParam;
import com.jd.mallcoo.task.core.client.CouponApi;
import com.jd.mallcoo.task.core.client.HangfireApi;
import com.jd.mallcoo.task.core.objmapping.CouponMapping;
import com.jd.mallcoo.task.core.repository.taskz.*;
import com.jd.mallcoo.task.core.service.core.TSPConfig;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;
import java.util.stream.Collectors;

/**
 * 异步发券任务Service
 */
@Service
public class SendCouponLineService {

    @Autowired
    private SendCouponTaskRepository sendCouponTaskRep;

    @Autowired
    private SendCouponTaskKeepRepository sendCouponTaskKeepRep;

    @Autowired
    private SendCouponTaskDetailRepository sendCouponTaskDetailRep;

    @Autowired
    private SendCouponTaskDetailKeepRepository sendCouponTaskDetailKeepRep;

    @Autowired
    private SendCouponResultInformTaskRepository sendResultInformTaskRep;

    @Autowired
    private CouponApi couponApi;

    @Autowired
    private HangfireApi hangfireApi;

    @Autowired
    private TSPConfig tspConfig;

    /**
     * 任务最大执行次数
     */
    private static final int COUNT_MAX_EXECUTE = 6;

    /**
     * 将待执行的异步发券任务压入Hangfire中的每批次获取数量
     */
    private static final int LIMIT_SEND_COUPON_TO_HF = 200;

    /**
     * 每批次处理的历史异步发券任务数量
     */
    private static final int LIMIT_SEND_COUPON_TO_HISTORY = 100;

    /**
     * 将需要执行的异步发券任务压入hangfire中
     *
     * @return
     */
    public JobResponse<String> sendCouponLineToHF() {
        // 获取一批待执行的任务
        List<SendCouponTask> taskList = sendCouponTaskRep.getBatchWait(LIMIT_SEND_COUPON_TO_HF);
        if (taskList == null || taskList.isEmpty()) {
            return new JobResponse<String>().ok("暂无待处理任务");
        }

        // 处理任务
        List<SendCouponTask> successTaskList = callHandle(tspConfig, taskList);

        // 标记已处理的任务数据
        if (!successTaskList.isEmpty()) {
            sendCouponTaskRep.pressIn(successTaskList.stream().map(SendCouponTask::getId).collect(Collectors.toList()));
        }

        return new JobResponse<String>().ok(String.format("任务处理完成，本次共处理%d条", successTaskList.size()));
    }

    /**
     * 处理hangfire调用
     *
     * @param tspConfig 调度任务配置
     * @param taskList  待处理任务实体集合
     * @return
     */
    private List<SendCouponTask> callHandle(TSPConfig tspConfig, List<SendCouponTask> taskList) {
        List<SendCouponTask> successTaskList = new ArrayList<>();
        // 将任务推入hangfire
        for (SendCouponTask task : taskList) {
            StagingRequestString stagingRequest = new StagingRequestString();
            stagingRequest.setAppId(tspConfig.getSendCouponLineAppID());
            stagingRequest.setRouteUrl(tspConfig.getSendCouponLineRouteUrl());
            stagingRequest.setData(task.getId());
            stagingRequest.setSuffix(SendCouponLinePubService.getChannelSuffix(task.getChangeChannel()));
            stagingRequest.setMallId(task.getMallID());


            var sendResult = hangfireApi.enqueue(stagingRequest);
            if (sendResult.code == APIClientCode.Success.getCode()) {
                successTaskList.add(task);
            }
        }

        return successTaskList;
    }

    /**
     * 执行异步发券
     *
     * @param request
     * @return
     */
    public JobResponse<String> sendLine(JobRequestString request) {
        // 获取对应任务数据
        SendCouponTask task = sendCouponTaskRep.lock(request.getData());
        if (task == null) {
            return taskExistsHandle(request.getData());
        }

        // 获取对应任务明细集合
        List<SendCouponTaskDetail> taskDetailList = sendCouponTaskDetailRep.getListByTask(task.getId());

        // 执行任务
        return callSend(task, taskDetailList);
    }

    /**
     * 调用发券接口
     *
     * @param task
     * @param taskDetailList
     * @return
     */
    private JobResponse<String> callSend(SendCouponTask task, List<SendCouponTaskDetail> taskDetailList) {
        // 调用发券接口进行发券
        try {
            SendCouponParam request = getSendRequest(task, taskDetailList);
            APIResponse<List<SendCouponModel>> response = couponApi.sendCoupon(request);

            // 发券接口返回结果处理
            disposeSendReponse(task, taskDetailList, response);
        } catch (Exception ex) {
            task.setSendState(SendCouponState.SendFail.getCode());
            task.setSendStateMsg(ex.toString());
        }

        // 任务执行结束
        return taskFinish(task, taskDetailList);
    }

    /**
     * 获取发券接口入参对象
     *
     * @param task         任务
     * @param taskDetailList 任务对应明细集合
     * @return
     */
    private SendCouponParam getSendRequest(SendCouponTask task, List<SendCouponTaskDetail> taskDetailList) {
        SendCouponParam request = CouponMapping.INSTANCE.mapSendCouponTaskToSendCouponParam(task);
        request.setUserList(CouponMapping.INSTANCE.mapSendCouponTaskDetailsToSendCouponUserInfos(taskDetailList));
        return request;
    }

    /**
     * 任务执行结束
     *
     * @param task         任务实体
     * @param taskDetailList 任务实体明细集合
     * @return
     */
    private JobResponse<String> taskFinish(SendCouponTask task, List<SendCouponTaskDetail> taskDetailList) {
        task.setUpdateTime(LocalDateTime.now());
        task.setIsLock(false);

        // 任务达最大执行次数处理
        if (task.getSendState() != SendCouponState.SendFinish.getCode()) {
            if (task.getCount() >= COUNT_MAX_EXECUTE) {
                task.setSendState(SendCouponState.SendFinish.getCode());
                task.setSendStateMsg("已达到最大执行次数");
            }
        }

        // 任务明细中记录执行结果
        sendCouponTaskDetailRep.batchFinish(taskDetailList);
        // 结束任务
        sendCouponTaskRep.finish(task);

        // 添加异步发券结果通知任务
        addResultInformTask(task);

        // 拼接返回结果
        if (task.getSendState() == SendCouponState.SendFinish.getCode()) {
            return new JobResponse<String>().ok("任务执行成功");
        } else {
            return new JobResponse<String>().bad("任务执行失败");
        }
    }

    /**
     * 添加异步发券结果通知任务
     *
     * @param task 异步发券任务实体
     * @return
     */
    private void addResultInformTask(SendCouponTask task) {
        if (task.getSendState() != SendCouponState.SendFinish.getCode()) {
            return;
        }

        // 这里需要根据实际类定义创建SendCouponResultInformTask对象
        // 假设有相关的构造函数或setter方法
        // SendCouponResultInformTask resultInformTask = new SendCouponResultInformTask();
        // resultInformTask.setMallID(task.getMallID());
        // resultInformTask.setSCTID(task.getID());
        // resultInformTask.setChangeChannel(task.getChangeChannel());
        // sendResultInformTaskRep.add(resultInformTask);
    }

    /**
     * 发券接口返回结果处理
     *
     * @param task         异步发券任务
     * @param taskDetailList 异步发券任务明细
     * @param response     发券接口返回结果
     */
    private void disposeSendReponse(SendCouponTask task, List<SendCouponTaskDetail> taskDetailList, APIResponse<List<SendCouponModel>> response) {
        if (response == null) {
            return;
        }
        // 是否终结发放流程
        if (isFinal(response.getCode())) {
            task.setSendState(SendCouponState.SendFinish.getCode());
            task.setSendStateMsg(response.getMessage());
            return;
        }

        // 是否全部发放成功
        boolean isAllSuccess = true;
        for (SendCouponTaskDetail sendDetail : taskDetailList) {
            SendCouponModel couponModel = response.getData() != null ? response.getData().stream().filter(x -> x.getTraceID().equals(sendDetail.getTraceID())).findFirst().orElse(null) : null;

            // 未找到对应券的发放结果（没找到结果就肯定是没成功）
            if (couponModel == null) {
                isAllSuccess = false;
                sendDetail.setCode((int) APIClientCode.Unknown.getCode());
                sendDetail.setCodeMsg(response.getMessage());
                continue;
            }

            // 发券结果处理
            sendDetail.setCode((int) couponModel.getCode());
            sendDetail.setCodeMsg(couponModel.getCodeMsg());
            sendDetail.setCouponID(couponModel.getCVIID());
            // 成功
            if (!isSuccess(couponModel.getCode())) {
                isAllSuccess = false;
                continue;
            }
        }

        // 处理异步发券任务最终的发放状态
        setSendState(isAllSuccess, task);
    }

    /**
     * 处理异步发券任务的发放状态
     *
     * @param isAllSuccess 是否全部发放成功
     * @param task
     */
    private void setSendState(boolean isAllSuccess, SendCouponTask task) {
        if (isAllSuccess) {
            task.setSendState(SendCouponState.SendFinish.getCode());
            task.setSendSuccess(true);
        } else {
            task.setSendState(SendCouponState.SendFail.getCode());
        }
        task.setSendStateMsg(CommonEnum.getEnum(task.getSendState(), SendCouponState.class).getDesc());
    }

    /**
     * 是否发放成功
     *
     * @param code 单张券结果
     * @return
     */
    private boolean isSuccess(int code) {
        APIClientCode couponCode = CommonEnum.getEnum(code, APIClientCode.class);
        // 发放成功 或 重复发放
        if (couponCode == APIClientCode.Success || couponCode == APIClientCode.CouponReceive) {
            return true;
        }
        return false;
    }

    private List<APIClientCode> finalCodeList = new ArrayList<APIClientCode>() {{
        add(APIClientCode.ParamError);
        add(APIClientCode.DataOverflow);
        add(APIClientCode.DataError);
    }};

    /**
     * 异步发券任务是否终结（无论如何重试都无法成功，所以无需再重试）
     *
     * @param code
     * @return
     */
    private boolean isFinal(int code) {
        APIClientCode codeEnum = CommonEnum.getEnum(code, APIClientCode.class);
        return finalCodeList.contains(codeEnum);
    }

    /**
     * 没有锁定到的任务返回结果处理
     *
     * @param taskID 任务ID
     * @return
     */
    private JobResponse<String> taskExistsHandle(String taskID) {
        boolean taskExists = sendCouponTaskRep.existsByID(taskID);
        if (taskExists) {
            // 如果任务还存在，则表示已经被锁住或已执行结束了，本次无法执行
            return new JobResponse<String>().bad("任务已锁住或已执行结束，本次无法执行");
        } else {
            return new JobResponse<String>().ok("未找到对应任务，直接完成");
        }
    }

    /**
     * 历史异步发券任务清理
     *
     * @return
     */
    public JobResponse<String> timingClean() {
        // 获取一批待清理的历史任务
        List<SendCouponTask> taskList = sendCouponTaskRep.getBatchHistory(LIMIT_SEND_COUPON_TO_HISTORY);
        if (taskList == null || taskList.isEmpty()) {
            return new JobResponse<String>().ok("暂无待处理任务");
        }

        // 获取其对应的任务明细
        List<String> sctIDs = taskList.stream().map(SendCouponTask::getId).collect(Collectors.toList());
        List<SendCouponTaskDetail> taskDetailList = sendCouponTaskDetailRep.getBatchHistory(sctIDs);

        // 备份数据
        backUps(taskList, taskDetailList);

        return new JobResponse<String>().ok(String.format("数据清理成功，本次共清理Task：%d条，TaskDetail：%d条", taskList.size(), taskDetailList.size()));
    }

    /**
     * 备份数据
     *
     * @param taskList      任务集合
     * @param taskDetailList 任务明细集合
     * @return
     */
    public void backUps(List<SendCouponTask> taskList, List<SendCouponTaskDetail> taskDetailList) {
        // 新增到历史任务表中
        List<SendCouponTask_Keep> taskKeepList = CouponMapping.INSTANCE.mapSendCouponTasksToSendCouponTaskKeeps(taskList);
        sendCouponTaskKeepRep.insertBatch(taskKeepList);

        // 新增到明细历史任务表中
        List<SendCouponTaskDetail_Keep> taskDetailKeepList = CouponMapping.INSTANCE.mapSendCouponTaskDetailsToSendCouponTaskDetailKeeps(taskDetailList);
        sendCouponTaskDetailKeepRep.insertBatch(taskDetailKeepList);

        // 将备份好的历史任务删除
        sendCouponTaskRep.deleteManyByIDs(taskList.stream().map(SendCouponTask::getId).collect(Collectors.toList()));
        // 将备份好的历史明细任务删除
        sendCouponTaskDetailRep.deleteManyByIDs(taskDetailList.stream().map(SendCouponTaskDetail::getId).collect(Collectors.toList()));
    }
}