package com.jd.mallcoo.crm.repository.dao;

import com.baomidou.mybatisplus.core.mapper.BaseMapper;
import com.jd.mallcoo.crm.domain.ConsBonusLimitRuleEntity;
import com.jd.mallcoo.crm.pojo.ConsBonusLimitRule;
import org.apache.ibatis.annotations.Param;

import java.util.List;

/**
 * <p>
 * 消费积分上限规则表 Mapper 接口
 * </p>
 *
 * @author zzp
 * @since 2024-05-09
 */
public interface ConsBonusLimitRuleMapper extends BaseMapper<ConsBonusLimitRule> {
    /**
     *  查询所有匹配的规则
     */
    List<ConsBonusLimitRuleEntity> GetConsBonusLimitRuleList(@Param("projectId") Long projectId, @Param("memberCardConfigId") Long memberCardConfigId,
                                                             @Param("categoryId") Long categoryId, @Param("shopId") Long shopId);
}
