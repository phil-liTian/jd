package com.jd.mallcoo.crm.repository.dao;

import com.baomidou.mybatisplus.core.mapper.BaseMapper;
import com.jd.mallcoo.crm.domain.BonusClearRuleWrapper;
import com.jd.mallcoo.crm.pojo.BonusClearRule;
import org.apache.ibatis.annotations.Param;

import java.util.List;

/**
 * <p>
 * 积分清零 Mapper 接口
 * </p>
 *
 * @author zzc
 * @since 2020-09-16
 */
public interface BonusClearRuleMapper extends BaseMapper<BonusClearRule> {

    /**
     * 获取集团下指定积分池对应的所有积分清零规则
     * @param groupId 集团Id
     * @param projectId 项目Id
     * @param bonusPoolId 积分池Id
     * @return
     */
    List<BonusClearRuleWrapper> selectListBybusinessPoolId(@Param("groupId") Long groupId, @Param("projectId") Long projectId, @Param("bonusPoolId") Long bonusPoolId);

}
