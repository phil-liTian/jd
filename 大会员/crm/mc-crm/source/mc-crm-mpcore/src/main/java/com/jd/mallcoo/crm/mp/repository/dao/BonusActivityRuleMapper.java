package com.jd.mallcoo.crm.mp.repository.dao;

import com.baomidou.mybatisplus.core.mapper.BaseMapper;
import com.jd.mallcoo.crm.mp.domain.BonusActivityRulePageParam;
import com.jd.mallcoo.crm.pojo.BonusActivityRule;
import org.apache.ibatis.annotations.Param;

import java.util.List;

/**
 * @author gelian
 * @date 2020/9/10 17:20
 */
public interface BonusActivityRuleMapper extends BaseMapper<BonusActivityRule> {
    /**
     * 获取指定项目的消费积分活动规则列表，支持分页
     *
     * @param param
     * @return
     */
    List<BonusActivityRule> selectPage(BonusActivityRulePageParam param);

    /**
     * 获取指定项目的消费积分活动规则列表的数量
     *
     * @param param
     * @return
     */
    Long countPage(BonusActivityRulePageParam param);

    /**
     * 获取指定的消费积分活动规则明细
     *
     * @param id 消费积分活动规则主键Id
     * @return
     */
    BonusActivityRule selectById(@Param("id") Long id);

    /**
     * 编辑指定消费积分活动规则
     *
     * @param bonusActivityRule 消费积分活动规则实体
     * @return
     */
    int updateInfo(BonusActivityRule bonusActivityRule);
}
