package com.jd.mallcoo.tuan.host.mp.controller;

import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jd.mallcoo.tuan.common.Pager;
import com.jd.mallcoo.tuan.common.annotation.IgnoreResponseBodyAdvice;
import com.jd.mallcoo.tuan.common.enums.*;
import com.jd.mallcoo.tuan.common.exception.BizException;
import com.jd.mallcoo.tuan.common.upload.CookieUtil;
import com.jd.mallcoo.tuan.common.upload.DownLoadUtil;
import com.jd.mallcoo.tuan.common.upload.FileService;
import com.jd.mallcoo.tuan.common.utils.JsonUtil;
import com.jd.mallcoo.tuan.common.utils.ResultVOUtil;
import com.jd.mallcoo.tuan.host.mp.Permission;
import com.jd.mallcoo.tuan.mp.contract.request.*;
import com.jd.mallcoo.tuan.mp.contract.response.*;
import com.jd.mallcoo.tuan.mp.core.client.response.SupportPayChannelModel;
import com.jd.mallcoo.tuan.mp.core.service.OrderBusiness;
import com.jd.mallcoo.tuan.mp.core.service.PayService;
import com.jd.mallcoo.tuan.mp.core.service.TuanBusiness;
import com.jd.mallcoo.tuan.pojo.mongo.ExportTask;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import jakarta.servlet.http.HttpServletResponse;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.http.HttpHeaders;
import org.springframework.http.HttpMethod;
import org.springframework.http.MediaType;
import org.springframework.http.client.SimpleClientHttpRequestFactory;
import org.springframework.util.StreamUtils;
import org.springframework.web.bind.annotation.*;
import org.springframework.web.client.RequestCallback;
import org.springframework.web.client.RestTemplate;
import org.springframework.web.util.UriComponents;
import org.springframework.web.util.UriComponentsBuilder;

import java.io.IOException;
import java.io.UnsupportedEncodingException;
import java.net.URLDecoder;
import java.net.URLEncoder;
import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.*;

@RestController
@Tag(name = "订单管理")
@RequestMapping("Order/")
public class OrderController extends BaseController {


    @Autowired
    private TuanBusiness tuanBusiness;

    @Autowired
    private OrderBusiness orderBusiness;

    @Autowired
    private PayService payService;

    @Autowired
    private DownLoadUtil downLoadUtil;

    @PostMapping("OrderList")
    @Operation(summary = "订单列表")
    @CheckPermission(Permission.order_List)
    public ResultVO<OrderListResponse> orderList(@RequestBody OrderListRequest request) {
        OrderListResponse result = new OrderListResponse();
        result.setActivityId(request.getActivityId());
        result.setGroupOrderId(request.getgId());
        result.setOrderId(request.getOrderId());
        result.setTuanList(tuanBusiness.getTuanByMallId(request.getMallID()));

        if (StringUtils.isNotEmpty(request.getgId()) && StringUtils.isNotEmpty(request.getoTime())) {
            try {
                LocalDateTime.parse(request.getoTime());
                result.setCreateTimeStart(request.getoTime());
            } catch (Exception e) {
                //解析失败不处理
            }
        }
        return ResultVOUtil.success(result);
    }

    @PostMapping("OrderListView")
    @Operation(summary = "订单列表视图")
    @CheckPermission(Permission.order_List)
    public ResultVO<Pager<OrderViewModel>> orderListView(@RequestBody OrderListViewRequest request) {
        try {
            Pager<OrderViewModel> pager = orderBusiness.getList(request.getMallID(),
                    request, isHasOperatePermission(false));

            return ResultVOUtil.success(pager);
        } catch (Exception ex) {
            return ResultVOUtil.fail(ex.getMessage());
        }
    }

    @PostMapping("OrderExport")
    @Operation(summary = "订单导出")
    @CheckPermission(Permission.order_List)
    public ResultVO<Object> orderExport(@RequestBody OrderQueryModel model) {
        try {
            ExportTask task = new ExportTask();
            task.setCreator(AuthContextUtil.getCurrentUser().getNickName());
            task.setExportType(ExportEnum.Order.getCode());
            task.setStatus(TaskState.Watting.getCode());
            task.setQueryModel(JsonUtil.obj2String(model));
            task.setCreateTime(LocalDateTime.now());
            task.setNextExeTime(LocalDateTime.now());
            task.setMallId(model.getMallId());
            task.setCreatorId(AuthContextUtil.getCurrentUser().getId());

            orderBusiness.saveTask(task);
            return ResultVOUtil.success("ok");
        } catch (Exception ex) {
            return ResultVOUtil.fail(ex.getMessage());
        }
    }

    @PostMapping("OrderItemExport")
    @Operation(summary = "订单明细导出")
    @CheckPermission(Permission.order_List)
    public ResultVO<Object> orderItemExport(@RequestBody OrderQueryModel model) {
        try {
            ExportTask task = new ExportTask();
            task.setCreator(AuthContextUtil.getCurrentUser().getNickName());
            task.setExportType(ExportEnum.OrderItem.getCode());
            task.setStatus(TaskState.Watting.getCode());
            task.setQueryModel(JsonUtil.obj2String(model));
            task.setCreateTime(LocalDateTime.now());
            task.setNextExeTime(LocalDateTime.now());
            task.setMallId(model.getMallId());
            task.setCreatorId(AuthContextUtil.getCurrentUser().getId());

            orderBusiness.saveTask(task);
            return ResultVOUtil.success("ok");
        } catch (Exception ex) {
            return ResultVOUtil.fail(ex.getMessage());
        }
    }

    @GetMapping("RefundOrderList")
    @Operation(summary = "退款订单列表")
    @CheckPermission(Permission.refundOrder_List)
    public ResultVO<RefundOrderListResponse> refundOrderList(@RequestParam(value = "orderId", required = false) String orderId,
                                                             @RequestParam(value = "mallId", defaultValue = "0") long mallId) {
        RefundOrderListResponse result = new RefundOrderListResponse();
        result.setOrderId(orderId);
        if (mallId == 0) {
            result.setTuanList(tuanBusiness.getTuanByMallId(mallId));
        } else {
            result.setTuanList(tuanBusiness.getTuanByMallId(mallId));
        }
        return ResultVOUtil.success(result);
    }

    @PostMapping("RefundOrderListView")
    @Operation(summary = "退款订单列表视图")
    @CheckPermission(Permission.refundOrder_List)
    public ResultVO<Pager<RefundOrderViewModel>> refundOrderListView(@RequestBody RefundOrderListViewRequest request) {
        try {
            Pager<RefundOrderViewModel> pager = orderBusiness.getRefundOrderList(request.getMallID(),
                    request, isHasOperatePermission(false));

            return ResultVOUtil.success(pager);
        } catch (Exception ex) {
            return ResultVOUtil.fail(ex.getMessage());
        }
    }

    @GetMapping("RefundOrderItemListView")
    @Operation(summary = "退款订单商品列表视图")
    @CheckPermission(Permission.refundOrder_List)
    public ResultVO<List<RefundOrderItemDto>> refundOrderItemListView(@RequestParam(value = "orderId") String orderId) {
        List<RefundOrderItemDto> orderItemList = orderBusiness.getRefundOrderItemList(orderId);
        return ResultVOUtil.success(orderItemList);
    }

    @PostMapping("DoRefundAudit")
    @Operation(summary = "修改退款状态")
    @CheckPermission(value = Permission.refundOrder_Edit)
    public ResultVO<Object> doRefundAudit(@RequestParam(value = "id") String id,
                                          @RequestParam(value = "status") Integer status,
                                          @RequestParam(value = "mallId") long mallId) {
        try {
            if (!isCanOperate(mallId)) {
                return ResultVOUtil.fail(false, "用户没有操作商场的权限");
            }

            boolean mallHasOrder = orderBusiness.declareMallHasRefundOrder(id, mallId);
            if (!mallHasOrder) {
                return ResultVOUtil.fail(false, "商场与数据不匹配");
            }

            boolean flag = orderBusiness.doRefundAudit(id, status, AuthContextUtil.getCurrentUser().getId(),
                    AuthContextUtil.getCurrentUser().getName());
            return ResultVOUtil.success(flag);
        } catch (Exception ex) {
            return ResultVOUtil.fail(false, ex.getMessage());
        }
    }

    @PostMapping("BatchRefundAudit")
    @Operation(summary = "批量审核通过")
    @CheckPermission(value = Permission.refundOrder_Edit)
    public ResultVO<Object> batchRefundAudit(@RequestParam(value = "ids") String[] ids) {
        try {
            if (ids == null || ids.length == 0) {
                return ResultVOUtil.fail("请传入需要批量退款的单号");
            }

            Map<String, String> result = orderBusiness.batchRefund(ids, AuthContextUtil.getCurrentUser().getId(),
                    AuthContextUtil.getCurrentUser().getName());

            StringBuilder sb = new StringBuilder();
            for (Map.Entry<String, String> r : result.entrySet()) {
                sb.append("<p>").append(r.getKey()).append(":").append(r.getValue()).append("</p>");
            }
            return ResultVOUtil.success(sb.toString());
        } catch (Exception ex) {
            return ResultVOUtil.fail(ex.getMessage());
        }
    }

    @PostMapping("RefundOrderExport")
    @Operation(summary = "退款订单导出")
    @CheckPermission(value = Permission.refundOrder_List)
    public ResultVO<Object> refundOrderExport(@RequestBody RefundOrderQueryModel model) {
        try {
            ExportTask task = new ExportTask();
            task.setCreator(AuthContextUtil.getCurrentUser().getNickName());
            task.setExportType(ExportEnum.RefundOrder.getCode());
            task.setStatus(TaskState.Watting.getCode());
            task.setQueryModel(JsonUtil.obj2String(model));
            task.setCreateTime(LocalDateTime.now());
            task.setNextExeTime(LocalDateTime.now());
            task.setMallId(model.getMallId());
            task.setCreatorId(AuthContextUtil.getCurrentUser().getId());

            orderBusiness.saveTask(task);
            return ResultVOUtil.success("ok");
        } catch (Exception ex) {
            return ResultVOUtil.fail(ex.getMessage());
        }
    }

    @GetMapping("CouponsView")
    @Operation(summary = "订单商品列表视图")
    public ResultVO<CouponsViewResponse> couponsView(@RequestParam(value = "orderId") String orderId,
                                                     @RequestParam(value = "orderItemId", required = false) String orderItemId,
                                                     @RequestParam(value = "refundOrderId", required = false) String refundOrderId) {
        CouponsViewResponse couponsViewResponse = orderBusiness.couponsView(orderId, orderItemId, refundOrderId);
        return ResultVOUtil.success(couponsViewResponse);
    }

    @PostMapping("ReDeliveryCoupon")
    @Operation(summary = "重试发券")
    @CheckPermission(Permission.order_List)
    public ResultVO<String> reDeliveryCoupon(@RequestParam(value = "orderId") String orderId,
                                             @RequestParam(value = "mallId") long mallId) {
        try {
            boolean result = orderBusiness.doReDeliveryCoupon(orderId, mallId);
            if (result) {
                return ResultVOUtil.success("重试发券成功，请稍后查看发券结果。");
            }
            return ResultVOUtil.fail("重试发券失败。");
        } catch (Exception ex) {
            return ResultVOUtil.fail(ex.getMessage());
        }
    }

    @PostMapping("Refund")
    @Operation(summary = "申请退款")
    @CheckPermission(value = Permission.order_List)
    public ResultVO<String> refund(@RequestParam(value = "orderId") String orderId,
                                   @RequestParam(value = "orderItemId") String orderItemId,
                                   @RequestParam(value = "refundReason") String refundReason,
                                   @RequestParam(value = "mallId") long mallId) {
        try {
            String result = orderBusiness.applyRefundOrderItem(mallId,
                    AuthContextUtil.getCurrentUser().getId(),
                    orderId,
                    orderItemId,
                    refundReason,
                    AuthContextUtil.getCurrentUser().getNickName());

            if (StringUtils.isEmpty(result)) {
                return ResultVOUtil.success("ok");
            }
            return ResultVOUtil.fail(result);
        } catch (Exception ex) {
            return ResultVOUtil.fail(ex.getMessage());
        }
    }

    @PostMapping("ReTryReturnScore")
    @Operation(summary = "重试退积分")
    @CheckPermission(value = Permission.order_List)
    public ResultVO<Boolean> reTryReturnScore(@RequestParam(value = "id") String id) {
        try {
            boolean flag = orderBusiness.reTryReturnScore(id);
            return ResultVOUtil.success(flag);
        } catch (Exception ex) {
            return ResultVOUtil.fail(ex.getMessage());
        }
    }

    @PostMapping("DoSignReturnResult")
    @Operation(summary = "标记退款成功")
    @CheckPermission(value = Permission.order_List)
    public ResultVO<Boolean> doSignReturnResult(@RequestParam(value = "id") String id) {
        try {
            boolean flag = orderBusiness.signReturnResult(id);
            return ResultVOUtil.success(flag);
        } catch (Exception ex) {
            return ResultVOUtil.fail(ex.getMessage());
        }
    }

    @GetMapping("TaskList")
    @Operation(summary = "导出任务列表")
    @CheckPermission(Permission.order_List)
    public ResultVO<Object> taskList(@RequestParam(value = "mallId") long mallId) {
        Map<String, Object> result = new HashMap<>();
        result.put("mallId", mallId);
        return ResultVOUtil.success(result);
    }

    @PostMapping("TaskListView")
    @Operation(summary = "导出任务列表视图")
    @CheckPermission(Permission.order_List)
    public ResultVO<Pager<ExportTaskDto>> taskListView(@RequestBody SearchExportTaskModel request) {

        if ( !isCanOperate(request.getSearchModel().getMallId())) {
            return ResultVOUtil.fail("用户没有操作商场的权限");
        }
        LocalDateTime startTime = null;
        LocalDateTime endTime = null;
        
        // 从请求模型中提取开始时间和结束时间
        if (request.getSearchModel() != null) {
            String startExportTimeStr = request.getSearchModel().getStartExportTime();
            String endExportTimeStr = request.getSearchModel().getEndExportTime();
            
            // 转换字符串时间为LocalDateTime
            if (startExportTimeStr != null && !startExportTimeStr.trim().isEmpty()) {
                startTime = LocalDateTime.parse(startExportTimeStr,
                        java.time.format.DateTimeFormatter.ofPattern("yyyy-M-d HH:mm"));
            }
            
            if (endExportTimeStr != null && !endExportTimeStr.trim().isEmpty()) {
                endTime = LocalDateTime.parse(endExportTimeStr,
                        java.time.format.DateTimeFormatter.ofPattern("yyyy-M-d HH:mm"));
            }
        }

        Pager<ExportTaskDto> pager = orderBusiness.getExportList(request.getSearchModel().getMallId(),
                AuthContextUtil.getCurrentUser().getId(),
                        request.getSearchModel().getType(),
                request.getSearchModel().getStatus(),
                startTime,
                endTime,
                request.getPageIndex(),
                request.getPageSize());

        return ResultVOUtil.success(pager);
    }


    @GetMapping("OssDownload")
    @Operation(summary = "导出下载")
    public void ossDownload(@RequestParam(value = "url") String url,
                            @RequestParam(value = "mallID") long mallID) {
        if (!isCanOperate(mallID)) {
            throw new BizException("用户没有操作商场的权限");
        } else {
            downLoadUtil.download(url, AuthTypeEnum.SECRET, null);
        }
    }

    @GetMapping("GroupOrderList")
    @Operation(summary = "拼团订单列表")
    @CheckPermission(Permission.order_List)
    public ResultVO<Void> groupOrderList() {
        return ResultVOUtil.success();
    }

    @PostMapping("GroupOrderExport")
    @Operation(summary = "拼团订单导出")
    @CheckPermission(value = Permission.order_List)
    public ResultVO<Object> groupOrderExport(@RequestBody GroupOrderQueryModel model) {
        try {
            ExportTask task = new ExportTask();
            task.setCreator(AuthContextUtil.getCurrentUser().getNickName());
            task.setExportType(ExportEnum.GroupOrder.getCode());
            task.setStatus(TaskState.Watting.getCode());
            task.setQueryModel(JsonUtil.obj2String(model));
            task.setCreateTime(LocalDateTime.now());
            task.setNextExeTime(LocalDateTime.now());
            task.setMallId(model.getMallId());
            task.setCreatorId(AuthContextUtil.getCurrentUser().getId());

            orderBusiness.saveTask(task);
            return ResultVOUtil.success("ok");
        } catch (Exception ex) {
            return ResultVOUtil.fail(ex.getMessage());
        }
    }

    @PostMapping("DoRefresh")
    @Operation(summary = "刷新退款订单")
    @CheckPermission(Permission.RefreshGoods)
    public ResultVO<String> doRefresh() {
        String startTime = LocalDateTime.now().format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss"));
        orderBusiness.refreshRefundOrder();
        String mess = String.format("时间%s--%s",
                startTime,
                LocalDateTime.now().format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss")));
        return ResultVOUtil.success(mess);
    }

    @PostMapping("DoRefreshInfo")
    @Operation(summary = "刷新订单信息")
    @CheckPermission(Permission.RefreshGoods)
    public ResultVO<String> doRefreshInfo() {
        String startTime = LocalDateTime.now().format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss"));
        orderBusiness.refreshOrderInfo();
        String mess = String.format("时间%s--%s",
                startTime,
                LocalDateTime.now().format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss")));
        return ResultVOUtil.success(mess);
    }

    @PostMapping("PayChannelInfoDict")
    @Operation(summary = "支付渠道信息字典")
    public ResultVO<List<SupportPayChannelModel>> payChannelInfoDict() {
        return ResultVOUtil.success(payService.getPayChannelSupportList());
    }
}