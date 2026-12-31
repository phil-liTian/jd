package com.jd.mallcoo.cardvoucher.ts.service.couponusestate;

import cn.hutool.json.JSONUtil;
import com.jd.mallcoo.cardvoucher.contract.dto.taskz.coupon.ExpireNotifyInfo;
import com.jd.mallcoo.cardvoucher.contract.dto.taskz.coupon.SendNotifyInfo;
import com.jd.mallcoo.cardvoucher.entity.basic.PutInChannel;
import com.jd.mallcoo.cardvoucher.entity.couponcenter.CouponAffiliateV2;
import com.jd.mallcoo.cardvoucher.entity.info.CardVoucherInfoV2;
import com.jd.mallcoo.cardvoucher.entity.task.CouponUseStateNotifyTask;
import com.jd.mallcoo.cardvoucher.enums.Basic.CouponChangeChannelV2;
import com.jd.mallcoo.cardvoucher.enums.Basic.CouponChangeType;
import com.jd.mallcoo.cardvoucher.enums.Basic.CouponShowType;
import com.jd.mallcoo.cardvoucher.enums.CommonEnum;
import com.jd.mallcoo.cardvoucher.common.JobResponse;
import com.jd.mallcoo.cardvoucher.repository.util.CouponBusiness;
import com.jd.mallcoo.cardvoucher.ts.repository.basic.PutInChannelRepository;
import com.jd.mallcoo.cardvoucher.ts.repository.coupon.CardVoucherInfoV2Repository;
import com.jd.mallcoo.cardvoucher.ts.repository.couponcenter.CouponAffiliateV2Repository;
import com.jd.mallcoo.cardvoucher.ts.repository.taskr.CouponUseStateNotifyTaskRepository;
import com.jd.mallcoo.cardvoucher.ts.service.config.ServiceConfig;
import com.jd.mallcoo.cardvoucher.ts.service.objmapping.CardVoucherInfoMapping;
import com.jd.mallcoo.cardvoucher.ts.service.util.LogUtil;
import org.springframework.amqp.rabbit.core.RabbitTemplate;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.List;
import java.util.Map;
import java.util.stream.Collectors;

/**
 * 券状态变更通知
 * TODO 应该要用接口统一封装不同的状态推送，但时间来不及
 */
@Service
public class UseStateNotifyTask {

    @Autowired
    private PutInChannelRepository putInChannelRepository ;

    @Autowired
    private CardVoucherInfoV2Repository cardVoucherInfoRepository ;

    @Autowired
    private CouponAffiliateV2Repository couponAffiliateRepository ;

    @Autowired
    private CouponUseStateNotifyTaskRepository couponUseStateNotifyTaskRepository ;

    @Autowired
    private LogUtil logUtil;

    @Autowired
    private ServiceConfig serviceConfig;


    @Autowired
    private RabbitTemplate rabbitTemplate;

    @Autowired
    private UseStateNotifyCommon useStateNotifyCommon;

    /**
     * 每批次获取的数据量
     */
    private static final int LIMIT = 2000;

    /**
     * 发消息通知
     *
     * @return 任务响应
     */
    public JobResponse<String> notifyJob() {
        // 获取一批待处理任务
        List<CouponUseStateNotifyTask> taskList = couponUseStateNotifyTaskRepository .getPendingLarge(LIMIT);
        if (taskList.isEmpty()) {
            return JobResponse.ok(null, "未获取到待处理任务");
        }

        // 获取对应券信息
        var cviIDList = taskList.stream().map(CouponUseStateNotifyTask::getCviID).collect(Collectors.toList());
        List<CardVoucherInfoV2> couponList = cardVoucherInfoRepository .getByIDList(cviIDList);
        if (couponList.isEmpty()) {
            return JobResponse.ok(null, "未获取到对应券数据");
        }
        Map<Long, CardVoucherInfoV2> couponDic = couponList.stream().collect(Collectors.toMap(CardVoucherInfoV2::getId, x -> x));

        // 获取对应发放渠道信息
        List<Long> picIDs = couponList.stream().map(CardVoucherInfoV2::getPutInChannelID).distinct().collect(Collectors.toList());
        List<PutInChannel> picList = putInChannelRepository.getListByIds(picIDs);

        // 获取对应券附属基本信息
        List<Long> couponIDs = couponList.stream().map(CardVoucherInfoV2::getId).collect(Collectors.toList());
        List<CouponAffiliateV2> affiliateList = couponAffiliateRepository.getListByCouponIds(couponIDs);
        var affiliateDic = affiliateList.stream().collect(Collectors.groupingBy(CouponAffiliateV2::getCouponID));

        for (CouponUseStateNotifyTask task : taskList) {
            if (!couponDic.containsKey(task.getCviID())) {
                continue;
            }

            // 获取当前任务对应的数据实体
            CardVoucherInfoV2 coupon = couponDic.get(task.getCviID());
            CouponAffiliateV2 affiliate = affiliateDic.get(task.getCviID()).get(0);
            CouponChangeChannelV2 changeChannel = getChangeChannel(picList, coupon.getPutInChannelID());

            // 执行任务
            handle(task, coupon, changeChannel, affiliate);
        }

        // 任务执行完成后删除
        List<Long> taskIDs = taskList.stream().map(CouponUseStateNotifyTask::getId).collect(Collectors.toList());
        couponUseStateNotifyTaskRepository .finish(taskIDs);

        return JobResponse.ok(null, String.format("处理完成，本次共处理 %d 条任务", taskList.size()));
    }

    /**
     * 获取渠道
     *
     * @param picList 渠道集合
     * @param picID   券上面的渠道ID
     * @return 渠道枚举值
     */
    private CouponChangeChannelV2 getChangeChannel(List<PutInChannel> picList, Long picID) {
        PutInChannel putInChannel = picList.stream().filter(x -> x.getId() == picID).findFirst().orElse(null);
        CouponChangeChannelV2 change = putInChannel == null ? CouponChangeChannelV2.None : CommonEnum.getEnum(putInChannel.getChannelEnumValue(), CouponChangeChannelV2.class);

        return change;
    }

    /**
     * 通知处理
     *
     * @param task          任务实体
     * @param coupon        券实体
     * @param changeChannel 渠道
     * @param affiliate     券附属信息集合
     */
    private void handle(CouponUseStateNotifyTask task, CardVoucherInfoV2 coupon, CouponChangeChannelV2 changeChannel,
                        CouponAffiliateV2 affiliate) {
        CouponChangeType typeEnum = CommonEnum.getEnum(task.getChangeType(), CouponChangeType.class);
        switch (typeEnum) {
            case Receive:
                sendNotify(coupon, changeChannel, affiliate);
                break;
            case Expire:
                expireNotify(coupon, changeChannel, affiliate);
                break;
            default:
                break;
        }
    }

    /**
     * 发券通知
     *
     * @param coupon        发放的券信息
     * @param changeChannel 渠道
     * @param affiliate     券附属信息集合
     */
    private void sendNotify(CardVoucherInfoV2 coupon, CouponChangeChannelV2 changeChannel, CouponAffiliateV2 affiliate) {
        // 由于 SendNotifyInfo 未定义，这里使用简化的消息发送逻辑
        // 实际实现需要根据业务需求补充

        SendNotifyInfo sendInfo = CardVoucherInfoMapping.INSTANCE.toSendInfo(coupon);
        sendInfo.setSendTime(coupon.getCreateTime());
        sendInfo.setSendNodeID(coupon.getSendNodeId());
        // 券码处理
        String vCode = coupon.getVCode();
        if (coupon.getIsThirdVCode() != null && coupon.getIsThirdVCode()) {
            vCode = CouponBusiness.getVCodeByShowType(coupon.getVCode(),CommonEnum.getEnum(affiliate.getShowType(), CouponShowType.class));
        }
        sendInfo.setCardVoucherRuleID(coupon.getCouponCenterRuleID());
        sendInfo.setRuleNo(affiliate.getCouponCenterRuleNo());
        sendInfo.setSingleCosts(affiliate.getSingleCosts());
        sendInfo.setSubsidy(affiliate.getSubsidy());

        sendInfo.setChannelEnumValue(changeChannel.getCode());

        String jsonStr = JSONUtil.toJsonStr(sendInfo);
        try {
            // 发布消息 - V1
            rabbitTemplate.convertAndSend(serviceConfig.getRabbitMqSendExchange(), serviceConfig.getRabbitMqSendRouteKey(),jsonStr);

            // 发布消息 - V2 topic exchange 模式
            String routekey = serviceConfig.getRabbitMqSendRouteKeyV2()
                    .replace("[business]", coupon.getPutInChannelID() + "")
                    .replace("[mallid]", coupon.getSendNodeId() + "");
            rabbitTemplate.convertAndSend(serviceConfig.getRabbitMqSendExchangeV2(),routekey,jsonStr);
        } catch (Exception ex) {
            logUtil.logError(String.format("SendNotify error【%s】", ex.toString()));
        }

        // 通知开放平台
        useStateNotifyCommon.sendOpenApi(coupon.getSendNodeId(), 0, CouponChangeType.Receive, jsonStr);
    }

    /**
     * 券过期通知
     *
     * @param coupon        券实体
     * @param changeChannel 渠道
     * @param affiliate     券附属信息
     */
    private void expireNotify(CardVoucherInfoV2 coupon, CouponChangeChannelV2 changeChannel, CouponAffiliateV2 affiliate) {
        ExpireNotifyInfo expirInfo = CardVoucherInfoMapping.INSTANCE.toExpirInfo(coupon);
        expirInfo.setCouponID(coupon.getId());
        expirInfo.setChannelEnumValue(changeChannel.getCode());
        expirInfo.setSendNodeID(coupon.getSendNodeId());
        expirInfo.setRuleNo(affiliate.getCouponCenterRuleNo());
        String jsonStr = JSONUtil.toJsonStr(expirInfo);
        try {
            logUtil.logInfo(String.format("---------------------发布消息券过期 - V1-------------------------"));
            // 发布消息 - V1
            // MQClient.getClient().publish(expireInfo, ServiceConfig.RABBITMQ_EXPIRE_ROUTEKEY, ServiceConfig.RABBITMQ_USE_EXCHANGE);
            rabbitTemplate.convertAndSend(serviceConfig.getRabbitMqUseExchange(),serviceConfig.getRabbitMqExpireRouteKey(),jsonStr);
            // 发布消息 - V2 topic exchange 模式
            logUtil.logInfo(String.format("---------------------发布消息券过期 - V2-------------------------"));
            String routekey = serviceConfig.getRabbitMqExpireRouteKeyV2()
                    .replace("[business]", coupon.getPutInChannelID() + "")
                    .replace("[mallid]", coupon.getSendNodeId() + "");
            rabbitTemplate.convertAndSend(serviceConfig.getRabbitMqUseExchangeV2(), routekey,jsonStr);

            logUtil.logInfo(String.format("---------------------发布消息券过期 - 结束-------------------------"));
        } catch (Exception ex) {
            logUtil.logError(String.format("ExpireNotify error【%s】", ex.toString()));
        }

        // 通知开放平台
        useStateNotifyCommon.sendOpenApi(coupon.getSendNodeId(), 0, CouponChangeType.Expire, jsonStr);
    }
}
