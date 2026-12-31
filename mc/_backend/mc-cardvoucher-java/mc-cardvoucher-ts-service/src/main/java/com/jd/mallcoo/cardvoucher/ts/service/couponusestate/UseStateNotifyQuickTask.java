package com.jd.mallcoo.cardvoucher.ts.service.couponusestate;

import cn.hutool.json.JSONUtil;
import com.jd.mallcoo.cardvoucher.contract.dto.taskz.coupon.InvalidNotifyInfo;
import com.jd.mallcoo.cardvoucher.contract.dto.taskz.coupon.UseCancelNotifyInfo;
import com.jd.mallcoo.cardvoucher.contract.dto.taskz.coupon.UseNotifyInfo;
import com.jd.mallcoo.cardvoucher.entity.basic.PutInChannel;
import com.jd.mallcoo.cardvoucher.entity.couponcenter.CouponAffiliateV2;
import com.jd.mallcoo.cardvoucher.entity.info.CardVoucherInfoV2;
import com.jd.mallcoo.cardvoucher.entity.info.CouponLifeCycle;
import com.jd.mallcoo.cardvoucher.entity.task.CouponUseStateNotifyTask;
import com.jd.mallcoo.cardvoucher.enums.Basic.CouponChangeChannelV2;
import com.jd.mallcoo.cardvoucher.enums.Basic.CouponChangeType;
import com.jd.mallcoo.cardvoucher.enums.Basic.CouponShowType;
import com.jd.mallcoo.cardvoucher.enums.CommonEnum;
import com.jd.mallcoo.cardvoucher.enums.Custom.BanDaoHotelConstant;
import com.jd.mallcoo.cardvoucher.common.JobResponse;
import com.jd.mallcoo.cardvoucher.repository.util.CouponBusiness;
import com.jd.mallcoo.cardvoucher.ts.repository.basic.PutInChannelRepository;
import com.jd.mallcoo.cardvoucher.ts.repository.coupon.CardVoucherInfoV2Repository;
import com.jd.mallcoo.cardvoucher.ts.repository.coupon.CouponLifeCycleRepository;
import com.jd.mallcoo.cardvoucher.ts.repository.couponcenter.CouponAffiliateV2Repository;
import com.jd.mallcoo.cardvoucher.ts.repository.taskr.CouponUseStateNotifyTaskRepository;
import com.jd.mallcoo.cardvoucher.ts.service.config.ServiceConfig;
import com.jd.mallcoo.cardvoucher.ts.service.objmapping.CardVoucherInfoMapping;
import com.jd.mallcoo.cardvoucher.ts.service.util.LogUtil;
import org.springframework.amqp.rabbit.core.RabbitTemplate;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.List;
import java.util.Map;
import java.util.stream.Collectors;

/**
 * 券状态变更通知
 * 注：ts-couponmc.service中也有写接入hangfire的逻辑，但是对数据库并发读取操作太频繁，不想影响性能，所以改为此种方式
 */
@Service
public class UseStateNotifyQuickTask {

    @Autowired
    private PutInChannelRepository putInChannelRepository;

    @Autowired
    private CardVoucherInfoV2Repository cardVoucherInfoRepository;

    @Autowired
    private CouponAffiliateV2Repository couponAffiliateRepository;

    @Autowired
    private CouponUseStateNotifyTaskRepository couponUseStateNotifyTaskRepository;

    @Autowired
    private CouponLifeCycleRepository couponLifeCycleRepository;

    @Autowired
    private ServiceConfig serviceConfig;


    @Autowired
    private RabbitTemplate rabbitTemplate;

    @Autowired
    private LogUtil logUtil;

    @Autowired
    private UseStateNotifyCommon useStateNotifyCommon;

    /**
     * 每批次获取的数据量
     */
    private static final int LIMIT = 1000;

    /**
     * 发消息通知
     *
     * @return 任务响应
     */
    public JobResponse<String> notifyJob() {
        // 获取一批待处理任务
        List<CouponUseStateNotifyTask> taskList = couponUseStateNotifyTaskRepository.getPendingQuick(LIMIT);
        if (taskList.isEmpty()) {
            return JobResponse.ok(null, "未获取到待处理任务");
        }

        // 获取对应券信息
        List<Long> cviIDList = taskList.stream().map(CouponUseStateNotifyTask::getCviID).collect(Collectors.toList());
        List<CardVoucherInfoV2> couponList = cardVoucherInfoRepository.getByIDList(cviIDList);
        if (couponList.isEmpty()) {
            return JobResponse.ok(null, "未获取到对应券信息");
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
        couponUseStateNotifyTaskRepository.finish(taskIDs);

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
            case Use:
                useNotify(coupon, changeChannel, affiliate);
                break;
            case ReturnCoupon:
                invalidNotify(coupon, changeChannel, task.getCreateTime());
                break;
            case CancelVerification:
                useCancelNotify(coupon, changeChannel, task.getCreateTime());
                break;
            default:
                break;
        }
    }

    /**
     * 核销通知
     *
     * @param coupon        被核销的券信息
     * @param changeChannel 渠道
     * @param affiliate     券附属信息集合
     */
    private void useNotify(CardVoucherInfoV2 coupon, CouponChangeChannelV2 changeChannel, CouponAffiliateV2 affiliate) {
        // 定制信息拼接
        // 由于 UseNotifyInfo 未定义，这里使用简化的消息发送逻辑
        UseNotifyInfo useInfo = CardVoucherInfoMapping.INSTANCE.toUseInfo(coupon);
        useInfo.setCouponID(coupon.getId());
        useInfo.setCvrid(coupon.getCouponCenterRuleID());  //对外统一用券中心的券模板ID
        useInfo.setChannelEnumValue(changeChannel.getCode());
        useInfo.setSendNodeID(coupon.getSendNodeId());
        useInfo.setUseNodeID(coupon.getUseNodeId());
        // V2 移除 PutInCouponManage，投放ID统一取券模板ID（CVRID）
        useInfo.setPicmid(coupon.getCardVoucherRuleID());
        useInfo.setPicmidEncrypt(CouponBusiness.picmIdDecrypt(coupon.getCardVoucherRuleID()));
        useInfo.setSendTime(coupon.getCreateTime());
        // 券码处理
        String vCode = coupon.getVCode();
        if (coupon.getIsThirdVCode() != null && coupon.getIsThirdVCode()) {
            vCode = CouponBusiness.getVCodeByShowType(coupon.getVCode(), CommonEnum.getEnum(affiliate.getShowType(), CouponShowType.class));
        }

        // 定制功能的信息拼接


        if (affiliate.getRemark1() != null && BanDaoHotelConstant.PayWayName.equals(affiliate.getRemark1().getOriginalName())) {
            try {
                useInfo.setPayWay(Integer.parseInt(affiliate.getRemark1().getOriginalValue()));
            } catch (NumberFormatException ignored) {
            }
        }
        if (affiliate.getRemark2() != null && BanDaoHotelConstant.PayCurrencyName.equals(affiliate.getRemark2().getOriginalName())) {
            try {
                useInfo.setPayCurrency(Integer.parseInt(affiliate.getRemark2().getOriginalValue()));
            } catch (NumberFormatException ignored) {
            }
        }
        if (affiliate.getRemark3() != null && BanDaoHotelConstant.PayRMBName.equals(affiliate.getRemark3().getOriginalName())) {
            try {
                useInfo.setPayRMBAmount(new BigDecimal(affiliate.getRemark3().getOriginalValue()));
            } catch (NumberFormatException ignored) {
            }
        }
        if (affiliate.getRemark4() != null && BanDaoHotelConstant.PayHKDName.equals(affiliate.getRemark4().getOriginalName())) {
            try {
                useInfo.setPayHKDAmount(new BigDecimal(affiliate.getRemark4().getOriginalValue()));
            } catch (NumberFormatException ignored) {
            }
        }

        String jsonStr = JSONUtil.toJsonStr(useInfo);
        try {
            // 发布消息
            // MQClient.getClient().publish(unInfo, ServiceConfig.RABBITMQ_USE_ROUTEKEY, ServiceConfig.RABBITMQ_USE_EXCHANGE);

            rabbitTemplate.convertAndSend(serviceConfig.getRabbitMqUseExchange(), serviceConfig.getRabbitMqUseRouteKey(), jsonStr);
        } catch (Exception ex) {
            logUtil.logError("UseNotify error【" + ex.toString() + "】");
        }

//        // 通知开放平台 暂时开放平台无法配置
//        useStateNotifyCommon.sendOpenApi(coupon.getSendNodeId(), 0, CouponChangeType.Use, jsonStr);
    }

    /**
     * 券作废通知
     *
     * @param coupon        券信息
     * @param changeChannel 渠道
     * @param operateTime   操作时间
     */
    private void invalidNotify(CardVoucherInfoV2 coupon, CouponChangeChannelV2 changeChannel, LocalDateTime operateTime) {
        InvalidNotifyInfo invalidInfo = CardVoucherInfoMapping.INSTANCE.toInvalidInfo(coupon);
        invalidInfo.setChannelEnumValue(changeChannel.getCode());
        invalidInfo.setInvalidTime(operateTime);
        invalidInfo.setSendNodeID(coupon.getSendNodeId());
        String jsonStr = JSONUtil.toJsonStr(invalidInfo);
        try {
            // 发布消息
            // MQClient.getClient().publish(invalidInfo, ServiceConfig.RABBITMQ_INVALID_ROUTEKEY, ServiceConfig.RABBITMQ_USE_EXCHANGE);
            rabbitTemplate.convertAndSend(serviceConfig.getRabbitMqUseExchange(), serviceConfig.getRabbitMqInvalidRouteKey(), jsonStr);
        } catch (Exception ex) {
            logUtil.logError("InvalidNotify error【" + ex.toString() + "】");
        }

//        // 通知开放平台 暂时开放平台无法配置
//        useStateNotifyCommon.sendOpenApi(coupon.getSendNodeId(), 0, CouponChangeType.ReturnCoupon, jsonStr);
    }

    /**
     * 撤销核销通知（核销回滚）
     *
     * @param coupon        券信息
     * @param changeChannel 渠道
     * @param operateTime   操作时间
     */
    private void useCancelNotify(CardVoucherInfoV2 coupon, CouponChangeChannelV2 changeChannel, LocalDateTime operateTime) {
        // 拼接撤销核销通知实体
        // 由于 UseCancelNotifyInfo 未定义，这里使用简化的消息发送逻辑
        UseCancelNotifyInfo useCancelInfo =packageUCNotifyInfo(coupon, changeChannel, operateTime);
        String jsonStr = JSONUtil.toJsonStr(useCancelInfo);
        try {
            // MQClient.getClient().publish(useCancelInfo, ServiceConfig.RABBITMQ_USECANCEL_ROUTEKEY, ServiceConfig.RABBITMQ_USE_EXCHANGE);
            rabbitTemplate.convertAndSend(serviceConfig.getRabbitMqUseExchange(), serviceConfig.getRabbitMqUseCancelRouteKey(), jsonStr);
        } catch (Exception ex) {
            logUtil.logError("UseCancelNotify error【" + ex.toString() + "】");
        }

//        // 通知开放平台 暂时开放平台无法配置
//        useStateNotifyCommon.sendOpenApi(coupon.getSendNodeId(), 0, CouponChangeType.CancelVerification, jsonStr);
    }

    /**
     * 拼接撤销核销通知实体
     *
     * @param coupon        券实体
     * @param changeChannel 券投放渠道
     * @param operateTime   操作时间
     * @return 撤销核销通知实体
     */
    private UseCancelNotifyInfo packageUCNotifyInfo(CardVoucherInfoV2 coupon, CouponChangeChannelV2 changeChannel, LocalDateTime operateTime) {
        // 获取其对应的撤销核销的生命周期（V2：按券ID+变更类型定位）
        CouponLifeCycle couponLife = couponLifeCycleRepository.getLatestByCouponChange(coupon.getId(), CouponChangeType.CancelVerification);

        var useCancelInfo = CardVoucherInfoMapping.INSTANCE.toCancelInfo(coupon);
        useCancelInfo.setCouponID(coupon.getId());
        useCancelInfo.setCvrid(coupon.getCouponCenterRuleID());
        useCancelInfo.setChannelEnumValue(changeChannel.getCode());
        useCancelInfo.setSendNodeID(coupon.getSendNodeId());
        useCancelInfo.setUseCancelTime(operateTime);
        if (couponLife != null) {
            useCancelInfo.setCancelDesc(couponLife.getCancelDesc());
            useCancelInfo.setCancelTypeList(couponLife.getCancelTypeList());
            useCancelInfo.setOperatorName(couponLife.getChangePeople());
        }

        return useCancelInfo;
    }
}
