package com.jd.mallcoo.crm.repository.dao;

import com.baomidou.mybatisplus.core.mapper.BaseMapper;
import com.jd.mallcoo.crm.domain.GradeChangeRuleEntity;
import com.jd.mallcoo.crm.pojo.GradeChangeRule;
import org.apache.ibatis.annotations.Param;

import java.util.List;

/**
 * 会员升降级规则
 */
public interface GradeChangeRuleMapper extends BaseMapper<GradeChangeRule> {

    List<GradeChangeRuleEntity> selectByBusinessPoolId(@Param("businessPoolId") Long businessPoolId);

    List<GradeChangeRuleEntity> selectGradeChangeRules(@Param("memberPoolId") Long memberPoolId,
                                                       @Param("currentMemberCardConfigId") Long currentMemberCardConfigId);

}