package com.jd.mallcoo.cardvoucher.mp.repository.rule;

import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.baomidou.mybatisplus.core.conditions.update.UpdateWrapper;
import com.jd.mallcoo.cardvoucher.entity.rule.CardVoucherRuleOrg;
import com.jd.mallcoo.cardvoucher.enums.Basic.OrgType;
import com.jd.mallcoo.cardvoucher.mp.repository.base.MPCardVoucherBaseRepository;
import com.jd.mallcoo.cardvoucher.mp.repository.mapper.CardVoucherRuleOrgMapper;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Repository;

import java.util.ArrayList;
import java.util.Collection;
import java.util.Collections;
import java.util.List;
import java.util.Map;
import java.util.stream.Collectors;

/**
 * 券模板组织架构 V2 仓储（MySQL / MyBatis-Plus）
 */
@Repository
public class CardVoucherRuleOrgRepository extends MPCardVoucherBaseRepository<CardVoucherRuleOrg, Long> {

    @Autowired
    private CardVoucherRuleOrgMapper cardVoucherRuleOrgMapper;


    /**
     * 按 ruleID 查询所有组织记录
     */
    public List<CardVoucherRuleOrg> getByRuleID(long ruleID) {
        QueryWrapper<CardVoucherRuleOrg> qw = new QueryWrapper<>();
        qw.eq("RuleID", ruleID);
        return getList(qw);
    }

    /**
     * 按 ruleID + vrID 查询：发放方仅按 RuleID，核销方按 RuleID+VrID
     */
    public List<CardVoucherRuleOrg> getByRuleIDAndVrID(long ruleID, long vrID) {
        return querySendAndVerifyOrgs(
                Collections.singletonList(ruleID),
                Collections.singletonMap(ruleID, Collections.singletonList(vrID)));
    }

    /**
     * 批量按 ruleID 列表查询组织记录
     */
    public List<CardVoucherRuleOrg> getByRuleIDs(List<Long> ruleIDs) {
        if (ruleIDs == null || ruleIDs.isEmpty()) return new ArrayList<>();
        QueryWrapper<CardVoucherRuleOrg> qw = new QueryWrapper<>();
        qw.in("RuleID", ruleIDs);
        return getList(qw);
    }

    /**
     * 批量按 ruleID → vrID(s) 查询：发放方仅按 RuleID，核销方按 RuleID+VrID 精确配对。
     * 同一 RuleID 可对应多个 VrID（传 Collection）。
     */
    public List<CardVoucherRuleOrg> getByRuleIDsAndVrIDs(Map<Long, ? extends Collection<Long>> ruleIdToVrIds) {
        if (ruleIdToVrIds == null || ruleIdToVrIds.isEmpty()) return new ArrayList<>();
        return querySendAndVerifyOrgs(ruleIdToVrIds.keySet(), ruleIdToVrIds);
    }

    /**
     * 一条 SQL：
     * (OrgType=发放方 AND RuleID IN (...))
     * OR (OrgType=核销方 AND (RuleID, VrID) IN (...))
     */
    private List<CardVoucherRuleOrg> querySendAndVerifyOrgs(Collection<Long> ruleIds,
                                                            Map<Long, ? extends Collection<Long>> ruleIdToVrIds) {
        if (ruleIds == null || ruleIds.isEmpty()) return new ArrayList<>();

        String verifyPairsSql = null;
        if (ruleIdToVrIds != null && !ruleIdToVrIds.isEmpty()) {
            verifyPairsSql = ruleIdToVrIds.entrySet().stream()
                    .filter(e -> e.getValue() != null && !e.getValue().isEmpty())
                    .flatMap(e -> e.getValue().stream()
                            .map(vrId -> "(" + e.getKey() + "," + (vrId == null ? 0L : vrId) + ")"))
                    .collect(Collectors.joining(","));
            if (verifyPairsSql.isEmpty()) {
                verifyPairsSql = null;
            }
        }

        final String pairs = verifyPairsSql;
        QueryWrapper<CardVoucherRuleOrg> qw = new QueryWrapper<>();
        qw.and(w -> {
            w.nested(n -> n.eq("OrgType", OrgType.Send.getCode()).in("RuleID", ruleIds));
            if (pairs != null) {
                w.or(n -> n.eq("OrgType", OrgType.Verify.getCode())
                        .apply("(RuleID, VrID) IN (" + pairs + ")"));
            }
        });
        return getList(qw);
    }

    /**
     * 按 ruleID + orgType 回写 CCRuleID、VrID
     */
    public void updateCcRuleAndVrId(long ruleID, int orgType, long ccRuleID, long vrID) {
        UpdateWrapper<CardVoucherRuleOrg> uw = new UpdateWrapper<>();
        uw.eq("RuleID", ruleID)
                .eq("OrgType", orgType)
                .set("CCRuleID", ccRuleID)
                .set("VrID", vrID);
        updateMany(uw);
    }

    /**
     * 按 ruleID + vrID + orgType 删除组织记录
     */
    public void deleteByRuleIDAndVrIDAndOrgType(long ruleID, long vrID, int orgType) {
        QueryWrapper<CardVoucherRuleOrg> qw = new QueryWrapper<>();
        qw.eq("RuleID", ruleID).eq("VrID", vrID).eq("OrgType", orgType);
        delete(qw);
    }

    /**
     * 按 ruleID + vrID 删除组织记录
     */
    public void deleteByRuleIDAndVrID(long ruleID, long vrID) {
        QueryWrapper<CardVoucherRuleOrg> qw = new QueryWrapper<>();
        qw.eq("RuleID", ruleID).eq("VrID", vrID);
        delete(qw);
    }

    /**
     * 按 ruleID + orgType 删除组织记录
     */
    public void deleteByRuleIDAndOrgType(long ruleID, int orgType) {
        QueryWrapper<CardVoucherRuleOrg> qw = new QueryWrapper<>();
        qw.eq("RuleID", ruleID).eq("OrgType", orgType);
        delete(qw);
    }

}
