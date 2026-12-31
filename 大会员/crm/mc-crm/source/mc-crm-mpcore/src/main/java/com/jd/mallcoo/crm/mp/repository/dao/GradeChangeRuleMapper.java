package com.jd.mallcoo.crm.mp.repository.dao;

import com.baomidou.mybatisplus.core.mapper.BaseMapper;
import com.jd.mallcoo.crm.mp.domain.GradeChangeRuleWrapper;
import com.jd.mallcoo.crm.pojo.GradeChangeRule;
import org.apache.ibatis.annotations.Param;

import java.util.List;

/**
 * 会员升降级规则
 */
public interface GradeChangeRuleMapper extends BaseMapper<GradeChangeRule> {

    /**
     * 通过会员池id查询会员池升降级规则及条件
     *
     * @param memberPoolId 会员池id
     * @return
     */
    List<GradeChangeRuleWrapper> selectByMemberPoolId(@Param("memberPoolId") Long memberPoolId);
}