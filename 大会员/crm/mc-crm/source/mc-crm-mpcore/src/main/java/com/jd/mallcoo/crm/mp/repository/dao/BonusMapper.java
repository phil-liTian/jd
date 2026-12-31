package com.jd.mallcoo.crm.mp.repository.dao;

import com.baomidou.mybatisplus.core.mapper.BaseMapper;
import com.jd.mallcoo.crm.mp.domain.BonusWrapper;
import com.jd.mallcoo.crm.mp.domain.BonusWrapperPageQueryParam;
import com.jd.mallcoo.crm.pojo.Bonus;
import org.apache.ibatis.annotations.Param;

import java.util.List;

public interface BonusMapper extends BaseMapper<Bonus> {
    /**
     * 查询集团下用户可用积分
     *
     * @param groupId 集团id
     * @param userIds 用户id列表
     * @return
     */
    List<Bonus> selectBonusByUserIds(@Param("groupId") Long groupId, @Param("userIds") List<Long> userIds);

    /**
     * 分页查询用户可用积分
     *
     * @param param 查询参数
     * @return
     */
    List<BonusWrapper> selectPageWrapperBonus(BonusWrapperPageQueryParam param);

    /**
     * 统计用户可用积分数量
     *
     * @param param 查询参数
     * @return
     */
    long selectCountWrapperBonus(BonusWrapperPageQueryParam param);

    /**
     * 查询用户所在积分池的可用积分
     *
     * @param groupId     集团id
     * @param bonusPoolId 积分池id
     * @param userId      用户id
     * @return
     */
    Bonus selectBonusByUserIdBonusPoolId(@Param("groupId") Long groupId, @Param("bonusPoolId") Long bonusPoolId, @Param("userId") Long userId);
}