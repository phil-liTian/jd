package com.jd.mallcoo.crm.repository.dao;

import com.baomidou.mybatisplus.core.mapper.BaseMapper;
import com.jd.mallcoo.crm.domain.PointCollectInfo;
import com.jd.mallcoo.crm.domain.PointStatementInfo;
import com.jd.mallcoo.crm.pojo.BonusOrder;
import org.apache.ibatis.annotations.Param;

import java.time.LocalDateTime;
import java.util.List;

/**
 * <p>
 * 积分订单化表 Mapper 接口
 * </p>
 *
 * @author zzc
 * @since 2020-09-23
 */
public interface BonusOrderMapper extends BaseMapper<BonusOrder> {
    int updateOneMany(@Param("ids") List<Long> ids, @Param("bizStatus") Integer bizStatus, @Param("updateTime") LocalDateTime updateTime, @Param("bizDesc") String bizDesc);

    List<PointStatementInfo> selectBasicExportList(@Param("bonusPoolId") Long bonusPoolId, @Param("beginTime") LocalDateTime beginTime, @Param("endTime") LocalDateTime endTime);

    List<PointCollectInfo> selectActiveBonusList(@Param("bonusPoolId") Long bonusPoolId, @Param("beginTime") LocalDateTime beginTime, @Param("endTime") LocalDateTime endTime);

    List<PointCollectInfo> selectUsedAndClearingBonusList(@Param("bonusPoolId") Long bonusPoolId, @Param("beginTime") LocalDateTime beginTime, @Param("endTime") LocalDateTime endTime);

    int updateBizStatusUserIDMemberId(@Param("bonusPoolId") Long bonusPoolId,
                                      @Param("userId") Long userId,
                                      @Param("bizStatus") Integer bizStatus, @Param("updateTime") LocalDateTime update_time);

//    int userOrderRemove(@Param("bonusPoolId") Long bonusPoolId,
//                        @Param("userId") Long userId,
//                        @Param("bonusOrderMemberTaskId") String bonusOrderMemberTaskId,
//                        @Param("bonusOrderLockTaskId") String bonusOrderLockTaskId,
//                        @Param("updateTime") LocalDateTime update_time);


}
