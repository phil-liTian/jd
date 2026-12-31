package com.jd.mallcoo.cardvoucher.ts.repository.rule;

import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.jd.mallcoo.cardvoucher.entity.rule.CardVoucherRule;
import com.jd.mallcoo.cardvoucher.enums.State;
import com.jd.mallcoo.cardvoucher.repository.mongo.CardVoucherBaseRepository;
import org.springframework.stereotype.Repository;

import java.util.List;


/**
 * 卡券模板信息仓储
 * 对应 C#: CardVoucherRuleRepositoryAsync
 */
@Repository
public class CardVoucherRuleRepository extends CardVoucherBaseRepository<CardVoucherRule, Long> {

    /**
     * 根据卡券模板ID集合查询
     *
     * @param idList 卡券模板ID集合
     * @return 卡券模板列表
     */
    public List<CardVoucherRule> getListByIdList(List<Long> idList) {
        QueryWrapper<CardVoucherRule> qw = new QueryWrapper<>();
        qw.in("id", idList);
        return getList(qw);
    }

    /**
     * 获取卡券模板信息
     *
     * @param cvrId 卡券模板ID
     * @return 卡券模板信息
     */
    public CardVoucherRule getById(Long cvrId) {
        QueryWrapper<CardVoucherRule> qw = new QueryWrapper<>();
        qw.eq("id", cvrId);
        return get(qw);
    }

    /**
     * 获取卡券模板信息
     *
     * @param cvrID  卡券模板ID
     * @param MallID 商场ID
     * @return 卡券模板信息
     */
    public CardVoucherRule getByCVRIDAndMallID(long cvrID, long MallID) {
        QueryWrapper<CardVoucherRule> qw = new QueryWrapper<>();
        qw.eq("id", cvrID).eq("MallID", MallID);
        return get(qw);
    }

    /**
     * 获取卡券模板信息
     *
     * @param RuleNo 卡券模板NO
     * @param MallID 商场ID
     * @return 卡券模板信息
     */
    public CardVoucherRule getByRuleNoAndMallID(String RuleNo, long MallID) {
        QueryWrapper<CardVoucherRule> qw = new QueryWrapper<>();
        qw.eq("RuleNo", RuleNo).eq("MallID", MallID);
        return get(qw);
    }

    /**
     * 获取指定券模板信息列表【发券接口专用】
     *
     * @param ids 券模板ID集合
     * @return 卡券模板列表
     */
    public List<CardVoucherRule> getListForSend(List<Long> ids) {
        QueryWrapper<CardVoucherRule> qw = new QueryWrapper<>();
        qw.in("id", ids).eq("State", State.Normal.getCode());
        return getList(qw);
    }



}
