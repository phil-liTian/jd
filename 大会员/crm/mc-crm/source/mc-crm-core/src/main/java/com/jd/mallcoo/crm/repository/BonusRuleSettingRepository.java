package com.jd.mallcoo.crm.repository;

import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.pojo.BonusRuleSetting;
import com.jd.mallcoo.crm.repository.dao.BonusRuleSettingMapper;
import org.springframework.stereotype.Repository;

import javax.annotation.Resource;

@Repository
public class BonusRuleSettingRepository {
    @Resource
    private BonusRuleSettingMapper bonusRuleSettingMapper;

    public BonusRuleSetting GetByProjectID(long projectID) {
        QueryWrapper<BonusRuleSetting> queryWrapper = new QueryWrapper<>();
        queryWrapper.lambda()
                .eq(BonusRuleSetting::getProjectId, projectID)
                .eq(BonusRuleSetting::getBizStatus, BizStatusEnum.NORMAL.getCode())
                .last("limit 1");
        return bonusRuleSettingMapper.selectOne(queryWrapper);
    }
}
