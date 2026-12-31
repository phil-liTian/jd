package com.jd.mallcoo.cardvoucher.ts.service.couponusestate;

import cn.hutool.json.JSONUtil;
import com.jd.mallcoo.cardvoucher.client.open.OpenServiceProxyClient;
import com.jd.mallcoo.cardvoucher.client.open.dto.request.NodeAddNotifyRequest;
import com.jd.mallcoo.cardvoucher.contract.OpenAPIResponse;
import com.jd.mallcoo.cardvoucher.contract.dto.taskz.coupon.OpenUseStateNotifyInfo;
import com.jd.mallcoo.cardvoucher.common.JobResponse;
import com.jd.mallcoo.cardvoucher.entity.basic.PutInChannel;
import com.jd.mallcoo.cardvoucher.entity.task.SendOpenApiFailTask;
import com.jd.mallcoo.cardvoucher.enums.Basic.CouponChangeChannelV2;
import com.jd.mallcoo.cardvoucher.enums.Basic.CouponChangeType;
import com.jd.mallcoo.cardvoucher.enums.CommonEnum;
import com.jd.mallcoo.cardvoucher.clientcode.enums.ClientCodeOpenAPI;
import com.jd.mallcoo.cardvoucher.ts.repository.taskr.SendOpenApiFailTaskRepository;
import com.jd.mallcoo.cardvoucher.ts.service.util.LogUtil;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.time.LocalDateTime;
import java.util.Collections;
import java.util.List;

/**
 * 券状态变更通知 通用能力
 */
@Service
public class UseStateNotifyCommon {

    /**
     * 券状态变更通知开放平台失败任务 - 仓储
     */
    @Autowired
    private SendOpenApiFailTaskRepository sendOpenApiFailTaskRep;

    @Autowired
    private OpenServiceProxyClient openServiceClient;

    @Autowired
    private LogUtil logUtil;

    private static final String NOTIFY_CODE = "StateChange";

    /**
     * 获取渠道
     *
     * @param picList 渠道集合
     * @param picID   券上面的渠道ID
     * @return 渠道枚举值
     */
    CouponChangeChannelV2 getChangeChannel(List<PutInChannel> picList, long picID) {
        PutInChannel putInChannel = picList.stream().filter(x -> x.getId() == picID).findFirst().orElse(null);
        return putInChannel == null ? CouponChangeChannelV2.None
                : CommonEnum.getEnum(putInChannel.getChannelEnumValue(), CouponChangeChannelV2.class);
    }

    /**
     * 通知发送给开放平台
     *
     * @param nodeId     核销方节点ID
     * @param priority   优先级，0-低 1-高。此字段标志着该笔通知是否走快速通道
     * @param changeType 券状态变更类型
     * @param jsonData   JSON格式的业务回调数据
     */
    void sendOpenApi(long nodeId, int priority, CouponChangeType changeType, String jsonData) {
        OpenUseStateNotifyInfo info = new OpenUseStateNotifyInfo();
        info.setChangeType(changeType.getCode());
        info.setBizData(jsonData);

        String bizData = JSONUtil.toJsonStr(info);

        JobResponse<String> callResult = callOpenApi(nodeId, priority, bizData);
        // 成功则直接返回
        if (callResult.Code == ClientCodeOpenAPI.Success.getCode()) {
            return;
        }

        // 否则走失败重试逻辑
        addSendOpenApiFailTask(nodeId, priority, bizData, callResult.Message);
    }

    /**
     * 调用开放平台
     *
     * @param nodeId   核销方节点ID
     * @param priority 优先级
     * @param jsonData 业务数据
     * @return 调用结果
     */
    JobResponse<String> callOpenApi(long nodeId, int priority, String jsonData) {
        // 开放平台通知
        NodeAddNotifyRequest notifyRequest = new NodeAddNotifyRequest();
        notifyRequest.setNotifyCode(NOTIFY_CODE);
        notifyRequest.setNodeIDList(Collections.singletonList(nodeId));
        notifyRequest.setBizData(jsonData);
        notifyRequest.setSourceSystem("coupon");
        notifyRequest.setPriority(priority);

        OpenAPIResponse<Boolean> result = openServiceClient.addQueue(notifyRequest);
        // 记录日志
        logUtil.logError("CallOpenApi result：【" + JSONUtil.toJsonStr(result) + "】");

        if (result.getCode() != ClientCodeOpenAPI.Success) {
            return JobResponse.bad(null, result.getMessage());
        }
        if (result.getData() == null || !result.getData()) {
            return JobResponse.bad(null, "失败，开放平台返回结果为 null 或者 false");
        }

        return JobResponse.ok(null);
    }

    /**
     * 新增一条通知推送开放平台失败的任务，用于后续重试
     *
     * @param nodeId   核销方节点ID
     * @param priority 优先级
     * @param jsonData 业务数据
     * @param desc     任务执行描述
     */
    void addSendOpenApiFailTask(long nodeId, int priority, String jsonData, String desc) {
        SendOpenApiFailTask task = new SendOpenApiFailTask();
        task.setNodeID(nodeId);
        task.setPriority(priority);
        task.setNotifyCode(NOTIFY_CODE);
        task.setBizData(jsonData);
        task.setDesc(desc);
        task.setCount(0);
        task.setCreateTime(LocalDateTime.now());
        task.setUpdateTime(LocalDateTime.now());

        sendOpenApiFailTaskRep.add(task);
    }
}
