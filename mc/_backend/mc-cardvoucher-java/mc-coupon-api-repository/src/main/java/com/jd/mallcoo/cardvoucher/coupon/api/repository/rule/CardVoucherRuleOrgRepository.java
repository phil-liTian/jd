package com.jd.mallcoo.cardvoucher.coupon.api.repository.rule;

import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.jd.mallcoo.cardvoucher.entity.rule.CardVoucherRuleOrg;
import com.jd.mallcoo.cardvoucher.enums.Basic.OrgType;
import com.jd.mallcoo.cardvoucher.repository.mongo.CardVoucherBaseRepository;
import org.springframework.stereotype.Repository;

import java.util.ArrayList;
import java.util.List;

/**
 * 券模板组织架构仓储（忽略MallID）
 * <p>
 * CardVoucherRuleOrg 表通过 CCRuleID 关联 CardVoucherRuleV2.id；
 * 可核销方（OrgType=2）会有多个版本，每个版本由 VrID 区分，需配合当前模板的 VerifiRuleVersionID 匹配。
 */
@Repository
public class CardVoucherRuleOrgRepository extends CardVoucherBaseRepository<CardVoucherRuleOrg, Long> {

    /**
     * 可发放方：按 CCRuleID 批量查询已选中的发放方组织节点
     *
     * @param ccRuleIDs 券模板ID集合（对应 CardVoucherRuleV2.id）
     * @return 组织架构记录列表
     */
    public List<CardVoucherRuleOrg> getSendNodes(List<Long> ccRuleIDs) {
        if (ccRuleIDs == null || ccRuleIDs.isEmpty()) return new ArrayList<>();
        QueryWrapper<CardVoucherRuleOrg> qw = new QueryWrapper<>();
        qw.in("CCRuleID", ccRuleIDs)
          .eq("OrgType", OrgType.Send.getCode())
          .eq("Selected", true);
        return getList(qw);
    }

    /**
     * 可核销方：按 CCRuleID + VrID 批量查询已选中的核销方组织节点
     * <p>
     * 可核销方每个版本对应一个 VrID，通过 IN 过滤掉历史版本数据，
     * 调用方需在内存中再按 (CCRuleID, VrID) 精确匹配每个模板的当前版本。
     *
     * @param ccRuleIDs 券模板ID集合（对应 CardVoucherRuleV2.id）
     * @param vrIDs     核销规则版本ID集合（对应 CardVoucherRuleV2.verifiRuleVersionID）
     * @return 组织架构记录列表
     */
    public List<CardVoucherRuleOrg> getVerifyNodes(List<Long> ccRuleIDs, List<Long> vrIDs) {
        if (ccRuleIDs == null || ccRuleIDs.isEmpty() || vrIDs == null || vrIDs.isEmpty()) {
            return new ArrayList<>();
        }
        QueryWrapper<CardVoucherRuleOrg> qw = new QueryWrapper<>();
        qw.in("CCRuleID", ccRuleIDs)
          .in("VrID", vrIDs)
          .eq("OrgType", OrgType.Verify.getCode())
          .eq("Selected", true);
        return getList(qw);
    }

    /**
     * 可核销方：按 CCRuleID + VrID 查询全部核销方组织节点（不过滤 Selected）
     * <p>
     * 返回含选中节点及其父级节点，供 nodeNameDesc 拼接反查父级节点名使用；
     * 由调用方（如 toSelectedNodeDtoList）在内存中筛选出选中节点。
     *
     * @param ccRuleID 券模板ID（对应 CardVoucherRuleV2.id）
     * @param vrID     核销规则版本ID（对应 CardVoucherRuleV2.verifiRuleVersionID）
     * @return 组织架构记录列表（全部节点）
     */
    public List<CardVoucherRuleOrg> getAllVerifyNodes(long ccRuleID, long vrID) {
        QueryWrapper<CardVoucherRuleOrg> qw = new QueryWrapper<>();
        qw.eq("CCRuleID", ccRuleID)
          .eq("VrID", vrID)
          .eq("OrgType", OrgType.Verify.getCode());
        return getList(qw);
    }

    /**
     * 按节点ID查询单条可核销方组织节点（用于权限校验 + 获取 NodeName）
     * <p>
     * 匹配条件：NodeID + OrgType=2(可核销方) + Selected=true + VrID（当前版本）
     *
     * @param nodeID 组织架构节点ID
     * @param vrID   核销规则版本ID
     * @return 组织架构记录，无匹配返回 null
     */
    public CardVoucherRuleOrg getVerifyNodeByNodeID(long nodeID, long vrID) {
        QueryWrapper<CardVoucherRuleOrg> qw = new QueryWrapper<>();
        qw.eq("NodeID", nodeID)
          .eq("OrgType", OrgType.Verify.getCode())
          .eq("Selected", true)
          .eq("VrID", vrID);
        return get(qw);
    }

    /**
     * 按节点ID + 核销版本ID集合批量查询可核销方组织节点【核销接口专用，避免循环查库】
     * <p>
     * 匹配条件：NodeID + OrgType=2(可核销方) + Selected=true + VrID IN vrIDs；
     * 调用方在内存中按 VrID 精确匹配每张券的当前核销版本。
     *
     * @param nodeID 组织架构节点ID
     * @param vrIDs  核销规则版本ID集合
     * @return 组织架构记录列表
     */
    public List<CardVoucherRuleOrg> getVerifyNodesByNodeID(long nodeID, List<Long> vrIDs) {
        if (vrIDs == null || vrIDs.isEmpty()) {
            return new ArrayList<>();
        }
        QueryWrapper<CardVoucherRuleOrg> qw = new QueryWrapper<>();
        qw.eq("NodeID", nodeID)
          .eq("OrgType", OrgType.Verify.getCode())
          .eq("Selected", true)
          .in("VrID", vrIDs);
        return getList(qw);
    }

    /**
     * 按节点ID集合 + 单个核销版本ID批量查询可核销方组织节点【CheckVCode 接口专用】
     * <p>
     * 匹配条件：NodeID IN nodeIDs + OrgType=2(可核销方) + Selected=true + VrID=vrID；
     * 返回结果即“券可核销方 ∩ 入参 NodeIDList”，既用于权限校验（非空即有交集），
     * 也直接作为回参 NodeList 的数据来源。
     *
     * @param nodeIDs 组织架构节点ID集合
     * @param vrID    核销规则版本ID
     * @return 组织架构记录列表（交集）
     */
    public List<CardVoucherRuleOrg> getVerifyNodesByNodeIDs(List<Long> nodeIDs, long vrID) {
        if (nodeIDs == null || nodeIDs.isEmpty()) {
            return new ArrayList<>();
        }
        QueryWrapper<CardVoucherRuleOrg> qw = new QueryWrapper<>();
        qw.in("NodeID", nodeIDs)
          .eq("OrgType", OrgType.Verify.getCode())
          .eq("Selected", true)
          .eq("VrID", vrID);
        return getList(qw);
    }
}
