package com.jd.mallcoo.tuan.task.core.export.impl;

import cn.hutool.core.util.DesensitizedUtil;
import com.jd.mallcoo.framework.utils.JsonUtil;
import com.jd.mallcoo.tuan.common.enums.*;
import com.jd.mallcoo.tuan.common.upload.FileService;
import com.jd.mallcoo.tuan.common.utils.DesensitizationUtil;
import com.jd.mallcoo.tuan.common.utils.EnumUtil;
import com.jd.mallcoo.tuan.pojo.mongo.Category;
import com.jd.mallcoo.tuan.pojo.mongo.OrderExtend;
import com.jd.mallcoo.tuan.pojo.mongo.TuanOffer;
import com.jd.mallcoo.tuan.pojo.mysql.entity.Order;
import com.jd.mallcoo.tuan.pojo.mysql.entity.OrderGoodsInfo;
import com.jd.mallcoo.tuan.pojo.mysql.entity.OrderItem;
import com.jd.mallcoo.tuan.pojo.mysql.entity.RefundOrder;
import com.jd.mallcoo.tuan.service.contract.dto.DesensitizationModel;
import com.jd.mallcoo.tuan.service.contract.dto.OrderExport;
import com.jd.mallcoo.tuan.service.contract.dto.OrderQueryModel;
import com.jd.mallcoo.tuan.task.core.client.response.SupportPayChannelModel;
import com.jd.mallcoo.tuan.task.core.export.ExportProvider;
import com.jd.mallcoo.tuan.task.core.repository.mongo.CategoryRepository;
import com.jd.mallcoo.tuan.task.core.repository.mongo.OrderExtendRepository;
import com.jd.mallcoo.tuan.task.core.repository.mongo.TuanRepository;
import com.jd.mallcoo.tuan.task.core.repository.mysql.OrderGoodsInfoRepository;
import com.jd.mallcoo.tuan.task.core.repository.mysql.OrderItemRepository;
import com.jd.mallcoo.tuan.task.core.repository.mysql.OrderRepository;
import com.jd.mallcoo.tuan.task.core.repository.mysql.RefundOrderRepository;
import com.jd.mallcoo.tuan.task.core.service.PayService;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.math.BigDecimal;
import java.time.format.DateTimeFormatter;
import java.util.ArrayList;
import java.util.Arrays;
import java.util.List;
import java.util.stream.Collectors;

@Service
public class OrderExportProvider extends ExportProvider<OrderExport> {

    @Autowired
    private FileService fileService;
    @Autowired
    private OrderRepository orderRepository;
    @Autowired
    private OrderExtendRepository orderExtendRep;
    @Autowired
    private RefundOrderRepository refundOrderRep;
    @Autowired
    private OrderItemRepository orderItemRep;
    @Autowired
    private OrderGoodsInfoRepository orderGoodsInfoRep;
    @Autowired
    private PayService payService;
    @Autowired
    private TuanRepository tuanRep;
    @Autowired
    private CategoryRepository categoryRep;

    @Override
    protected List<OrderExport> getList(String param, int page, int limit, DesensitizationModel desensitizationModel) {
        List<OrderExport> result = new ArrayList<>();
        OrderQueryModel request = JsonUtil.parseObject(param, OrderQueryModel.class);
        var listPage = orderRepository.getList(request.getMallId(), request, page, limit);
        setList(listPage.getRecords(), request.getMallId(), desensitizationModel, result);
        return result;
    }

    private void setList(List<Order> list, long mallId, DesensitizationModel desensitizationModel, List<OrderExport> result) {
        List<String> oids = list.stream().map(Order::getId).collect(Collectors.toList());
        if (!oids.isEmpty()) {
            List<OrderExtend> orederExtends = orderExtendRep.getByIds(oids);

            List<RefundOrder> refundOrderList = refundOrderRep.getByMallIdAndOrderIds(oids, mallId);
            List<OrderItem> orderItemList = orderItemRep.getlistByOrderIds(oids);
            List<String> orderItemIds = orderItemList.stream().map(OrderItem::getId).collect(Collectors.toList());
            List<OrderGoodsInfo> orderGoodsInfoList = orderGoodsInfoRep.getGoodsInfosByOrderItemIds(orderItemIds);

            var channelInfoList = payService.getPayChannelSupportList();

            list.forEach(o -> {
                OrderExport export = new OrderExport();
                export.setId(o.getId());
                export.setTuanType(EnumUtil.getDesc(o.getTuanType(), TuanType.class));
                export.setTuanId(o.getTuanId() + "");
                export.setTuanName(o.getTuanName());
                export.setUserId(o.getUserId() + "");
                export.setCreateTime(o.getCreateTime()== null ? "--" : o.getCreateTime().format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss")));
                export.setTuanPrice(o.getTuanPrice().toString());
                export.setBuyCount(o.getBuyCount() + "");
                export.setUsedScore(o.getUsedScore() + "");
                export.setScorePrice(o.getScorePrice().toString());
                export.setPayCash(o.getPayCash().toString());
                export.setPayTime(o.getPayTime()== null ? "--" : o.getPayTime().format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss")));

                OrderExtend oe = orederExtends.stream().filter(a -> a.getId().equals(o.getId())).findFirst().orElse(null);
                export.setBuyerMessage(oe != null ? oe.getBuyerMessage() : "");
                export.setPayOrderId(oe != null ? oe.getPayOrderId() : "");
                export.setTotalAmount(o.getTuanPrice().multiply(new BigDecimal(o.getBuyCount())).toString());
                export.setNickName(DesensitizationUtil.desensitized(o.getNickName(), DesensitizedUtil.DesensitizedType.USER_ID, desensitizationModel.getIsNickName()));
                export.setUserMobile(DesensitizationUtil.desensitized(o.getUserMobile(), DesensitizedUtil.DesensitizedType.MOBILE_PHONE, desensitizationModel.getIsSMobile()));

                if (o.getTuanType() == TuanType.Group.getCode() && o.getGroupId() > 0) {
                    if (o.getGroupMasterPrice().compareTo(BigDecimal.ZERO) > 0) {
                        export.setGroupDiscount((o.getTuanPrice().subtract(o.getGroupMasterPrice())).multiply(new BigDecimal(o.getBuyCount())).toString() + "(拼主)");
                    } else {
                        export.setGroupDiscount((o.getTuanPrice().subtract(o.getGroupPrice())).multiply(new BigDecimal(o.getBuyCount())).toString());
                    }
                }

                if (o.getTuanType() != TuanType.Group.getCode()) {
                    if (oe != null && oe.getMemberDiscountPrice().compareTo(BigDecimal.ZERO) > 0) {
                        export.setMemberLevelDiscount((o.getTuanPrice().subtract(oe.getMemberDiscountPrice())).multiply(new BigDecimal(o.getBuyCount())).toString());
                    }
                    if (oe != null && oe.getPaidMemberDiscountPrice().compareTo(BigDecimal.ZERO) > 0) {
                        export.setMemberLevelDiscount((o.getTuanPrice().subtract(oe.getPaidMemberDiscountPrice())).multiply(new BigDecimal(o.getBuyCount())).toString());
                    }
                }

                export.setGroupStatusDesc(getGroupStatusDesc(o.getGroupStatus()));
                export.setScoreStatusDesc(getScoreStatusDesc(o.getScoreStatus()));
                export.setOrderStatusDesc(getOrderStatusDesc(o.getOrderStatus()));
                export.setShareStatusDesc(oe != null && oe.getShareStatus() != TuanShareStatus.None.getCode() ? EnumUtil.getDesc(oe.getShareStatus(), TuanShareStatus.class) : "--");

                List<Integer> allowOrderStatus = Arrays.asList(OrderRefundStatus.AuditSuccess.getCode(), OrderRefundStatus.WaitRefund.getCode(), OrderRefundStatus.Refunded.getCode(), OrderRefundStatus.ManualRefund.getCode());

                List<RefundOrder> currentRefundOrders = refundOrderList.stream()
                        .filter(a -> a.getOrderId().equals(o.getId()) && allowOrderStatus.contains(a.getRefundStatus()))
                        .toList();

                BigDecimal refundTotalCash = BigDecimal.ZERO;
                BigDecimal returnTotalScore = BigDecimal.ZERO;
                export.setRefundDesc("否");
                if (!currentRefundOrders.isEmpty()) {
                    refundTotalCash = currentRefundOrders.stream().map(RefundOrder::getCash).reduce(BigDecimal.ZERO, BigDecimal::add);
                    returnTotalScore = currentRefundOrders.stream().map(RefundOrder::getScore).reduce(BigDecimal.ZERO, BigDecimal::add);
                    export.setRefundDesc("是");
                }
                export.setRefundCash(refundTotalCash.toString());
                export.setReturnScore(returnTotalScore.toString());

                List<OrderItem> currentOrderItems = orderItemList.stream().filter(p -> p.getOrderId().equals(o.getId())).toList();
                List<String> currentOrderItemIds = currentOrderItems.stream().map(OrderItem::getId).toList();
                List<OrderGoodsInfo> currentOrderGoodsInfo = orderGoodsInfoList.stream().filter(p -> currentOrderItemIds.contains(p.getOrderItemId())).toList();

                int totalCouponNum = 0;
                int sendedCouponNum = 0;
                int orderItemNum = currentOrderItems.size();

                export.setSendCouponDesc("--");
                export.setSendCouponStatusDesc("--");
                export.setChannelDesc("--");

                if (o.getOrderStatus() == OrderStatus.Payed.getCode()) {
                    totalCouponNum = currentOrderGoodsInfo.size();
                    sendedCouponNum = (int) currentOrderGoodsInfo.stream().filter(p -> p.getCouponId() > 0).count();
                    export.setSendCouponDesc(sendedCouponNum + "/" + totalCouponNum);
                    export.setSendCouponStatusDesc(EnumUtil.getDesc(o.getSendCouponStatus(), SendCouponStatus.class));
                    export.setChannelDesc(getPayChannelDesc(channelInfoList, o.getPayChannel()));
                }
                result.add(export);
            });
        }

        List<Long> tids = list.stream().map(Order::getTuanId).collect(Collectors.toList());
        if (!tids.isEmpty()) {
            List<TuanOffer> tuans = tuanRep.getTuanListByIds(tids);
            List<Long> categoryIds = tuans.stream().map(TuanOffer::getCategoryId).collect(Collectors.toList());
            if (!categoryIds.isEmpty()) {
                List<Category> tuanCategories = categoryRep.getByIds(categoryIds);
                result.forEach(o -> {
                    TuanOffer tuan = tuans.stream().filter(t -> t.getId() == Long.parseLong(o.getTuanId())).findFirst().orElse(null);
                    if (tuan != null) {
                        Category category = tuanCategories.stream().filter(tc -> tc.getId() == (tuan.getCategoryId())).findFirst().orElse(null);
                        o.setTuanCategoryName(category != null ? category.getName() : null);
                    }
                });
            }
        }
    }

    @Override
    protected String upload(List<OrderExport> data) {
        return fileService.generateExcel(data, OrderExport.class, ExportEnum.Order.getDesc());
    }

    @Override
    public boolean needDesensitization() {
        return true;
    }

    @Override
    public ExportEnum getExportType() {
        return ExportEnum.Order;
    }
}
