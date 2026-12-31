package com.jd.mallcoo.crm.repository;

import com.baomidou.mybatisplus.core.conditions.query.LambdaQueryWrapper;
import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.pojo.ReturnBonusRule;
import com.jd.mallcoo.crm.repository.dao.ReturnBonusRuleMapper;
import org.springframework.stereotype.Repository;

import javax.annotation.Resource;
import java.util.List;

@Repository
public class ReturnBonusRuleRepository {
    @Resource
    private ReturnBonusRuleMapper mapper;

    public ReturnBonusRule getByProjectId(Long projectId) {
        LambdaQueryWrapper<ReturnBonusRule> queryWrapper = new QueryWrapper<ReturnBonusRule>().lambda();
        queryWrapper.eq(ReturnBonusRule::getProjectId, projectId)
                .eq(ReturnBonusRule::getBizStatus, BizStatusEnum.NORMAL.getCode());
        List<ReturnBonusRule> rules = mapper.selectList(queryWrapper);
        return rules.stream().findFirst().orElse(null);
    }
}
