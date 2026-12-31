package com.jd.mallcoo.task.core.service.sendcouponline;


import com.fasterxml.jackson.core.type.TypeReference;
import com.jd.mallcoo.common.apidto.hangfire.request.JobRequestString;
import com.jd.mallcoo.common.apidto.hangfire.request.StagingRequestString;
import com.jd.mallcoo.common.apidto.hangfire.response.hangfire.JobResponse;
import com.jd.mallcoo.common.component.HttpCommon;
import com.jd.mallcoo.common.component.channel.ChannelUrl;
import com.jd.mallcoo.common.utils.JsonUtil;
import com.jd.mallcoo.enums.basic.CouponChangeChannelV2;
import com.jd.mallcoo.pojo.info.CardVoucherInfo;
import com.jd.mallcoo.pojo.taskz.SendCouponResultInformTask;
import com.jd.mallcoo.pojo.taskz.SendCouponTask;
import com.jd.mallcoo.pojo.taskz.SendCouponTaskDetail;
import com.jd.mallcoo.service.contract.APIClientCode;
import com.jd.mallcoo.service.contract.APIResponse;
import com.jd.mallcoo.service.inner.contract.v1.taskz.entity.ChannelInformEntity_In;
import com.jd.mallcoo.service.inner.contract.v1.taskz.param.ChannelInformParam;
import com.jd.mallcoo.task.core.client.HangfireApi;
import com.jd.mallcoo.task.core.objmapping.CouponMapping;
import com.jd.mallcoo.task.core.repository.coupon.CardVoucherInfoRepository;
import com.jd.mallcoo.task.core.repository.taskz.SendCouponResultInformTaskRepository;
import com.jd.mallcoo.task.core.repository.taskz.SendCouponTaskDetailRepository;
import com.jd.mallcoo.task.core.repository.taskz.SendCouponTaskRepository;
import com.jd.mallcoo.task.core.service.core.TSPConfig;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.http.client.HttpComponentsClientHttpRequestFactory;
import org.springframework.stereotype.Service;
import org.springframework.web.client.RestTemplate;

import java.util.ArrayList;
import java.util.List;
import java.util.stream.Collectors;

/**
 * 异步发券结果通知service
 */
@Service
public class SendCouponResultInformService {

    @Autowired
    private SendCouponResultInformTaskRepository sendResultTaskRep;

    @Autowired
    private SendCouponTaskRepository sendCouponTaskRep;

    @Autowired
    private SendCouponTaskDetailRepository sendCouponTaskDetailRep;

    @Autowired
    private CardVoucherInfoRepository couponRep;

    @Autowired
    private HangfireApi hangfireApi;

    @Autowired
    private TSPConfig tspConfig;

    @Autowired
    private HttpCommon httpCommon;

    /**
     * 每批次获取的任务条数
     */
    private static final int LIMIT_SEND_RESULT_INFORM_TO_HF = 200;

    /**
     * 将异步发券结果通知任务压入hangfire中
     *
     * @return
     */
    public JobResponse<String> sendResultToHF() {
        // 获取一批待执行的任务
        List<SendCouponResultInformTask> taskList = sendResultTaskRep.getBatchWait(LIMIT_SEND_RESULT_INFORM_TO_HF);
        if (taskList == null || taskList.isEmpty()) {
            return new JobResponse<String>().ok("暂无待处理任务");
        }

        // 处理任务
        List<SendCouponResultInformTask> successTaskList = callHandle(tspConfig, taskList);

        // 标记已处理的任务数据
        if (!successTaskList.isEmpty()) {
            sendResultTaskRep.pressIn(successTaskList.stream().map(SendCouponResultInformTask::getId).collect(Collectors.toList()));
        }

        return new JobResponse<String>().ok(String.format("任务处理完成，本次共处理%d条", successTaskList.size()));
    }

    /**
     * 处理任务
     *
     * @param tspConfig
     * @param taskList
     * @return
     */
    private List<SendCouponResultInformTask> callHandle(TSPConfig tspConfig, List<SendCouponResultInformTask> taskList) {
        List<SendCouponResultInformTask> successTaskList = new ArrayList<>();

        // 将任务推入hangfire
        for (SendCouponResultInformTask task : taskList) {
            StagingRequestString stagingRequest = new StagingRequestString();
            stagingRequest.setAppId(tspConfig.getSendCouponResultInformAppID());
            stagingRequest.setRouteUrl(tspConfig.getSendCouponResultInformRouteUrl());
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
     * 通知对应业务
     *
     * @param request
     * @return
     */
    public JobResponse<String> inform(JobRequestString request) {
        // 获取对应任务数据
        SendCouponResultInformTask task = sendResultTaskRep.lock(request.getData());
        if (task == null) {
            return taskExistsHandle(request.getData());
        }

        // 通知渠道
        return callChannel(task);
    }

    /**
     * 调用业务
     *
     * @param task
     * @return
     */
    private JobResponse<String> callChannel(SendCouponResultInformTask task) {
        // 获取通知对应的异步发券任务
        SendCouponTask sendTask = sendCouponTaskRep.getByID(task.getSCTID());
        if (sendTask == null) {
            sendResultTaskRep.success(task.getId());
            return new JobResponse<String>().ok("未找到对应异步发券任务，直接完成");
        }
        List<SendCouponTaskDetail> taskDetailList = sendCouponTaskDetailRep.getListByTask(sendTask.getId());

        // 获取其对应的券数据
        List<Long> couponIDs = taskDetailList.stream()
                .filter(x -> x.getCouponID() > 0)
                .map(SendCouponTaskDetail::getCouponID)
                .distinct()
                .collect(Collectors.toList());
        List<CardVoucherInfo> couponList = couponRep.getListBySend(couponIDs);

        // 接口入参拼接
        ChannelInformParam request = packageRequest(sendTask, taskDetailList, couponList);

        // 调用业务接口进行通知
        return callChannelInform(task.getId(), task.getChangeChannel(), sendTask.getSendResultInformUrl(), request);
    }

    /**
     * 调用渠道对应接口通知
     *
     * @param taskID            任务ID
     * @param channel           渠道
     * @param sendResultInformUrl 回调通知url
     * @param request           接口请求DTO
     * @return
     */
    private JobResponse<String> callChannelInform(String taskID, int channel, String sendResultInformUrl, ChannelInformParam request) {
        try {
            APIResponse response = null;
            // 当业务有传入回调url时直接使用该url回调，当没有传入时，使用配置的url进行回调
            if (sendResultInformUrl != null && !sendResultInformUrl.trim().isEmpty()) {
                response = invokeUrl(channel, sendResultInformUrl, request);
            } else {
                response = invokeUrl(channel, ChannelUrl.SendLineInform_Url, request);
            }

            if (response.getCode() == APIClientCode.Success.getCode()) {
                sendResultTaskRep.success(taskID);
                return new JobResponse<String>().ok("任务执行成功");
            }

            return new JobResponse<String>().bad(String.format("任务执行失败：Code：%s，Message：%s", response.getCode(), response.getMessage()));
        } catch (Exception ex) {
            sendResultTaskRep.fail(taskID);
            return new JobResponse<String>().bad("任务执行失败：" + ex.toString());
        }
    }

    /**
     * 组装异步发券结果
     *
     * @param sendTask      异步发券任务
     * @param taskDetailList 异步发券任务明细
     * @param couponList    发券实体集合
     * @return
     */
    private ChannelInformParam packageRequest(SendCouponTask sendTask, List<SendCouponTaskDetail> taskDetailList, List<CardVoucherInfo> couponList) {
        ChannelInformParam informResult = new ChannelInformParam();
        informResult.setResultInformList(new ArrayList<>());

        for (SendCouponTaskDetail sendDetail : taskDetailList) {
            ChannelInformEntity_In informModel = null;

            CardVoucherInfo coupon = couponList.stream()
                    .filter(x -> x.getId() == sendDetail.getCouponID())
                    .findFirst()
                    .orElse(null);
            if (coupon != null) {
                informModel = CouponMapping.INSTANCE.mapCardVoucherInfoToChannelInformEntityIn(coupon);
                informModel.setCode(sendDetail.getCode());
                informModel.setCodeMsg(sendDetail.getCodeMsg());
            } else {
                informModel = CouponMapping.INSTANCE.mapSendCouponTaskDetailToChannelInformEntityIn(sendDetail);
                // 需要根据实际映射关系设置属性
                informModel.setMallID(sendTask.getMallID());
            }

            informResult.getResultInformList().add(informModel);
        }

        return informResult;
    }

    /**
     * 没有锁定到的任务返回结果处理
     *
     * @param taskID 任务ID
     * @return
     */
    private JobResponse<String> taskExistsHandle(String taskID) {
        boolean taskExists = sendResultTaskRep.existsByID(taskID);
        if (taskExists) {
            // 如果任务还存在，则表示已经被锁住了，本次无法执行
            return new JobResponse<String>().bad("任务已锁住，本次无法执行");
        } else {
            return new JobResponse<String>().ok("未找到对应任务，直接完成");
        }
    }

    /**
     * 调用渠道通知方法
     *
     * @param url
     * @param request
     * @return
     */
    private APIResponse invokeUrl(int channel, String url, ChannelInformParam request) {
        try {
            String bodyString = httpCommon.chanelInvoke(channel, url, request);
            APIResponse response = JsonUtil.string2Obj(bodyString, new TypeReference<APIResponse>() {
            });
            return response;
        } catch (Exception ex) {
            APIResponse response = new APIResponse();
            response.setCode(APIClientCode.Unknown.getCode());
            response.setMessage(ex.getMessage());
            return response;
        }
    }
}