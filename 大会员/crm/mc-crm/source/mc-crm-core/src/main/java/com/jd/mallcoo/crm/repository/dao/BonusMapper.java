package com.jd.mallcoo.crm.repository.dao;

import com.baomidou.mybatisplus.core.mapper.BaseMapper;
import com.jd.mallcoo.crm.domain.BonusNotSumBonusEntity;
import com.jd.mallcoo.crm.domain.UserBonusUserInfoEntity;
import com.jd.mallcoo.crm.pojo.Bonus;
import com.sun.source.tree.LabeledStatementTree;
import org.apache.ibatis.annotations.Param;

import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.List;

public interface BonusMapper extends BaseMapper<Bonus> {
    /**
     * 查询用户所在积分池的可用积分
     *
     * @param groupId     集团id
     * @param bonusPoolId 积分池id
     * @param userId      用户id
     * @return
     */
    Bonus selectBonusByUserIdBonusPoolId(@Param("groupId") Long groupId, @Param("bonusPoolId") Long bonusPoolId, @Param("userId") Long userId);

    int updateBonus(@Param("id") Long id, @Param("bonus") BigDecimal bonus, @Param("lowerLimit") BigDecimal lowerLimit);

    int updateBonusAndTotalBonus(@Param("id") Long id, @Param("bonus") BigDecimal incBonus, @Param("total_bonus") BigDecimal totalBonus, @Param("lowerLimit") BigDecimal lowerLimit);

    /**
     * 此方法是查询用户预清零积分使用
     *
     * @param startId
     * @param endId
     * @param groupId
     * @param bonusPoolId
     * @return
     */
    List<UserBonusUserInfoEntity> selectUserPreClearBonusList(@Param("startId") long startId, @Param("endId") long endId, @Param("groupId") Long groupId, @Param("bonusPoolId") Long bonusPoolId);

    Long selectMinId();

    Long selectBonusPoolMinId(@Param("bonusPoolId") Long bonusPoolId);

    Long selectBonusPoolMaxId(@Param("bonusPoolId") Long bonusPoolId);


    Long selectMaxId();

    List<BonusNotSumBonusEntity> selectBonusNotSumBonus(@Param("startId") long startId, @Param("endId") long endId, @Param("bonusPoolId") Long bonusPoolId);

    List<Bonus> selectBonusClearList(@Param("bonusPoolId") Long bonusPoolId, @Param("startId") long startId, @Param("endId") long endId, @Param("expireTime") LocalDateTime expireTime);
}