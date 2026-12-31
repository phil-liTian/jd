package com.jd.mallcoo.crm.mp.repository.dao;

import com.baomidou.mybatisplus.core.mapper.BaseMapper;
import com.jd.mallcoo.crm.pojo.BonusConfig;
import org.apache.ibatis.annotations.Param;

public interface BonusConfigMapper extends BaseMapper<BonusConfig> {
    /**
     * 获取指定的消费积分配置
     *
     * @param groupId     集团Id
     * @param projectId   项目Id
     * @param bonusPoolId 积分池Id
     * @return
     */
    BonusConfig selectByPoolOrProject(@Param("groupId") Long groupId, @Param("projectId") Long projectId, @Param("bonusPoolId") Long bonusPoolId);

    /**
     * 修改指定消费积分配置
     *
     * @param bonusConfig
     * @return
     */
    int updateByBonusPool(BonusConfig bonusConfig);
}