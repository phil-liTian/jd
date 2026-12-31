package com.jd.mallcoo.cardvoucher.ts.service.mpsend;

import com.jd.mallcoo.cardvoucher.client.messagecenter2.MessageCenter2ProxyApi;
import com.jd.mallcoo.cardvoucher.client.messagecenter2.entity.OrderCollection;
import com.jd.mallcoo.cardvoucher.client.messagecenter2.entity.UserAuth;
import com.jd.mallcoo.cardvoucher.client.messagecenter2.request.NodeSendMessageRequest;
import com.jd.mallcoo.cardvoucher.client.messagecenter2.response.NodeSendMessageResponse;
import com.jd.mallcoo.cardvoucher.entity.sendcoupon.MPPutInCouponRule;
import com.jd.mallcoo.cardvoucher.entity.task.MpSendMsgGroupTask;
import com.jd.mallcoo.cardvoucher.entity.task.MpSendUserMsgTask;
import com.jd.mallcoo.cardvoucher.common.JobResponse;
import com.jd.mallcoo.cardvoucher.enums.Client.Code;
import com.jd.mallcoo.cardvoucher.enums.Task.TaskStatusEnum;
import com.jd.mallcoo.cardvoucher.ts.repository.mpsendcoupon.MPPutInCouponRuleRepository;
import com.jd.mallcoo.cardvoucher.ts.repository.taskr.MpSendMsgGroupTaskRepository;
import com.jd.mallcoo.cardvoucher.ts.repository.taskr.MpSendUserMsgTaskRepository;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.HashMap;
import java.util.List;
import java.util.Map;
import java.util.stream.Collectors;

/**
 * 后台发券 发放结束后发送消息通知service
 */
@Service
public class MpSendMsgService {

    @Autowired
    private MPPutInCouponRuleRepository mpPutInCouponRuleRepositoryAsync;

    @Autowired
    private MpSendMsgGroupTaskRepository mpSendMsgGroupTaskRepository;

    @Autowired
    private MpSendUserMsgTaskRepository mpSendUserMsgTaskRepository;

    @Autowired
    private MessageCenter2ProxyApi messageCenter2ProxyApi;

    /**
     * 卡券模块标识
     */
    private static final String MODULE_ID = "cardvoucher";

    /**
     * 后台发券全部发放成功后给用户发消息节点标识
     */
    private static final String NODE_ID = "couponmpsend";

    /**
     * 后台发券-启动用户发消息任务的任务 最大执行次数
     */
    private static final int LIFTBANUSERTASK_MAX_COUNT = 3;

    /**
     * 后台发券-启动用户发消息任务的任务 每批次获取的要解禁的任务数量
     */
    private static final int LIFTBANUSERTASK_BATCH_LIMIT = 2000;

    /**
     * 后台发券 - 用户发券成功后发消息任务 最大执行次数
     */
    private static final int SENDUSERMSGTASK_MAX_COUNT = 3;

    /**
     * 后台发券 - 用户发券成功后发消息任务 每批次获取的最大任务数
     */
    private static final int SENDUSERMSGTASK_LIMIT = 1000;


    /**
     * 后台发券 - 用户发消息解禁任务
     *
     * @return 任务响应
     */
    public JobResponse<String> liftBanUserTask() {
        // 获取一条待处理任务
        MpSendMsgGroupTask task = mpSendMsgGroupTaskRepository.getWait(LIFTBANUSERTASK_MAX_COUNT);
        if (task == null) {
            return JobResponse.ok(null, "未获取到任何需处理任务");
        }

        int count = 0;
        // 分批次解禁任务
        for (int i = 0; i < 100; i++) {
            // 获取一批待解禁任务
            List<MpSendUserMsgTask> msumTaskList = mpSendUserMsgTaskRepository.getListByNeedNotHandle(task.getMpPutInCouponRuleID(), LIFTBANUSERTASK_BATCH_LIMIT);
            if (msumTaskList.isEmpty()) {
                break;
            }

            // 将这批任务解禁
            mpSendUserMsgTaskRepository.lifeBanByIds(msumTaskList.stream().map(MpSendUserMsgTask::getId).collect(Collectors.toList()));

            count += msumTaskList.size();
        }

        // 任务执行结束
        mpSendMsgGroupTaskRepository.finish(task.getId(), String.format("处理完成，一共解禁了 %d 条任务", count), TaskStatusEnum.Success.getCode(), null);

        return JobResponse.ok(null, String.format("处理完成，mppicrID：%d，一共解禁了 %d 条任务", task.getMpPutInCouponRuleID(), count));
    }

    /**
     * 后台发券 - 用户发券成功后发消息任务
     *
     * @return 任务响应
     */
    public JobResponse<String> sendUserMsgTask() {
        // 获取一批待处理任务
        List<MpSendUserMsgTask> taskList = mpSendUserMsgTaskRepository.getWaitList(SENDUSERMSGTASK_MAX_COUNT, SENDUSERMSGTASK_LIMIT);
        if (taskList.isEmpty()) {
            return JobResponse.ok(null, "未获取到任何需处理任务");
        }

        var mppicrIds = taskList.stream().map(MpSendUserMsgTask::getMpPutInCouponRuleID).distinct().collect(Collectors.toList());
        List<MPPutInCouponRule> mppicrList = mpPutInCouponRuleRepositoryAsync.getListByIds(mppicrIds);

        int successCount = 0;
        for (MpSendUserMsgTask task : taskList) {
            MPPutInCouponRule mppicr = mppicrList.stream().filter(x -> x.getId() == (task.getMpPutInCouponRuleID())).findFirst().orElse(null);
//            if (mppicr == null) {
//                continue;
//            }
            JobResponse<String> taskResult = handleMpSendUserMsgTask(task, mppicr);
            // 成功
            if (taskResult.Code == Code.Success.getCode()) { // Code.Success
                successCount++;
                mpSendUserMsgTaskRepository.finish(task.getId(), taskResult.Message, TaskStatusEnum.Success, null);
            } else {
                // 失败
                mpSendUserMsgTaskRepository.finish(task.getId(), taskResult.Message, TaskStatusEnum.Fail, LocalDateTime.now().plusMinutes(1));
            }
        }

        return JobResponse.ok(null, String.format("恭喜，执行完成，本次共获取到 %d 条任务，实际执行成功 %d 条", taskList.size(), successCount));
    }

    /**
     * 处理一条发送消息任务
     *
     * @param task   任务实体
     * @param mppicr 后台发券规则实体
     * @return 任务响应
     */
    private JobResponse<String> handleMpSendUserMsgTask(MpSendUserMsgTask task, MPPutInCouponRule mppicr) {
        // 实际实现需要接入消息中心服务
        NodeSendMessageRequest msgRequest = getMsgRequest(task, mppicr);
        ResultVO<NodeSendMessageResponse> msgResponse = messageCenter2ProxyApi.sendMessage(msgRequest);
        return JobResponse.create("", msgResponse.code, msgResponse.msg);
    }

    /**
     * 获取消息发送接口入参对象
     *
     * @param task   任务实体
     * @param mppicr 后台发券规则实体
     * @return 消息请求对象
     */
    private static NodeSendMessageRequest getMsgRequest(MpSendUserMsgTask task, MPPutInCouponRule mppicr) {
        // 步骤1：格式化
        DateTimeFormatter formatter = DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss");
        String formattedTime = mppicr.getPutInTimeEnd().format(formatter);

        // 步骤2：解析回 LocalDateTime
        LocalDateTime sendTime = LocalDateTime.parse(formattedTime, formatter);

        Map<String, String> pars = new HashMap<>(4);
        pars.put("mallId", task.getNodeID() + "");
        pars.put("puttitle", mppicr.getTitle());
        pars.put("sendtime", sendTime.format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss")));
        pars.put("successcount", task.getSuccessCount() + "");

        NodeSendMessageRequest msgRequest = new NodeSendMessageRequest();
        msgRequest.setModule(MODULE_ID);
        msgRequest.setEvent(NODE_ID);
        msgRequest.setNodeID(task.getNodeID());

        // 设置订单信息
        OrderCollection order = new OrderCollection();
        order.setBusinessId(String.valueOf(task.getId()));
        msgRequest.setOrder(order);

        msgRequest.setParameters(pars);
        // 设置用户认证信息
        UserAuth userAuth = new UserAuth();
        userAuth.setUserId(task.getUserID());
        msgRequest.setUserAuth(userAuth);
//        msgRequest.setExtConfig();


        return msgRequest;
    }
}
