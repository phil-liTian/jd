package com.jd.mallcoo.crm.repository.dao;

import com.baomidou.mybatisplus.core.mapper.BaseMapper;
import com.jd.mallcoo.crm.domain.PointCollectInfo;
import com.jd.mallcoo.crm.pojo.Bonus;
import com.jd.mallcoo.crm.pojo.BonusHistoryUser;
import org.apache.ibatis.annotations.Param;

import java.time.LocalDateTime;
import java.util.List;

public interface BonusHistoryUserMapper extends BaseMapper<BonusHistoryUser> {

    BonusHistoryUser selectMinBonusHistoryUser(@Param("member_pool_id") Long memberPoolId, @Param("user_id") Long userId, @Param("calculate_time") LocalDateTime calculateTime);

    List<BonusHistoryUser> getBonuserOrderUserBackrollList(@Param("lastExecId") long lastExecId, @Param("bonusPoolId") long bonusPoolId,
                                                           @Param("userId") long userId, @Param("importMaxId") long importMaxId,
                                                           @Param("maxAuditStatusIndex") long maxAuditStatusIndex);

    List<BonusHistoryUser> getBonuserOrderAuditStatusSaveTaskList(@Param("bonusPoolId") Long bonusPoolId, @Param("bonusHistoryUserId") long bonusHistoryUserId, @Param("maxAuditStatusIndex") long maxAuditStatusIndex);

    List<PointCollectInfo> selectBasicExportList(@Param("bonusPoolId") Long bonusPoolId, @Param("beginTime") LocalDateTime beginTime, @Param("endTime")LocalDateTime endTime);

    int insertReturnId(@Param("bonusHistoryUser") BonusHistoryUser bonusHistoryUser,@Param("myBonusActivityRuleInfoList") String myBonusActivityRuleInfoList);

    BonusHistoryUser QueryMaxId();
}