package com.jd.mallcoo.task.core.service.couponpushmsg;

import com.jd.mallcoo.common.apidto.hangfire.response.hangfire.JobResponse;
import com.jd.mallcoo.common.apidto.messagecenter2.entity.ExtConfig;
import com.jd.mallcoo.common.apidto.messagecenter2.entity.OrderCollection;
import com.jd.mallcoo.common.apidto.messagecenter2.entity.UserAuth;
import com.jd.mallcoo.common.apidto.messagecenter2.request.SendMessageRequest;
import com.jd.mallcoo.common.serviceclientcode.ClientCode_OpenAPI;
import com.jd.mallcoo.enums.CommonEnum;
import com.jd.mallcoo.enums.basic.CardVoucherType;
import com.jd.mallcoo.pojo.info.CardVoucherInfo;
import com.jd.mallcoo.pojo.info.CouponBeToExpireTimeRecord;
import com.jd.mallcoo.pojo.taskz.CouponBeToExpireMsgTask;
import com.jd.mallcoo.task.core.client.MessageCenter2Api;
import com.jd.mallcoo.task.core.repository.coupon.CardVoucherInfoRepository;
import com.jd.mallcoo.task.core.repository.coupon.CouponBeToExpireTimeRecordRepository;
import com.jd.mallcoo.task.core.repository.taskz.CouponBeToExpireMsgTaskRepository;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.time.LocalDateTime;
import java.util.*;

/**
 * 券过期消息通知 2.0 service
 */
@Service
public class BeToExpirePushMsgService {

    //region 服务注入
    /// <summary>
    /// 券即将过期时间记录表 仓储
    /// </summary>
    @Autowired
    private CouponBeToExpireTimeRecordRepository beToExpireTimeRecordRep;

    /// <summary>
    /// 券明细 仓储
    /// </summary>
    @Autowired
    private CardVoucherInfoRepository couponRep;

    /// <summary>
    /// 券过期消息通知任务仓储实例
    /// </summary>
    @Autowired
    private CouponBeToExpireMsgTaskRepository couponExpireMsgTaskRep;

    @Autowired
    private MessageCenter2Api messageCenter2Api;
    //endregion

    /// <summary>
    /// 聚合需通知的即将过期券任务-每批次获取已过期券的数量
    /// </summary>
    private static final int LIMIT_GET_EXPIRE_COUPON = 10000;

    /// <summary>
    /// 即将过期消息通知推送任务-每批次获取的待处理任务数量
    /// </summary>
    private static final int LIMIT_GET_WAIT_TASK = 100;

    /// <summary>
    /// 卡券模块标识
    /// </summary>
    private static final String MODULE_ID = "cardvoucher";

    /// <summary>
    /// 券过期推送节点标识
    /// </summary>
    private static final String NODE_ID = "cardexpire";

    //region 聚合需通知的即将过期券任务

    /// <summary>
    /// 聚合需通知的即将过期券任务
    /// </summary>
    /// <returns></returns>
    public JobResponse<String> expireAggregate() {
        //获取一批待处理数据
        List<CouponBeToExpireTimeRecord> cbtetRecordList = beToExpireTimeRecordRep.getListBySend(LIMIT_GET_EXPIRE_COUPON);
        if (cbtetRecordList.isEmpty()) {
            return new JobResponse<String>().ok("未获取到即将过期需要通知的券数据");
        }

        //获取其对应券信息
        List<Long> couponIDs = new ArrayList<>();
        for (CouponBeToExpireTimeRecord record : cbtetRecordList) {
            couponIDs.add(record.getCouponID());
        }
        List<CardVoucherInfo> couponList = couponRep.getListByUseState(couponIDs);
        //获取其中实际需要处理的券发放记录（先拿全量任务去获取实际要发消息的券，再拿券去反向过滤任务，以此获取到实际需要处理的券）
        List<CouponBeToExpireTimeRecord> needCbtetRecordList = new ArrayList<>();
        List<Long> couponIdList = new ArrayList<>();
        for (CardVoucherInfo coupon : couponList) {
            couponIdList.add(coupon.getId());
        }
        for (CouponBeToExpireTimeRecord record : cbtetRecordList) {
            if (couponIdList.contains(record.getCouponID())) {
                needCbtetRecordList.add(record);
            }
        }

        //时间天标识
        int day = Integer.parseInt(LocalDateTime.now().toString().substring(0, 10).replace("-", ""));
        //每批次处理的用户字典（分组：MallID + UserID）
        Map<String, List<CardVoucherInfo>> batchCouponDic = new HashMap<>();

        // 使用复合键分组
        Map<String, List<CouponBeToExpireTimeRecord>> batchRecordLookUp = new HashMap<>();
        for (CouponBeToExpireTimeRecord record : needCbtetRecordList) {
            String key = record.getMallID() + "_" + record.getUserID() + "_" + record.getSendTime();
            if (!batchRecordLookUp.containsKey(key)) {
                batchRecordLookUp.put(key, new ArrayList<>());
            }
            batchRecordLookUp.get(key).add(record);
        }

        for (Map.Entry<String, List<CouponBeToExpireTimeRecord>> entry : batchRecordLookUp.entrySet()) {
            List<Long> itemCouponIDs = new ArrayList<>();
            for (CouponBeToExpireTimeRecord record : entry.getValue()) {
                itemCouponIDs.add(record.getCouponID());
            }
            List<CardVoucherInfo> itemCouponList = new ArrayList<>();
            for (CardVoucherInfo coupon : couponList) {
                if (itemCouponIDs.contains(coupon.getId())) {
                    itemCouponList.add(coupon);
                }
            }
            batchCouponDic.put(entry.getKey(), itemCouponList);
        }

        //将聚合好的券消息保存成任务
        int taskCount = handleBatchMsg(day, batchCouponDic);

        //将处理完成的记录完成
        List<String> ids = new ArrayList<>();
        for (CouponBeToExpireTimeRecord record : cbtetRecordList) {
            ids.add(record.getId());
        }
        beToExpireTimeRecordRep.finish(ids);

        return new JobResponse<String>().ok(String.format("处理完成，本次共获取到 %d 条待发放记录，过滤后获取到 %d 张需通知券，实际生成 %d 条推送任务",
                cbtetRecordList.size(), couponList.size(), taskCount));
    }

    /// <summary>
    /// 处理一批消息
    /// </summary>
    /// <param name="day">时间天标识</param>
    /// <param name="batchCouponDic">当前批次券数据</param>
    /// <returns></returns>
    private int handleBatchMsg(int day, Map<String, List<CardVoucherInfo>> batchCouponDic) {
        List<CouponBeToExpireMsgTask> taskList = new ArrayList<>(batchCouponDic.size());

        // 解析复合键并创建任务
        for (Map.Entry<String, List<CardVoucherInfo>> entry : batchCouponDic.entrySet()) {
            String[] keyParts = entry.getKey().split("_");
            long mallID = Long.parseLong(keyParts[0]);
            long userID = Long.parseLong(keyParts[1]);
            LocalDateTime sendTime = LocalDateTime.parse(keyParts[2]);

            //获取通知消息任务实体并加入任务集合
            taskList.add(getTaskEntity(day, mallID, userID, sendTime, entry.getValue()));
        }

        if (!taskList.isEmpty()) {
            couponExpireMsgTaskRep.addBatch(taskList);
        }

        return taskList.size();
    }

    /// <summary>
    /// 获取消息通知任务实体
    /// </summary>
    /// <param name="day">时间天标识</param>
    /// <param name="mallID">商场ID</param>
    /// <param name="userID">用户ID</param>
    /// <param name="sendTime">发送时间</param>
    /// <param name="couponList">用户对应券集合</param>
    /// <returns></returns>
    private CouponBeToExpireMsgTask getTaskEntity(int day, long mallID, long userID, LocalDateTime sendTime, List<CardVoucherInfo> couponList) {
        CouponBeToExpireMsgTask task = new CouponBeToExpireMsgTask();
        task.setMallID(mallID);
        task.setUserID(userID);
        task.setDay(day);
        task.setParams(getParams(couponList));
        task.setIsSuccess(false);

        List<String> ids = new ArrayList<>();
        for (CardVoucherInfo coupon : couponList) {
            ids.add(coupon.getId() + "");
        }
        task.setRefID(String.join(",", ids));
        task.setSendTime(sendTime);
        task.setCreateTime(LocalDateTime.now());
        task.setUpdateTime(LocalDateTime.now());

        return task;
    }

    /// <summary>
    /// 获取消息体参数字典
    /// </summary>
    /// <param name="couponList"></param>
    /// <returns></returns>
    private Map<String, String> getParams(List<CardVoucherInfo> couponList) {
        Map<String, String> pars = new HashMap<>(5);
        pars.put("cardcount", String.valueOf(couponList.size()));

        CardVoucherInfo couponFirst = couponList.get(0);
        if (couponList.size() > 1) {
            //如果内容太多，发短信时会报错
            List<CardVoucherInfo> tempList = couponList;
            if (couponList.size() > 4) {
                tempList = couponList.subList(0, 4);
            }

            List<String> names = new ArrayList<>();
            for (CardVoucherInfo coupon : tempList) {
                names.add(coupon.getName());
            }
            pars.put("cardname", String.join(",", names) + "...");
            pars.put("cardtype", "");
            pars.put("cardexptime", "");
            pars.put("cardoverduetime", couponFirst.getOverdueTime().toString().substring(0, 10));
        } else {
            pars.put("cardname", couponFirst.getName());
            pars.put("cardtype", CommonEnum.getEnum(couponFirst.getType(), CardVoucherType.class).getDesc());
            pars.put("cardexptime", couponFirst.getEnableTime().toString().substring(0, 10) + "~" + couponFirst.getOverdueTime().toString().substring(0, 10));
            pars.put("cardoverduetime", couponFirst.getOverdueTime().toString().substring(0, 10));
        }

        return pars;
    }
    //endregion

    //region 券即将过期消息通知推送任务

    /// <summary>
    /// 券即将过期消息通知推送任务
    /// </summary>
    /// <returns></returns>
    public JobResponse<String> expirePushMsg() {
        //获取一批待处理任务
        List<CouponBeToExpireMsgTask> taskList = couponExpireMsgTaskRep.getWaitList(LIMIT_GET_WAIT_TASK);
        if (taskList.isEmpty()) {
            return new JobResponse<String>().ok("暂无待处理任务");
        }

        //处理任务
        handleMsgTask(taskList);

        return new JobResponse<String>().ok(String.format("处理完成，本次共处理 %d 条任务", taskList.size()));
    }

    /// <summary>
    /// 处理任务
    /// </summary>
    /// <param name="taskList"></param>
    /// <returns></returns>
    private void handleMsgTask(List<CouponBeToExpireMsgTask> taskList) {
        for (CouponBeToExpireMsgTask task : taskList) {
            //获取入参
            SendMessageRequest request = getMsgRequest(task);

            String desc = "成功";
            try {
                var response = messageCenter2Api.sendMessage(request);
                if (response.code != ClientCode_OpenAPI.Success.getCode()) {
                    desc = "失败，" + response.msg;
                }
            } catch (Exception ex) {
                desc = ex.toString();
            }

            //结束当前任务
            couponExpireMsgTaskRep.finish(task.getId(), desc);
        }
    }

    /// <summary>
    /// 获取发消息接口调用入参对象
    /// </summary>
    /// <param name="task">任务实体</param>
    /// <returns></returns>
    private SendMessageRequest getMsgRequest(CouponBeToExpireMsgTask task) {
        // 创建消息中心请求对象
        SendMessageRequest request = new SendMessageRequest();
        request.setModule(MODULE_ID);
        request.setEvent(NODE_ID);
        request.setMallId(task.getMallID());

        // 设置用户认证信息
        UserAuth userAuth = new UserAuth();
        userAuth.setUserId(task.getUserID());
        request.setUserAuth(userAuth);

        // 设置参数
        request.setParameters(task.getParams());

        // 设置扩展配置
        ExtConfig extConfig = new ExtConfig();
        extConfig.setSendTime(task.getSendTime());
        request.setExtConfig(extConfig);

        // 设置订单信息
        OrderCollection order = new OrderCollection();
        order.setBusinessId(String.valueOf(task.getId()));
        request.setOrder(order);

        return request;
    }
    //endregion
}