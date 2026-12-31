package com.jd.mallcoo.tuan.host.service.controller;

import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jd.mallcoo.tuan.common.annotation.IgnoreResponseBodyAdvice;
import com.jd.mallcoo.tuan.common.enums.CodeEnum;
import com.jd.mallcoo.tuan.common.utils.ResponseModel;
import com.jd.mallcoo.tuan.common.utils.ResultVOUtil;
import com.jd.mallcoo.tuan.pojo.mysql.entity.RefundOrder;
import com.jd.mallcoo.tuan.pojo.mysql.entity.RefundOrderItem;
import com.jd.mallcoo.tuan.service.contract.request.GetByMallIdRequest;
import com.jd.mallcoo.tuan.service.contract.request.QueryRefundOrderRequest;
import com.jd.mallcoo.tuan.service.contract.response.AuditingOrderCountModel;
import com.jd.mallcoo.tuan.service.contract.response.QueryRefundOrderResponse;
import com.jd.mallcoo.tuan.service.contract.response.RefundOrderItemEntity;
import com.jd.mallcoo.tuan.service.core.service.OrderRefundService;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

import java.util.ArrayList;
import java.util.List;
import java.util.stream.Collectors;

@RestController
@RequestMapping("/Refund/")
@Tag(name = "退款管理")
public class RefundController {

    @Autowired
    private OrderRefundService orderRefundService;

    /**
     * 查询审核中的团购退单数量和跳转地址
     * @param request 请求参数
     * @return 审核中订单数量响应
     */
    @PostMapping("AdudingOrderCount")
    @Operation(summary = "查询审核中的团购退单数量和跳转地址")
    public ResultVO<AuditingOrderCountModel> adudingOrderCount(@RequestBody GetByMallIdRequest request) {
        return ResultVOUtil.success(orderRefundService.getAdudingOrderCount(request.getMallID()));
    }

    /**
     * 查询单个退款单所对应的子单信息
     * @param request 请求参数
     * @return 退款订单查询响应
     */
    @PostMapping("QueryRefundOrder")
    @Operation(summary = "查询单个退款单所对应的子单信息")
    @IgnoreResponseBodyAdvice
    public ResponseModel<QueryRefundOrderResponse> queryRefundOrder(@RequestBody QueryRefundOrderRequest request) {
        QueryRefundOrderResponse data = new QueryRefundOrderResponse();
        data.setRefundOrderItemList(new ArrayList<>());

        RefundOrder refundOrder = orderRefundService.getRefundOrder(request.getRefundOrderId());
        if (refundOrder == null || refundOrder.getMallId() != request.getMallId() || refundOrder.getUserId() != request.getUserId()) {
            return new ResponseModel<>(CodeEnum.UserDataError.getCode(), data);
        }

        List<RefundOrderItem> refundOrderItemList = orderRefundService.getRefundOrderItemListByRefundOrderId(request.getRefundOrderId());
        if (refundOrderItemList != null && !refundOrderItemList.isEmpty()) {
            List<RefundOrderItemEntity> entityList = refundOrderItemList.stream()
                    .map(l -> {
                        RefundOrderItemEntity entity = new RefundOrderItemEntity();
                        entity.setOrderItemId(l.getOrderItemId());
                        return entity;
                    }).collect(Collectors.toList());
            data.setRefundOrderItemList(entityList);
        }
        data.setTuanId(refundOrder.getTuanId());
        data.setCash(refundOrder.getCash());
        data.setScore(refundOrder.getScore());
        return new ResponseModel<>(CodeEnum.SUCCESS.getCode(), data);
    }
}