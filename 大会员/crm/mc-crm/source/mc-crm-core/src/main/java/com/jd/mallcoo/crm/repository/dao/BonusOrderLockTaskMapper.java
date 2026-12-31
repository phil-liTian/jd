package com.jd.mallcoo.crm.repository.dao;

import com.baomidou.mybatisplus.core.mapper.BaseMapper;
import com.jd.mallcoo.crm.pojo.BonusOrderLockTask;
import org.apache.ibatis.annotations.Param;

import java.time.LocalDateTime;

/**
 * <p>
 * 积分订单化-积分订单异步锁或者任务表 Mapper 接口
 * </p>
 *
 * @author zzc
 * @since 2020-09-23
 */
public interface BonusOrderLockTaskMapper extends BaseMapper<BonusOrderLockTask> {
    int insertUpdateBonusOrderLocakTask(@Param("id") String id, @Param("groupId") Long groupId, @Param("valueStr") String valueStr, @Param("valueLong") Long valueLong, @Param("updateTime") LocalDateTime updateTime);
}
