package com.jd.mallcoo.crm.repository.dao;

import com.baomidou.mybatisplus.core.mapper.BaseMapper;
import com.jd.mallcoo.crm.domain.ExpiryBonus;
import com.jd.mallcoo.crm.domain.PointCollectInfo;
import com.jd.mallcoo.crm.domain.SurplusBonus;
import com.jd.mallcoo.crm.pojo.ActiveProduceBonus;
import org.apache.ibatis.annotations.Param;

import java.time.LocalDateTime;
import java.util.List;

/**
 * <p>
 * 活动积分生产表 Mapper 接口
 * </p>
 *
 * @author zzc
 * @since 2020-09-09
 */
public interface ActiveProduceBonusMapper extends BaseMapper<ActiveProduceBonus> {

    List<PointCollectInfo> selectBasicList(@Param("bonusPoolId") Long bonusPoolId, @Param("beginTime") LocalDateTime beginTime, @Param("endTime") LocalDateTime endTime);

    List<SurplusBonus> selectTotalSurplusBonus(@Param("bonusPoolId") Long bonusPoolId);

    List<ExpiryBonus> selectExpiryRangeBonus(@Param("bonusPoolId") Long bonusPoolId, @Param("beginTime") LocalDateTime beginTime, @Param("endTime") LocalDateTime endTime);

    int updateBizStatusIds(@Param("ids") List<Long> ids,
                           @Param("bizStatus") Integer bizStatus, @Param("updateTime") LocalDateTime update_time);

    int updateBizStatusId(@Param("id") Long id,
                          @Param("bizStatus") Integer bizStatus, @Param("updateTime") LocalDateTime update_time);

    int updateBizStatusUserIDMemberId(@Param("bonusPoolId") Long bonusPoolId,
                                      @Param("userId") Long userId,
                                      //@Param("memberId") Long memberId,
                                      @Param("bizStatus") Integer bizStatus, @Param("updateTime") LocalDateTime update_time);

}
