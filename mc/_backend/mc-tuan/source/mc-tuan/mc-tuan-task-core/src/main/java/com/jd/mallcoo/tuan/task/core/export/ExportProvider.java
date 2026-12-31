package com.jd.mallcoo.tuan.task.core.export;

import com.jd.mallcoo.tuan.common.enums.*;
import com.jd.mallcoo.tuan.service.contract.dto.DesensitizationModel;
import com.jd.mallcoo.tuan.task.core.client.response.SupportPayChannelModel;
import org.apache.commons.lang3.StringUtils;

import java.util.ArrayList;
import java.util.List;

public abstract class ExportProvider<T> {

    public String export(String queryModel, DesensitizationModel desensitizationModel) {
        List<T> result = new ArrayList<>();
        int page = 1;
        int limit = 1000;
        while (true) {
            List<T> list = getList(queryModel, page, limit, desensitizationModel);
            if (list.isEmpty()) {
                break;
            }
            result.addAll(list);
            if (list.size() < 1000) {
                break;
            }
            page++;
        }
        return upload(result);
    }

    public abstract ExportEnum getExportType();

    protected abstract List<T> getList(String param, int page, int limit, DesensitizationModel desensitizationModel);

    protected abstract String upload(List<T> data);

    public abstract boolean needDesensitization();

    /**
     * 获取支付渠道描述
     *
     * @param channelList 支付渠道列表
     * @param channel     支付渠道
     * @return 支付渠道描述
     */
    protected String getPayChannelDesc(List<SupportPayChannelModel> channelList, int channel) {
        String channelDesc = "--";
        if (channel <= 0) {
            return channelDesc;
        }
        if (channelList == null || channelList.isEmpty()) {
            return String.valueOf(channel);
        }
        SupportPayChannelModel payChannelInfo = channelList.stream()
                .filter(p -> p.getChannel() == channel)
                .findFirst()
                .orElse(null);
        if (payChannelInfo != null && !StringUtils.isEmpty(payChannelInfo.getChannelName())) {
            return payChannelInfo.getChannelName();
        } else {
            return String.valueOf(channel);
        }
    }

    /**
     * 获取拼团状态描述
     *
     * @param groupStatus 拼团状态
     * @return 拼团状态描述
     */
    protected String getGroupStatusDesc(Integer groupStatus) {
        return switch (CommonEnum.getEnum(groupStatus, GroupStatus.class)) {
            case WaitOpen, Spelling -> GroupStatus.Spelling.getDesc();
            case SpellSuccess -> GroupStatus.SpellSuccess.getDesc();
            case SpellFailed -> GroupStatus.SpellFailed.getDesc();
            default -> "--";
        };
    }

    /**
     * 获取扣积分状态描述
     *
     * @param scoreStatus 扣积分状态
     * @return 扣积分状态描述
     */
    protected String getScoreStatusDesc(Integer scoreStatus) {
        return switch (CommonEnum.getEnum(scoreStatus, OrderResourceStatus.class)) {
            case Returned -> "已退还";
            case Consumed -> "已扣减";
            case ConsumeFailed -> "扣减失败";
            default -> "--";
        };
    }

    /**
     * 获取退积分描述
     * @return 退积分状态描述
     */
    protected String getScoreStatusRefundDesc(Integer scoreStatus) {
        return switch (CommonEnum.getEnum(scoreStatus, OrderResourceStatus.class)) {
            case Returned -> "已退还";
            case WaitReturn -> "待退还";
            case Returning -> "退还中";
            case ReturnFailed -> "退还失败";
            default -> "--";
        };
    }

    protected String getOrderStatusDesc(Integer orderStatus) {
        String orderStatusDesc = "";
        switch (CommonEnum.getEnum(orderStatus, OrderStatus.class)) {
            case Created:
                orderStatusDesc = OrderStatus.Created.getDesc();
                break;
            case UserCanceled:
            case Expire:
            case ScoreDeductFailed:
            case GroupExpire:
            case OpenGroupExpire:
                orderStatusDesc = OrderStatus.UserCanceled.getDesc();
                break;
            case Payed:
            case WaitDelivery:
            case Deliveried:
            case DeliveryFailed:
                orderStatusDesc = OrderStatus.Payed.getDesc();
                break;
            default:
                break;
        }
        return orderStatusDesc;
    }

    protected String getCashStatusDesc(Integer refundStatus) {
        return switch (CommonEnum.getEnum(refundStatus, OrderRefundStatus.class)) {
            case AuditSuccess -> "退款中";
            case Refunded -> "已退款";
            case Auditing, RefundApplying -> "待退款";
            default -> "--";
        };
    }
}
