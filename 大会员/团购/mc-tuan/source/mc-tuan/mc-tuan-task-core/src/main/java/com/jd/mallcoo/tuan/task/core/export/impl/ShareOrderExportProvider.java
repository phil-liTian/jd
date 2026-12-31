package com.jd.mallcoo.tuan.task.core.export.impl;

import cn.hutool.core.util.DesensitizedUtil;
import com.jd.mallcoo.framework.utils.JsonUtil;
import com.jd.mallcoo.tuan.common.enums.*;
import com.jd.mallcoo.tuan.common.upload.FileService;
import com.jd.mallcoo.tuan.common.utils.DesensitizationUtil;
import com.jd.mallcoo.tuan.common.utils.EnumUtil;
import com.jd.mallcoo.tuan.common.utils.TimeUtil;
import com.jd.mallcoo.tuan.pojo.mongo.TuanShareDetail;
import com.jd.mallcoo.tuan.pojo.mysql.entity.OrderItem;
import com.jd.mallcoo.tuan.service.contract.dto.*;
import com.jd.mallcoo.tuan.task.core.export.ExportProvider;
import com.jd.mallcoo.tuan.task.core.repository.mongo.TuanShareDetailRepository;
import com.jd.mallcoo.tuan.task.core.repository.mysql.OrderItemRepository;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.ArrayList;
import java.util.List;
import java.util.stream.Collectors;

@Service
public class ShareOrderExportProvider extends ExportProvider<ShareOrderExport> {

    @Autowired
    private FileService fileService;
    @Autowired
    private TuanShareDetailRepository tuanShareDetailRepository;
    @Autowired
    private OrderItemRepository orderItemRepository;

    @Override
    protected List<ShareOrderExport> getList(String param, int page, int limit, DesensitizationModel desensitizationModel) {
        List<ShareOrderExport> result = new ArrayList<>();
        ShareProfitListQueryModel request = JsonUtil.parseObject(param, ShareProfitListQueryModel.class);
        var listPage = tuanShareDetailRepository.getOrderDetailsByQueryModel(request, page, limit);
        setList(listPage, request.getMallId(), desensitizationModel, result);
        return result;
    }

    private void setList(List<TuanShareDetail> list, long mallId, DesensitizationModel desensitizationModel, List<ShareOrderExport> result) {
        List<String> oids = list.stream().map(TuanShareDetail::getTuanOrderId).collect(Collectors.toList());

        List<OrderItem> orderItemList = orderItemRepository.getlistByOrderIds(oids);

        for (TuanShareDetail item : list) {
            ShareOrderExport export = new ShareOrderExport();
            export.setCouponRuleNo(item.getCouponRuleNo());
            export.setCouponName(item.getCouponName());
            export.setTuanOrderId(item.getTuanOrderId());
            export.setTuanShareOrderId(item.getTuanShareOrderId());
            export.setOrderName(item.getOrderName());
            export.setTuanId(item.getTuanId());

            export.setCouponStatusDesc(EnumUtil.getDesc(item.getCouponStatus(), CouponStatus.class));

            export.setWithdrawStatusDesc("--");
            export.setShareStatusDesc("--");
            export.setSharePayeeName("--");

            if (item.getCouponStatus() != TuanCouponUseStatus.GroupbuyCancel.getCode() &&
                    item.getCouponStatus() != TuanCouponUseStatus.Expire.getCode()) {
                export.setShareStatusDesc(item.getShareStatus() == TuanShareStatus.CreateFailed.getCode() ||
                        item.getShareStatus() == TuanShareStatus.Waiting.getCode() ?
                        TuanShareStatus.Waiting.getDesc() :
                        EnumUtil.getDesc(item.getShareStatus(), TuanShareStatus.class));
                export.setWithdrawStatusDesc(item.getWithdrawStatus() == TuanWithdrawStatus.Withdrawable.getCode() ? "是" : "否");
                export.setSharePayeeName(item.getSharePayeeName() != null ? item.getSharePayeeName() : "--");
            }

            export.setOrderTimeDesc(item.getOrderTime() == null || item.getOrderTime().equals(TimeUtil.MinValue) ?
                    "--" : item.getOrderTime().format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss")));
            export.setPayTimeDesc(item.getPayTime() == null || item.getPayTime().equals(TimeUtil.MinValue) ?
                    "--" : item.getPayTime().format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss")));

            export.setShareSuccessTimeDesc(item.getShareStatus() == TuanShareStatus.Success.getCode() &&
                    item.getShareSuccessTime() != null &&
                    item.getShareSuccessTime().isAfter(TimeUtil.MinValue) ?
                    item.getShareSuccessTime().format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss")) : "--");

            export.setShareAmountFaceValue(String.valueOf(item.getShareAmount() / 100.0));
            export.setCouponAmountFaceValue(String.valueOf(item.getCouponAmount() / 100.0));
            export.setMallCommissionAmountFaceValue(String.valueOf(item.getMallCommissionAmount() / 100.0));
            export.setMallCommissionRateDesc(item.getMallCommissionRate() != null && item.getMallCommissionRate().compareTo(BigDecimal.ZERO) > 0 ? item.getMallCommissionRate() + "%" : "0");

            export.setNickName(DesensitizationUtil.desensitized(item.getNickName(), DesensitizedUtil.DesensitizedType.USER_ID, desensitizationModel.getIsNickName()));
            export.setUserMobile(DesensitizationUtil.desensitized(item.getUserMobile(), DesensitizedUtil.DesensitizedType.MOBILE_PHONE, desensitizationModel.getIsSMobile()));


            OrderItem currentOrderItem = orderItemList.stream()
                    .filter(p -> p.getId().equals(item.getTuanOrderItemId()))
                    .findFirst()
                    .orElse(null);

            boolean isRefund = (currentOrderItem != null &&
                    (currentOrderItem.getRefundStatus() == OrderRefundStatus.Auditing.getCode() ||
                            currentOrderItem.getRefundStatus() == OrderRefundStatus.Refunded.getCode() ||
                            currentOrderItem.getRefundStatus() == OrderRefundStatus.AuditSuccess.getCode() ||
                            currentOrderItem.getRefundStatus() == OrderRefundStatus.WaitRefund.getCode() ||
                            currentOrderItem.getRefundStatus() == OrderRefundStatus.ManualRefund.getCode() ||
                            currentOrderItem.getRefundStatus() == OrderRefundStatus.RefundApplying.getCode()));

            export.setRefundDesc("否");
            if (isRefund) {
                export.setRefundDesc("是");
            }
            result.add(export);
        }
    }

    @Override
    protected String upload(List<ShareOrderExport> data) {
        return fileService.generateExcel(data, ShareOrderExport.class, ExportEnum.TuanShareDetail.getDesc());
    }

    @Override
    public boolean needDesensitization() {
        return true;
    }

    @Override
    public ExportEnum getExportType() {
        return ExportEnum.TuanShareDetail;
    }
}
