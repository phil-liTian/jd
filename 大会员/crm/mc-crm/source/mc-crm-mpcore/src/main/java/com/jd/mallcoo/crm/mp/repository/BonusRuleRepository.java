package com.jd.mallcoo.crm.mp.repository;

import cn.hutool.core.collection.CollUtil;
import cn.hutool.core.lang.Tuple;
import cn.hutool.core.util.StrUtil;
import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jd.mallcoo.crm.mp.aspect.AutoFill;
import com.jd.mallcoo.crm.mp.aspect.AutoFillTypeEnum;
import com.jd.mallcoo.crm.mp.domain.BonusRulePageParam;
import com.jd.mallcoo.crm.mp.repository.dao.BonusRuleMapper;
import com.jd.mallcoo.crm.pojo.BonusRule;
import org.springframework.stereotype.Repository;
import org.springframework.util.CollectionUtils;

import javax.annotation.Resource;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;
import java.util.stream.Collectors;

/**
 * @author YUANCHENGMAN
 * @date 2020-10-28
 */
@Repository
public class BonusRuleRepository extends ServiceImpl<BonusRuleMapper, BonusRule> {

    @Resource
    private BonusRuleMapper mapper;

    @AutoFill(autoFillType = AutoFillTypeEnum.INSERT)
    public boolean insert(BonusRule bonusRule) {
        return super.save(bonusRule);
    }

    @Override
    @AutoFill(autoFillType = AutoFillTypeEnum.UPDATE)
    public boolean updateById(BonusRule bonusRule) {
        return super.updateById(bonusRule);
    }

    public Tuple selectPage(BonusRulePageParam param) {
        List<BonusRule> list = mapper.selectList(param);

        if (StrUtil.isNotBlank(param.getCategoryId())) {
            list = list.stream().filter(t -> CollUtil.isNotEmpty(t.getCategoryList()) && t.getCategoryList().contains(Long.valueOf(param.getCategoryId()))
                    || CollUtil.isNotEmpty(t.getCategoryDoubleList()) && t.getCategoryDoubleList().stream().anyMatch(p -> p.getCategoryId().equals(Long.valueOf(param.getCategoryId())))
            ).collect(Collectors.toList());
        }
        if (CollUtil.isNotEmpty(param.getShopIds())) {
            for (String shopId : param.getShopIds()) {
                list = list.stream().filter(t -> t.getShopList().contains(Long.valueOf(shopId)))
                        .collect(Collectors.toList());
            }
        }
        if (StrUtil.isNotBlank(param.getSubCategoryId())) {
            list = list.stream().filter(t -> CollUtil.isNotEmpty(t.getCategoryDoubleList()) && t.getCategoryDoubleList().stream()
                    .anyMatch(p -> p.getSubCategoryId() != null && p.getSubCategoryId().contains(Long.valueOf(param.getSubCategoryId()))
                            || p.getSubCategoryId() == null && param.getCategoryId() != null && Long.valueOf(param.getCategoryId()).equals(p.getCategoryId())))
                    .collect(Collectors.toList());
        }
        if (param.getCardConfigId() != null) {
            list = list.stream().filter(t -> t.getMccRuleList().stream().anyMatch(p -> p.getMccId().equals(param.getCardConfigId())))
                    .collect(Collectors.toList());
        }

        Long totalCount = (long) list.size();
        list = list.stream().skip(param.getSkipCount()).limit(param.getPageSize()).collect(Collectors.toList());

        return new Tuple(list, totalCount);
    }

    //public Long countPage(BonusRulePageParam param) {
    //    return mapper.countPage(param);
    //}

    public BonusRule selectById(Long id) {
        return mapper.selectById(id);
    }

    public List<BonusRule> selectListByProjectAndRuleLevel(Long groupId, Long projectId, Integer ruleLevel) {
        return mapper.selectListByProjectAndRuleLevel(groupId, projectId, ruleLevel);
    }

    public List<BonusRule> selectListByCardIds(Long groupId, Long projectId, List<Long> selCardIds) {
        return mapper.selectListByCardIds(groupId, projectId, selCardIds);
    }

    /**
     * 编辑指定消费积分规则
     *
     * @param bonusRule 消费积分规则实体
     * @return
     */
    @AutoFill(autoFillType = AutoFillTypeEnum.UPDATE)
    public int updateInfo(BonusRule bonusRule) {
        BonusRule rule = new BonusRule();
        rule.setId(bonusRule.getId());
        rule.setRuleName(bonusRule.getRuleName());
        rule.setEffectiveTime(bonusRule.getEffectiveTime());
        rule.setIsSimpleRuleMode(bonusRule.getIsSimpleRuleMode());
        rule.setComputingMode(bonusRule.getComputingMode());
        rule.setMccRuleList(CollectionUtils.isEmpty(bonusRule.getMccRuleList()) ? new ArrayList<>() : bonusRule.getMccRuleList());
        rule.setCategoryList(CollectionUtils.isEmpty(bonusRule.getCategoryList()) ? new ArrayList<>() : bonusRule.getCategoryList());
        rule.setCategoryList(CollectionUtils.isEmpty(bonusRule.getShopList()) ? new ArrayList<>() : bonusRule.getCategoryList());
        rule.setRuleItemList(CollectionUtils.isEmpty(bonusRule.getRuleItemList()) ? new ArrayList<>() : bonusRule.getRuleItemList());
        rule.setUpdaterId(bonusRule.getUpdaterId());
        rule.setUpdater(bonusRule.getUpdater());
        rule.setUpdateTime(LocalDateTime.now());
        return mapper.updateById(bonusRule);
    }
}
