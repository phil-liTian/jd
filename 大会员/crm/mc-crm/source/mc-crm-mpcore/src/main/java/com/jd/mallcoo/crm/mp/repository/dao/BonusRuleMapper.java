package com.jd.mallcoo.crm.mp.repository.dao;

import com.baomidou.mybatisplus.core.mapper.BaseMapper;
import com.jd.mallcoo.crm.mp.domain.BonusRulePageParam;
import com.jd.mallcoo.crm.pojo.BonusRule;
import org.apache.ibatis.annotations.Param;

import java.util.List;

/**
 * @author gelian
 * @date 2020/9/8 16:15
 */
public interface BonusRuleMapper extends BaseMapper<BonusRule> {

    /**
     * 获取指定项目的消费积分规则列表，支持分页
     *
     * @param param
     * @return
     */
    List<BonusRule> selectList(BonusRulePageParam param);

    /**
     * 获取指定项目的消费积分规则列表的数量
     *
     * @param param
     * @return
     */
    Long countPage(BonusRulePageParam param);

    /**
     * 获取指定项目下同级的所有消费积分规则配置
     *
     * @param groupId   集团Id
     * @param projectId 项目Id
     * @param ruleLevel 层级
     * @return
     */
    List<BonusRule> selectListByProjectAndRuleLevel(@Param("groupId") Long groupId, @Param("projectId") Long projectId, @Param("ruleLevel") Integer ruleLevel);

    /**
     * 根据会员卡类型获取规则列表
     *
     * @param groupId       集团Id
     * @param projectId     项目Id
     * @param cardConfigIds 会员卡类型集合
     * @return
     */
    List<BonusRule> selectListByCardIds(@Param("groupId") Long groupId, @Param("projectId") Long projectId, @Param("cardConfigIds") List<Long> cardConfigIds);

    ///**
    // * 编辑指定消费积分规则
    // *
    // * @param bonusRule 消费积分规则实体
    // * @return
    // */
    //int updateInfo(BonusRule bonusRule);
}
