package com.jd.mallcoo.crm.repository.dao;

import com.baomidou.mybatisplus.core.mapper.BaseMapper;
import com.jd.mallcoo.crm.domain.ExpiryBonus;
import com.jd.mallcoo.crm.domain.UserClearStatistics;
import com.jd.mallcoo.crm.domain.UserClearTypeStatistics;
import com.jd.mallcoo.crm.pojo.ProjectExpireBonus;
import org.apache.ibatis.annotations.Param;

import java.time.LocalDateTime;
import java.util.List;

/**
 * <p>
 * 用户商场基础积分清零表 Mapper 接口
 * </p>
 *
 * @author zzc
 * @since 2020-09-09
 */
public interface ProjectExpireBonusMapper extends BaseMapper<ProjectExpireBonus> {

    List<ExpiryBonus> selectExpiryBonus(@Param("bonusPoolId") Long bonusPoolId);

    List<UserClearStatistics> queryUserClearStatistics(@Param("bonusPoolId") Long bonusPoolId, @Param("userId") Long userId, @Param("count") Integer count);

    List<ExpiryBonus> selectExpiryBonusRange(@Param("bonusPoolId") Long bonusPoolId, @Param("beginTime") LocalDateTime beginTime, @Param("endTime") LocalDateTime endTime);

    List<UserClearTypeStatistics> queryUserClearTypeStatistics(@Param("bonusPoolId") Long bonusPoolId,
                                                               @Param("userId") Long userId,
                                                               @Param("count") Integer count,
                                                               @Param("clearPlanType") Integer clearPlanType,
                                                               @Param("endTime") LocalDateTime endTime);

    int updateBizStatusIds(@Param("ids") List<Long> ids,
                           @Param("bizStatus") Integer bizStatus, @Param("updateTime") LocalDateTime update_time);

    int updateBizStatusId(@Param("id") Long id,
                          @Param("bizStatus") Integer bizStatus, @Param("updateTime") LocalDateTime update_time);

    int updateBizStatusBegIdEndId(@Param("bonusPoolId") Long bonusPoolId, @Param("startId") Long startId, @Param("endId") Long endId,
                                  @Param("bizStatus") Integer bizStatus, @Param("updateTime") LocalDateTime update_time);

    int updateBizStatusUserIDMemberId(@Param("bonusPoolId") Long bonusPoolId,
                                      @Param("userId") Long userId,
                                      //@Param("memberId") Long memberId,
                                      @Param("bizStatus") Integer bizStatus, @Param("updateTime") LocalDateTime update_time);

    int updateManyAsyncBizStatus(@Param("projectId") Long projectId,
                                 @Param("userId") Long userId,
                                 //@Param("memberId") Long memberId,
                                 @Param("clearEndTime") LocalDateTime clearEndTime,
                                 @Param("expireTime") LocalDateTime expireTime,
                                 @Param("bizStatus") Integer bizStatus, @Param("updateTime") LocalDateTime update_time);

    Long selectMinId(@Param("bonusPoolId") Long bonusPoolId);

    Long selectMaxId(@Param("bonusPoolId") Long bonusPoolId);
}
