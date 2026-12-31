package com.jd.mallcoo.cardvoucher.mp.service.basic;

import com.baomidou.dynamic.datasource.annotation.DSTransactional;
import com.fasterxml.jackson.core.type.TypeReference;
import com.fasterxml.jackson.databind.ObjectMapper;
import com.jd.mallcoo.cardvoucher.entity.couponcenter.CouponRule;
import com.jd.mallcoo.cardvoucher.entity.couponcenter.VerificationRule;
import com.jd.mallcoo.cardvoucher.entity.rule.CardVoucherRuleDraft;
import com.jd.mallcoo.cardvoucher.entity.rule.CardVoucherRuleOrg;
import com.jd.mallcoo.cardvoucher.entity.rule.CardVoucherRuleV2;
import com.jd.mallcoo.cardvoucher.enums.Basic.CreateLevelType;
import com.jd.mallcoo.cardvoucher.enums.Basic.OrgType;
import com.jd.mallcoo.cardvoucher.enums.Log.LogType;
import com.jd.mallcoo.cardvoucher.mp.repository.couponcenter.CouponRuleRepository;
import com.jd.mallcoo.cardvoucher.mp.repository.couponcenter.VerificationRuleRepository;
import com.jd.mallcoo.cardvoucher.mp.repository.rule.CardVoucherRuleDraftRepository;
import com.jd.mallcoo.cardvoucher.mp.repository.rule.CardVoucherRuleOrgRepository;
import com.jd.mallcoo.cardvoucher.mp.repository.rule.CardVoucherRuleV2Repository;
import com.jd.mallcoo.cardvoucher.mp.service.log.oplog.OpLog;
import com.jd.mallcoo.cardvoucher.mp.service.log.oplog.OpLogContext;
import com.jd.mallcoo.cardvoucher.repository.util.CouponBusiness;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.nio.charset.StandardCharsets;
import java.security.MessageDigest;
import java.security.NoSuchAlgorithmException;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.Comparator;
import java.util.LinkedHashMap;
import java.util.List;
import java.util.Map;
import java.util.stream.Collectors;

/**
 * 券模板 V2 审核服务（独立 Service 确保 @Transactional 生效）
 * <p>
 * 负责审核通过时的复杂写操作：券中心冗余、核销规则版本、组织架构 MD5、草稿覆盖。
 */
@Slf4j
@Service
public class CardVoucherRuleV2AuditService {

    @Autowired
    private CardVoucherRuleV2Repository cvrV2Repository;
    @Autowired
    private CardVoucherRuleOrgRepository cvrOrgRepository;
    @Autowired
    private CardVoucherRuleDraftRepository draftRepository;
    @Autowired
    private CouponRuleRepository couponRuleRepository;
    @Autowired
    private VerificationRuleRepository verificationRuleRepository;

    @Autowired
    private ObjectMapper objectMapper;

    /**
     * 审核通过
     * <p>
     * 无草稿：插入 CouponRule + VerificationRule，计算 org MD5 并回写；
     * 发放方 Org.VrID=0，可核销方 Org.VrID=VerificationRule.id。
     * 有草稿：发放方/核销方各自按 MD5 处理；applyToAll 独立重写各版本核销方 org。
     */
    public void approve(CardVoucherRuleV2 existing, CMSUserDTO user) {
        if (!existing.isHasDraft()) {
            approveWithoutDraft(existing, user);
        } else {
            approveWithDraft(existing, user);
        }
    }

    // ==================== 无草稿 ====================
    @DSTransactional
    @OpLog(table = "CardVoucherRule", type = LogType.ApprovalPass)
    public void approveWithoutDraft(CardVoucherRuleV2 existing, CMSUserDTO user) {
        // 1. 插入 CouponRule
        CouponRule ccRule = new CouponRule();
        ccRule.setId(existing.getId()); // CouponRule.id = CardVoucherRuleV2.id
        ccRule.setRuleNo(existing.getRuleNo());
        ccRule.setName(existing.getName());
        ccRule.setSubtitle(existing.getSubtitle());
        ccRule.setType(existing.getType());
        ccRule.setPlatformID(existing.getId());
        ccRule.setPlatformRuleNo(existing.getRuleNo());
        ccRule.setPlatformType(CouponBusiness.PLATFORMTYPE_VALUE);
        ccRule.setCreateLevelType(CreateLevelType.OneSelf.getCode());
        couponRuleRepository.add(ccRule);

        // 2. 插入 VerificationRule
        VerificationRule vr = new VerificationRule();
        vr.setPlatformID(existing.getId());
        vr.setPlatformType(CouponBusiness.PLATFORMTYPE_VALUE);
        verificationRuleRepository.insert(vr);

        // 3. 获取组织架构数据，按 OrgType 分组计算 MD5
        List<CardVoucherRuleOrg> allOrgs = cvrOrgRepository.getByRuleID(existing.getId());
        String sendMd5 = computeOrgMd5(filterByOrgType(allOrgs, OrgType.Send.getCode()));
        String verifyMd5 = computeOrgMd5(filterByOrgType(allOrgs, OrgType.Verify.getCode()));

        // 4. 更新主表：审核通过 + 激活 + 核销版本 + MD5
        LocalDateTime now = LocalDateTime.now();
        cvrV2Repository.updateOnApproveWithoutDraft(
                existing.getId(), vr.getId(), sendMd5, verifyMd5,
                user.getId(), user.getName(), now);

        // 5. 回写 org：发放方 VrID=0，可核销方 VrID=VerificationRule.id
        cvrOrgRepository.updateCcRuleAndVrId(
                existing.getId(), OrgType.Send.getCode(), ccRule.getId(), 0L);
        cvrOrgRepository.updateCcRuleAndVrId(
                existing.getId(), OrgType.Verify.getCode(), ccRule.getId(), vr.getId());
        OpLogContext.before(existing);
        OpLogContext.after("首次审批通过");
    }

    // ==================== 有草稿 ====================
    @DSTransactional
    @OpLog(table = "CardVoucherRule", type = LogType.ApprovalPass)
    public void approveWithDraft(CardVoucherRuleV2 existing, CMSUserDTO user) {
        OpLogContext.before(existing);
        CardVoucherRuleDraft draft = draftRepository.getByRuleID(existing.getId());

        // 1. 反序列化草稿数据
        CardVoucherRuleV2 draftRule = deserializeRule(draft.getRuleJson());
        List<CardVoucherRuleOrg> draftSendOrgs = deserializeOrgList(draft.getRuleOrgSendJson());
        List<CardVoucherRuleOrg> draftVerifyOrgs = deserializeOrgList(draft.getRuleOrgVerifyJson());

        // 2. 发放方 / 核销方各自 MD5 比对
        String draftSendMd5 = computeOrgMd5(draftSendOrgs);
        String draftVerifyMd5 = computeOrgMd5(draftVerifyOrgs);
        boolean sendChanged = !draftSendMd5.equals(existing.getOrgSendMd5());
        boolean verifyChanged = !draftVerifyMd5.equals(existing.getOrgVerifyMd5());
        boolean applyToAll = Boolean.TRUE.equals(draft.getApplyToAll());

        long oldVrID = existing.getVerifiRuleVersionID();
        long newVrID = oldVrID;
        LocalDateTime now = LocalDateTime.now();

        // 3. 发放方：MD5 不一致则先删后增（VrID=0）；一致不动；与 applyToAll 无关
        if (sendChanged) {
            cvrOrgRepository.deleteByRuleIDAndOrgType(existing.getId(), OrgType.Send.getCode());
            List<CardVoucherRuleOrg> newSendOrgs = new ArrayList<>();
            copyOrgList(newSendOrgs, draftSendOrgs, OrgType.Send.getCode(), existing.getId(), 0L, now);
            if (!newSendOrgs.isEmpty()) {
                cvrOrgRepository.insertBatch(newSendOrgs);
            }
        }

        // 4. 核销方
        if (applyToAll) {
            // applyToAll 独立判断：必要时新建 VR，再按该模板全部 VR 版本统一重写核销方 org
            if (verifyChanged) {
                VerificationRule vr = new VerificationRule();
                vr.setPlatformID(existing.getId());
                vr.setPlatformType(CouponBusiness.PLATFORMTYPE_VALUE);
                verificationRuleRepository.insert(vr);
                newVrID = vr.getId();
            }
            // 插入新 VR 后查全部版本（含 newVrID / oldVrID / 更早历史），统一先删后插
            List<VerificationRule> allVersions = verificationRuleRepository.getListByPlatform(
                    existing.getId(), CouponBusiness.PLATFORMTYPE_VALUE);
            List<CardVoucherRuleOrg> newVerifyOrgs = new ArrayList<>();
            if (allVersions != null) {
                for (VerificationRule version : allVersions) {
                    cvrOrgRepository.deleteByRuleIDAndVrIDAndOrgType(
                            existing.getId(), version.getId(), OrgType.Verify.getCode());
                    copyOrgList(newVerifyOrgs, draftVerifyOrgs, OrgType.Verify.getCode(),
                            existing.getId(), version.getId(), now);
                }
            }
            if (!newVerifyOrgs.isEmpty()) {
                cvrOrgRepository.insertBatch(newVerifyOrgs);
            }
        } else if (verifyChanged) {
            // 非 applyToAll：只处理当前版本，历史版本不动
            VerificationRule vr = new VerificationRule();
            vr.setPlatformID(existing.getId());
            vr.setPlatformType(CouponBusiness.PLATFORMTYPE_VALUE);
            verificationRuleRepository.insert(vr);
            newVrID = vr.getId();

            cvrOrgRepository.deleteByRuleIDAndVrIDAndOrgType(
                    existing.getId(), oldVrID, OrgType.Verify.getCode());
            List<CardVoucherRuleOrg> newVerifyOrgs = new ArrayList<>();
            copyOrgList(newVerifyOrgs, draftVerifyOrgs, OrgType.Verify.getCode(),
                    existing.getId(), newVrID, now);
            if (!newVerifyOrgs.isEmpty()) {
                cvrOrgRepository.insertBatch(newVerifyOrgs);
            }
        }

        // 5. 更新主表
        cvrV2Repository.updateOnApproveWithDraft(
                existing.getId(), draftRule, newVrID,
                draftSendMd5, draftVerifyMd5, user.getId(), user.getName(), now);
        // 6. 草稿标记删除
        draftRepository.markDeleted(draft.getId(), user.getId(), user.getName(), now);

        OpLogContext.after(draftRule);
    }

    // ==================== 工具方法 ====================

    /** 计算组织架构集合的 MD5（排除 id, orgType, ruleID, ccRuleID, vrID, createTime） */
    private String computeOrgMd5(List<CardVoucherRuleOrg> orgs) {
        if (orgs == null || orgs.isEmpty()) {
            return "";
        }
        // 按 nodeId 排序保证一致性，只取 nodeType/nodeId/nodeName/selected
        List<Map<String, Object>> sorted = orgs.stream()
                .sorted(Comparator.comparing(o -> o.getNodeId() == null ? 0L : o.getNodeId()))
                .map(o -> {
                    Map<String, Object> m = new LinkedHashMap<>();
                    m.put("nodeType", o.getNodeType());
                    m.put("nodeId", o.getNodeId());
                    m.put("ParentId", o.getParentId());
                    m.put("nodeName", o.getNodeName());
                    m.put("selected", o.getSelected());
                    return m;
                })
                .collect(Collectors.toList());
        try {
            return md5(objectMapper.writeValueAsString(sorted));
        } catch (Exception e) {
            log.error("计算 org MD5 失败", e);
            return "";
        }
    }

    /** 按 orgType 过滤 */
    private List<CardVoucherRuleOrg> filterByOrgType(List<CardVoucherRuleOrg> orgs, int orgType) {
        return orgs.stream().filter(o -> o.getOrgType() != null && o.getOrgType() == orgType).collect(Collectors.toList());
    }

    /** 复制 org 列表到新实体（ruleID 即 CardVoucherRuleV2.id，与 ccRuleID=CouponRule.id 值相同） */
    private void copyOrgList(List<CardVoucherRuleOrg> target, List<CardVoucherRuleOrg> source,
                              int orgType, long ruleID, long vrID, LocalDateTime now) {
        for (var org : source) {
            CardVoucherRuleOrg o = new CardVoucherRuleOrg();
            o.setOrgType(orgType);
            o.setNodeType(org.getNodeType());
            o.setNodeId(org.getNodeId());
            o.setParentId(org.getParentId() != null ? org.getParentId() : 0L);
            o.setNodeName(org.getNodeName());
            o.setRuleID(ruleID);
            o.setSelected(Boolean.TRUE.equals(org.getSelected()));
            o.setCcRuleID(ruleID); // CouponRule.id = ruleID，建表时设为相同值
            o.setVrID(vrID);
            o.setCreateTime(now);
            target.add(o);
        }
    }

    private CardVoucherRuleV2 deserializeRule(String json) {
        try {
            return objectMapper.readValue(json, CardVoucherRuleV2.class);
        } catch (Exception e) {
            throw new RuntimeException("草稿规则反序列化失败", e);
        }
    }

    private List<CardVoucherRuleOrg> deserializeOrgList(String json) {
        try {
            return objectMapper.readValue(json, new TypeReference<List<CardVoucherRuleOrg>>() {});
        } catch (Exception e) {
            throw new RuntimeException("草稿组织架构反序列化失败", e);
        }
    }

    private String md5(String input) {
        if (input == null) return null;
        try {
            MessageDigest md = MessageDigest.getInstance("MD5");
            byte[] hash = md.digest(input.getBytes(StandardCharsets.UTF_8));
            StringBuilder sb = new StringBuilder();
            for (byte b : hash) sb.append(String.format("%02x", b));
            return sb.toString();
        } catch (NoSuchAlgorithmException e) {
            throw new RuntimeException("MD5 algorithm not available", e);
        }
    }
}
