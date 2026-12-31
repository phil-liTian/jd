package com.jd.mallcoo.cardvoucher.mp.repository.auditrule;

import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.jd.mallcoo.cardvoucher.entity.auditrule.RuleAuditModifyRecord;
import com.jd.mallcoo.cardvoucher.repository.mongo.CardVoucherBaseRepository;
import org.springframework.stereotype.Repository;

/**
 * 券模板审核更正记录表 仓储
 * 对应 C#: RuleAuditModifyRecordRepositoryAsync
 */
@Repository
public class RuleAuditModifyRecordRepository extends CardVoucherBaseRepository<RuleAuditModifyRecord, String> {

    /**
     * 获取指定券模板对应的最新一条更正信息
     *
     * @param ruleID 券模板ID
     * @return 最新更正记录
     */
    public RuleAuditModifyRecord getByRuleAndNewest(long ruleID) {
        QueryWrapper<RuleAuditModifyRecord> qw = new QueryWrapper<>();
        qw.eq("RuleID", ruleID).orderByDesc("UpdateTime");
        return get(qw);
    }

    /**
     * 新增更正记录信息
     *
     * @param record 记录实体
     */
    public void add(RuleAuditModifyRecord record) {
        insert(record);
    }
}
