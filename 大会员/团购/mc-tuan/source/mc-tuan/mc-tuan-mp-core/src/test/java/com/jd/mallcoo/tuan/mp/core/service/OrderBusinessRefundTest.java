package com.jd.mallcoo.tuan.mp.core.service;

import com.jd.mallcoo.tuan.common.enums.*;
import com.jd.mallcoo.tuan.mp.core.repository.mongo.OrderExtendRepository;
import com.jd.mallcoo.tuan.mp.core.repository.mysql.*;
import com.jd.mallcoo.tuan.pojo.mysql.entity.*;
import org.junit.Before;
import org.junit.Test;
import org.mockito.ArgumentCaptor;
import org.mockito.InjectMocks;
import org.mockito.Mock;
import org.mockito.MockitoAnnotations;

import java.math.BigDecimal;
import java.util.List;

import static org.junit.Assert.*;
import static org.mockito.ArgumentMatchers.*;
import static org.mockito.Mockito.*;

/**
 * OrderBusiness.doRefundAudit 单元测试
 * 覆盖 Bug1：refundOrder 写库次数从 N 次降为 1 次
 */
public class OrderBusinessRefundTest {

    @InjectMocks
    private OrderBusiness orderBusiness;

    @Mock
    private RefundOrderRepository refundOrderRep;
    @Mock
    private OrderItemRepository orderItemRep;
    @Mock
    private OrderService orderService;
    @Mock
    private Coupon2Service coupon2Service;
    @Mock
    private PayService payService;
    @Mock
    private OrderExtendRepository orderExtendRep;
    @Mock
    private RefundOrderItemRepository refundOrderItemRep;

    @Before
    public void setUp() {
        MockitoAnnotations.openMocks(this);
    }

    // -----------------------------------------------------------------------
    // Bug1: 驳回审核时，refundOrder 只写库一次（无论 orderItem 有多少个）
    // -----------------------------------------------------------------------

    @Test
    public void auditFail_withMultipleOrderItems_writesRefundOrderOnce() {
        RefundOrder refundOrder = buildRefundOrder(OrderRefundStatus.Auditing, OrderRefundFlow.PayCenter, BigDecimal.TEN);
        OrderItem item1 = buildOrderItem("item1", OrderRefundStatus.Auditing);
        OrderItem item2 = buildOrderItem("item2", OrderRefundStatus.Auditing);

        when(refundOrderRep.getById("R1")).thenReturn(refundOrder);
        when(orderItemRep.getListByRefundOrderId("O1", "R1")).thenReturn(List.of(item1, item2));
        when(coupon2Service.freezeCouponV2(anyBoolean(), anyLong(), anyLong(), anyString(), anyLong(), anyString(), anyBoolean()))
                .thenReturn(true);
        when(orderService.refundSuccessBatch(anyList(), anyList(), any(), any())).thenReturn(true);

        orderBusiness.doRefundAudit("R1", OrderRefundStatus.AuditFail.getCode(), 1L, "admin");

        // refundSuccessBatch 只调用一次，即 refundOrder 只写库一次
        verify(orderService, times(1)).refundSuccessBatch(anyList(), anyList(), any(RefundOrder.class), any(RefundOrderLog.class));
        // 旧的单条方法不应被调用
        verify(orderService, never()).refundSuccess(any(), any(), any(), any());
    }

    @Test
    public void auditFail_withMultipleOrderItems_unfreezesCouponForEachItem() {
        RefundOrder refundOrder = buildRefundOrder(OrderRefundStatus.Auditing, OrderRefundFlow.PayCenter, BigDecimal.TEN);
        OrderItem item1 = buildOrderItem("item1", OrderRefundStatus.Auditing);
        OrderItem item2 = buildOrderItem("item2", OrderRefundStatus.Auditing);

        when(refundOrderRep.getById("R1")).thenReturn(refundOrder);
        when(orderItemRep.getListByRefundOrderId("O1", "R1")).thenReturn(List.of(item1, item2));
        when(coupon2Service.freezeCouponV2(anyBoolean(), anyLong(), anyLong(), anyString(), anyLong(), anyString(), anyBoolean()))
                .thenReturn(true);
        when(orderService.refundSuccessBatch(anyList(), anyList(), any(), any())).thenReturn(true);

        orderBusiness.doRefundAudit("R1", OrderRefundStatus.AuditFail.getCode(), 1L, "admin");

        // 每个 OrderItem 都要解冻券
        verify(coupon2Service, times(2)).freezeCouponV2(eq(false), anyLong(), anyLong(), anyString(), anyLong(), anyString(), eq(false));
    }

    @Test
    public void auditFail_orderItemsGetAuditFailStatus() {
        RefundOrder refundOrder = buildRefundOrder(OrderRefundStatus.Auditing, OrderRefundFlow.PayCenter, BigDecimal.TEN);
        OrderItem item1 = buildOrderItem("item1", OrderRefundStatus.Auditing);
        OrderItem item2 = buildOrderItem("item2", OrderRefundStatus.Auditing);

        when(refundOrderRep.getById("R1")).thenReturn(refundOrder);
        when(orderItemRep.getListByRefundOrderId("O1", "R1")).thenReturn(List.of(item1, item2));
        when(coupon2Service.freezeCouponV2(anyBoolean(), anyLong(), anyLong(), anyString(), anyLong(), anyString(), anyBoolean()))
                .thenReturn(true);

        ArgumentCaptor<List<OrderItem>> itemsCaptor = ArgumentCaptor.forClass(List.class);
        when(orderService.refundSuccessBatch(itemsCaptor.capture(), anyList(), any(), any())).thenReturn(true);

        orderBusiness.doRefundAudit("R1", OrderRefundStatus.AuditFail.getCode(), 1L, "admin");

        List<OrderItem> saved = itemsCaptor.getValue();
        assertEquals(2, saved.size());
        assertTrue(saved.stream().allMatch(i -> i.getRefundStatus() == OrderRefundStatus.AuditFail.getCode()));
    }

    @Test
    public void auditSuccess_fullScore_noScore_orderItemsGetRefundedStatus() {
        // FullScore 流程且无现金：AuditSuccess 应直接变为 Refunded
        RefundOrder refundOrder = buildRefundOrder(OrderRefundStatus.Auditing, OrderRefundFlow.FullScore, BigDecimal.ZERO);
        refundOrder.setScore(BigDecimal.ZERO);
        OrderItem item1 = buildOrderItem("item1", OrderRefundStatus.Auditing);

        when(refundOrderRep.getById("R1")).thenReturn(refundOrder);
        when(orderItemRep.getListByRefundOrderId("O1", "R1")).thenReturn(List.of(item1));

        ArgumentCaptor<List<OrderItem>> itemsCaptor = ArgumentCaptor.forClass(List.class);
        when(orderService.refundSuccessBatch(itemsCaptor.capture(), anyList(), any(), any())).thenReturn(true);

        orderBusiness.doRefundAudit("R1", OrderRefundStatus.AuditSuccess.getCode(), 1L, "admin");

        List<OrderItem> saved = itemsCaptor.getValue();
        assertEquals(OrderRefundStatus.Refunded.getCode(), (int) saved.get(0).getRefundStatus());
    }

    @Test
    public void auditSuccess_payCenter_singleItem_writesRefundOrderOnce() {
        RefundOrder refundOrder = buildRefundOrder(OrderRefundStatus.Auditing, OrderRefundFlow.PayCenter, BigDecimal.TEN);
        OrderItem item1 = buildOrderItem("item1", OrderRefundStatus.Auditing);

        when(refundOrderRep.getById("R1")).thenReturn(refundOrder);
        when(orderItemRep.getListByRefundOrderId("O1", "R1")).thenReturn(List.of(item1));
        // commitRefund 内部调用 payCenterApiClient，返回任意成功结果
        // commitRefund 内部通过 payService.refund 提交退款，返回 code=1(Success)
        when(payService.refund(any(com.jd.mallcoo.tuan.mp.core.client.request.RefundRequest.class)))
                .thenReturn(new com.jd.mallcoo.tuan.common.utils.ResponseModel<>());
        when(orderService.refundSuccessBatch(anyList(), anyList(), any(), any())).thenReturn(true);

        orderBusiness.doRefundAudit("R1", OrderRefundStatus.AuditSuccess.getCode(), 1L, "admin");

        verify(orderService, times(1)).refundSuccessBatch(anyList(), anyList(), any(RefundOrder.class), any(RefundOrderLog.class));
    }

    // -----------------------------------------------------------------------
    // 辅助方法
    // -----------------------------------------------------------------------

    private RefundOrder buildRefundOrder(OrderRefundStatus status, OrderRefundFlow flow, BigDecimal cash) {
        RefundOrder r = new RefundOrder();
        r.setId("R1");
        r.setOrderId("O1");
        r.setMallId(100L);
        r.setUserId(200L);
        r.setRefundStatus(status.getCode());
        r.setRefundFlow(flow.getCode());
        r.setCash(cash);
        r.setScore(BigDecimal.ZERO);
        r.setRefundType(OrderRefundType.User.getCode());
        r.setPayChannel(PayChannel.WxMpPay.getCode());
        r.setVersion(0);
        return r;
    }

    private OrderItem buildOrderItem(String id, OrderRefundStatus status) {
        OrderItem item = new OrderItem();
        item.setId(id);
        item.setOrderId("O1");
        item.setMallId(100L);
        item.setUserId(200L);
        item.setRefundOrderId("R1");
        item.setRefundStatus(status.getCode());
        item.setItemCash(BigDecimal.TEN);
        item.setItemScore(BigDecimal.ZERO);
        item.setVersion(0);
        return item;
    }
}
