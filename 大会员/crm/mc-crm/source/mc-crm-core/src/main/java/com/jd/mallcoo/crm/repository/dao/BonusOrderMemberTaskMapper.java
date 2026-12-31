package com.jd.mallcoo.crm.repository.dao;

import com.baomidou.mybatisplus.core.mapper.BaseMapper;
import com.jd.mallcoo.crm.pojo.BonusOrderMemberTask;
import org.apache.ibatis.annotations.Param;

import java.time.LocalDateTime;

/**
 * <p>
 * 积分订单化-执行User_Task任务 Mapper 接口
 * </p>
 *
 * @author zzc
 * @since 2020-09-23
 */
public interface BonusOrderMemberTaskMapper extends BaseMapper<BonusOrderMemberTask> {
    int updateOne(@Param("id") String id, @Param("taskCount") long taskCount, @Param("updateTime") LocalDateTime updateTime,@Param("isInc") Long isInc);
}
