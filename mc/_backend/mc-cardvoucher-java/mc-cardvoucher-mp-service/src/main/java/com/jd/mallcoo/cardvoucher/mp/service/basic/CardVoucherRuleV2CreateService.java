package com.jd.mallcoo.cardvoucher.mp.service.basic;

import com.baomidou.dynamic.datasource.annotation.DSTransactional;
import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.jd.mallcoo.cardvoucher.entity.rule.CardVoucherRuleOrg;
import com.jd.mallcoo.cardvoucher.entity.rule.CardVoucherRuleV2;
import com.jd.mallcoo.cardvoucher.enums.Basic.OrgType;
import com.jd.mallcoo.cardvoucher.enums.Log.LogType;
import com.jd.mallcoo.cardvoucher.mp.repository.rule.CardVoucherRuleOrgRepository;
import com.jd.mallcoo.cardvoucher.mp.repository.rule.CardVoucherRuleV2Repository;
import com.jd.mallcoo.cardvoucher.mp.service.log.oplog.OpLog;
import com.jd.mallcoo.cardvoucher.mp.service.log.oplog.OpLogContext;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

/**
 * 券模板 V2 创建服务（独立 Service 确保 @Transactional 生效）
 * <p>
 * 从 CardVoucherRuleV2Service 中拆分出来，避免 Spring AOP 自调用使事务失效。
 * 负责主表写入 + 组织架构 + 券中心冗余写入 + 核销规则版本。
 */
@Service
public class CardVoucherRuleV2CreateService {

    @Autowired
    private CardVoucherRuleV2Repository cvrV2Repository;
    @Autowired
    private CardVoucherRuleOrgRepository cvrOrgRepository;

    /**
     * 事务写入：主表 + 组织架构 + 券中心冗余 + 核销规则版本
     */
    @DSTransactional
    @OpLog(table = "CardVoucherRule", type = LogType.Add)
    public void createNewRule(CardVoucherRuleV2 entity,
                              List<CardVoucherRuleOrg> orgSendList,
                              List<CardVoucherRuleOrg> orgVerifyList) {

        OpLogContext.before("新建数据");
        // 写入主表
        cvrV2Repository.insert(entity);
        OpLogContext.after(entity);
        // 写入可发放方组织记录
        LocalDateTime now = LocalDateTime.now();

        List<CardVoucherRuleOrg> orgSendbatch = buildOrgBatch(orgSendList, OrgType.Send.getCode(), entity.getId(), now);
        cvrOrgRepository.insertBatch(orgSendbatch);

        // 写入可核销方组织记录
        List<CardVoucherRuleOrg> orgVerifybatch = buildOrgBatch(orgVerifyList, OrgType.Verify.getCode(), entity.getId(), now);
        cvrOrgRepository.insertBatch(orgVerifybatch);

//        // 冗余写入券中心
//        saveCCCouponRule(entity);
//        // 核销规则版本
//        long verifiRuleVersionID = saveVerificationRule(entity);
//        updateVerifyVersionID(entity.getId(), verifiRuleVersionID);
    }

    /**
     * 事务写入：修改已有模板（无草稿时直接更新主表）
     * <p>
     * 更新主表 + 删除旧组织记录 + 插入新组织记录 + 核销规则新版本
     */
    @DSTransactional
    @OpLog(table = "CardVoucherRule", type = LogType.Update)
    public void modifyExistingRule(CardVoucherRuleV2 entity,
                                   List<CardVoucherRuleOrg> orgSendList,
                                   List<CardVoucherRuleOrg> orgVerifyList, CardVoucherRuleV2 odlEntity) {
        OpLogContext.before(odlEntity);
        // 更新主表
        cvrV2Repository.updateById(entity);
        OpLogContext.after(entity);

        // 删除旧组织记录
        QueryWrapper<CardVoucherRuleOrg> deleteQw = new QueryWrapper<>();
        deleteQw.eq("RuleID", entity.getId());
        cvrOrgRepository.delete(deleteQw);

        // 插入新的可发放方组织记录
        LocalDateTime now = LocalDateTime.now();
        List<CardVoucherRuleOrg> orgSendbatch = buildOrgBatch(orgSendList, OrgType.Send.getCode(), entity.getId(), now);
        cvrOrgRepository.insertBatch(orgSendbatch);

        // 插入新的可核销方组织记录
        List<CardVoucherRuleOrg> orgVerifybatch = buildOrgBatch(orgVerifyList, OrgType.Verify.getCode(), entity.getId(), now);
        cvrOrgRepository.insertBatch(orgVerifybatch);

//        // 核销规则新版本
//        long verifiRuleVersionID = saveVerificationRule(entity);
//        updateVerifyVersionID(entity.getId(), verifiRuleVersionID);
    }

    /**
     * 事务写入：复制模板（主表 + 组织架构）
     * <p>
     * 复制场景不需要写入券中心冗余和核销规则，后续审核通过时自动补全。
     */
    @DSTransactional
    public void copyRule(CardVoucherRuleV2 entity, List<CardVoucherRuleOrg> orgs) {
        cvrV2Repository.insert(entity);

        LocalDateTime now = LocalDateTime.now();
        for (var org : orgs) {
            org.setId(0);
            org.setRuleID(entity.getId());
            org.setCreateTime(now);
        }
        cvrOrgRepository.insertBatch(orgs);
    }

    /** 组装组织架构批量写入实体（含 ParentID、Selected） */
    private List<CardVoucherRuleOrg> buildOrgBatch(List<CardVoucherRuleOrg> source,
                                                   int orgType,
                                                   long ruleId,
                                                   LocalDateTime now) {
        List<CardVoucherRuleOrg> batch = new ArrayList<>(source.size());
        for (var org : source) {
            CardVoucherRuleOrg orgEntity = new CardVoucherRuleOrg();
            orgEntity.setOrgType(orgType);
            orgEntity.setNodeType(org.getNodeType());
            orgEntity.setNodeId(org.getNodeId());
            orgEntity.setParentId(org.getParentId() != null ? org.getParentId() : 0L);
            orgEntity.setNodeName(org.getNodeName());
            orgEntity.setRuleID(ruleId);
            orgEntity.setSelected(Boolean.TRUE.equals(org.getSelected()));
            orgEntity.setCreateTime(now);
            batch.add(orgEntity);
        }
        return batch;
    }
}