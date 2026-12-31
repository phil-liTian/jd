package com.jd.mallcoo.cardvoucher.ts.service.couponcodeexport;

import com.jd.mallcoo.cardvoucher.client.coupon.CouponClient;
import com.jd.mallcoo.cardvoucher.clientcode.enums.APIClientCode;
import com.jd.mallcoo.cardvoucher.common.JobResponse;
import com.jd.mallcoo.cardvoucher.coupon.CouponResult;
import com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.entity.SendCoupon_UserInfo;
import com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.model.SendCouponModel;
import com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.param.SendCouponParam;
import com.jd.mallcoo.cardvoucher.entity.task.CouponCodeExportDetail;
import com.jd.mallcoo.cardvoucher.entity.task.CouponCodeExportTask;
import com.jd.mallcoo.cardvoucher.enums.Basic.CouponChangeChannelV2;
import com.jd.mallcoo.cardvoucher.enums.Basic.CouponChangePlatformV2;
import com.jd.mallcoo.cardvoucher.enums.Task.CouponCodeExportDetailState;
import com.jd.mallcoo.cardvoucher.enums.Task.CouponCodeExportSendResult;
import com.jd.mallcoo.cardvoucher.ts.repository.taskr.CouponCodeExportDetailRepository;
import com.jd.mallcoo.cardvoucher.ts.repository.taskr.CouponCodeExportTaskRepository;
import com.jd.mallcoo.cardvoucher.ts.repository.taskr.UserExportTaskRepository;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.ArrayList;
import java.util.HashMap;
import java.util.List;
import java.util.Map;
import java.util.UUID;

/**
 * 券码导出发券编排服务（TS 长任务侧）。
 * <p>
 * 单次 {@link #handle()} 完成一整条任务：抢占任务 → 按 ExportCount 补齐明细 → 逐批（20 张）走
 * RuleNo 路径发券 → 按 TraceID 回写券码/失败 → 汇总成功/失败 → 任务置 Success 并把 UserExportTask
 * 回置 Queue。由 Hangfire 周期触发 {@code POST Coupon/v1/CouponCodeExport/Handle}。
 */
@Service
@Slf4j
public class CouponCodeExportService {

    /** 每批发券条数 */
    private static final int BATCH_SIZE = 20;

    /** 单条明细最大重试次数 */
    private static final int MAX_RETRY = 3;

    /** Handling 任务判定超时（无心跳）分钟数，超过则可被重新抢占恢复 */
    private static final int TIMEOUT_MINUTES = 5;

    /** RuleNo 路径必填的第三方名称，用固定非空值即可 */
    private static final String THIRD_PARTY_NAME = "券码导出";

    @Autowired
    private CouponClient couponClient;

    @Autowired
    private CouponCodeExportTaskRepository taskRepository;

    @Autowired
    private CouponCodeExportDetailRepository detailRepository;

    @Autowired
    private UserExportTaskRepository userExportTaskRepository;

    /**
     * 处理一条券码导出任务（单次触发只发完「本次可立即发送」的明细，不在本次内立即重试失败行）。
     * <p>
     * 未抢到任务时直接返回成功且不调用任何发券接口。抢到后补齐明细、循环发送本次可发的明细：
     * <ul>
     *   <li><b>仍有待处理明细</b>（未发送，或失败但重试未达上限——含尚在 1 分钟重试冷却期内的失败行）：
     *       任务<b>不置 Success</b>，调用 {@link CouponCodeExportTaskRepository#requeue} 转回 Wait，
     *       保持「执行中」语义等下一次触发继续，从而实现「失败后间隔一分钟再重试、直到全部终态」。</li>
     *   <li><b>全部明细已终态</b>（成功，或失败且重试耗尽）：汇总并 finish 置 Success，回置 UserExportTask。</li>
     * </ul>
     * 若中途抛出未预期异常：不置 Success 也不 requeue（任务保持 Handling），日志记录后返回 bad——
     * 处理期间每批都刷过心跳，异常后 5 分钟无心跳即被 {@link CouponCodeExportTaskRepository#acquireTask}
     * 重新抢占恢复，已成功的明细不会重发。
     */
    public JobResponse<String> handle() {
        CouponCodeExportTask task = taskRepository.acquireTask(TIMEOUT_MINUTES);
        if (task == null) {
            return JobResponse.ok("0", "未获取到待处理任务");
        }
        try {
            topUpDetails(task);
            processAllBatches(task);
            // 本次可立即发送的都发完了；若仍有待发/待重试（含重试冷却中）的明细，转回 Wait 等下次继续
            if (detailRepository.countPendingDetail(task.getId(), MAX_RETRY) > 0) {
                taskRepository.requeue(task.getId());
                return JobResponse.ok(String.valueOf(task.getId()), "本批发券已处理，剩余待发/待重试明细留待下次继续");
            }
            summarizeAndFinish(task);
            return JobResponse.ok(String.valueOf(task.getId()), "券码导出任务处理完成");
        } catch (Exception ex) {
            // 不置 Success 也不 requeue，保留 Handling，靠 5 分钟无心跳恢复重试
            log.error("券码导出任务处理异常, taskId={}", task.getId(), ex);
            return JobResponse.bad(String.valueOf(task.getId()), "券码导出任务处理异常: " + ex);
        }
    }

    /**
     * 按 {@code ExportCount - 已生成明细数} 补齐明细。每条独立无连字符 UUID 作 BusinessID 与 TraceID。
     * <p>
     * ponytail: batchInsert 内部已按 2000 条子批多值 INSERT，这里一次性 build 完整列表再交给它；
     * 百万级需求下内存约为 N 个轻量对象（每个仅 taskID + 两个 32 字符 UUID），可接受。每插完一子批刷一次
     * 心跳，避免百万级插入耗时超过 {@link #TIMEOUT_MINUTES} 分钟被 acquireTask 误判超时抢占。若日后要严格
     * 限内存，可把 build 循环也按 10_000 分块——当前保持简单。
     */
    private void topUpDetails(CouponCodeExportTask task) {
        long existing = detailRepository.countByTaskId(task.getId());
        long need = task.getExportCount() - existing;
        if (need <= 0) {
            return;
        }
        List<CouponCodeExportDetail> list = new ArrayList<>((int) need);
        for (long i = 0; i < need; i++) {
            CouponCodeExportDetail detail = new CouponCodeExportDetail();
            detail.setTaskID(task.getId());
            detail.setBusinessID(uuid());
            detail.setTraceID(uuid());
            detail.setSendState(CouponCodeExportDetailState.NotSent.getCode());
            detail.setRetryCount(0);
            list.add(detail);
        }
        detailRepository.batchInsert(list, () -> taskRepository.heartbeat(task.getId()));
    }

    /**
     * 循环取「本次可立即发送」批次直到取不到为止；每批发券后刷心跳。
     * <p>
     * 终止保证：{@link #sendBatch} 对它取到的每条明细必定 markSuccess（离开可发送集合）或 markFail
     * （置 SendFail 并刷新 UpdateTime，据 1 分钟冷却立即离开本次可发送集合）。getSendableBatch 只取
     * NotSent 或（SendFail 且 RetryCount&lt;MAX_RETRY 且已过冷却）的行——本次失败的行冷却未满，本次不会
     * 再被取到。故本次可发送集合单调收缩，循环必然在有限步内终止；失败行的重试留待下一次触发（≥1 分钟后）。
     */
    private void processAllBatches(CouponCodeExportTask task) {
        while (true) {
            List<CouponCodeExportDetail> batch =
                    detailRepository.getSendableBatch(task.getId(), BATCH_SIZE, MAX_RETRY);
            if (batch == null || batch.isEmpty()) {
                break;
            }
            sendBatch(task, batch);
            taskRepository.heartbeat(task.getId());
        }
    }

    /**
     * 发送一批明细：走 RuleNo 路径、无用户绑定。对本批每条明细，无论接口成功、失败、异常还是结果缺失，
     * 都恰好落一次 markSuccess 或 markFail（终止保证的关键，见 {@link #processAllBatches}）。
     */
    private void sendBatch(CouponCodeExportTask task, List<CouponCodeExportDetail> batch) {
        SendCouponParam param = new SendCouponParam();
        param.setNodeID(task.getNodeID());
        param.setChangePlatform(CouponChangePlatformV2.Web.getCode());
        param.setChangeChannel(CouponChangeChannelV2.CouponCodeExport.getCode());
        param.setAllSuccess(false);
        // 操作人：发起导出的后台用户
        param.setChangePeopleID(task.getMpUserID());
        param.setChangePeople(task.getMpUserName());

        // 券模板名称作为 ThirdPartyName（走 RuleNo 路径时必传）
        String thirdPartyName = task.getRuleName() != null ? task.getRuleName() : THIRD_PARTY_NAME;
        List<SendCoupon_UserInfo> userList = new ArrayList<>(batch.size());
        for (CouponCodeExportDetail detail : batch) {
            SendCoupon_UserInfo userInfo = new SendCoupon_UserInfo();
            userInfo.setRuleNo(task.getRuleNo());
            userInfo.setThirdPartyID(String.valueOf(task.getId()));
            userInfo.setThirdPartyItemID(String.valueOf(detail.getId()));
            userInfo.setThirdPartyName(thirdPartyName);
            // 明细字段拼写 businessID（正确拼写）→ 外部合同历史拼写字段 bussinessID
            userInfo.setBussinessID(detail.getBusinessID());
            userInfo.setTraceID(detail.getTraceID());
            // 不设置 UserID（券不绑定用户），不设置 PICMID（走 RuleNo 路径）
            userList.add(userInfo);
        }
        param.setUserList(userList);

        List<SendCouponModel> results = callCoupon(param);

        if (results == null) {
            // HTTP 异常或空结果：整批失败一次（RetryCount+1）
            for (CouponCodeExportDetail detail : batch) {
                detailRepository.markFail(detail.getId(), "发券接口调用失败");
            }
            return;
        }

        Map<String, SendCouponModel> byTraceId = new HashMap<>(results.size() * 2);
        for (SendCouponModel model : results) {
            if (model != null && model.getTraceID() != null) {
                byTraceId.put(model.getTraceID(), model);
            }
        }

        for (CouponCodeExportDetail detail : batch) {
            SendCouponModel model = byTraceId.get(detail.getTraceID());
            if (model == null) {
                detailRepository.markFail(detail.getId(), "发券结果缺失");
            } else if (isSuccess(model)) {
                detailRepository.markSuccess(detail.getId(), model.getVCode());
            } else {
                detailRepository.markFail(detail.getId(), model.getCodeMsg());
            }
        }
    }

    /**
     * 调用发券接口。参照 {@link com.jd.mallcoo.cardvoucher.ts.service.mpsend.MPSendCouponService}
     * 的返回值处理：先看外层 {@link CouponResult#getCode()}——只有外层 code 为成功(1) 才逐张按券结果处理；
     * 外层失败（如 {@code code=3 "券模板不支持当前节点发放"}、data=null）时整批视为发券失败，返回 null，
     * 由调用方对本批每条明细 markFail（而非逐条判为「结果缺失」）。HTTP 异常同样返回 null。
     */
    private List<SendCouponModel> callCoupon(SendCouponParam param) {
        try {
            CouponResult<List<SendCouponModel>> res = couponClient.sendCoupon(param);
            if (res == null || res.getCode() != APIClientCode.Success.getCode()) {
                log.warn("发券接口整批失败, code={}, message={}",
                        res == null ? null : res.getCode(), res == null ? null : res.getMessage());
                return null;
            }
            return res.getData();
        } catch (Exception ex) {
            log.error("调用发券接口异常", ex);
            return null;
        }
    }

    /** 发券成功判定：code 为成功(1) 或券已领取(638)。 */
    private boolean isSuccess(SendCouponModel model) {
        Integer code = model.getCode();
        return code != null && (code == APIClientCode.Success.getCode() || code == APIClientCode.CouponReceive.getCode());
    }

    /**
     * 汇总并完成任务：成功数取 SendSuccess，最终失败数取 SendFail 且 RetryCount 达上限；
     * 全成功→AllSuccess，全无→AllFail，否则→PartialSuccess。任务置 Success，UserExportTask 回置 Queue。
     */
    private void summarizeAndFinish(CouponCodeExportTask task) {
        int success = detailRepository.countBySendState(task.getId(), CouponCodeExportDetailState.SendSuccess.getCode());
        int fail = detailRepository.countFinalFail(task.getId(), MAX_RETRY);

        CouponCodeExportSendResult sendResult;
        if (success == task.getExportCount()) {
            sendResult = CouponCodeExportSendResult.AllSuccess;
        } else if (success == 0) {
            sendResult = CouponCodeExportSendResult.AllFail;
        } else {
            sendResult = CouponCodeExportSendResult.PartialSuccess;
        }

        taskRepository.finish(task.getId(), success, fail, sendResult.getCode());
        userExportTaskRepository.resetToQueue(task.getUserExportTaskID(), success, "券码导出完成");
    }

    /** 无连字符 UUID，用作 BusinessID / TraceID。 */
    private String uuid() {
        return UUID.randomUUID().toString().replace("-", "");
    }
}
