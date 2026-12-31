package com.jd.mallcoo.cardvoucher.ts.service;

import com.jd.mallcoo.cardvoucher.client.hangfire.request.JobRequestString;
import com.jd.mallcoo.cardvoucher.entity.info.CardVoucherInfoV2;
import com.jd.mallcoo.cardvoucher.entity.info.CouponLifeCycle;
import com.jd.mallcoo.cardvoucher.entity.task.ChangeCouponFollowUpTask;
import com.jd.mallcoo.cardvoucher.entity.task.CouponUserComplementTask;
import com.jd.mallcoo.cardvoucher.enums.Basic.CouponChangeType;
import com.jd.mallcoo.cardvoucher.common.JobResponse;
import com.jd.mallcoo.cardvoucher.ts.repository.coupon.CardVoucherInfoV2Repository;
import com.jd.mallcoo.cardvoucher.ts.repository.coupon.CouponLifeCycleRepository;
import com.jd.mallcoo.cardvoucher.ts.repository.taskr.ChangeCouponFollowUpTaskRepository;
import com.jd.mallcoo.cardvoucher.ts.repository.taskr.CouponUserComplementTaskRepository;
import com.jd.mallcoo.cardvoucher.ts.service.taskr.TaskService;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

/**
 * 券核销相关service
 */
@Service
public class UseCouponService {

    @Autowired
    private CardVoucherInfoV2Repository cardVoucherInfoRepositoryAsync;

    @Autowired
    private ChangeCouponFollowUpTaskRepository changeCouponFollowUpTaskRepositoryAsync;

    @Autowired
    private CouponLifeCycleRepository couponLifeCycleRepositoryAsync;

    @Autowired
    private CouponUserComplementTaskRepository couponUserComplementTaskRepositoryAsync;

    @Autowired
    private TaskService taskService;

    /**
     * 核销接口后续步骤补全
     *
     * @param request 请求参数
     * @return 任务响应
     */
    public JobResponse<String> useCouponFollowUp(JobRequestString request) {
        // 获取对应任务数据
        Long taskId = Long.valueOf(request.getData());
        var task = changeCouponFollowUpTaskRepositoryAsync.getByLock(taskId);
        if (task == null) {
            return taskExistsHandle(taskId);
        }

        // 获取对应批次的券集合数据
        List<CardVoucherInfoV2> couponList = cardVoucherInfoRepositoryAsync.getListByFollowUp(task.getCouponIDList());
        if (couponList.isEmpty()) {
            return JobResponse.bad(request.getData(), "未获取到对应券数据");
        }

        // 做核销接口后续流程补全
        followUp(couponList, task);

        // 完成任务
        changeCouponFollowUpTaskRepositoryAsync.finish(task.getId());

        // 返回任务执行成功结果
        return JobResponse.ok(String.valueOf(task.getId()), String.format("任务执行成功，共处理%d条券数据", couponList.size()));
    }

    /**
     * 没有锁定到的任务返回结果处理
     *
     * @param taskID 任务ID
     * @return 任务响应
     */
    private JobResponse<String> taskExistsHandle(Long taskID) {
        boolean taskExists = changeCouponFollowUpTaskRepositoryAsync.existsById(taskID);
        if (taskExists) {
            // 如果任务还存在，则表示已经被锁住了，本次无法执行
            return JobResponse.bad(String.valueOf(taskID), "任务已锁住，本次无法执行");
        } else {
            return JobResponse.ok(String.valueOf(taskID), "未找到到对应任务，直接完成");
        }
    }

    /**
     * 创建券生命周期及其它（V2：核销统计逻辑已去除）
     *
     * @param couponList 核销成功的券集合
     * @param task
     */
    private void followUp(List<CardVoucherInfoV2> couponList, ChangeCouponFollowUpTask task) {
        if (couponList == null || couponList.isEmpty()) {
            return;
        }

        List<CouponLifeCycle> coList = new ArrayList<>();
        List<CouponUserComplementTask> mctList = new ArrayList<>();
        CouponLifeCycle co;
        for (CardVoucherInfoV2 cvi : couponList) {
            // 核销变更记录
            co = new CouponLifeCycle();
            co.setCardVoucherInfoID(cvi.getId());
            co.setCardVoucherRuleID(cvi.getCardVoucherRuleID());
            co.setChangeChannel(task.getChangeChannel());
            co.setChangePeopleID(task.getChangePeopleID());
            co.setChangePeople(task.getChangePeople());
            co.setUserID(cvi.getUserID());
            co.setChangePlatform(task.getChangePlatform());
            co.setChangeTime(task.getCreateTime());
            co.setChangeType(CouponChangeType.Use.getCode());
            // 核销方节点记录（取自后续补全任务快照）
            co.setOperateNodeType(task.getNodeType());
            co.setOperateNodeId(task.getNodeId());
            co.setOperateNodeName(task.getNodeName());
            coList.add(co);

            // 卡券用户信息补全任务
            // 没有会员卡号、手机号、昵称的卡券，需要再做补全
            // 无用户券（UserID<=0）没有可补全的用户信息，跳过
            if (cvi.getUserID() > 0 &&
                    (cvi.getCardNo() == null || cvi.getCardNo().isEmpty() ||
                    cvi.getMobile() == null || cvi.getMobile().isEmpty() ||
                    cvi.getNickName() == null || cvi.getNickName().isEmpty())) {
                CouponUserComplementTask mct = new CouponUserComplementTask();
                mct.setNodeID(cvi.getUseNodeId());
                mct.setCviiD(cvi.getId());
                mctList.add(mct);
            }
        }
        // 新增券操作记录
        couponLifeCycleRepositoryAsync.insertBatch(coList);
        // 新增卡券用户信息补全任务
        if (!mctList.isEmpty()) {
            couponUserComplementTaskRepositoryAsync.addBatch(mctList);
        }

        // 将状态变更需要通知的券保存到 券状态变更通知任务表 中
        taskService.saveCouponUseStateNotifyTaskV2(couponList, CouponChangeType.Use);
    }
}
