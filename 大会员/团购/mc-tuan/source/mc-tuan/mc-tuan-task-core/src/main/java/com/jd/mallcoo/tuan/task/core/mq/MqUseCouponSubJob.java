package com.jd.mallcoo.tuan.task.core.mq;

import com.jd.mallcoo.framework.utils.JsonUtil;
import com.jd.mallcoo.tuan.common.enums.CouponChangeChannelV2;
import com.jd.mallcoo.tuan.common.enums.CouponVerificationType;
import com.jd.mallcoo.tuan.common.enums.TuanCouponUseStatus;
import com.jd.mallcoo.tuan.common.task.TaskConstant;
import com.jd.mallcoo.tuan.common.task.TaskInfo;
import com.jd.mallcoo.tuan.pojo.mongo.OrderExtend;
import com.jd.mallcoo.tuan.pojo.mongo.TuanOffer;
import com.jd.mallcoo.tuan.pojo.mongo.TuanShareDetail;
import com.jd.mallcoo.tuan.pojo.mysql.entity.OrderItem;
import com.jd.mallcoo.tuan.service.contract.request.CouponUseNotifyInfo;
import com.jd.mallcoo.tuan.task.core.repository.mongo.OrderExtendRepository;
import com.jd.mallcoo.tuan.task.core.repository.mongo.TuanRepository;
import com.jd.mallcoo.tuan.task.core.repository.mongo.TuanShareDetailRepository;
import com.jd.mallcoo.tuan.task.core.repository.mysql.OrderItemRepository;
import com.jd.mallcoo.tuan.task.core.service.TaskCenter;
import org.apache.commons.lang3.StringUtils;
import org.apache.commons.lang3.math.NumberUtils;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.amqp.rabbit.annotation.Exchange;
import org.springframework.amqp.rabbit.annotation.Queue;
import org.springframework.amqp.rabbit.annotation.QueueBinding;
import org.springframework.amqp.rabbit.annotation.RabbitListener;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.time.LocalDateTime;
import java.util.List;

@Service
public class MqUseCouponSubJob {

    private final Logger logger = LoggerFactory.getLogger(MqUseCouponSubJob.class);
    @Autowired
    private OrderExtendRepository orderExtendRep;
    @Autowired
    private OrderItemRepository orderItemRep;
    @Autowired
    private TuanRepository tuanRep;
    @Autowired
    private TuanShareDetailRepository tuanShareDetailRepository;
    @Autowired
    private TaskCenter taskCenter;

    @RabbitListener(bindings = @QueueBinding(value = @Queue("Coupon.UseStatus.Tuan"),
            exchange = @Exchange(value = "Coupon.Notify", type = "direct"), key = "Coupon.UseStatus"))
    public void mqUseCouponSubJob(String message) {
        try {
            logger.info("mqUseCouponSubJob : {}", message);
            CouponUseNotifyInfo couponUseData = JsonUtil.parseObject(message, CouponUseNotifyInfo.class);
            if (couponUseData != null && couponUseData.getChannelEnumValue() == CouponChangeChannelV2.Groupbuy.getCode() && (couponUseData.getVerification() == 2 || couponUseData.getVerification() == 3)) {
                //_log.Info("卡券核销任务:{0}", mqconsume);
                useCouponProcessEvent(couponUseData);
            }
        } catch (Exception e) {
            logger.error("mqUseCouponSubJob", e);
        }
    }

    /**
     * 卡券核销
     */
    private boolean useCouponProcessEvent(CouponUseNotifyInfo mqconsume) {
        long tuanId = 0;

        if (mqconsume == null || StringUtils.isEmpty(mqconsume.getThirdPartyId()) || !NumberUtils.isDigits(mqconsume.getThirdPartyId())) {
            return true;
        }

        try {
            tuanId = Long.parseLong(mqconsume.getThirdPartyId());
        } catch (NumberFormatException e) {
            return true;
        }

        TuanOffer tuan = tuanRep.get(tuanId);
        if (tuan == null || !tuan.getEnableShareProfit() || StringUtils.isEmpty(mqconsume.getBussinessId()) || StringUtils.isEmpty(mqconsume.getTraceId())) {
            return true;
        }

        // 获取支付订单项
        OrderItem orderItem = orderItemRep.getOrderItem(mqconsume.getBussinessId());
        // 获取支付订单扩展表
        OrderExtend tuanOrderExtend = orderExtendRep.getByIdPrimary(orderItem.getOrderId());
        if (tuanOrderExtend == null || !tuanOrderExtend.getEnableShareProfit()) {
            return true;
        }
        // 获取支付订单
//        Order order = orderRepository.getOrder(orderItem.getOrderId());
        // 判断是否商圈收付通,暂时只有商圈收付通支持分账，暂时这样判断
        // 需要所有渠道都支持分账，2025-07-14，这里有个问题，如果是只用微信小程序支付，但不支持分账的话，应该把分账功能关闭
        // if (order == null || order.getPayChannel() != PayChannel.WxBusinessCirclePay.getCode()) {
        //     return true;
        // }

        // 获取券分账明细
        TuanShareDetail shareDetail = tuanShareDetailRepository.getById(mqconsume.getTraceId());
        if (shareDetail != null) {
            shareDetail.setUseTime(mqconsume.getOperatorTime());
            shareDetail.setVerificationType(mqconsume.getVerification() == 3 ? CouponVerificationType.ShopVerification.getCode() : CouponVerificationType.MallVerification.getCode());
            shareDetail.setCouponStatus(TuanCouponUseStatus.Used.getCode());
            shareDetail.setUpdateTime(LocalDateTime.now());
            shareDetail.setSharePayeeName(mqconsume.getVerification() == 3 ? mqconsume.getOperatorShopName() : mqconsume.getOperatorMallName());
            shareDetail.setShopId(mqconsume.getVerification() == 3 ? mqconsume.getOperatorShopId() : 0L);
            // 变更
            tuanShareDetailRepository.updateById(shareDetail);
            LocalDateTime runTime = LocalDateTime.now().plusSeconds(5);

            int autoShareHours = Math.max(tuanOrderExtend.getAutoShareHours(), 0);

            boolean isSuccess;
            // 插入分账任务
            TaskInfo taskInfo = new TaskInfo();
            taskInfo.setKey(TaskConstant.OrderShareProfitTaskKey);
            taskInfo.setId(shareDetail.getId());
            taskInfo.setCustomRunTime(runTime.plusHours(autoShareHours));

            isSuccess = taskCenter.createTask(taskInfo);
            if (isSuccess) {
                // 券全部核销事件
                List<TuanShareDetail> allShareDetailList = tuanShareDetailRepository.getListByTuanOrderId(shareDetail.getMallId(), shareDetail.getTuanOrderId(), true);
                if (allShareDetailList.stream().allMatch(p -> p.getCouponStatus() == TuanCouponUseStatus.Used.getCode())) {
                    TaskInfo allUsedTaskInfo = new TaskInfo();
                    allUsedTaskInfo.setKey(TaskConstant.CouponAllUseddOrderShareTaskKey);
                    allUsedTaskInfo.setId(shareDetail.getTuanOrderId());
                    allUsedTaskInfo.setIsNeedGuid(true);
                    allUsedTaskInfo.setCustomRunTime(runTime.plusHours(autoShareHours).plusMinutes(5));

                    taskCenter.createTask(allUsedTaskInfo);
                }
            }
            return isSuccess;
        }
        return true;
    }
}
