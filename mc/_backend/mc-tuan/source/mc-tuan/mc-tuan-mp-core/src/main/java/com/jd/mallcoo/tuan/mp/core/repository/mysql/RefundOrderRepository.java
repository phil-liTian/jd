package com.jd.mallcoo.tuan.mp.core.repository.mysql;

import com.baomidou.mybatisplus.core.conditions.query.LambdaQueryWrapper;
import com.baomidou.mybatisplus.extension.plugins.pagination.Page;
import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jd.mallcoo.tuan.common.enums.*;
import com.jd.mallcoo.tuan.mp.contract.request.RefundOrderListViewRequest;
import com.jd.mallcoo.tuan.mp.core.repository.mysql.mapper.RefundOrderMapper;
import com.jd.mallcoo.tuan.pojo.mysql.entity.RefundOrder;
import org.apache.commons.lang3.StringUtils;
import org.springframework.stereotype.Repository;

import java.time.LocalDate;
import java.time.LocalDateTime;
import java.time.LocalTime;
import java.util.Arrays;
import java.util.List;

@Repository
public class RefundOrderRepository extends ServiceImpl<RefundOrderMapper, RefundOrder> {

    public List<RefundOrder> getByMallIdAndOrderIds(List<String> orderIds, long mallId) {
        return lambdaQuery()
                .eq(RefundOrder::getMallId, mallId)
                .in(RefundOrder::getOrderId, orderIds).list();
    }

    public Page<RefundOrder> getList(long mallID, RefundOrderListViewRequest request) {
        LambdaQueryWrapper<RefundOrder> wrapper = new LambdaQueryWrapper<>();

        wrapper.eq(RefundOrder::getMallId, mallID);

        if (StringUtils.isNotEmpty(request.getBeginCreateTime())) {
            LocalDateTime beginTime = LocalDateTime.parse(request.getBeginCreateTime(),
                    java.time.format.DateTimeFormatter.ofPattern("yyyy-M-d HH:mm"));
            wrapper.ge(RefundOrder::getApplyTime, beginTime);
        }
        if (StringUtils.isNotEmpty(request.getEndCreateTime())) {
            LocalDateTime endTime = LocalDateTime.parse(request.getEndCreateTime(),
                    java.time.format.DateTimeFormatter.ofPattern("yyyy-M-d HH:mm"));
            wrapper.lt(RefundOrder::getApplyTime, endTime);
        }

        if (StringUtils.isNotEmpty(request.getBeginRefundTime())) {
            LocalDateTime beginTime = LocalDateTime.parse(request.getBeginRefundTime(),
                    java.time.format.DateTimeFormatter.ofPattern("yyyy-M-d HH:mm"));
            wrapper.ge(RefundOrder::getRefundTime, beginTime);
        }
        if (StringUtils.isNotEmpty(request.getEndRefundTime())) {
            LocalDateTime endTime = LocalDateTime.parse(request.getEndRefundTime(),
                    java.time.format.DateTimeFormatter.ofPattern("yyyy-M-d HH:mm"));

            wrapper.lt(RefundOrder::getRefundTime, endTime);
        }

        if (StringUtils.isNotEmpty(request.getId())) {
            wrapper.like(RefundOrder::getId, request.getId());
        }

        if (StringUtils.isNotEmpty(request.getTuanId())) {
            wrapper.eq(RefundOrder::getTuanId, Long.parseLong(request.getTuanId()));
        }

        if (StringUtils.isNotEmpty(request.getOrderRefundStatus())) {
            if (request.getOrderRefundStatus().indexOf('-') >= 0) {
                int scoreStatusValue = Integer.parseInt(request.getOrderRefundStatus().split("-")[1]);
                if (scoreStatusValue > 0) {
                    wrapper.eq(RefundOrder::getScoreRefundStatus, scoreStatusValue);
                }
            } else {
                int ors = Integer.parseInt(request.getOrderRefundStatus());

                if (ors == OrderRefundStatus.Refunded.getCode()) {
                    wrapper.eq(RefundOrder::getRefundStatus, ors);
                    wrapper.in(RefundOrder::getScoreRefundStatus, Arrays.asList(OrderResourceStatus.Returned.getCode(), OrderResourceStatus.None.getCode()));
                } else if (ors == OrderRefundStatus.WaitRefund.getCode()) {
                    wrapper.in(RefundOrder::getRefundStatus, Arrays.asList(OrderRefundStatus.Auditing.getCode(), OrderRefundStatus.AuditSuccess.getCode()))
                            .or()
                            .eq(RefundOrder::getScoreRefundStatus, OrderResourceStatus.Returning.getCode());
                } else {
                    wrapper.eq(RefundOrder::getRefundStatus, ors);
                }
            }
        }

        if (StringUtils.isNotEmpty(request.getPayType())) {
            wrapper.eq(RefundOrder::getPayChannel, Integer.parseInt(request.getPayType()));
        }

        if (StringUtils.isNotEmpty(request.getKeyword())) {
            wrapper.like(RefundOrder::getUserMobile, request.getKeyword());
        }

        if (StringUtils.isNotEmpty(request.getOrderName())) {
            wrapper.like(RefundOrder::getTuanName, request.getOrderName());
        }

        if (StringUtils.isNotEmpty(request.getTuanType())) {
            wrapper.eq(RefundOrder::getTuanType, Integer.parseInt(request.getTuanType()));
        }

        if (StringUtils.isNotEmpty(request.getOrderId())) {
            wrapper.eq(RefundOrder::getOrderId, request.getOrderId());
        }
        wrapper.orderByDesc(RefundOrder::getApplyTime);
        Page<RefundOrder> page = new Page<>(request.getPageIndex(), request.getPageSize());
        return baseMapper.selectPage(page, wrapper);
    }

    public boolean updateOrder(RefundOrder refundOrder) {
        refundOrder.setVersion(refundOrder.getVersion() + 1);
        return updateById(refundOrder);
    }

    public List<RefundOrder> getlistByIds(List<String> oids) {
        return lambdaQuery().in(RefundOrder::getId, oids).list();
    }
}
