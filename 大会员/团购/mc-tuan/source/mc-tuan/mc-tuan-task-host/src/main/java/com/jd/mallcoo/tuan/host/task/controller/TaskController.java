package com.jd.mallcoo.tuan.host.task.controller;

import com.jd.mallcoo.tuan.common.task.TaskConstant;
import com.jd.mallcoo.tuan.task.core.job.ExportTaskJob;
import com.jd.mallcoo.tuan.task.core.service.*;
import io.swagger.v3.oas.annotations.Operation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;

@RestController
@RequestMapping("/task")
public class TaskController {

    @Autowired
    private TaskCenter taskCenter;
    @Autowired
    private OrderCommonService orderCommonService;
    @Autowired
    private OrderPayService orderPayService;
    @Autowired
    private OrderRefundService orderRefundService;
    @Autowired
    private TuanActivityService tuanActivityService;
    @Autowired
    private TuanService tuanService;
    @Autowired
    private ExportTaskJob exportTaskJob;

    @PostMapping("/export")
    @Operation(summary = "导出")
    public String test() {
        exportTaskJob.execute();
        return LocalDateTime.now().format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss"));
    }

    @PostMapping("/onDeliveryCouponTask")
    public boolean onDeliveryCouponTask() {
        return taskCenter.onTaskRun(TaskConstant.DeliveryCouponTaskKey, orderCommonService::onDeliveryCouponTask);
    }

    @PostMapping("/onDeleteCouponTask")
    public boolean onDeleteCouponTask() {
        return taskCenter.onTaskRun(TaskConstant.DeleteCouponTaskKey, orderCommonService::onDeleteCouponTask);
    }

    @PostMapping("/onRollbackStockTask")
    public boolean onRollbackStockTask() {
        return taskCenter.onTaskRun(TaskConstant.RollbackStockTaskKey, orderCommonService::onRollbackStockTask);
    }

    @PostMapping("/onRollbackUserBuyCountTask")
    public boolean onRollbackUserBuyCountTask() {
        return taskCenter.onTaskRun(TaskConstant.RollbackUserBuyCountTaskKey, orderCommonService::onRollbackUserBuyCountTask);
    }

    @PostMapping("/onExpireOrderTask")
    public boolean onExpireOrderTask() {
        return taskCenter.onTaskRun(TaskConstant.ExpireOrderTaskKey, orderCommonService::onExpireOrderTask);
    }

    @PostMapping("/OnExpireFlushOrderTaskKey")
    public boolean onExpireFlushOrderTaskKey() {
        return taskCenter.onTaskRun(TaskConstant.ExpireFlushOrderTaskKey, orderCommonService::onExpireOrderTask);
    }

    @PostMapping("/onAutomatemarketTask")
    public boolean onAutomatemarketTask() {
        return taskCenter.onTaskRun(TaskConstant.AutomatemarketTaskKey, orderCommonService::onAutomatemarketTask);
    }

    @PostMapping("/onOfferedGroupTask")
    public boolean onOfferedGroupTask() {
        return taskCenter.onTaskRun(TaskConstant.OfferedGroupSucceedTaskKey, orderCommonService::onOfferedGroupTask);
    }

    @PostMapping("/onRollbackOfferedNumberTask")
    public boolean onRollbackOfferedNumberTask() {
        return taskCenter.onTaskRun(TaskConstant.RollbackOfferedNumberTaskKey, orderCommonService::onRollbackOfferedNumberTask);
    }

    @PostMapping("/onClosedOrderAtOnceTask")
    public boolean onClosedOrderAtOnceTask() {
        return taskCenter.onTaskRun(TaskConstant.ClosedOrderAtOnceTaskKey, orderCommonService::onClosedOrderAtOnceTask);
    }

    @PostMapping("/onOfferedGroupFailTask")
    public boolean onOfferedGroupFailTask() {
        return taskCenter.onTaskRun(TaskConstant.OfferedGroupFailTaskKey, orderCommonService::onOfferedGroupFailTask);
    }

    @PostMapping("/onRollbackActivityBuyCountTask")
    public boolean onRollbackActivityBuyCountTask() {
        return taskCenter.onTaskRun(TaskConstant.RollbackActivityBuyCountTaskKey, orderCommonService::onRollbackActivityBuyCountTask);
    }

    @PostMapping("/onBatchDeliveryCouponTask")
    public boolean onBatchDeliveryCouponTask() {
        return taskCenter.onTaskRun(TaskConstant.BatchDeliveryCouponTaskKey, orderCommonService::onBatchDeliveryCouponTask);
    }

    @PostMapping("/onCouponDeliveryStatusTask")
    public boolean onCouponDeliveryStatusTask() {
        return taskCenter.onTaskRun(TaskConstant.CouponDeliveryStatusTaskKey, orderCommonService::onCouponDeliveryStatusTask);
    }

    @PostMapping("/onRollbackCyclicUserBuyCountTask")
    public boolean onRollbackCyclicUserBuyCountTask() {
        return taskCenter.onTaskRun(TaskConstant.RollbackCyclicBuyCountTaskKey, orderCommonService::onRollbackCyclicUserBuyCountTask);
    }

    @PostMapping("/onPayCallbackTask")
    public boolean onPayCallbackTask() {
        return taskCenter.onTaskRun(TaskConstant.PayCallbackTaskKey, orderPayService::onPayCallbackTask);
    }

    @PostMapping("/onEnoughPeopleGroupTask")
    public boolean onEnoughPeopleGroupTask() {
        return taskCenter.onTaskRun(TaskConstant.EnoughPeopleToFoundGroupTaskKey, orderPayService::onEnoughPeopleGroupTask);
    }

    @PostMapping("/onExpireFoundGroupTask")
    public boolean onExpireFoundGroupTask() {
        return taskCenter.onTaskRun(TaskConstant.ExpireFoundGroupTaskKey, orderPayService::onExpireFoundGroupTask);
    }

    @PostMapping("/onDeductScoreTask")
    public boolean onDeductScoreTask() {
        return taskCenter.onTaskRun(TaskConstant.DeductScoreTaskKey, orderPayService::onDeductScoreTask);
    }

    @PostMapping("/onGroupResultMessageTask")
    public boolean onGroupResultMessageTask() {
        return taskCenter.onTaskRun(TaskConstant.GroupResultMessageTaskKey, orderPayService::onGroupResultMessageTask);
    }

    @PostMapping("/onOrderShareProfitTask")
    public boolean onOrderShareProfitTask() {
        return taskCenter.onTaskRun(TaskConstant.OrderShareProfitTaskKey, orderPayService::onOrderShareProfitTask);
    }

    @PostMapping("/onCouponAllUsedOrderShareTask")
    public boolean onCouponAllUsedOrderShareTask() {
        return taskCenter.onTaskRun(TaskConstant.CouponAllUseddOrderShareTaskKey, orderPayService::onCouponAllUsedOrderShareTask);
    }


    @PostMapping("/onUnFreezeCouponTask")
    public boolean onUnFreezeCouponTask() {
        return taskCenter.onTaskRun(TaskConstant.UnFreezeCouponTaskKey, orderRefundService::onUnFreezeCouponTask);
    }

    @PostMapping("/onFreezeCouponTask")
    public boolean onFreezeCouponTask() {
        return taskCenter.onTaskRun(TaskConstant.FreezeCouponTaskKey, orderRefundService::onFreezeCouponTask);
    }

    @PostMapping("/onSystemRefundTask")
    public boolean onSystemRefundTask() {
        return taskCenter.onTaskRun(TaskConstant.SystemRefundTaskKey, orderRefundService::onSystemRefundTask);
    }

    @PostMapping("/onCouponExpiredRefundTask")
    public boolean onCouponExpiredRefundTask() {
        return taskCenter.onTaskRun(TaskConstant.CouponExpiredRefundTaskKey, orderRefundService::onCouponExpiredRefundTask);
    }

    @PostMapping("/onRefundFreezeCouponTask")
    public boolean onRefundFreezeCouponTask() {
        return taskCenter.onTaskRun(TaskConstant.RefundFreezeCouponTaskKey, orderRefundService::onRefundFreezeCouponTask);
    }

    @PostMapping("/onReturnScoreTask")
    public boolean onReturnScoreTask() {
        return taskCenter.onTaskRun(TaskConstant.ReturnScoreTaskKey, orderRefundService::onReturnScoreTask);
    }

    @PostMapping("/onOrderSendCouponStatusTask")
    public boolean onOrderSendCouponStatusTask() {
        return taskCenter.onTaskRun(TaskConstant.OrderSendCouponStatusTaskKey, orderRefundService::onOrderSendCouponStatusTask);
    }

    @PostMapping("/onShareDetailCouponStatusTask")
    public boolean onShareDetailCouponStatusTask() {
        return taskCenter.onTaskRun(TaskConstant.OrderShareDetailCouponStatusTaskKey, orderRefundService::onShareDetailCouponStatusTask);
    }

    @PostMapping("/onOrderShareRefundHandleTask")
    public boolean onOrderShareRefundHandleTask() {
        return taskCenter.onTaskRun(TaskConstant.OrderShareRefundHandleTaskKey, orderRefundService::onOrderShareRefundHandleTask);
    }

    @PostMapping("/onAddTuanUserBuyChanceTask")
    public boolean onAddTuanUserBuyChanceTask() {
        return taskCenter.onTaskRun(TaskConstant.AddUserExtraBuyChanceTaskKey, tuanActivityService::onAddTuanUserBuyChanceTask);
    }

    @PostMapping("/onRollbackActivityOrderTask")
    public boolean onRollbackActivityOrderTask() {
        return taskCenter.onTaskRun(TaskConstant.RollbackActivityOrderTaskKey, tuanActivityService::onRollbackActivityOrderTask);
    }

    @PostMapping("/onReturnCouponStock")
    public boolean onReturnCouponStock() {
        return taskCenter.onTaskRun(TaskConstant.ReturnCouponStockTaskKey, tuanService::onReturnCouponStock);
    }

}
