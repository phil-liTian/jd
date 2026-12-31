package com.jd.mallcoo.tuan.task.core.service;

import com.jd.mallcoo.tuan.common.enums.OrderRefundStatus;
import com.jd.mallcoo.tuan.task.core.repository.mongo.TuanRepository;
import com.jd.mallcoo.tuan.task.core.repository.mysql.OrderItemRepository;
import com.jd.mallcoo.tuan.task.core.repository.mysql.RefundOrderRepository;
import com.jd.mallcoo.tuan.pojo.mysql.entity.Order;
import com.jd.mallcoo.tuan.pojo.mysql.entity.OrderItem;
import com.jd.mallcoo.tuan.pojo.mysql.entity.RefundOrder;
import org.junit.Before;
import org.junit.Test;
import org.mockito.InjectMocks;
import org.mockito.Mock;
import org.mockito.MockitoAnnotations;

import java.math.BigDecimal;
import java.util.List;

import static org.junit.Assert.assertTrue;
import static org.mockito.ArgumentMatchers.*;
import static org.mockito.Mockito.*;

/**
 * OrderRefundService.doRefundOrderFreezeCoupon 单元测试
 * 覆盖 Bug2：isExpire=true 时不覆盖终态状态
 */
public class OrderRefundServiceFreezeTest {

    @InjectMocks
    private OrderRefundService orderRefundService;

    @Mock
    private OrderItemRepository orderItemRepository;
    @Mock
    private RefundOrderRepository refundOrderRepository;
    @Mock
    private OrderTransService orderTransService;
    @Mock
    private TuanRepository tuanRep;
    @Mock
    private Coupon2Service coupon2Service;

    @Before
    public void setUp() {
        MockitoAnnotations.openMocks(this);
    }

    // -----------------------------------------------------------------------
    // Bug2: isExpire=true 时，终态退款单不应被覆盖为 AuditFail
    // -----------------------------------------------------------------------

    @Test
    public void expire_whenRefundStatusIsAuditSuccess_returnsTrue_withoutWritingDB() {
        Order order = buildOrder();
        RefundOrder refundOrder = buildRefundOrder(OrderRefundStatus.AuditSuccess);
        OrderItem item = buildOrderItem();

        when(orderItemRepository.getOrderItemsByRefundOrderId("O1", "R1")).thenReturn(List.of(item));
        when(refundOrderRepository.getRefundOrder("R1")).thenReturn(refundOrder);

        boolean result = orderRefundService.doRefundOrderFreezeCoupon(order, "R1", true, 1);

        assertTrue(result);
        // 终态不写库
        verify(orderTransService, never()).updateRefundOrder(any(), any(), any(), anyList(), anyList());
    }

    @Test
    public void expire_whenRefundStatusIsRefunded_returnsTrue_withoutWritingDB() {
        Order order = buildOrder();
        RefundOrder refundOrder = buildRefundOrder(OrderRefundStatus.Refunded);
        OrderItem item = buildOrderItem();

        when(orderItemRepository.getOrderItemsByRefundOrderId("O1", "R1")).thenReturn(List.of(item));
        when(refundOrderRepository.getRefundOrder("R1")).thenReturn(refundOrder);

        boolean result = orderRefundService.doRefundOrderFreezeCoupon(order, "R1", true, 1);

        assertTrue(result);
        verify(orderTransService, never()).updateRefundOrder(any(), any(), any(), anyList(), anyList());
    }

    @Test
    public void expire_whenRefundStatusIsManualRefund_returnsTrue_withoutWritingDB() {
        Order order = buildOrder();
        RefundOrder refundOrder = buildRefundOrder(OrderRefundStatus.ManualRefund);
        OrderItem item = buildOrderItem();

        when(orderItemRepository.getOrderItemsByRefundOrderId("O1", "R1")).thenReturn(List.of(item));
        when(refundOrderRepository.getRefundOrder("R1")).thenReturn(refundOrder);

        boolean result = orderRefundService.doRefundOrderFreezeCoupon(order, "R1", true, 1);

        assertTrue(result);
        verify(orderTransService, never()).updateRefundOrder(any(), any(), any(), anyList(), anyList());
    }

    @Test
    public void expire_whenRefundStatusIsAuditFail_returnsTrue_withoutWritingDB() {
        Order order = buildOrder();
        RefundOrder refundOrder = buildRefundOrder(OrderRefundStatus.AuditFail);
        OrderItem item = buildOrderItem();

        when(orderItemRepository.getOrderItemsByRefundOrderId("O1", "R1")).thenReturn(List.of(item));
        when(refundOrderRepository.getRefundOrder("R1")).thenReturn(refundOrder);

        boolean result = orderRefundService.doRefundOrderFreezeCoupon(order, "R1", true, 1);

        assertTrue(result);
        verify(orderTransService, never()).updateRefundOrder(any(), any(), any(), anyList(), anyList());
    }

    @Test
    public void expire_whenRefundStatusIsRefundFailed_returnsTrue_withoutWritingDB() {
        Order order = buildOrder();
        RefundOrder refundOrder = buildRefundOrder(OrderRefundStatus.RefundFailed);
        OrderItem item = buildOrderItem();

        when(orderItemRepository.getOrderItemsByRefundOrderId("O1", "R1")).thenReturn(List.of(item));
        when(refundOrderRepository.getRefundOrder("R1")).thenReturn(refundOrder);

        boolean result = orderRefundService.doRefundOrderFreezeCoupon(order, "R1", true, 1);

        assertTrue(result);
        verify(orderTransService, never()).updateRefundOrder(any(), any(), any(), anyList(), anyList());
    }

    @Test
    public void expire_whenRefundStatusIsRefundApplying_writesAuditFailToDB() {
        // RefundApplying(90) 不是终态，超时应写入 AuditFail
        Order order = buildOrder();
        RefundOrder refundOrder = buildRefundOrder(OrderRefundStatus.RefundApplying);
        OrderItem item = buildOrderItem();

        when(orderItemRepository.getOrderItemsByRefundOrderId("O1", "R1")).thenReturn(List.of(item));
        when(refundOrderRepository.getRefundOrder("R1")).thenReturn(refundOrder);
        when(orderTransService.updateRefundOrder(any(), any(), any(), anyList(), anyList())).thenReturn(true);

        orderRefundService.doRefundOrderFreezeCoupon(order, "R1", true, 1);

        verify(orderTransService, times(1)).updateRefundOrder(
                argThat(r -> r.getRefundStatus() == OrderRefundStatus.AuditFail.getCode()),
                any(), any(), anyList(), anyList());
    }

    @Test
    public void expire_whenRefundStatusIsAuditing_returnsTrue_withoutWritingDB() {
        // Auditing(10) 保持原有行为：直接跳过
        Order order = buildOrder();
        RefundOrder refundOrder = buildRefundOrder(OrderRefundStatus.Auditing);
        OrderItem item = buildOrderItem();

        when(orderItemRepository.getOrderItemsByRefundOrderId("O1", "R1")).thenReturn(List.of(item));
        when(refundOrderRepository.getRefundOrder("R1")).thenReturn(refundOrder);

        boolean result = orderRefundService.doRefundOrderFreezeCoupon(order, "R1", true, 1);

        assertTrue(result);
        verify(orderTransService, never()).updateRefundOrder(any(), any(), any(), anyList(), anyList());
    }

    // -----------------------------------------------------------------------
    // 辅助方法
    // -----------------------------------------------------------------------

    private Order buildOrder() {
        Order o = new Order();
        o.setId("O1");
        o.setMallId(100L);
        o.setUserId(200L);
        o.setTuanId(1L);
        o.setOrderStatus(com.jd.mallcoo.tuan.common.enums.OrderStatus.Payed.getCode());
        o.setVersion(0);
        return o;
    }

    private RefundOrder buildRefundOrder(OrderRefundStatus status) {
        RefundOrder r = new RefundOrder();
        r.setId("R1");
        r.setOrderId("O1");
        r.setMallId(100L);
        r.setUserId(200L);
        r.setRefundStatus(status.getCode());
        r.setCash(BigDecimal.TEN);
        r.setScore(BigDecimal.ZERO);
        r.setVersion(0);
        return r;
    }

    private OrderItem buildOrderItem() {
        OrderItem item = new OrderItem();
        item.setId("item1");
        item.setOrderId("O1");
        item.setRefundOrderId("R1");
        item.setRefundStatus(OrderRefundStatus.Auditing.getCode());
        item.setCouponStatus(com.jd.mallcoo.tuan.common.enums.CouponStatus.Unknow.getCode());
        item.setVersion(0);
        return item;
    }
}
