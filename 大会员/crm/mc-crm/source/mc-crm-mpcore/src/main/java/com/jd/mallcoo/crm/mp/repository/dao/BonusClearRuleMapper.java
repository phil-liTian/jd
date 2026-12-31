package com.jd.mallcoo.crm.mp.repository.dao;

import com.baomidou.mybatisplus.core.mapper.BaseMapper;
import com.jd.mallcoo.crm.mp.domain.BonusClearRuleWrapper;
import com.jd.mallcoo.crm.mp.domain.UpdateBonusClearUpVersionParam;
import com.jd.mallcoo.crm.pojo.BonusClearRule;
import org.apache.ibatis.annotations.Param;

import java.util.List;

/**
 * 积分清零规则表仓储
 *
 * @author gelian
 * @date 2020/9/2 10:04
 */
public interface BonusClearRuleMapper extends BaseMapper<BonusClearRule> {

    /**
     * 获取集团下指定积分池对应的所有积分清零规则
     *
     * @param groupId     集团Id
     * @param projectId   项目Id
     * @param bonusPoolId 积分池Id
     * @return
     */
    List<BonusClearRuleWrapper> selectListBybusinessPoolId(@Param("groupId") Long groupId, @Param("projectId") Long projectId, @Param("bonusPoolId") Long bonusPoolId);

    /**
     * 更新相关的所有积分清零规则的版本
     *
     * @param param
     * @return
     */
    int updateUpVersion(UpdateBonusClearUpVersionParam param);
}
