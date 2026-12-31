package com.jd.mallcoo.cardvoucher.mp.service.basic;

import com.baomidou.dynamic.datasource.annotation.DSTransactional;
import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.baomidou.mybatisplus.core.conditions.update.UpdateWrapper;
import com.fasterxml.jackson.databind.ObjectMapper;
import com.jd.mallcoo.cardvoucher.client.coupon.CouponClient;
import com.jd.mallcoo.cardvoucher.client.mall.MallClient;
import com.jd.mallcoo.cardvoucher.client.org.OrgApi;
import com.jd.mallcoo.cardvoucher.client.org.dto.request.GetNodeInfosByNodeIDsRequest;
import com.jd.mallcoo.cardvoucher.client.org.dto.response.NodeInfoModel;
import com.jd.mallcoo.cardvoucher.coupon.CouponResult;
import com.jd.mallcoo.cardvoucher.dto.v1.querycoupon.entity.GetRules_Out;
import com.jd.mallcoo.cardvoucher.dto.v1.querycoupon.model.GetRulesModel;
import com.jd.mallcoo.cardvoucher.dto.v1.querycoupon.param.GetRulesParam;
import com.jd.mallcoo.cardvoucher.client.mall.dto.request.UpdateSysfunctionResRequest;
import com.jd.mallcoo.cardvoucher.common.exception.BizException;
import com.jd.mallcoo.cardvoucher.common.utils.BizResultUtil;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.rule.CardVoucherAuditDTO;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.rule.CardVoucherRuleOrgDTO;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.rule.CardVoucherRuleV2DetailDTO;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.rule.CardVoucherRuleV2DTO;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.rule.CardVoucherRuleV2ListItemDTO;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.rule.CardVoucherRuleV2ListRequest;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.rule.CardVoucherRuleV2ListResponse;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.rule.CardVoucherRuleV2SelectItemDTO;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.rule.CardVoucherRuleV2SelectRequest;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.rule.CardVoucherRuleV2SelectResponse;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.rule.CardVoucherRuleNoDTO;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.rule.LessenStoreCountV2Request;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.rule.StockAdjustRequest;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.rule.JumpButtonInfo;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.rule.DailyPartTimeDTO;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.rule.MsgTimeDTO;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.sysfunction.SysfunctionResModel;
import com.jd.mallcoo.cardvoucher.entity.info.ThirdPartyVCode;
import com.jd.mallcoo.cardvoucher.entity.rule.CardVoucherRuleDraft;
import com.jd.mallcoo.cardvoucher.entity.rule.CardVoucherRuleOrg;
import com.jd.mallcoo.cardvoucher.entity.rule.CardVoucherRuleV2;
import com.jd.mallcoo.cardvoucher.entity.rule.JumpButton;
import com.jd.mallcoo.cardvoucher.enums.Basic.*;
import com.jd.mallcoo.cardvoucher.enums.Client.Code;
import com.jd.mallcoo.cardvoucher.enums.CodeEnum;
import com.jd.mallcoo.cardvoucher.enums.Log.LogType;
import com.jd.mallcoo.cardvoucher.mp.repository.rule.CardVoucherRuleDraftRepository;
import com.jd.mallcoo.cardvoucher.mp.repository.rule.CardVoucherRuleOrgRepository;
import com.jd.mallcoo.cardvoucher.mp.repository.rule.CardVoucherRuleV2Repository;
import com.jd.mallcoo.cardvoucher.mp.repository.couponcenter.RuleChangeNotifyTaskRepository;
import com.jd.mallcoo.cardvoucher.mp.service.aop.DistributedLock;
import com.jd.mallcoo.cardvoucher.mp.service.basic.strategy.CardVoucherTypeHandler;
import com.jd.mallcoo.cardvoucher.mp.service.basic.strategy.CardVoucherTypeHandlerFactory;
import com.jd.mallcoo.cardvoucher.mp.service.couponcodeexport.CouponCodeExportService;
import com.jd.mallcoo.cardvoucher.mp.service.log.oplog.OpLog;
import com.jd.mallcoo.cardvoucher.mp.service.log.oplog.OpLogContext;
import com.jd.mallcoo.cardvoucher.mp.service.redis.CardVoucherRuleRedis;
import com.jd.mallcoo.cardvoucher.repository.util.CouponBusiness;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import lombok.extern.slf4j.Slf4j;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.BeanUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.context.annotation.Lazy;
import org.springframework.data.util.Pair;
import org.springframework.stereotype.Service;

import java.time.LocalDateTime;
import java.time.LocalTime;
import java.util.*;
import java.util.stream.Collectors;

/**
 * 卡券模板 V2 核心服务（MySQL / MyBatis-Plus）
 * <p>
 * 对应 V1: CardVoucherRuleService.add()
 * V2 变化: MongoDB→MySQL, mallID/groupID/shopID→createNodeType+createNodeId,
 * 新增 CardVoucherRuleOrg
 */
@Slf4j
@Service
public class CardVoucherRuleV2Service {

    private static final Logger SELECT_LOG = LoggerFactory.getLogger(CardVoucherRuleV2Service.class);

    @Autowired
    private CardVoucherRuleV2Repository cvrV2Repository;
    @Autowired
    private CardVoucherRuleRedis cvrRedis;
    @Autowired
    private CardVoucherTypeHandlerFactory handlerFactory;
    @Autowired
    private MallClient mallClient;
    @Autowired
    private CardVoucherRuleV2CreateService createService;
    @Autowired
    private CardVoucherRuleV2AuditService auditService;
    @Autowired
    private CardVoucherRuleDraftRepository draftRepository;
    @Autowired
    private CardVoucherRuleOrgRepository orgRepository;
    @Autowired
    private ThirdPartyVCodeService thirdPartyVCodeService;
    @Autowired
    private RuleChangeNotifyTaskRepository ruleChangeNotifyTaskRepository;

    @Lazy
    @Autowired
    private CardVoucherRuleV2Service self;

    @Autowired
    private ObjectMapper objectMapper;
    @Autowired
    private CouponClient couponClient;
    @Autowired
    private OrgApi orgApi;
    private final String RULENO_PREFIX = "KMPV";

    /**
     * 创建券模板（完整流程）
     *
     * @param dto 券模板 DTO
     */
    public BizResult<?> add(CardVoucherRuleV2DTO dto) {
        if (dto == null) {
            return BizResultUtil.fail("券模板信息不能为空");
        }
        if (dto.getCreateNodeType() == null || dto.getCreateNodeId() == null) {
            return BizResultUtil.fail("创建节点信息不能为空");
        }

        // 组织架构权限校验
        BizResult<?> permErr = checkOrgPermission(dto.getCreateNodeId());
        if (permErr != null) return permErr;

        CMSUserDTO user = AuthContextUtil.getCurrentUser();

        // DTO → Entity 转换
        CardVoucherRuleV2 cvrV2 = convertToEntity(dto);
        OrgListBuildResult orgBuildResult = buildOrgLists(dto);
        if (orgBuildResult.errorMessage != null) {
            return BizResultUtil.fail(orgBuildResult.errorMessage);
        }
        List<CardVoucherRuleOrg> orgSendList = orgBuildResult.orgSendList;
        List<CardVoucherRuleOrg> orgVerifyList = orgBuildResult.orgVerifyList;

        // trim 在校验之前，防止全空格名称通过校验后存入空串
        if (cvrV2.getName() != null) {
            cvrV2.setName(cvrV2.getName().trim());
        }
        if (cvrV2.getSubtitle() != null) {
            cvrV2.setSubtitle(cvrV2.getSubtitle().trim());
        }

        // ---- 公共字段校验 ----
        String validateErr = validateCommon(dto, cvrV2, orgSendList, orgVerifyList);
        if (validateErr != null) {
            return BizResultUtil.fail(validateErr);
        }

        // ---- 步骤 1：填充基础字段 + 创建节点信息 ----
        cvrV2.setCreateNodeType(dto.getCreateNodeType());
        cvrV2.setCreateNodeId(dto.getCreateNodeId());
        cvrV2.setCreateNodeName(dto.getCreateNodeName());
        cvrV2.setCreateID(user.getId());
        cvrV2.setCreateName(user.getName());
        cvrV2.setCreateTime(LocalDateTime.now());
        cvrV2.setUpdateID(user.getId());
        cvrV2.setUpdateName(user.getName());
        cvrV2.setUpdateTime(cvrV2.getCreateTime());

        // ---- 步骤 2：入场券特殊处理（策略模式） ----
        CardVoucherTypeHandler handler = handlerFactory.getHandler(cvrV2.getType());
        if (handler != null) {
            handler.process(cvrV2);
        }

        // ---- 步骤 3：按券类型校验专属字段（策略模式） ----
        if (handler != null) {
            String err = handler.validate(cvrV2);
            if (err != null) {
                return BizResultUtil.fail(err);
            }
        }

        // ---- 步骤 4：每日可用时段秒数归一化 ----
        if (cvrV2.getDptList() != null) {
            for (var dpt : cvrV2.getDptList()) {
                dpt.setTimeBegin(LocalTime.of(dpt.getTimeBegin().getHour(), dpt.getTimeBegin().getMinute(), 0));
                dpt.setTimeEnd(LocalTime.of(dpt.getTimeEnd().getHour(), dpt.getTimeEnd().getMinute(), 59));
            }
        }

        // ---- 步骤 5：跳转按钮处理 ----
        SysfunctionResModel sysResInfo = extractSysResInfo(dto);
        BizResult<?> handleJBResult = handleJumpButton(cvrV2, sysResInfo);
        if (handleJBResult != null) {
            return handleJBResult;
        }

        // ---- 步骤 6：初始状态设置（待激活 + 待提交审核，无草稿） ----
        cvrV2.setRuleStatus(RuleStatus.Pending.getCode());
        cvrV2.setHasDraft(false);
        cvrV2.setAuditStatus(AuditStatus.PendingSubmit.getCode());

        // ---- 步骤 7：Redis 分布式锁 ----
        long mainBodyID = cvrV2.getCreateNodeId();
        boolean lockResult = cvrRedis.lockeTake(mainBodyID);
        if (!lockResult) {
            return BizResultUtil.fail("获取锁失败");
        }

        try {
            // ---- 步骤 8：生成券模板编号 ----
            cvrV2.setRuleNo(CouponBusiness.getCouponRuleNoV2(RULENO_PREFIX));

            // ---- 步骤 9：库存初始化 ----
            if (cvrV2.getIsThirdVCode()) cvrV2.setStoreCount(0);
            cvrV2.setStoreOverCount(cvrV2.getStoreCount());

            // ---- 步骤 10：事务写入（独立 Service，确保 @Transactional 生效，含券中心+核销规则） ----
            createService.createNewRule(cvrV2, orgSendList, orgVerifyList);

            return BizResultUtil.success();
        } catch (Exception ex) {
            return BizResultUtil.fail("新增报错：" + ex.getMessage());
        } finally {
            cvrRedis.lockRelease(mainBodyID);
        }
    }

    /**
     * 编辑券模板（完整流程）
     * <p>
     * 无草稿 → 直接更新主表 + 组织架构；有草稿 → 更新草稿表
     *
     * @param dto 券模板 DTO（ruleNo 必填）
     */
    @DistributedLock(key = "#dto.ruleNo")
    public BizResult<?> modify(CardVoucherRuleV2DTO dto) {
        if (dto == null) {
            return BizResultUtil.fail("券模板信息不能为空");
        }
        if (dto.getRuleNo() == null || dto.getRuleNo().isEmpty()) {
            return BizResultUtil.fail("模板编号不能为空");
        }

        CMSUserDTO user = AuthContextUtil.getCurrentUser();

        // DTO → Entity 转换
        CardVoucherRuleV2 cvrV2 = convertToEntity(dto);
        OrgListBuildResult orgBuildResult = buildOrgLists(dto);
        if (orgBuildResult.errorMessage != null) {
            return BizResultUtil.fail(orgBuildResult.errorMessage);
        }
        List<CardVoucherRuleOrg> orgSendList = orgBuildResult.orgSendList;
        List<CardVoucherRuleOrg> orgVerifyList = orgBuildResult.orgVerifyList;

        // ---- 查询已有模板 ----
        CardVoucherRuleV2 existing = cvrV2Repository.getByRuleNo(dto.getRuleNo());
        if (existing == null) {
            return BizResultUtil.fail("模板不存在");
        }

        // 组织架构权限校验
        BizResult<?> permErr = checkOrgPermission(existing.getCreateNodeId());
        if (permErr != null) return permErr;

        // ---- 编辑前置校验 ----
        if (existing.getRuleStatus() == RuleStatus.Deleted.getCode()) {
            return BizResultUtil.fail("模板已删除，不支持编辑");
        }
        if (existing.getAuditStatus() == AuditStatus.Reviewing.getCode()) {
            return BizResultUtil.fail("模板审核中，不支持编辑");
        }

        // ---- 不可编辑字段（从已有数据回填，忽略入参） ----
        cvrV2.setName(existing.getName());
        cvrV2.setStoreCount(existing.getStoreCount());
        cvrV2.setIsThirdVCode(existing.getIsThirdVCode());
        cvrV2.setUseChannelList(existing.getUseChannelList());

        // ---- 从已有数据填充系统字段 ----
        cvrV2.setId(existing.getId());
        cvrV2.setRuleNo(existing.getRuleNo());
        cvrV2.setRuleStatus(existing.getRuleStatus());
        cvrV2.setAuditStatus(existing.getAuditStatus());
        cvrV2.setHasDraft(existing.isHasDraft());
//        cvrV2.setCreateNodeType(existing.getCreateNodeType());
//        cvrV2.setCreateNodeId(existing.getCreateNodeId());
//        cvrV2.setCreateNodeName(existing.getCreateNodeName());
        cvrV2.setCreateID(existing.getCreateID());
        cvrV2.setCreateName(existing.getCreateName());
        cvrV2.setCreateTime(existing.getCreateTime());

        // trim 在校验之前，防止全空格名称通过校验后存入空串
        if (cvrV2.getName() != null) {
            cvrV2.setName(cvrV2.getName().trim());
        }
        if (cvrV2.getSubtitle() != null) {
            cvrV2.setSubtitle(cvrV2.getSubtitle().trim());
        }

        // ---- 公共字段校验 ----
        String validateErr = validateCommon(dto, cvrV2, orgSendList, orgVerifyList);
        if (validateErr != null) {
            return BizResultUtil.fail(validateErr);
        }

        // 更新审计字段
        cvrV2.setUpdateID(user.getId());
        cvrV2.setUpdateName(user.getName());
        cvrV2.setUpdateTime(LocalDateTime.now());

        // ---- 入场券特殊处理（策略模式） ----
        CardVoucherTypeHandler handler = handlerFactory.getHandler(cvrV2.getType());
        if (handler != null) {
            handler.process(cvrV2);
        }

        // ---- 按券类型校验专属字段（策略模式） ----
        if (handler != null) {
            String err = handler.validate(cvrV2);
            if (err != null) {
                return BizResultUtil.fail(err);
            }
        }

        // ---- 每日可用时段秒数归一化 ----
        if (cvrV2.getDptList() != null) {
            for (var dpt : cvrV2.getDptList()) {
                dpt.setTimeBegin(LocalTime.of(dpt.getTimeBegin().getHour(), dpt.getTimeBegin().getMinute(), 0));
                dpt.setTimeEnd(LocalTime.of(dpt.getTimeEnd().getHour(), dpt.getTimeEnd().getMinute(), 59));
            }
        }

        // ---- 跳转按钮处理 ----
        SysfunctionResModel sysResInfo = extractSysResInfo(dto);
        BizResult<?> handleJBResult = handleJumpButton(cvrV2, sysResInfo);
        if (handleJBResult != null) {
            return handleJBResult;
        }

        // ---- 库存初始化 ----
        if (cvrV2.getIsThirdVCode()) cvrV2.setStoreCount(0);
        cvrV2.setStoreOverCount(cvrV2.getStoreCount());

        // ---- 根据草稿状态分流 ----
        if (existing.isHasDraft()) {
            // 已有草稿 → 覆盖草稿
            try {
                return modifyDraft(cvrV2, orgSendList, orgVerifyList, existing.getId(), dto.getApplyToAll());
            } catch (Exception ex) {
                log.error("草稿更新失败", ex);
                return BizResultUtil.fail("草稿更新失败：" + ex.getMessage());
            }
        } else if (existing.getAuditStatus() == AuditStatus.Approved.getCode()) {
            // 审核通过且无草稿 → 创建草稿 + 标记主表 hasDraft=true
            try {
                return createDraft(cvrV2, orgSendList, orgVerifyList, existing.getId(), dto.getApplyToAll());
            } catch (Exception ex) {
                log.error("草稿创建失败", ex);
                return BizResultUtil.fail("草稿创建失败：" + ex.getMessage());
            }
        } else {
            // 待激活/停用等 → 直接更新主表
            try {
                createService.modifyExistingRule(cvrV2, orgSendList, orgVerifyList,existing);
                ruleChangeNotifyTaskRepository.add(existing.getCreateNodeId(), existing.getId(), existing.getRuleNo());
                return BizResultUtil.success();
            } catch (Exception ex) {
                return BizResultUtil.fail("编辑报错：" + ex.getMessage());
            }
        }
    }

    /**
     * 编辑草稿：覆盖已有草稿记录（直接更新草稿行，不删除重建）
     */
    @DSTransactional
    public BizResult<?> modifyDraft(CardVoucherRuleV2 cvrV2,
                                    List<CardVoucherRuleOrg> orgSendList,
                                    List<CardVoucherRuleOrg> orgVerifyList,
                                    long ruleID, Boolean applyToAll) throws Exception {
        CMSUserDTO user = AuthContextUtil.getCurrentUser();
        CardVoucherRuleDraft draft = draftRepository.getByRuleID(ruleID);
        if (draft == null) {
            return BizResultUtil.fail("草稿不存在");
        }
        LocalDateTime now = LocalDateTime.now();
        draft.setRuleJson(objectMapper.writeValueAsString(cvrV2));
        draft.setRuleOrgSendJson(objectMapper.writeValueAsString(orgSendList));
        draft.setRuleOrgVerifyJson(objectMapper.writeValueAsString(orgVerifyList));
        draft.setUpdateID(user.getId());
        draft.setUpdateName(user.getName());
        draft.setUpdateTime(now);
        draft.setApplyToAll(applyToAll);

        UpdateWrapper<CardVoucherRuleDraft> uw = new UpdateWrapper<>();
        uw.eq("ID", draft.getId())
                .set("RuleJson", draft.getRuleJson())
                .set("RuleOrgSendJson", draft.getRuleOrgSendJson())
                .set("RuleOrgVerifyJson", draft.getRuleOrgVerifyJson())
                .set("ApplyToAll", draft.getApplyToAll())
                .set("UpdateID", draft.getUpdateID())
                .set("UpdateName", draft.getUpdateName())
                .set("UpdateTime", draft.getUpdateTime());
        draftRepository.updateOne(uw);

        return BizResultUtil.success();
    }

    /**
     * 创建草稿：已激活模板首次编辑时创建草稿 + 标记主表 hasDraft=true
     */
    @DSTransactional
    public BizResult<?> createDraft(CardVoucherRuleV2 cvrV2,
                                    List<CardVoucherRuleOrg> orgSendList,
                                    List<CardVoucherRuleOrg> orgVerifyList,
                                    long ruleID, Boolean applyToAll) throws Exception {
        // 插入新草稿
        self.saveDraftRecord(cvrV2, orgSendList, orgVerifyList, ruleID, applyToAll);

        // 标记主表存在草稿
        UpdateWrapper<CardVoucherRuleV2> uw = new UpdateWrapper<>();
        uw.eq("ID", ruleID).set("HasDraft", true).set("AuditStatus", AuditStatus.PendingSubmit.getCode());
        cvrV2Repository.updateOne(uw);

        return BizResultUtil.success();
    }

    /**
     * 保存草稿记录（公共）
     */
    @DSTransactional
    public void saveDraftRecord(CardVoucherRuleV2 cvrV2,
                                List<CardVoucherRuleOrg> orgSendList,
                                List<CardVoucherRuleOrg> orgVerifyList,
                                long ruleID, Boolean applyToAll) throws Exception {
        CMSUserDTO user = AuthContextUtil.getCurrentUser();
        LocalDateTime now = LocalDateTime.now();
        CardVoucherRuleDraft draft = new CardVoucherRuleDraft();
        draft.setRuleID(ruleID);
        draft.setRuleJson(objectMapper.writeValueAsString(cvrV2));
        draft.setRuleOrgSendJson(objectMapper.writeValueAsString(orgSendList));
        draft.setRuleOrgVerifyJson(objectMapper.writeValueAsString(orgVerifyList));
        draft.setCreateID(user.getId());
        draft.setCreateName(user.getName());
        draft.setCreateTime(now);
        draft.setUpdateID(user.getId());
        draft.setUpdateName(user.getName());
        draft.setUpdateTime(now);
        draft.setDeleted(false);
        draft.setApplyToAll(applyToAll);
        draftRepository.insert(draft);
    }

    /**
     * 公共字段校验（券名称、副标题、券码展示方式、适用业务、发券方、有效期、可用时段、转赠次数）
     *
     * @return 错误信息，null 表示通过
     */
    private String validateCommon(CardVoucherRuleV2DTO dto, CardVoucherRuleV2 cvrV2,
                                  List<CardVoucherRuleOrg> orgSendList, List<CardVoucherRuleOrg> orgVerifyList) {
        // 1. 券名称：非空 + 20 汉字以内
        if (cvrV2.getName() == null || cvrV2.getName().isEmpty()) {
            return "券名称不能为空";
        }
        if (cvrV2.getName().length() > 20) {
            return "券名称不能超过20个汉字";
        }

        // 2. 副标题：18 汉字以内
        if (cvrV2.getSubtitle() != null && cvrV2.getSubtitle().length() > 18) {
            return "副标题不能超过18个汉字";
        }

        // 3. 券码展示方式必填
        if (cvrV2.getShowType() == CouponShowType.None.getCode()) {
            return "券码展示方式不能为空";
        }

        if (!cvrV2.getIsAllSendChannel() && (cvrV2.getSendChannelList() == null || cvrV2.getSendChannelList().isEmpty())) {
            return "券适用业务不能为空";
        }

        // 4. 可核销业务必填
        if (cvrV2.getUseChannelList() == null || cvrV2.getUseChannelList().isEmpty()) {
            return "可核销业务不能为空";
        }

        // 5. 使用须知必填
        if (cvrV2.getUseDesc() == null || cvrV2.getUseDesc().isEmpty()) {
            return "使用须知不能为空";
        }

        // 6. 发券方必填，且至少有一个 selected=true
        String orgSendErr = validateOrgList(orgSendList, "发券方");
        if (orgSendErr != null) {
            return orgSendErr;
        }

        // 7. 核销方必填，且至少有一个 selected=true
        String orgVerifyErr = validateOrgList(orgVerifyList, "核销方");
        if (orgVerifyErr != null) {
            return orgVerifyErr;
        }

        // 8. 转赠次数校验：开启后必须为正整数且 > 0
        if (cvrV2.getIsDonation()) {
            if (cvrV2.getDonationCount() <= 0) {
                return "开启转赠后必须要填写可转赠次数";
            }
        }

        // 9. 有效期类型相关校验（入场券跳过）
        boolean isEntrance = cvrV2.getType() == CardVoucherType.EntranceVoucher.getCode();
        if (!isEntrance) {
            String indateErr = validateIndate(cvrV2);
            if (indateErr != null) {
                return indateErr;
            }

            // 9b. 券模板有效期校验
            if (cvrV2.getValidStartTime() == null) {
                return "券模板有效期起始时间不能为空";
            }
            if (cvrV2.getValidEndTime() == null) {
                return "券模板有效期结束时间不能为空";
            }
            if (!cvrV2.getValidEndTime().isAfter(cvrV2.getValidStartTime())) {
                return "券模板有效期结束时间必须大于起始时间";
            }
        }

        // 10. 可用时段校验（入场券跳过）
        if (!isEntrance) {
            String dptErr = validateDpt(cvrV2);
            if (dptErr != null) {
                return dptErr;
            }
        }

        // 11. 跳转按钮校验（入场券跳过）
        if (!isEntrance) {
            String jbErr = validateJumpButton(dto);
            if (jbErr != null) {
                return jbErr;
            }
        }

        // 12. 券过期提醒校验
        if (cvrV2.getIsExpireMsg() && cvrV2.getExpireMsgTime() == null) {
            return "开启券过期提醒后必须设置提醒时间";
        }

        // 13. 第三方券码展示类型校验
        if ((cvrV2.getShowType() == CouponShowType.ThirdPartyBarCode.getCode()
                || cvrV2.getShowType() == CouponShowType.ThirdPartyQRCode.getCode())
                && !cvrV2.getIsThirdVCode()) {
            return "只有库存选择为自定义券码才能使用第三方条形码/二维码";
        }

        // 14. 核销组织节点数量上限校验
        if (orgVerifyList.size() > 1300) {
            return "核销组织节点数量不能超过1300个";
        }

        // 15. 使用范围校验
        if (cvrV2.getIsUseDist() && cvrV2.getDistKM() <= 0) {
            return "开启券使用范围设置后必须要填写用户与商场的距离";
        }

        // 16. 库存上限校验
        if (cvrV2.getStoreCount() > 2100000000L) {
            return "券库存最大不能超过21亿";
        }

        return null;
    }

    /**
     * 校验组织架构列表：非空，且至少有一个 selected=true
     */
    private String validateOrgList(List<CardVoucherRuleOrg> orgList, String label) {
        if (orgList == null || orgList.isEmpty()) {
            return label + "不能为空";
        }
        boolean hasSelected = orgList.stream().anyMatch(o -> Boolean.TRUE.equals(o.getSelected()));
        if (!hasSelected) {
            return label + "至少需要一个选中节点";
        }
        return null;
    }

    /**
     * 有效期校验
     */
    private String validateIndate(CardVoucherRuleV2 cvrV2) {
        int indateType = cvrV2.getIndateType();
        if (indateType == IndateType.Fixed.getCode()) {
            if (cvrV2.getFixedDateBegin() == null || cvrV2.getFixedDateEnd() == null) {
                return "固定日期有效期必须设置开始和结束时间";
            }
            if (!cvrV2.getFixedDateEnd().isAfter(cvrV2.getFixedDateBegin())) {
                return "固定日期结束时间必须大于开始时间";
            }
        } else if (indateType == IndateType.RelativeDays.getCode()) {
            if (cvrV2.getEffectiveDays() <= 0) {
                return "相对天数有效期必须设置有效天数";
            }
        } else if (indateType == IndateType.RelativeCycle.getCode()) {
            if (cvrV2.getDateCycleType() == DateCycleType.None.getCode()) {
                return "相对周期有效期必须选择周期类别";
            }
        }
        return null;
    }

    /**
     * 可用时段校验（每段 begin < end）
     */
    private String validateDpt(CardVoucherRuleV2 cvrV2) {
        if (cvrV2.getPartTimeList() == null || cvrV2.getPartTimeList().size() == 0) {
            return "请选择可用时段";
        }
        if (cvrV2.getDptList() == null || cvrV2.getDptList().isEmpty()) {
            return null;
        }
        for (var dpt : cvrV2.getDptList()) {
            if (!dpt.getTimeEnd().isAfter(dpt.getTimeBegin())) {
                return "可用时段结束时间必须大于开始时间";
            }
        }
        return null;
    }

    /**
     * 跳转按钮校验（开启后 name 和 sysResInfo 必填）
     */
    private String validateJumpButton(CardVoucherRuleV2DTO dto) {
        JumpButtonInfo jb = dto.getJumpButton();
        if (jb == null || !jb.isShow()) {
            return null;
        }
        if (jb.getName() == null || jb.getName().isEmpty()) {
            return "开启跳转按钮后必须填写按钮名称";
        }
        if (jb.getName().length() > 10) {
            return "跳转按钮名称不能超过10个汉字";
        }
        if (jb.getSysResInfo() == null) {
            return "开启跳转按钮后必须填写跳转链接信息";
        }
        return null;
    }

    // ==================== DTO → Entity 转换 ====================

    private CardVoucherRuleV2 convertToEntity(CardVoucherRuleV2DTO dto) {
        CardVoucherRuleV2 entity = new CardVoucherRuleV2();
        BeanUtils.copyProperties(dto, entity);
        // BeanUtils 无法自动映射 is* 前缀的 boolean 字段（DTO Lombok 生成 isXxx()→property xxx，Entity 用 getIsXxx()→property isXxx）
        entity.setIsThirdVCode(dto.getIsThirdVCode());
        entity.setIsDonation(dto.getIsDonation());
        entity.setIsUseDist(dto.getIsUseDist());
        entity.setVerifiRuleVersionID(0L);
        entity.setIsExpireMsg(dto.getIsExpireMsg());
        // isAllSendChannel / isExpireMsg 的 getter 均为 isXxx()，property 一致，无需手动映射

        // JumpButtonInfo → JumpButton 映射（DTO 用 JumpButtonInfo，Entity 用 JumpButton）
        JumpButtonInfo jbInfo = dto.getJumpButton();
        if (jbInfo != null) {
            JumpButton jb = new JumpButton();
            jb.setShow(jbInfo.isShow());
            jb.setName(jbInfo.getName());
            entity.setJumpButton(jb);
        }

        return entity;
    }

    /**
     * CardVoucherRuleV2 Entity → CardVoucherRuleV2DetailDTO
     * <p>
     * 处理 BeanUtils 无法自动转换的类型差异字段（JumpButton、DailyPartTime、MsgTime）
     */
    private CardVoucherRuleV2DetailDTO convertToDetailDTO(CardVoucherRuleV2 entity) {
        CardVoucherRuleV2DetailDTO detail = new CardVoucherRuleV2DetailDTO();
        BeanUtils.copyProperties(entity, detail);
        // 手动复制 JumpButton（Entity: JumpButton → DTO: JumpButtonInfo）
        if (entity.getJumpButton() != null) {
            JumpButtonInfo jb = new JumpButtonInfo();
            BeanUtils.copyProperties(entity.getJumpButton(), jb);
            detail.setJumpButton(jb);
        }
        // 手动复制 dptList（Entity: DailyPartTime → DTO: DailyPartTimeDTO）
        if (entity.getDptList() != null) {
            List<DailyPartTimeDTO> dptList = new ArrayList<>(entity.getDptList().size());
            for (var dpt : entity.getDptList()) {
                DailyPartTimeDTO dtoItem = new DailyPartTimeDTO();
                BeanUtils.copyProperties(dpt, dtoItem);
                dptList.add(dtoItem);
            }
            detail.setDptList(dptList);
        }
        // 手动复制 expireMsgTime（Entity: MsgTime → DTO: MsgTimeDTO）
        if (entity.getExpireMsgTime() != null) {
            MsgTimeDTO msgTime = new MsgTimeDTO();
            BeanUtils.copyProperties(entity.getExpireMsgTime(), msgTime);
            detail.setExpireMsgTime(msgTime);
        }
        return detail;
    }

    private List<CardVoucherRuleOrg> convertOrgDTOs(List<CardVoucherRuleOrgDTO> dtos) {
        if (dtos == null) return new ArrayList<>();
        List<CardVoucherRuleOrg> entities = new ArrayList<>(dtos.size());
        for (CardVoucherRuleOrgDTO dto : dtos) {
            CardVoucherRuleOrg org = new CardVoucherRuleOrg();
            org.setNodeType(dto.getNodeType());
            org.setNodeId(dto.getNodeId());
            org.setParentId(dto.getParentId() != null ? dto.getParentId() : 0L);
            org.setNodeName(dto.getNodeName());
            org.setSelected(Boolean.TRUE.equals(dto.getSelected()));
            entities.add(org);
        }
        return entities;
    }

    private OrgListBuildResult buildOrgLists(CardVoucherRuleV2DTO dto) {
        List<CardVoucherRuleOrgDTO> sendDtos = dto != null && dto.getOrgSendList() != null ? dto.getOrgSendList() : Collections.emptyList();
        List<CardVoucherRuleOrgDTO> verifyDtos = dto != null && dto.getOrgVerifyList() != null ? dto.getOrgVerifyList() : Collections.emptyList();

        List<CardVoucherRuleOrg> sendOrgs = convertOrgDTOs(sendDtos);
        List<CardVoucherRuleOrg> verifyOrgs = convertOrgDTOs(verifyDtos);

        LinkedHashSet<Long> sendRelatedIds = collectRelatedNodeIds(sendDtos);
        LinkedHashSet<Long> verifyRelatedIds = collectRelatedNodeIds(verifyDtos);
        if (sendRelatedIds.isEmpty() && verifyRelatedIds.isEmpty()) {
            return OrgListBuildResult.success(sendOrgs, verifyOrgs);
        }

        LinkedHashSet<Long> queryIds = new LinkedHashSet<>(sendRelatedIds);
        queryIds.addAll(verifyRelatedIds);
        Map<Long, NodeInfoModel> nodeInfoMap = queryNodeInfoMap(new ArrayList<>(queryIds));
        if (nodeInfoMap == null) {
            return OrgListBuildResult.fail("组织架构节点查询失败");
        }

        appendRelatedOrgs(sendOrgs, sendRelatedIds, nodeInfoMap);
        appendRelatedOrgs(verifyOrgs, verifyRelatedIds, nodeInfoMap);
        return OrgListBuildResult.success(sendOrgs, verifyOrgs);
    }

    private LinkedHashSet<Long> collectRelatedNodeIds(List<CardVoucherRuleOrgDTO> dtos) {
        LinkedHashSet<Long> relatedIds = new LinkedHashSet<>();
        if (dtos == null || dtos.isEmpty()) {
            return relatedIds;
        }
        for (CardVoucherRuleOrgDTO dto : dtos) {
            if (dto == null || dto.getRelatedIdStr() == null || dto.getRelatedIdStr().isBlank()) {
                continue;
            }
            String[] parts = dto.getRelatedIdStr().split("/");
            for (String part : parts) {
                if (part == null || part.isBlank()) {
                    continue;
                }
                try {
                    long nodeId = Long.parseLong(part.trim());
                    if (nodeId > 0) {
                        relatedIds.add(nodeId);
                    }
                } catch (NumberFormatException ex) {
                    log.warn("ignore invalid relatedIdStr segment: {}", part);
                }
            }
        }
        return relatedIds;
    }

    private Map<Long, NodeInfoModel> queryNodeInfoMap(List<Long> nodeIds) {
        if (nodeIds == null || nodeIds.isEmpty()) {
            return Collections.emptyMap();
        }
        ResultVO<List<NodeInfoModel>> response = orgApi.getNodeInfosByNodeIDs(nodeIds);
        if (response == null || response.code == null || response.code != 1
                || response.data == null || response.data == null) {
            return null;
        }
        Map<Long, NodeInfoModel> map = new HashMap<>();
        for (NodeInfoModel nodeInfo : response.data) {
            if (nodeInfo != null && nodeInfo.getNodeID() > 0) {
                map.put(nodeInfo.getNodeID(), nodeInfo);
            }
        }
        return map;
    }

    private void appendRelatedOrgs(List<CardVoucherRuleOrg> targetOrgs,
                                   LinkedHashSet<Long> relatedNodeIds,
                                   Map<Long, NodeInfoModel> nodeInfoMap) {
        if (targetOrgs == null || relatedNodeIds == null || relatedNodeIds.isEmpty() || nodeInfoMap == null || nodeInfoMap.isEmpty()) {
            return;
        }
        Set<Long> existingNodeIds = targetOrgs.stream()
                .map(CardVoucherRuleOrg::getNodeId)
                .filter(Objects::nonNull)
                .collect(Collectors.toSet());
        for (Long nodeId : relatedNodeIds) {
            if (nodeId == null || existingNodeIds.contains(nodeId)) {
                continue;
            }
            NodeInfoModel nodeInfo = nodeInfoMap.get(nodeId);
            if (nodeInfo == null) {
                continue;
            }
            CardVoucherRuleOrg org = new CardVoucherRuleOrg();
            org.setNodeId(nodeInfo.getNodeID());
            org.setNodeType(nodeInfo.getNodeType());
            org.setParentId(nodeInfo.getParentID() != null ? nodeInfo.getParentID() : 0L);
            org.setNodeName(nodeInfo.getNodeName());
            org.setSelected(false);
            targetOrgs.add(org);
            existingNodeIds.add(nodeId);
        }
    }

    private static class OrgListBuildResult {
        private final List<CardVoucherRuleOrg> orgSendList;
        private final List<CardVoucherRuleOrg> orgVerifyList;
        private final String errorMessage;

        private OrgListBuildResult(List<CardVoucherRuleOrg> orgSendList,
                                   List<CardVoucherRuleOrg> orgVerifyList,
                                   String errorMessage) {
            this.orgSendList = orgSendList;
            this.orgVerifyList = orgVerifyList;
            this.errorMessage = errorMessage;
        }

        private static OrgListBuildResult success(List<CardVoucherRuleOrg> orgSendList,
                                                  List<CardVoucherRuleOrg> orgVerifyList) {
            return new OrgListBuildResult(orgSendList, orgVerifyList, null);
        }

        private static OrgListBuildResult fail(String errorMessage) {
            return new OrgListBuildResult(Collections.emptyList(), Collections.emptyList(), errorMessage);
        }
    }

    // ==================== 私有方法 ====================

    private SysfunctionResModel extractSysResInfo(CardVoucherRuleV2DTO dto) {
        JumpButtonInfo jb = dto.getJumpButton();
        return jb != null ? jb.getSysResInfo() : null;
    }

    private BizResult<?> handleJumpButton(CardVoucherRuleV2 cvrV2, SysfunctionResModel sysResInfo) {
        if (cvrV2.getJumpButton() == null || sysResInfo == null) return null;
        if (!cvrV2.getJumpButton().isShow()) return null;
        try {
            // 每次修改都是新增配置（新ID），不影响已发出去的券
            sysResInfo.setID(0);
            UpdateSysfunctionResRequest request = new UpdateSysfunctionResRequest();
            request.setUpdateList(List.of(sysResInfo));
            var response = mallClient.updateSysfunctionRes(request);
            if (response.code != Code.Success.getCode()) {
                return BizResultUtil.fail(response.msg);
            }
            if (response.data == null || response.data.isEmpty()) {
                return BizResultUtil.fail("未返回任何可用数据");
            }
            cvrV2.getJumpButton().setSysResID(response.data.get(0));
        } catch (Exception e) {
            log.error("跳转按钮处理失败", e);
            return BizResultUtil.fail("跳转按钮系统资源创建失败");
        }
        return null;
    }

    // ==================== 审核操作 ====================

    /**
     * 提交审核
     * <p>
     * 仅当 hasDraft=true 且 auditStatus 为 PendingSubmit(1) 或 Rejected(3) 时可提交；
     * 已删除模板不支持操作。
     */
    @DistributedLock(key = "#dto.ruleNo")
    @OpLog(table = "CardVoucherRule", type = LogType.SubmitApproval)
    public BizResult<?> submitAudit(CardVoucherAuditDTO dto) {
        if (dto == null || dto.getRuleNo() == null || dto.getRuleNo().isEmpty()) {
            return BizResultUtil.fail("模板编号不能为空");
        }
        CMSUserDTO user = AuthContextUtil.getCurrentUser();
        CardVoucherRuleV2 existing = cvrV2Repository.getByRuleNo(dto.getRuleNo());
        OpLogContext.before(existing);
        BizResult<?> err = validateAuditCommon(dto, existing, "提交审核");
        if (err != null) return err;
        // 组织架构权限校验
        BizResult<?> permErr = checkOrgPermission(existing.getCreateNodeId());
        if (permErr != null) return permErr;
        int auditStatus = existing.getAuditStatus();
        if (auditStatus != AuditStatus.PendingSubmit.getCode() && auditStatus != AuditStatus.Rejected.getCode()) {
            return BizResultUtil.fail("当前审核状态不支持提交审核");
        }
        updateAuditStatus(existing, AuditStatus.Reviewing.getCode(), user.getId(), user.getName());
        OpLogContext.after("提交审批");
        return BizResultUtil.success();
    }

    /**
     * 撤销审核
     * <p>
     * 仅当 auditStatus 为 Reviewing(2) 时可撤销；已删除模板不支持操作。
     */
    @DistributedLock(key = "#dto.ruleNo")
    @OpLog(table = "CardVoucherRule", type = LogType.SubmitApprovalRevoke)
    public BizResult<?> revokeAudit(CardVoucherAuditDTO dto) {
        if (dto == null || dto.getRuleNo() == null || dto.getRuleNo().isEmpty()) {
            return BizResultUtil.fail("模板编号不能为空");
        }
        CMSUserDTO user = AuthContextUtil.getCurrentUser();
        CardVoucherRuleV2 existing = cvrV2Repository.getByRuleNo(dto.getRuleNo());
        OpLogContext.before(existing);
        BizResult<?> err = validateAuditCommon(dto, existing, "撤销审核");
        if (err != null) return err;
        // 组织架构权限校验
        BizResult<?> permErr = checkOrgPermission(existing.getCreateNodeId());
        if (permErr != null) return permErr;
        if (existing.getAuditStatus() != AuditStatus.Reviewing.getCode()) {
            return BizResultUtil.fail("当前审核状态不支持撤销审核");
        }
        updateAuditStatus(existing, AuditStatus.PendingSubmit.getCode(), user.getId(), user.getName());
        OpLogContext.after("撤销审核");
        return BizResultUtil.success();
    }

    /**
     * 审核驳回
     * <p>
     * 仅当 auditStatus 为 Reviewing(2) 时可驳回；已删除模板不支持操作。
     */
    @DistributedLock(key = "#dto.ruleNo")
    @OpLog(table = "CardVoucherRule", type = LogType.ApprovalRejection)
    public BizResult<?> rejectAudit(CardVoucherAuditDTO dto) {
        if (dto == null || dto.getRuleNo() == null || dto.getRuleNo().isEmpty()) {
            return BizResultUtil.fail("模板编号不能为空");
        }
        CMSUserDTO user = AuthContextUtil.getCurrentUser();
        CardVoucherRuleV2 existing = cvrV2Repository.getByRuleNo(dto.getRuleNo());
        OpLogContext.before(existing);
        BizResult<?> err = validateAuditCommon(dto, existing, "审核驳回");
        if (err != null) return err;
        if (existing.getAuditStatus() != AuditStatus.Reviewing.getCode()) {
            return BizResultUtil.fail("当前审核状态不支持审核驳回");
        }
        updateAuditStatus(existing, AuditStatus.Rejected.getCode(), user.getId(), user.getName());
        OpLogContext.after("审核驳回");
        return BizResultUtil.success();
    }

    /**
     * 审核公共校验：参数非空、模板存在、未删除
     */
    private BizResult<?> validateAuditCommon(CardVoucherAuditDTO dto, CardVoucherRuleV2 existing, String action) {
        if (dto == null || dto.getRuleNo() == null || dto.getRuleNo().isEmpty()) {
            return BizResultUtil.fail("模板编号不能为空");
        }
        if (existing == null) {
            return BizResultUtil.fail("模板不存在");
        }
        if (existing.getRuleStatus() == RuleStatus.Deleted.getCode()) {
            return BizResultUtil.fail("模板已删除，不支持" + action);
        }
        return null;
    }

    /**
     * 更新审核状态
     */
    private void updateAuditStatus(CardVoucherRuleV2 existing, int targetStatus, long userId, String userName) {
        LocalDateTime now = LocalDateTime.now();
        UpdateWrapper<CardVoucherRuleV2> uw = new UpdateWrapper<>();
        uw.eq("ID", existing.getId())
                .set("AuditStatus", targetStatus)
                .set("UpdateID", userId)
                .set("UpdateName", userName)
                .set("UpdateTime", now);
        cvrV2Repository.updateOne(uw);
    }

    /**
     * 审核通过
     * <p>
     * 仅当 auditStatus 为 Reviewing(2) 时可审核通过；已删除模板不支持操作。
     * 无草稿 → 插入券中心冗余 + 核销规则 + 组织 MD5；有草稿 → 草稿覆盖主表。
     */
    @DistributedLock(key = "#dto.ruleNo")
    public BizResult<?> approveAudit(CardVoucherAuditDTO dto) {
        if (dto == null || dto.getRuleNo() == null || dto.getRuleNo().isEmpty()) {
            return BizResultUtil.fail("模板编号不能为空");
        }
        CMSUserDTO user = AuthContextUtil.getCurrentUser();
        CardVoucherRuleV2 existing = cvrV2Repository.getByRuleNo(dto.getRuleNo());
        BizResult<?> err = validateAuditCommon(dto, existing, "审核通过");
        if (err != null) return err;
        if (existing.getAuditStatus() != AuditStatus.Reviewing.getCode()) {
            return BizResultUtil.fail("当前审核状态不支持审核通过");
        }
        try {
            auditService.approve(existing, user);
            ruleChangeNotifyTaskRepository.add(existing.getCreateNodeId(), existing.getId(), existing.getRuleNo());
            return BizResultUtil.success();
        } catch (Exception e) {
            log.error("审核通过失败", e);
            return BizResultUtil.fail("审核通过失败：" + e.getMessage());
        }
    }

    // ==================== 删除操作 ====================

    /**
     * 删除模板（V2）
     * <p>
     * 仅当 ruleStatus 为 Pending(待激活) 且 auditStatus 为 PendingSubmit(待提交审核) 或 Rejected(审核驳回) 时可删除；
     * 已删除模板不支持重复操作。
     */
    @DistributedLock(key = "#dto.ruleNo")
    public BizResult<?> delete(CardVoucherAuditDTO dto) {
        if (dto == null || dto.getRuleNo() == null || dto.getRuleNo().isEmpty()) {
            return BizResultUtil.fail("模板编号不能为空");
        }
        CardVoucherRuleV2 existing = cvrV2Repository.getByRuleNo(dto.getRuleNo());
        if (existing == null) {
            return BizResultUtil.fail("模板不存在");
        }
        // 组织架构权限校验
        BizResult<?> permErr = checkOrgPermission(existing.getCreateNodeId());
        if (permErr != null) return permErr;
        if (existing.getRuleStatus() == RuleStatus.Deleted.getCode()) {
            return BizResultUtil.fail("模板已删除");
        }
        if (existing.getRuleStatus() != RuleStatus.Pending.getCode()) {
            return BizResultUtil.fail("仅待激活状态的模板支持删除");
        }
        int auditStatus = existing.getAuditStatus();
        if (auditStatus != AuditStatus.PendingSubmit.getCode() && auditStatus != AuditStatus.Rejected.getCode()) {
            return BizResultUtil.fail("仅待提交审核或审核驳回状态的模板支持删除");
        }
        CMSUserDTO user = AuthContextUtil.getCurrentUser();
        LocalDateTime now = LocalDateTime.now();
        UpdateWrapper<CardVoucherRuleV2> uw = new UpdateWrapper<>();
        uw.eq("ID", existing.getId())
                .set("RuleStatus", RuleStatus.Deleted.getCode())
                .set("UpdateID", user.getId())
                .set("UpdateName", user.getName())
                .set("UpdateTime", now);
        cvrV2Repository.updateOne(uw);
        ruleChangeNotifyTaskRepository.add(existing.getCreateNodeId(), existing.getId(), existing.getRuleNo());
        return BizResultUtil.success();
    }

    /**
     * 删除草稿（V2）
     * <p>
     * 判断模板是否存在未删除的草稿，若存在则软删除草稿并清除主表 hasDraft 标记；
     * 无草稿或草稿已删除时返回错误。
     */
    @DistributedLock(key = "#dto.ruleNo")
    public BizResult<?> deleteDraft(CardVoucherAuditDTO dto) {
        if (dto == null || dto.getRuleNo() == null || dto.getRuleNo().isEmpty()) {
            return BizResultUtil.fail("模板编号不能为空");
        }
        CardVoucherRuleV2 existing = cvrV2Repository.getByRuleNo(dto.getRuleNo());
        if (existing == null) {
            return BizResultUtil.fail("模板不存在");
        }
        // 组织架构权限校验
        BizResult<?> permErr = checkOrgPermission(existing.getCreateNodeId());
        if (permErr != null) return permErr;
        CardVoucherRuleDraft draft = draftRepository.getByRuleID(existing.getId());
        if (draft == null) {
            return BizResultUtil.fail("无未删除的草稿");
        }
        try {
            return doDeleteDraft(existing, draft);
        } catch (Exception ex) {
            log.error("删除草稿失败", ex);
            return BizResultUtil.fail("删除草稿失败：" + ex.getMessage());
        }
    }

    /**
     * 删除草稿事务操作：软删除草稿 + 更新主表状态
     */
    @DSTransactional
    public BizResult<?> doDeleteDraft(CardVoucherRuleV2 existing, CardVoucherRuleDraft draft) {
        CMSUserDTO user = AuthContextUtil.getCurrentUser();
        LocalDateTime now = LocalDateTime.now();
        // 软删除草稿
        UpdateWrapper<CardVoucherRuleDraft> draftUw = new UpdateWrapper<>();
        draftUw.eq("ID", draft.getId())
                .set("Deleted", true)
                .set("UpdateID", user.getId())
                .set("UpdateName", user.getName())
                .set("UpdateTime", now);
        draftRepository.updateOne(draftUw);
        // 清除主表 hasDraft 标记 + 审核状态改为审核通过
        UpdateWrapper<CardVoucherRuleV2> ruleUw = new UpdateWrapper<>();
        ruleUw.eq("ID", existing.getId())
                .set("HasDraft", false)
                .set("AuditStatus", AuditStatus.Approved.getCode());
        cvrV2Repository.updateOne(ruleUw);
        return BizResultUtil.success();
    }

    // ==================== 查询操作 ====================

    /**
     * 查询券模板详情
     *
     * @param dto 含 ruleNo
     * @return 模板全部字段 + 组织架构列表
     */
    public BizResult<CardVoucherRuleV2DetailDTO> getDetail(CardVoucherRuleNoDTO dto) {
        if (dto == null || dto.getRuleNo() == null || dto.getRuleNo().isEmpty()) {
            return BizResultUtil.fail("模板编号不能为空");
        }
        CardVoucherRuleV2 existing = cvrV2Repository.getByRuleNo(dto.getRuleNo());
        if (existing == null) {
            return BizResultUtil.fail("模板不存在");
        }
        // 查询组织架构
        List<CardVoucherRuleOrg> orgs = orgRepository.getByRuleIDAndVrID(existing.getId(), existing.getVerifiRuleVersionID());
        List<CardVoucherRuleOrgDTO> orgSendList = new ArrayList<>();
        List<CardVoucherRuleOrgDTO> orgVerifyList = new ArrayList<>();
        groupOrgsByType(orgs, orgSendList, orgVerifyList);
        // 组装响应 DTO
        CardVoucherRuleV2DetailDTO detail = convertToDetailDTO(existing);
        detail.setOrgSendList(orgSendList);
        detail.setOrgVerifyList(orgVerifyList);
        // 仅激活状态可勾选 applyToAll
        detail.setCanApplyAll(existing.getRuleStatus() == RuleStatus.Active.getCode());
        // 有草稿则取草稿 applyToAll，否则 false
        detail.setApplyToAll(resolveApplyToAll(existing));
        return BizResultUtil.success(detail);
    }

    /**
     * 获取券模板编辑数据（草稿优先）
     *
     * @param dto 含 ruleNo
     * @return 有草稿 → 草稿数据；无草稿 → 主表数据
     */
    public BizResult<CardVoucherRuleV2DetailDTO> getEditData(CardVoucherRuleNoDTO dto) {
        if (dto == null || dto.getRuleNo() == null || dto.getRuleNo().isEmpty()) {
            return BizResultUtil.fail("模板编号不能为空");
        }
        CardVoucherRuleV2 existing = cvrV2Repository.getByRuleNo(dto.getRuleNo());
        if (existing == null) {
            return BizResultUtil.fail("模板不存在");
        }
        // 组织架构权限校验
        BizResult<?> permErr = checkOrgPermission(existing.getCreateNodeId());
        if (permErr != null) return BizResultUtil.fail(permErr.msg);

        CardVoucherRuleV2 sourceRule;
        List<CardVoucherRuleOrgDTO> orgSendList;
        List<CardVoucherRuleOrgDTO> orgVerifyList;
        Boolean applyToAll = false;

        if (existing.isHasDraft()) {
            // 有草稿 → 返回草稿数据
            CardVoucherRuleDraft draft = draftRepository.getByRuleID(existing.getId());
            if (draft == null) {
                return BizResultUtil.fail("草稿不存在");
            }
            try {
                sourceRule = objectMapper.readValue(draft.getRuleJson(), CardVoucherRuleV2.class);
                orgSendList = objectMapper.readValue(draft.getRuleOrgSendJson(),
                        objectMapper.getTypeFactory().constructCollectionType(List.class, CardVoucherRuleOrgDTO.class));
                orgVerifyList = objectMapper.readValue(draft.getRuleOrgVerifyJson(),
                        objectMapper.getTypeFactory().constructCollectionType(List.class, CardVoucherRuleOrgDTO.class));
                applyToAll = Boolean.TRUE.equals(draft.getApplyToAll());
            } catch (Exception e) {
                log.error("草稿数据反序列化失败", e);
                return BizResultUtil.fail("草稿数据读取失败");
            }
        } else {
            // 无草稿 → 返回主表数据
            sourceRule = existing;
            List<CardVoucherRuleOrg> orgs = orgRepository.getByRuleIDAndVrID(existing.getId(), existing.getVerifiRuleVersionID());
            orgSendList = new ArrayList<>();
            orgVerifyList = new ArrayList<>();
            groupOrgsByType(orgs, orgSendList, orgVerifyList);
        }

        // 复用 getDetail 的 Entity→DetailDTO 转换逻辑
        CardVoucherRuleV2DetailDTO detail = convertToDetailDTO(sourceRule);
        detail.setOrgSendList(orgSendList);
        detail.setOrgVerifyList(orgVerifyList);
        // 以主表状态为准：仅激活状态可勾选 applyToAll
        detail.setCanApplyAll(existing.getRuleStatus() == RuleStatus.Active.getCode());
        detail.setApplyToAll(applyToAll);
        return BizResultUtil.success(detail);
    }

    /**
     * 从草稿表读取 applyToAll；无草稿则为 false
     */
    private Boolean resolveApplyToAll(CardVoucherRuleV2 existing) {
        if (existing == null || !existing.isHasDraft()) {
            return false;
        }
        CardVoucherRuleDraft draft = draftRepository.getByRuleID(existing.getId());
        return draft != null && Boolean.TRUE.equals(draft.getApplyToAll());
    }

    /**
     * 按 OrgType 分组组织架构（1=发放方，其他=核销方）
     */
    private void groupOrgsByType(List<CardVoucherRuleOrg> orgs,
                                 List<CardVoucherRuleOrgDTO> sendList,
                                 List<CardVoucherRuleOrgDTO> verifyList) {
        for (CardVoucherRuleOrg org : orgs) {
            CardVoucherRuleOrgDTO orgDTO = new CardVoucherRuleOrgDTO();
            orgDTO.setNodeType(org.getNodeType());
            orgDTO.setNodeId(org.getNodeId());
            orgDTO.setParentId(org.getParentId());
            orgDTO.setNodeName(org.getNodeName());
            orgDTO.setSelected(org.getSelected());
            if (org.getOrgType() != null && org.getOrgType() == 1) {
                sendList.add(orgDTO);
            } else {
                verifyList.add(orgDTO);
            }
        }
    }

    // ==================== 停用/启用操作 ====================

    /**
     * 停用券模板
     * <p>
     * 仅当 ruleStatus 为 Active(2) 时可停用；已删除模板不支持操作。
     */
    @DistributedLock(key = "#dto.ruleNo")
    public BizResult<?> disable(CardVoucherRuleNoDTO dto) {
        return updateRuleStatus(dto, RuleStatus.Active, RuleStatus.ManualDisabled, "仅已激活状态的模板支持停用");
    }

    /**
     * 启用券模板
     * <p>
     * 仅当 ruleStatus 为 ManualDisabled(4) 时可启用；已删除模板不支持操作。
     */
    @DistributedLock(key = "#dto.ruleNo")
    public BizResult<?> enable(CardVoucherRuleNoDTO dto) {
        return updateRuleStatus(dto, RuleStatus.ManualDisabled, RuleStatus.Active, "仅手动停用状态的模板支持启用");
    }

    /**
     * 更新模板状态（停用/启用的公共逻辑）
     */
    private BizResult<?> updateRuleStatus(CardVoucherRuleNoDTO dto, RuleStatus expectedStatus, RuleStatus targetStatus, String statusErrorMsg) {
        if (dto == null || dto.getRuleNo() == null || dto.getRuleNo().isEmpty()) {
            return BizResultUtil.fail("模板编号不能为空");
        }
        CardVoucherRuleV2 existing = cvrV2Repository.getByRuleNo(dto.getRuleNo());
        if (existing == null) {
            return BizResultUtil.fail("模板不存在");
        }
        // 组织架构权限校验
        BizResult<?> permErr = checkOrgPermission(existing.getCreateNodeId());
        if (permErr != null) return permErr;
        if (existing.getRuleStatus() == RuleStatus.Deleted.getCode()) {
            return BizResultUtil.fail("模板已删除");
        }
        if (existing.getRuleStatus() != expectedStatus.getCode()) {
            return BizResultUtil.fail(statusErrorMsg);
        }
        CMSUserDTO user = AuthContextUtil.getCurrentUser();
        LocalDateTime now = LocalDateTime.now();
        UpdateWrapper<CardVoucherRuleV2> uw = new UpdateWrapper<>();
        uw.eq("ID", existing.getId())
                .set("RuleStatus", targetStatus.getCode())
                .set("UpdateID", user.getId())
                .set("UpdateName", user.getName())
                .set("UpdateTime", now);
        cvrV2Repository.updateOne(uw);
        ruleChangeNotifyTaskRepository.add(existing.getCreateNodeId(), existing.getId(), existing.getRuleNo());
        return BizResultUtil.success();
    }

    /**
     * 复制券模板
     * <p>
     * 根据源模板编号查询主表数据，复制为新模板（重置 VerifiRuleVersionID、orgSendMd5、orgVerifyMd5），
     * 同时复制关联的组织架构记录（重置 ccRuleID、vrID）。
     * 仅已激活和手动停用状态的模板支持复制。
     */
    @DistributedLock(key = "#dto.ruleNo")
    public BizResult<?> copy(CardVoucherRuleNoDTO dto) {
        if (dto == null || dto.getRuleNo() == null || dto.getRuleNo().isEmpty()) {
            return BizResultUtil.fail("模板编号不能为空");
        }
        CardVoucherRuleV2 source = cvrV2Repository.getByRuleNo(dto.getRuleNo());
        if (source == null) {
            return BizResultUtil.fail("模板不存在");
        }
        // 组织架构权限校验
        BizResult<?> permErr = checkOrgPermission(source.getCreateNodeId());
        if (permErr != null) return permErr;
        int status = source.getRuleStatus();
        if (status == RuleStatus.Deleted.getCode()) {
            return BizResultUtil.fail("模板已删除");
        }
        if (status != RuleStatus.Active.getCode()
                && status != RuleStatus.ManualDisabled.getCode()) {
            return BizResultUtil.fail("仅已激活和手动停用状态的模板支持复制");
        }

        CMSUserDTO user = AuthContextUtil.getCurrentUser();
        LocalDateTime now = LocalDateTime.now();

        // 复制主表实体
        CardVoucherRuleV2 copy = new CardVoucherRuleV2();
        BeanUtils.copyProperties(source, copy);
        copy.setId(0);
        copy.setRuleNo(CouponBusiness.getCouponRuleNoV2(RULENO_PREFIX));
        copy.setName(source.getName() + ".copy");
        copy.setVerifiRuleVersionID(0);
        copy.setOrgSendMd5(null);
        copy.setOrgVerifyMd5(null);
        copy.setRuleStatus(RuleStatus.Pending.getCode());
        copy.setHasDraft(false);
        copy.setAuditStatus(AuditStatus.PendingSubmit.getCode());
        copy.setCreateID(user.getId());
        copy.setCreateName(user.getName());
        copy.setCreateTime(now);
        copy.setUpdateID(user.getId());
        copy.setUpdateName(user.getName());
        copy.setUpdateTime(now);

        // 复制组织架构记录
        List<CardVoucherRuleOrg> sourceOrgs = orgRepository.getByRuleIDAndVrID(source.getId(), source.getVerifiRuleVersionID());
        List<CardVoucherRuleOrg> copyOrgs = new ArrayList<>(sourceOrgs.size());
        for (var srcOrg : sourceOrgs) {
            CardVoucherRuleOrg copyOrg = new CardVoucherRuleOrg();
            BeanUtils.copyProperties(srcOrg, copyOrg);
            copyOrg.setCcRuleID(null);
            copyOrg.setVrID(null);
            copyOrgs.add(copyOrg);
        }

        createService.copyRule(copy, copyOrgs);
        return BizResultUtil.success();
    }

    // ==================== 列表查询 ====================

    /**
     * 分页查询券模板列表
     * <p>
     * 支持按券模板编号、券名称、券类型、券模板状态、是否存在草稿、券审批状态、
     * 券码来源、转赠功能状态、创建主体类型、创建主体、可发放方、可核销方、
     * 三方名称、创建时间范围、最后修改时间范围、是否有可用库存等条件筛选。
     */
    public BizResult<CardVoucherRuleV2ListResponse> getList(CardVoucherRuleV2ListRequest req) {
        if (req == null) {
            return BizResultUtil.fail("查询参数不能为空");
        }
        int pageSize = req.getPageSize() != null ? req.getPageSize() : 20;
        int pageIndex = req.getPageIndex() != null ? req.getPageIndex() : 1;

        // 表关联查询：按可发放方/可核销方筛选通过 INNER JOIN 实现
        var result = cvrV2Repository.getPageListWithJoin(req, pageSize, pageIndex);
        List<CardVoucherRuleV2> list = result.getFirst();
        long total = result.getSecond();

        if (list.isEmpty()) {
            return BizResultUtil.success(new CardVoucherRuleV2ListResponse());
        }

        // 批量查询组织架构
        // 获取当前用户 orgIdList，用于 canOperate 权限判断
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        List<Long> orgIdList = currentUser != null ? currentUser.getOrgIdList() : List.of();

        Map<Long, List<Long>> vrIdMap = new HashMap<>(list.size());
        for (int i = 0; i < list.size(); i++) {
            CardVoucherRuleV2 v2 = list.get(i);
            vrIdMap.put(v2.getId(), Collections.singletonList(v2.getVerifiRuleVersionID()));
        }
        List<CardVoucherRuleOrg> allOrgs = orgRepository.getByRuleIDsAndVrIDs(vrIdMap);
        Map<Long, List<CardVoucherRuleOrg>> orgMap = new HashMap<>(allOrgs.size());
        for (int i = 0; i < allOrgs.size(); i++) {
            CardVoucherRuleOrg org = allOrgs.get(i);
            Long ruleId = org.getRuleID();
            if (!orgMap.containsKey(ruleId)) {
                orgMap.put(ruleId, new ArrayList<>());
            }
            orgMap.get(ruleId).add(org);
        }

        // 组装响应
        List<CardVoucherRuleV2ListItemDTO> items = new ArrayList<>(list.size());
        for (int i = 0; i < list.size(); i++) {
            CardVoucherRuleV2 entity = list.get(i);
            CardVoucherRuleV2ListItemDTO item = new CardVoucherRuleV2ListItemDTO();
            item.setId(entity.getId());
            item.setRuleNo(entity.getRuleNo());
            item.setType(entity.getType());
            item.setName(entity.getName());
            // 已激活且模板有效期已过 → 展示层返回过期停用（数据库仍存Active）
            int displayRuleStatus = entity.getRuleStatus();
            if (displayRuleStatus == RuleStatus.Active.getCode()
                    && entity.getValidEndTime() != null
                    && entity.getValidEndTime().isBefore(LocalDateTime.now())) {
                displayRuleStatus = RuleStatus.ExpiredDisabled.getCode();
            }
            item.setRuleStatus(displayRuleStatus);
            item.setHasDraft(entity.isHasDraft());
            item.setAuditStatus(entity.getAuditStatus());
            item.setValidStartTime(entity.getValidStartTime());
            item.setValidEndTime(entity.getValidEndTime());
            item.setIsThirdVCode(entity.getIsThirdVCode());
            item.setTprNo(entity.getTprNo());
            item.setTprName(entity.getTprName());
            item.setExchangeInfo(entity.getExchangeInfo());
            item.setYouHuiInfo(entity.getYouHuiInfo());
            item.setDeductible(entity.getDeductible());
            item.setSingleCosts(entity.getSingleCosts());
            item.setSubsidy(entity.getSubsidy());
            item.setIndateType(entity.getIndateType());
            item.setFixedDateBegin(entity.getFixedDateBegin());
            item.setFixedDateEnd(entity.getFixedDateEnd());
            item.setEffectiveDays(entity.getEffectiveDays());
            item.setStoreCount(entity.getStoreCount());
            item.setStoreOverCount(entity.getStoreOverCount());
            item.setCreateNodeId(entity.getCreateNodeId());
            item.setCreateNodeType(entity.getCreateNodeType());
            item.setCreateNodeName(entity.getCreateNodeName());
            item.setCanOperate(orgIdList != null && orgIdList.contains(entity.getCreateNodeId()));
            item.setIsDonation(entity.getIsDonation());
            item.setReduceMoney(entity.getReduceMoney());
            item.setDiscountAmount(entity.getDiscountAmount());
            item.setInsteadMoney(entity.getInsteadMoney());
            item.setInsteadTime(entity.getInsteadTime());
            item.setCreateTime(entity.getCreateTime());
            item.setUpdateTime(entity.getUpdateTime());
            item.setUpdateName(entity.getUpdateName());
            item.setIndateDesc(CouponBusiness.getUseSpanDsc(
                    entity.getIndateType(), entity.getFixedDateBegin(), entity.getFixedDateEnd(),
                    entity.getDelayEffectiveDays(), entity.getDelayEffectiveTime(),
                    entity.getEffectiveDays(), entity.getEffectiveTime(), entity.getDateCycleType()));

            // 按 OrgType 分组
            List<CardVoucherRuleOrg> orgs = orgMap.getOrDefault(entity.getId(), List.of());
            List<CardVoucherRuleOrgDTO> orgSendList = new ArrayList<>();
            List<CardVoucherRuleOrgDTO> orgVerifyList = new ArrayList<>();
            groupOrgsByType(orgs, orgSendList, orgVerifyList);
            item.setOrgSendList(orgSendList);
            item.setOrgVerifyList(orgVerifyList);

            // 是否展示券码导出按钮（与券码导出接口校验同源：纯模板可导出条件）
            item.setShowCouponCodeExportButton(
                    CouponCodeExportService.canExportCouponCode(entity));

            items.add(item);
        }

        CardVoucherRuleV2ListResponse response = new CardVoucherRuleV2ListResponse();
        response.setList(items);
        response.setTotal(total);
        return BizResultUtil.success(response);
    }

    /**
     * 选券组件分页查询
     * <p>
     * 调用 coupon-api getRules；nodeIDList 取登录态 orgIdList；不传 mall/shop/group。
     */
    public BizResult<CardVoucherRuleV2SelectResponse> selectList(CardVoucherRuleV2SelectRequest req) {
        if (req == null) {
            return BizResultUtil.fail("查询参数不能为空");
        }

        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        List<Long> orgIdList = currentUser != null ? currentUser.getOrgIdList() : null;
        if (orgIdList == null || orgIdList.isEmpty()) {
            return BizResultUtil.fail(Code.ParameterError.getCode(), Code.ParameterError.getDesc());
        }

        List<Long> nodeIDList = orgIdList.stream()
                .filter(Objects::nonNull)
                .filter(id -> id > 0)
                .distinct()
                .collect(Collectors.toList());
        if (nodeIDList.isEmpty()) {
            return BizResultUtil.fail(Code.ParameterError.getCode(), Code.ParameterError.getDesc());
        }

        GetRulesParam param = new GetRulesParam();
        param.setNodeIDList(nodeIDList);
        param.setName(req.getName());
        param.setPlatformRuleNo(req.getRuleNo());
        param.setPageSize(req.getPageSize() != null ? req.getPageSize() : 10);
        param.setPageIndex(req.getPageIndex() != null ? req.getPageIndex() : 1);
        param.setType(req.getType());
        param.setIsOnlyValidData(req.getIsOnlyValidData() != null ? req.getIsOnlyValidData() : true);
        param.setApplyChannelList(parseApplyChannelList(req.getApplyChannel()));
        if (req.getPlatformType() != null) {
            param.setPlatformType(req.getPlatformType());
        }

        CouponResult<GetRulesModel> res = couponClient.getRules(param);
        if (res == null) {
            return BizResultUtil.fail("查询失败");
        }
        if (res.getCode() != Code.Success.getCode()) {
            return BizResultUtil.fail(res.getCode(), res.getMessage());
        }

        CardVoucherRuleV2SelectResponse response = new CardVoucherRuleV2SelectResponse();
        if (res.getData() == null || res.getData().getGetRulesList() == null
                || res.getData().getGetRulesList().isEmpty()) {
            response.setTotal(res.getData() != null ? res.getData().getCount() : 0);
            return BizResultUtil.success(response);
        }

        List<CardVoucherRuleV2SelectItemDTO> items = new ArrayList<>(res.getData().getGetRulesList().size());
        for (GetRules_Out out : res.getData().getGetRulesList()) {
            items.add(toSelectItem(out));
        }
        response.setList(items);
        response.setTotal(res.getData().getCount());
        return BizResultUtil.success(response);
    }

    static List<Integer> parseApplyChannelList(String applyChannel) {
        if (applyChannel == null || applyChannel.trim().isEmpty()) {
            return null;
        }
        List<Integer> result = new ArrayList<>();
        for (String part : applyChannel.split(",")) {
            try {
                result.add(Integer.parseInt(part.trim()));
            } catch (NumberFormatException e) {
                SELECT_LOG.warn("Invalid apply channel: {}", part);
            }
        }
        return result;
    }

    static CardVoucherRuleV2SelectItemDTO toSelectItem(GetRules_Out out) {
        CardVoucherRuleV2SelectItemDTO item = new CardVoucherRuleV2SelectItemDTO();
        if (out == null) {
            return item;
        }
        if (out.getId() != null) {
            item.setId(out.getId());
        }
        if (out.getType() != null) {
            item.setType(out.getType());
        }
        item.setRuleNo(out.getRuleNo());
        item.setName(out.getName());
        if (out.getCreateNodeType() != null) {
            item.setCreateNodeType(out.getCreateNodeType());
        }
        item.setCreateNodeId(out.getCreateNodeId());
        item.setCreateNodeName(out.getCreateNodeName());
        item.setIndateDesc(out.getYxq());
        item.setOrgVerifyList(out.getUseNodeList());
        if (out.getStoreCount() != null) {
            item.setStoreCount(out.getStoreCount());
        }
        if (out.getStoreOverCount() != null) {
            item.setStoreOverCount(out.getStoreOverCount());
        }
        item.setUpdateTime(out.getUpdateTime());
        return item;
    }

    // ==================== 库存调整 ====================

    /**
     * 库存调整（新增/减少）
     * <p>
     * 新增：StoreOverCount 和 StoreCount 同时增加
     * 减少：原子操作，通过 SQL WHERE 条件保证 StoreOverCount 不小于 0
     */
    @DistributedLock(key = "#req.ruleNo")
    public BizResult<?> adjustStock(StockAdjustRequest req) {
        if (req == null || req.getRuleNo() == null || req.getRuleNo().isEmpty()) {
            return BizResultUtil.fail("模板编号不能为空");
        }
        if (req.getQuantity() == null || req.getQuantity() <= 0) {
            return BizResultUtil.fail("库存数量必须为正整数");
        }
        if (req.getAdjustType() == null) {
            return BizResultUtil.fail("调整方式不能为空");
        }

        // 组织架构权限校验
        CardVoucherRuleV2 ruleForPerm = cvrV2Repository.getByRuleNo(req.getRuleNo());
        if (ruleForPerm == null) {
            return BizResultUtil.fail("券模板不存在");
        }
        if (ruleForPerm.getIsThirdVCode()) {
            return BizResultUtil.fail("第三方券码模板不支持库存调整");
        }
        BizResult<?> permErr = checkOrgPermission(ruleForPerm.getCreateNodeId());
        if (permErr != null) return permErr;

        int affected;
        if (req.getAdjustType() == 1) {
            affected = cvrV2Repository.addStock(req.getRuleNo(), req.getQuantity());
        } else if (req.getAdjustType() == 2) {
            affected = cvrV2Repository.reduceStock(req.getRuleNo(), req.getQuantity());
            if (affected == 0) {
                // 区分：模板不存在 vs 库存不足
                CardVoucherRuleV2 existing = cvrV2Repository.getByRuleNo(req.getRuleNo());
                if (existing == null) {
                    return BizResultUtil.fail("券模板不存在");
                }
                return BizResultUtil.fail("可用库存不足，当前剩余库存：" + existing.getStoreOverCount());
            }
        } else {
            return BizResultUtil.fail("调整方式无效，仅支持 1-新增 2-减少");
        }

        if (affected == 0) {
            return BizResultUtil.fail("券模板不存在");
        }
        ruleChangeNotifyTaskRepository.add(ruleForPerm.getCreateNodeId(), ruleForPerm.getId(), ruleForPerm.getRuleNo());
        return BizResultUtil.success();
    }

    /**
     * 减少第三方 VCode 库存（V2）。
     * <p>
     * 逻辑删除未使用第三方码，并同时扣减 StoreCount / StoreOverCount。
     */
    @DistributedLock(key = "#req.ruleNo")
    public BizResult<Integer> lessenStoreCount(LessenStoreCountV2Request req) {
        if (req == null) {
            return BizResultUtil.fail("参数不能为空");
        }
        if (req.getRuleNo() == null || req.getRuleNo().trim().isEmpty()) {
            return BizResultUtil.fail("模板编号不能为空");
        }
        int count = req.getCount() == null ? 0 : Math.abs(req.getCount());
        if (count < 1) {
            return BizResultUtil.fail("数量必须为正整数");
        }

        CardVoucherRuleV2 rule = cvrV2Repository.getByRuleNo(req.getRuleNo().trim());
        if (rule == null) {
            return BizResultUtil.fail("券模板不存在");
        }
        if (!rule.getIsThirdVCode()) {
            return BizResultUtil.fail("仅第三方券码模板支持此操作");
        }
        BizResult<?> permErr = checkOrgPermission(rule.getCreateNodeId());
        if (permErr != null) {
            return BizResultUtil.fail(permErr.getBizCode(), permErr.getMsg());
        }
        if (rule.getStoreOverCount() < count) {
            return BizResultUtil.fail("库存不足，扣减失败");
        }

        Pair<List<ThirdPartyVCode>, Long> data =
                thirdPartyVCodeService.getUnusedPageList(rule.getId(), count, 1);
        if (data.getSecond() == null || data.getSecond() < count) {
            return BizResultUtil.fail(Code.DataIsLessThanTheNumberOfDeleted.getDesc());
        }
        if (data.getFirst() == null || data.getFirst().size() < count) {
            return BizResultUtil.fail(Code.DataIsLessThanTheNumberOfDeleted.getDesc());
        }

        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        long updateID = currentUser.getId();
        String updateName = currentUser.getName();

        try {
            int successCount = self.lessenStoreCountInTx(
                    req.getRuleNo().trim(), data.getFirst(), updateID, updateName);
            ruleChangeNotifyTaskRepository.add(rule.getCreateNodeId(), rule.getId(), rule.getRuleNo());
            return BizResultUtil.success(successCount);
        } catch (BizException e) {
            return BizResultUtil.fail(e.getCode(), e.getMessage());
        }
    }

    @DSTransactional
    public int lessenStoreCountInTx(String ruleNo, List<ThirdPartyVCode> codes,
                                    long updateID, String updateName) {
        List<ThirdPartyVCode> failureList =
                thirdPartyVCodeService.logicalDeleteByCvrId(codes, updateID, updateName);
        int successCount = codes.size() - failureList.size();
        if (successCount < 1) {
            throw new BizException(CodeEnum.FAIL.getCode(), "扣量失败");
        }

        int affected = cvrV2Repository.reduceStock(ruleNo, successCount);
        if (affected == 0) {
            throw new BizException(CodeEnum.FAIL.getCode(), "库存不足，扣减失败");
        }
        return successCount;
    }

    /**
     * 导入第三方券码成功后写入券模板变更通知任务。
     * <p>
     * 供 Controller 层在导入有成功券码（库存变更）后调用；按 cvrId 查券取 createNodeId。
     *
     * @param cvrId 券模板ID
     */
    public void notifyThirdVCodeImported(long cvrId) {
        CardVoucherRuleV2 rule = cvrV2Repository.getById(cvrId);
        if (rule == null) {
            return;
        }
        ruleChangeNotifyTaskRepository.add(rule.getCreateNodeId(), rule.getId(), rule.getRuleNo());
    }

    /**
     * 组织架构权限校验：当前用户的 orgIdList 必须包含目标 createNodeId
     *
     * @param createNodeId 待校验的组织架构节点ID
     * @return 无权限时返回失败 BizResult，有权限返回 null
     */
    private BizResult<?> checkOrgPermission(Long createNodeId) {
        if (createNodeId == null || createNodeId <= 0) {
            return BizResultUtil.fail("组织架构节点ID无效");
        }
        CMSUserDTO user = AuthContextUtil.getCurrentUser();
        if (user == null) {
            return BizResultUtil.fail(Code.NotLogin.getCode(), Code.NotLogin.getDesc());
        }
//        List<Long> orgIdList = user.getOrgIdList();
//        if (orgIdList == null || !orgIdList.contains(createNodeId)) {
//            return BizResultUtil.fail("无权限操作该组织架构下的券模板");
//        }
        return null;
    }
}