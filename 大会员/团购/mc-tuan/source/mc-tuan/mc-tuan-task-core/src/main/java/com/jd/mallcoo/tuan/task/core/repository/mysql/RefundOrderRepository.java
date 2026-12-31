package com.jd.mallcoo.tuan.task.core.repository.mysql;

import com.baomidou.mybatisplus.core.conditions.query.LambdaQueryWrapper;
import com.baomidou.mybatisplus.extension.plugins.pagination.Page;
import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jd.mallcoo.tuan.common.enums.OrderRefundStatus;
import com.jd.mallcoo.tuan.common.enums.OrderResourceStatus;
import com.jd.mallcoo.tuan.common.enums.TuanType;
import com.jd.mallcoo.tuan.pojo.mysql.entity.RefundOrder;
import com.jd.mallcoo.tuan.service.contract.dto.RefundOrderQueryModel;
import com.jd.mallcoo.tuan.task.core.repository.mysql.mapper.RefundOrderMapper;
import org.apache.commons.lang3.StringUtils;
import org.springframework.stereotype.Repository;

import java.time.LocalDate;
import java.time.LocalDateTime;
import java.time.LocalTime;
import java.util.Arrays;
import java.util.List;
import java.util.stream.Collectors;

@Repository
public class RefundOrderRepository extends ServiceImpl<RefundOrderMapper, RefundOrder> {

    public RefundOrder getRefundOrder(String id) {
        return baseMapper.selectById(id);
    }

    public List<RefundOrder> getByMallIdAndOrderIds(List<String> orderIds, long mallId) {
        return lambdaQuery()
                .eq(RefundOrder::getMallId, mallId)
                .in(RefundOrder::getOrderId, orderIds).list();
    }

    public Page<RefundOrder> getRefundOrdersByModel(RefundOrderQueryModel model, int pageIndex, int limit) {
        LambdaQueryWrapper<RefundOrder> wrapper = new LambdaQueryWrapper<>();
        wrapper.eq(RefundOrder::getMallId, model.getMallId());

        if (model.getBeginCreateTime() != null) {
            wrapper.ge(RefundOrder::getApplyTime, model.getBeginCreateTime());
        }
        if (model.getEndCreateTime() != null) {
            wrapper.lt(RefundOrder::getApplyTime, model.getEndCreateTime());
        }
        if (model.getBeginRefundTime() != null) {
            wrapper.ge(RefundOrder::getRefundTime, model.getBeginRefundTime());
        }
        if (model.getEndRefundTime() != null) {
            wrapper.lt(RefundOrder::getRefundTime, model.getEndRefundTime());
        }
        if (model.getId() != null && model.getId() > 0) {
            wrapper.like(RefundOrder::getId, model.getId());
        }
        if (!StringUtils.isEmpty(model.getTuanId())) {
            wrapper.eq(RefundOrder::getTuanId, model.getTuanId());
        }

        if (!StringUtils.isEmpty(model.getOrderRefundStatus())) {
            if (model.getOrderRefundStatus().indexOf('-') > 0) {
                int scoreStatusValue = Integer.parseInt(model.getOrderRefundStatus().split("-")[1]);
                if (scoreStatusValue > 0) {
                    OrderResourceStatus scoreStatus = OrderResourceStatus.values()[scoreStatusValue];
                    wrapper.eq(RefundOrder::getScoreRefundStatus, scoreStatus);
                }
            } else {
                OrderRefundStatus ors = OrderRefundStatus.values()[Integer.parseInt(model.getOrderRefundStatus())];
                if (ors == OrderRefundStatus.Refunded) {
                    wrapper.eq(RefundOrder::getRefundStatus, ors);
                    List<OrderResourceStatus> scoreRefundStatusList = Arrays.asList(OrderResourceStatus.Returned, OrderResourceStatus.None);
                    wrapper.in(RefundOrder::getScoreRefundStatus, scoreRefundStatusList);
                } else if (ors == OrderRefundStatus.WaitRefund) {
                    List<OrderRefundStatus> refundStatusList = Arrays.asList(OrderRefundStatus.Auditing, OrderRefundStatus.AuditSuccess);
                    wrapper.and(w -> w.in(RefundOrder::getRefundStatus, refundStatusList).or().eq(RefundOrder::getScoreRefundStatus, OrderResourceStatus.Returning));
                } else {
                    wrapper.eq(RefundOrder::getRefundStatus, ors);
                }
            }
        }

        if (!StringUtils.isEmpty(model.getPayType())) {
            int pt = Integer.parseInt(model.getPayType());
            wrapper.eq(RefundOrder::getPayChannel, pt);
        }
        if (!StringUtils.isEmpty(model.getKeyword())) {
            wrapper.like(RefundOrder::getUserMobile, model.getKeyword());
        }
        if (!StringUtils.isEmpty(model.getOrderName())) {
            wrapper.like(RefundOrder::getTuanName, model.getOrderName());
        }
        if (!StringUtils.isEmpty(model.getTuanType())) {
            TuanType tt = TuanType.values()[Integer.parseInt(model.getTuanType())];
            wrapper.eq(RefundOrder::getTuanType, tt);
        }
        if (!StringUtils.isEmpty(model.getOrderId())) {
            wrapper.like(RefundOrder::getOrderId, model.getOrderId());
        }

        wrapper.orderByAsc(RefundOrder::getApplyTime);

        Page<RefundOrder> page = new Page<>(pageIndex, limit);
        return baseMapper.selectPage(page, wrapper);
    }
}
