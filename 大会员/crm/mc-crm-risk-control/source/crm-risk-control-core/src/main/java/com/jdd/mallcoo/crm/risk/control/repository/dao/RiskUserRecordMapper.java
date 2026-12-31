package com.jdd.mallcoo.crm.risk.control.repository.dao;

import com.baomidou.mybatisplus.core.mapper.BaseMapper;
import com.jdd.mallcoo.crm.risk.control.entity.RiskUserRecord;
import org.apache.ibatis.annotations.Param;

import java.util.List;

/**
 * <p>
 * 用户黑白名单记录  Mapper 接口
 * </p>
 *
 * @author zzc
 * @since 2020-12-01
 */
public interface RiskUserRecordMapper extends BaseMapper<RiskUserRecord> {
    RiskUserRecord selectByGroupIdUserId(@Param("groupId") long groupId, @Param("userId") long userId);
    RiskUserRecord selectByGroupIdMobile(@Param("groupId") long groupId, @Param("mobile") String userId);
}
