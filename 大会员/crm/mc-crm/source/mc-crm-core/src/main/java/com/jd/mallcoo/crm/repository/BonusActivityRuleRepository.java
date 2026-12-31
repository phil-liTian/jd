package com.jd.mallcoo.crm.repository;

import com.baomidou.mybatisplus.core.conditions.query.LambdaQueryWrapper;
import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.pojo.BonusActivityRule;
import com.jd.mallcoo.crm.repository.dao.BonusActivityRuleMapper;
import org.springframework.stereotype.Repository;

import javax.annotation.Resource;
import java.time.LocalDateTime;
import java.util.List;

@Repository
public class BonusActivityRuleRepository {
    @Resource
    private BonusActivityRuleMapper bonusActivityRuleMapper;

    public List<BonusActivityRule> getListByCardTypeID(long projectID, LocalDateTime tradeTime) {
        LambdaQueryWrapper<BonusActivityRule> queryWrapper = new QueryWrapper<BonusActivityRule>().lambda();
        queryWrapper.eq(BonusActivityRule::getProjectId, projectID)
                //.in(BonusActivityRule::getMccIdList,memberCardConfigId)
                .le(BonusActivityRule::getStartTime,tradeTime)
                .ge(BonusActivityRule::getEndTime,tradeTime)
                .eq(BonusActivityRule::getBizStatus, BizStatusEnum.NORMAL.getCode());
        return bonusActivityRuleMapper.selectList(queryWrapper);
    }
}