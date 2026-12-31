package com.jd.mallcoo.cardvoucher.mp.repository.rule;

import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.baomidou.mybatisplus.core.conditions.update.UpdateWrapper;
import com.jd.mallcoo.cardvoucher.entity.rule.CardVoucherRuleDraft;
import com.jd.mallcoo.cardvoucher.mp.repository.base.MPCardVoucherBaseRepository;
import com.jd.mallcoo.cardvoucher.mp.repository.mapper.CardVoucherRuleDraftMapper;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;

/**
 * 券模板草稿 V2 仓储（MySQL / MyBatis-Plus）
 */
@Repository
public class CardVoucherRuleDraftRepository extends MPCardVoucherBaseRepository<CardVoucherRuleDraft, Long> {

    @Autowired
    private CardVoucherRuleDraftMapper cardVoucherRuleDraftMapper;


    /**
     * 按 ruleID 查询未删除的草稿
     */
    public CardVoucherRuleDraft getByRuleID(long ruleID) {
        QueryWrapper<CardVoucherRuleDraft> qw = new QueryWrapper<>();
        qw.eq("RuleID", ruleID).eq("Deleted", false);
        return get(qw);
    }

    /**
     * 逻辑删除草稿
     */
    public void markDeleted(long id, long updateID, String updateName, LocalDateTime updateTime) {
        UpdateWrapper<CardVoucherRuleDraft> uw = new UpdateWrapper<>();
        uw.eq("ID", id)
                .set("Deleted", true)
                .set("UpdateID", updateID)
                .set("UpdateName", updateName)
                .set("UpdateTime", updateTime);
        updateOne(uw);
    }
}
