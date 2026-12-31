package com.jdd.mallcoo.crm.risk.control.repository.dao;

import com.baomidou.mybatisplus.core.mapper.BaseMapper;
import com.jdd.mallcoo.crm.risk.control.entity.RiskBonusRule;
import org.apache.ibatis.annotations.Param;

import java.time.LocalDateTime;
import java.util.List;

/**
 * <p>
 * 异常积分规则  Mapper 接口
 * </p>
 *
 * @author zzc
 * @since 2020-12-01
 */
public interface RiskBonusRuleMapper extends BaseMapper<RiskBonusRule> {

    List<RiskBonusRule> selectListByGroupIdProjectId(@Param("groupId") Long groupId, @Param("projectId") Long projectId, @Param("actionTime") LocalDateTime actionTime);
}
