package com.jd.mallcoo.invitelease.host.service.controller;

import com.jd.mallcoo.invitelease.common.annotation.IgnoreResponseBodyAdvice;
import com.jd.mallcoo.invitelease.pojo.mongo.lease.LeaseConfig;
import com.jd.mallcoo.invitelease.pojo.mongo.lease.StockAddress;
import com.jd.mallcoo.invitelease.service.contract.model.leaseoa.*;
import com.jd.mallcoo.invitelease.service.contract.request.BaseIDRequest;
import com.jd.mallcoo.invitelease.service.contract.request.BaseMallIdRequest;
import com.jd.mallcoo.invitelease.service.contract.request.leaseoa.OAGetOrderListRequest;
import com.jd.mallcoo.invitelease.service.contract.request.leaseoa.OALeaseRemandItemRequest;
import com.jd.mallcoo.invitelease.service.contract.request.leaseoa.OARetryRefundRequest;
import com.jd.mallcoo.invitelease.service.contract.response.ResponseModel;
import com.jd.mallcoo.invitelease.service.core.service.LeaseOAService;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

import java.util.List;
import java.util.stream.Collectors;

/**
 * 物品租借OA控制器
 * 用于后台管理端租借物品管理
 */
@RestController
@RequestMapping("/LeaseOA")
public class LeaseOAController {

    @Autowired
    private LeaseOAService leaseOAService;

    /**
     * 获取配置
     *
     * @param request 请求参数
     * @return 响应结果
     */
    @PostMapping("/LeaseConfig")
    @IgnoreResponseBodyAdvice
    public ResponseModel<LeaseConfigModel> leaseConfig(@RequestBody BaseMallIdRequest request) {
        LeaseConfigModel result = leaseOAService.getLeaseConfig(request);
        if (result != null) {
            ResponseModel<LeaseConfigModel> response = new ResponseModel<>();
            response.setCode(1);
            response.setData(result);
            return response;
        }
        return ResponseModel.error("未配置物品租借");
    }

    /**
     * 获取租借地点
     *
     * @param request 请求参数
     * @return 响应结果
     */
    @PostMapping("/GetStockAddresses")
    @IgnoreResponseBodyAdvice
    public ResponseModel<GetStockAddressesModel> getStockAddresses(@RequestBody BaseMallIdRequest request) {
        LeaseConfigModel model = leaseOAService.getLeaseConfig(request);
        if (model == null || model.getAddressList() == null) {
            return ResponseModel.error("未配置租借地点");
        }
        GetStockAddressesModel data = new GetStockAddressesModel();
        data.setStockAddress(model);
        data.setSameAddress(model.isSameAddress());
        ResponseModel<GetStockAddressesModel> response = new ResponseModel<>();
        response.setCode(1);
        response.setData(data);
        return response;
    }

    /**
     * 获取剩余库存
     *
     * @param request 请求参数
     * @return 响应结果
     */
    @PostMapping("/GetStockCount")
    @IgnoreResponseBodyAdvice
    public ResponseModel<List<StockAddressModel>> getStockCount(@RequestBody BaseIDRequest request) {
        List<StockAddressModel> model = leaseOAService.getStockCount(request);
        if (model == null) {
            return ResponseModel.error("无库存地点");
        }

        ResponseModel<List<StockAddressModel>> response = new ResponseModel<>();
        response.setCode(1);
        response.setData(model);
        return response;
    }

    /**
     * 获取订单列表
     *
     * @param request 请求参数
     * @return 响应结果
     */
    @PostMapping("/GetOrderList")
    @IgnoreResponseBodyAdvice
    public ResponseModel<List<LeaseOrderModel>> getOrderList(@RequestBody OAGetOrderListRequest request) {
        if (request.getMallID() == 0) {
            return ResponseModel.error("参数错误");
        }

        return leaseOAService.getOrderList(request);
    }

    /**
     * 是否支付费用
     *
     * @param request 请求参数
     * @return 响应结果
     */
    @PostMapping("/GetPayLeaseItemInfo")
    @IgnoreResponseBodyAdvice
    public ResponseModel<PayLeaseItemInfoModel> getPayLeaseItemInfo(@RequestBody OALeaseRemandItemRequest request) {
        return leaseOAService.getPayLeaseItemInfo(request);
    }

    /**
     * 确认出借
     *
     * @param request 请求参数
     * @return 响应结果
     */
    @PostMapping("/LeaseItem")
    @IgnoreResponseBodyAdvice
    public ResponseModel leaseItem(@RequestBody OALeaseRemandItemRequest request) {
        return leaseOAService.leaseItem(request);
    }

    /**
     * 验证出借
     *
     * @param request 请求参数
     * @return 响应结果
     */
    @PostMapping("/CheckLeaseItem")
    @IgnoreResponseBodyAdvice
    public ResponseModel<GetCheckLeaseItemModel> checkLeaseItem(@RequestBody OALeaseRemandItemRequest request) {
        return leaseOAService.checkLeaseItem(request);
    }

    /**
     * 确认归还(无使用费归还)
     *
     * @param request 请求参数
     * @return 响应结果
     */
    @PostMapping("/RemandItem")
    @IgnoreResponseBodyAdvice
    public ResponseModel remandItem(@RequestBody OALeaseRemandItemRequest request) {
        return leaseOAService.remandItem(request);
    }

    /**
     * 退款-重试
     *
     * @param request 请求参数
     * @return 响应结果
     */
    @PostMapping("/RetryRemand")
    @IgnoreResponseBodyAdvice
    public ResponseModel retryRemand(@RequestBody OARetryRefundRequest request) {
        return leaseOAService.retryRemand(request);
    }
}
