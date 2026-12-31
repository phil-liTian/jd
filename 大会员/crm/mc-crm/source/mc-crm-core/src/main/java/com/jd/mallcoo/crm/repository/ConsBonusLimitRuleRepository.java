package com.jd.mallcoo.crm.repository;

import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jd.mallcoo.crm.domain.ConsBonusLimitRuleEntity;
import com.jd.mallcoo.crm.pojo.ConsBonusLimitRule;
import com.jd.mallcoo.crm.repository.dao.ConsBonusLimitRuleMapper;
import org.apache.ibatis.annotations.Param;
import org.springframework.stereotype.Repository;

import javax.annotation.Resource;
import java.util.List;

@Repository
public class ConsBonusLimitRuleRepository extends ServiceImpl<ConsBonusLimitRuleMapper, ConsBonusLimitRule> {
    @Resource
    private ConsBonusLimitRuleMapper consBonusLimitRuleMapper;

    /**
     *  查询所有匹配的规则
     */
    public List<ConsBonusLimitRuleEntity> GetConsBonusLimitRuleList(Long projectId, Long memberCardConfigId,
                                                                    Long categoryId, Long shopId) {
        List<ConsBonusLimitRuleEntity> consBonusLimitRuleEntities = consBonusLimitRuleMapper.GetConsBonusLimitRuleList(projectId, memberCardConfigId, categoryId, shopId);
        return consBonusLimitRuleEntities;
    }
}
