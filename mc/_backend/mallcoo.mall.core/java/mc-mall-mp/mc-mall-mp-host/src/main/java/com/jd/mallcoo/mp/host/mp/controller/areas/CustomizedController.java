package com.jd.mallcoo.mp.host.mp.controller.areas;

import com.jd.mallcoo.mp.host.mp.controller.BaseController;
import com.jd.mallcoo.mp.host.mp.dto.RefundOrderRequest;
import com.jd.mallcoo.mp.mp.contract.response.ApiResponse;
import com.jd.mallcoo.mp.mp.core.business.qt.QtCustomizedService;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

import java.util.ArrayList;
import java.util.List;

/**
 * 定制控制器
 * 对应 .NET: Mc.Mall.MP.WebSite.Areas.API.Controllers.CustomizedController
 *
 * @author mallcoo
 */
@RestController
@RequestMapping("api/Customized/")
@Tag(name = "定制服务", description = "前滩定制相关接口")
public class CustomizedController extends BaseController {

    private static final Logger logger = LoggerFactory.getLogger(CustomizedController.class);

    private final QtCustomizedService qtCustomizedService;

    @Autowired
    public CustomizedController(QtCustomizedService qtCustomizedService) {
        this.qtCustomizedService = qtCustomizedService;
    }

    /**
     * 无条件退款--前滩定制
     *
     * @param request 退款请求
     * @return 退款结果
     */
    @PostMapping("RefundOrder")
    @Operation(summary = "无条件退款", description = "前滩定制退款接口")
    public ApiResponse refundOrder(@RequestBody RefundOrderRequest request) {
        logger.info("收到退款请求, mallID: {}, orderID: {}", request.getMallID(), request.getOrderID());
        
        // 参数校验
        if (request.getMallID() == null || request.getMallID() < 1) {
            return ApiResponse.fail(-1, "商场ID不能为空");
        }
        
        boolean hasOrder = (request.getOrderID() != null && request.getOrderID() > 0) 
                || (request.getOrderNo() != null && !request.getOrderNo().isEmpty())
                || (request.getOrderIDList() != null && !request.getOrderIDList().isEmpty());
        
        if (!hasOrder) {
            return ApiResponse.fail(-1, "订单ID、订单编号、订单ID列表至少提供一个");
        }
        
        if (request.getUserName() == null || request.getUserName().isEmpty()) {
            return ApiResponse.fail(-1, "操作人姓名不能为空");
        }
        
        if (request.getUserID() == null || request.getUserID() < 1) {
            return ApiResponse.fail(-1, "操作人ID不能为空");
        }
        
        // 生成任务号列表
        List<String> taskNoList = new ArrayList<>();
        if (request.getOrderIDList() != null && !request.getOrderIDList().isEmpty()) {
            for (int i = 0; i < request.getOrderIDList().size(); i++) {
                taskNoList.add(createRefundTaskNo(request.getUserID()));
            }
        } else {
            taskNoList.add(createRefundTaskNo(request.getUserID()));
        }
        
        // 调用退款服务
        QtCustomizedService.QtRefundResult result = qtCustomizedService.refundOrder(
                request.getMallID(),
                request.getActivityID(),
                request.getOrderID(),
                request.getOrderNo(),
                request.getUserID(),
                request.getUserName(),
                taskNoList,
                request.getOrderIDList()
        );
        
        if (!result.isSuccess()) {
            logger.warn("退款失败: {}", result.getMessage());
            return ApiResponse.fail(-1, result.getMessage());
        }
        
        logger.info("退款任务创建成功, taskNoList: {}", taskNoList);
        return ApiResponse.success();
    }
    
    /**
     * 创建退款任务号
     */
    private String createRefundTaskNo(Long userId) {
        return "REFUND_" + userId + "_" + System.currentTimeMillis();
    }
}
