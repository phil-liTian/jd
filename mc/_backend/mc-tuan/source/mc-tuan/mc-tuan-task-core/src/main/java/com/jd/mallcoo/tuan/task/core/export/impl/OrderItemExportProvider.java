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
import com.jd.mallcoo.tuan.pojo.mysql.entity.OrderGoodsInfo;
import com.jd.mallcoo.tuan.pojo.mysql.entity.OrderItem;
import com.jd.mallcoo.tuan.pojo.mysql.entity.RefundOrder;
import com.jd.mallcoo.tuan.service.contract.dto.*;
import com.jd.mallcoo.tuan.task.core.export.ExportProvider;
import com.jd.mallcoo.tuan.task.core.repository.mongo.CategoryRepository;
import com.jd.mallcoo.tuan.task.core.repository.mongo.OrderExtendRepository;
import com.jd.mallcoo.tuan.task.core.repository.mongo.TuanRepository;
import com.jd.mallcoo.tuan.task.core.repository.mysql.OrderGoodsInfoRepository;
import com.jd.mallcoo.tuan.task.core.repository.mysql.OrderItemRepository;
import com.jd.mallcoo.tuan.task.core.repository.mysql.OrderRepository;
import com.jd.mallcoo.tuan.task.core.repository.mysql.RefundOrderRepository;
import com.jd.mallcoo.tuan.task.core.service.PayService;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.math.BigDecimal;
import java.time.format.DateTimeFormatter;
import java.util.ArrayList;
import java.util.Arrays;
import java.util.List;
import java.util.stream.Collectors;

@Service
public class OrderItemExportProvider extends ExportProvider<OrderItemExport> {

    @Autowired
    private FileService fileService;
    @Autowired
    private OrderRepository orderRepository;
    @Autowired
    private OrderExtendRepository orderExtendRep;
    @Autowired
    private OrderItemRepository orderItemRep;
    @Autowired
    private OrderGoodsInfoRepository orderGoodsInfoRep;
    @Autowired
    private TuanRepository tuanRep;
    @Autowired
    private CategoryRepository categoryRep;
    @Autowired
    private PayService payService;

    @Override
    protected List<OrderItemExport> getList(String param, int page, int limit, DesensitizationModel desensitizationModel) {
        List<OrderItemExport> result = new ArrayList<>();
        OrderQueryModel request = JsonUtil.parseObject(param, OrderQueryModel.class);
        var listPage = orderRepository.getOrdersByQueryExportModel(request, page, limit);
        setList(listPage, desensitizationModel, result);
        return result;
    }

    void setList(List<OrderViewModel> list, DesensitizationModel desensitizationModel, List<OrderItemExport> result) {
        List<String> oids = list.stream().map(OrderDto::getId).collect(Collectors.toList());
        if (!oids.isEmpty()) {
            List<OrderExtend> orederExtends = orderExtendRep.getByIds(oids);

            List<OrderItem> orderItemList = orderItemRep.getlistByOrderIds(oids);
            List<String> orderItemIds = orderItemList.stream().map(OrderItem::getId).collect(Collectors.toList());
            List<OrderGoodsInfo> orderGoodsInfoList = orderGoodsInfoRep.getGoodsInfosByOrderItemIds(orderItemIds);

            var channelInfoList = payService.getPayChannelSupportList();

            list.forEach(o -> {
                OrderItemExport export = new OrderItemExport();
                export.setId(o.getId());
                export.setOrderItemId(o.getOrderItemId());
                export.setOrderPayNumber(o.getOrderPayNumber());
                export.setTuanType(EnumUtil.getDesc(o.getTuanType(), TuanType.class));
                export.setTuanName(o.getTuanName());
                export.setUserId(o.getUserId() + "");
                export.setCreateTime(o.getCreateTime()== null ? "--" : o.getCreateTime().format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss")));
                export.setTuanPrice(o.getTuanPrice()== null ? "" : o.getTuanPrice().toString());
                export.setPayTime(o.getPayTime()== null ? "--" : o.getPayTime().format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss")));

                o.setBuyCount(1);
                OrderExtend oe = orederExtends.stream().filter(a -> a.getId().equals(o.getId())).findFirst().orElse(null);
                export.setBuyerMessage(oe != null ? oe.getBuyerMessage() : "");
                export.setPayOrderId(oe != null ? oe.getPayOrderId() : "");
                export.setNickName(DesensitizationUtil.desensitized(o.getNickName(), DesensitizedUtil.DesensitizedType.USER_ID, desensitizationModel.getIsNickName()));
                export.setUserMobile(DesensitizationUtil.desensitized(o.getUserMobile(), DesensitizedUtil.DesensitizedType.MOBILE_PHONE, desensitizationModel.getIsSMobile()));


                if (o.getTuanType() == TuanType.Group.getCode() && o.getGroupId() > 0) {
                    if (o.getGroupMasterPrice().compareTo(BigDecimal.ZERO) > 0) {
                        export.setGroupDiscount((o.getTuanPrice().subtract(o.getGroupMasterPrice())).multiply(new BigDecimal(o.getBuyCount())) + "(拼主)");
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

                switch (CommonEnum.getEnum(o.getRefundStatus(), OrderRefundStatus.class)) {
                    case None:
                        export.setRefundCash("0");
                        export.setReturnScore("0");
                        export.setRefundStatusDesc("未退款");
                        break;
                    case Refunded:
                        export.setRefundCash(o.getItemCash().toString());
                        export.setReturnScore(o.getItemScore().toString());
                        export.setRefundStatusDesc("已退款");
                        break;
                    case AuditFail:
                        export.setRefundCash("0");
                        export.setReturnScore("0");
                        export.setRefundStatusDesc("退款审核驳回");
                        break;
                    case Auditing:
                        export.setRefundCash(o.getItemCash().toString());
                        export.setReturnScore(o.getItemScore().toString());
                        export.setRefundStatusDesc("退款审核中");
                        break;
                    default:
                        export.setRefundCash(o.getItemCash().toString());
                        export.setReturnScore(o.getItemScore().toString());
                        export.setRefundStatusDesc("退款中");
                        break;
                }

                export.setPayCash(o.getItemCash()== null ? "" : o.getItemCash().toString());
                export.setUsedScore(o.getItemScore()== null ? "" : o.getItemScore().toString());

                List<OrderGoodsInfo> currentOrderGoodsInfo = orderGoodsInfoList.stream()
                        .filter(p -> p.getOrderItemId().equals(o.getOrderItemId()))
                        .toList();

                int totalCouponNum = 0;
                int sendedCouponNum = 0;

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

        List<Long> tids = list.stream().map(OrderDto::getTuanId).collect(Collectors.toList());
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
    protected String upload(List<OrderItemExport> data) {
        return fileService.generateExcel(data, OrderItemExport.class, ExportEnum.OrderItem.getDesc());
    }

    @Override
    public boolean needDesensitization() {
        return true;
    }

    @Override
    public ExportEnum getExportType() {
        return ExportEnum.OrderItem;
    }
}
