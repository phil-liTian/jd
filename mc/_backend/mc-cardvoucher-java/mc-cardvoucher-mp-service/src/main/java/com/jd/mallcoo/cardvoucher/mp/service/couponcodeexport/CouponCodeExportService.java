package com.jd.mallcoo.cardvoucher.mp.service.couponcodeexport;

import com.alibaba.fastjson.JSONObject;
import com.jd.mallcoo.cardvoucher.common.utils.BizResultUtil;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.couponcodeexport.CouponCodeExportCreateRequest;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.couponcodeexport.CouponCodeExportCreateResponse;
import com.jd.mallcoo.cardvoucher.entity.rule.CardVoucherRuleOrg;
import com.jd.mallcoo.cardvoucher.entity.rule.CardVoucherRuleV2;
import com.jd.mallcoo.cardvoucher.entity.task.CouponCodeExportTask;
import com.jd.mallcoo.cardvoucher.entity.task.UserExportTask;
import com.jd.mallcoo.cardvoucher.enums.Basic.CouponChangeChannelV2;
import com.jd.mallcoo.cardvoucher.enums.Basic.OrgType;
import com.jd.mallcoo.cardvoucher.enums.Basic.RuleStatus;
import com.jd.mallcoo.cardvoucher.enums.Task.CouponCodeExportSendResult;
import com.jd.mallcoo.cardvoucher.enums.Task.ExportTaskStatus;
import com.jd.mallcoo.cardvoucher.enums.Task.ExportTaskType;
import com.jd.mallcoo.cardvoucher.enums.Task.TaskStatusEnum;
import com.jd.mallcoo.cardvoucher.mp.repository.rule.CardVoucherRuleOrgRepository;
import com.jd.mallcoo.cardvoucher.mp.repository.rule.CardVoucherRuleV2Repository;
import com.jd.mallcoo.cardvoucher.mp.repository.task.CouponCodeExportTaskRepository;
import com.jd.mallcoo.cardvoucher.mp.service.basic.UserExportTaskService;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 券码异步导出任务创建服务（MP 后台）。
 * <p>
 * 校验券模板可导出后，依次创建 UserExportTask（占位，状态 ExportIn）与
 * CouponCodeExportTask（状态 Wait），后续由 TS 长任务按 RuleNo 批量发券并回置占位任务。
 */
@Slf4j
@Service
public class CouponCodeExportService {

    /** 单次导出上限（张） */
    private static final int MAX_EXPORT_COUNT = 1_000_000;

    @Autowired
    private CardVoucherRuleV2Repository ruleV2Repository;
    @Autowired
    private CardVoucherRuleOrgRepository orgRepository;
    @Autowired
    private CouponCodeExportTaskRepository taskRepository;
    @Autowired
    private UserExportTaskService userExportTaskService;

    /**
     * 控制器入口：解析当前登录用户后委托给可测核心方法。
     */
    public BizResult<CouponCodeExportCreateResponse> create(CouponCodeExportCreateRequest request) {
        return create(request, AuthContextUtil.getCurrentUser());
    }

    /**
     * 可测核心：完成全部校验 + 跨库持久化。任一校验失败立即返回，不落库任何数据。
     */
    public BizResult<CouponCodeExportCreateResponse> create(CouponCodeExportCreateRequest request, CMSUserDTO currentUser) {
        // 1. 入参与用户
        if (request == null || request.getRuleID() == null || request.getRuleID() <= 0) {
            return BizResultUtil.fail("券模板ID不能为空");
        }
        Integer exportCount = request.getExportCount();
        if (exportCount == null || exportCount < 1 || exportCount > MAX_EXPORT_COUNT) {
            return BizResultUtil.fail("导出数量必须在1到1000000之间");
        }
        if (currentUser == null) {
            return BizResultUtil.fail("当前用户无效");
        }
        long ruleID = request.getRuleID();

        // 2. 模板存在
        CardVoucherRuleV2 rule = ruleV2Repository.getById(ruleID);
        if (rule == null) {
            return BizResultUtil.fail("券模板不存在");
        }

        // 3~4、6. 纯模板可导出条件（已激活 / 有效期内 / 支持券码导出渠道）
        String templateErr = checkTemplateExportError(rule);
        if (templateErr != null) {
            return BizResultUtil.fail(templateErr);
        }

        // 5. 剩余库存足够
        if (rule.getStoreOverCount() < exportCount) {
            return BizResultUtil.fail("券模板剩余库存不足");
        }

        // 7. 发放权限：用户节点与 OrgType=Send AND Selected=true 的模板节点有交集
        //    NodeID 取用户有权限的第一个可发放方节点（不再用模板 CreateNodeID）
        List<CardVoucherRuleOrg> orgs = orgRepository.getByRuleID(ruleID);
        List<Long> userNodeIds = currentUser.getOrgIdList();
        Long sendNodeID = null;
        if (orgs != null && userNodeIds != null) {
            for (CardVoucherRuleOrg org : orgs) {
                if (org.getOrgType() != null
                        && org.getOrgType() == OrgType.Send.getCode()
                        && Boolean.TRUE.equals(org.getSelected())
                        && userNodeIds.contains(org.getNodeId())) {
                    sendNodeID = org.getNodeId();
                    break;
                }
            }
        }
        if (sendNodeID == null) {
            return BizResultUtil.fail("无券模板发放权限");
        }

        // 8. 无在途任务
        if (taskRepository.existsInFlightByRuleID(ruleID)) {
            return BizResultUtil.fail("该券模板已有正在处理的券码导出任务");
        }

        // 持久化：a. UserExportTask 占位
        // ponytail: 两表跨库（UserExportTask=couponmain / CouponCodeExportTask=couponext），已放弃 @DSTransactional。
        // 第 b 步失败会残留一条 ExportIn 占位孤儿（用户可见「导出中」但不误发券、不重复），概率低；
        // 若业务上不接受该孤儿，改回 @DSTransactional（多数据源事务）。
        UserExportTask uet = new UserExportTask();
        uet.setUid(currentUser.getId());
        uet.setExportTaskType(ExportTaskType.CouponCodeExport.getCode());
        uet.setStatus(ExportTaskStatus.ExportIn.getCode());
        uet.setDesc("券码异步导出中");
        uet.setCount(exportCount.longValue());
        uet.setQueryString(buildQueryString(ruleID));
        userExportTaskService.taskInsert(uet);
        long userExportTaskId = uet.getId();

        // b. CouponCodeExportTask 任务
        CouponCodeExportTask task = new CouponCodeExportTask();
        task.setRuleID(ruleID);
        task.setRuleNo(rule.getRuleNo());
        task.setRuleName(rule.getName());
        task.setNodeID(sendNodeID);
        task.setExportCount(exportCount);
        task.setMpUserID(currentUser.getId());
        task.setMpUserName(currentUser.getName());
        task.setUserExportTaskID(userExportTaskId);
        task.setTaskStatus(TaskStatusEnum.Wait.getCode());
        task.setSendResult(CouponCodeExportSendResult.NotStarted.getCode());
        taskRepository.add(task);

        return BizResultUtil.success(new CouponCodeExportCreateResponse(task.getId()));
    }

    /**
     * 券模板是否可做券码导出（纯模板维度：已激活 / 有效期内 / 支持券码导出渠道 / 有剩余库存）。
     * <p>
     * 供券模板列表分页判断是否展示「券码导出」按钮，与 {@link #create} 校验同源。
     * 不含发放权限、在途任务校验——发放权限只在创建导出时校验（能在列表中看到该模板即已有权限），
     * 在途任务依赖实时状态，属请求维度，由 create 单独兜底。此处库存仅判断「有剩余」，
     * create 另按导出数量做 {@code storeOverCount >= exportCount} 的强校验。
     *
     * @param rule 券模板
     */
    public static boolean canExportCouponCode(CardVoucherRuleV2 rule) {
        return checkTemplateExportError(rule) == null;
    }

    /**
     * 纯模板可导出条件校验，返回错误信息（null 表示通过）。
     */
    private static String checkTemplateExportError(CardVoucherRuleV2 rule) {
        if (rule == null) {
            return "券模板不存在";
        }
        // 已激活
        if (rule.getRuleStatus() != RuleStatus.Active.getCode()) {
            return "券模板未激活";
        }
        // 在有效期内
        LocalDateTime now = LocalDateTime.now();
        LocalDateTime start = rule.getValidStartTime();
        LocalDateTime end = rule.getValidEndTime();
        if (start == null || end == null || now.isBefore(start) || now.isAfter(end)) {
            return "券模板不在有效期内";
        }
        // 支持券码导出渠道
        boolean channelSupported = rule.isAllSendChannel()
                || (rule.getSendChannelList() != null
                && rule.getSendChannelList().contains(CouponChangeChannelV2.CouponCodeExport.getCode()));
        if (!channelSupported) {
            return "券模板不支持券码导出";
        }
        // 有剩余库存
        if (rule.getStoreOverCount() <= 0) {
            return "券模板剩余库存不足";
        }
        return null;
    }

    /**
     * 构造 UserExportTask.QueryString：至少含 ruleID，供后续定位任务；关联主要靠 UserExportTaskID。
     */
    private String buildQueryString(long ruleID) {
        JSONObject conditions = new JSONObject();
        conditions.put("ruleID", ruleID);
        return conditions.toJSONString();
    }
}
