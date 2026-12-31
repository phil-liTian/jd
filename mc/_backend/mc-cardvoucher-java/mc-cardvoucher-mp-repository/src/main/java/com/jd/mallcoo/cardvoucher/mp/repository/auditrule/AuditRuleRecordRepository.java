package com.jd.mallcoo.cardvoucher.mp.repository.auditrule;

import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.baomidou.mybatisplus.core.conditions.update.UpdateWrapper;
import com.jd.mallcoo.cardvoucher.entity.auditrule.AuditRuleRecord;
import com.jd.mallcoo.cardvoucher.repository.mongo.CardVoucherBaseRepository;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 券模板审核记录表 仓储
 * 对应 C#: AuditRuleRecordRepositoryAsync (Mc.CardVoucher.MP.Repository.AuditRule)
 */
@Repository
public class AuditRuleRecordRepository extends CardVoucherBaseRepository<AuditRuleRecord, String> {

    /**
     * 新增一条审核记录
     *
     * @param entity 审核记录实体
     */
    public void add(AuditRuleRecord entity) {
        insert(entity);
    }

    /**
     * 获取指定券模板的一条待处理审核记录
     *
     * @param mallId 商场ID
     * @param shopId 商户ID
     * @param ruleId 券模板ID
     * @return 审核记录
     */
    public AuditRuleRecord getPending(Long mallId, Long shopId, Long ruleId) {
        QueryWrapper<AuditRuleRecord> qw = new QueryWrapper<>();
        qw.eq("RuleID", ruleId)
                .eq("MallID", mallId)
                .eq("ShopID", shopId)
                .eq("IsProcessed", false);
        return get(qw);
    }

    /**
     * 获取指定券模板的最新一条审核记录
     *
     * @param mallId 商场ID
     * @param ruleId 券模板ID
     * @return 审核记录
     */
    public AuditRuleRecord getNewest(Long mallId, Long ruleId) {
        QueryWrapper<AuditRuleRecord> qw = new QueryWrapper<>();
        qw.eq("RuleID", ruleId)
                .eq("MallID", mallId)
                .orderByDesc("CreateTime");
        return get(qw);
    }

    /**
     * 获取一批券模板的待处理驳回记录
     *
     * @param mallId 商场ID
     * @param ruleIds 券模板ID集合
     * @return 审核记录列表
     */
    public List<AuditRuleRecord> getProcessingByRuleIds(Long mallId, List<Long> ruleIds) {
        QueryWrapper<AuditRuleRecord> qw = new QueryWrapper<>();
        qw.in("RuleID", ruleIds)
                .eq("MallID", mallId)
                .eq("IsProcessed", false)
                .select("RuleID");
        return getList(qw);
    }

    /**
     * 处理指定审核记录
     *
     * @param auditRuleRecordId 审核记录ID
     * @param updateId          修改人ID
     * @param updateName        修改人名
     */
    public void process(String auditRuleRecordId, Long updateId, String updateName) {
        UpdateWrapper<AuditRuleRecord> uw = new UpdateWrapper<>();
        uw.eq("_id", auditRuleRecordId)
                .set("IsProcessed", true)
                .set("UpdateID", updateId)
                .set("UpdateName", updateName)
                .set("UpdateTime", LocalDateTime.now());
        updateOne(uw);
    }
}
