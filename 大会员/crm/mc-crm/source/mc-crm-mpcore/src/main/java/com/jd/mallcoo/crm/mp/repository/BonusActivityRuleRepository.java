package com.jd.mallcoo.crm.mp.repository;

import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jd.mallcoo.crm.mp.aspect.AutoFill;
import com.jd.mallcoo.crm.mp.aspect.AutoFillTypeEnum;
import com.jd.mallcoo.crm.mp.domain.BonusActivityRulePageParam;
import com.jd.mallcoo.crm.mp.repository.dao.BonusActivityRuleMapper;
import com.jd.mallcoo.crm.pojo.BonusActivityRule;
import org.springframework.stereotype.Repository;

import javax.annotation.Resource;
import java.math.BigDecimal;
import java.util.ArrayList;
import java.util.List;

/**
 * @author YUANCHENGMAN
 * @date 2020-10-28
 */
@Repository
public class BonusActivityRuleRepository extends ServiceImpl<BonusActivityRuleMapper, BonusActivityRule> {

    @Resource
    private BonusActivityRuleMapper mapper;

    @AutoFill
    public boolean insert(BonusActivityRule bonusActivityRule) {
        if (bonusActivityRule.getAdditionalGiveBonusMax() == null) {
            bonusActivityRule.setAdditionalGiveBonusMax(new BigDecimal("0.00"));
        }
        if(bonusActivityRule.getPayTypeList()==null || bonusActivityRule.getPayTypeList().size()==0)
        {
            //未配置时，支付方式默认全选
            bonusActivityRule.setAllPayType(1);
            bonusActivityRule.setPayTypeList(new ArrayList<>());
        }
        return super.save(bonusActivityRule);
    }

    @Override
    @AutoFill(autoFillType = AutoFillTypeEnum.UPDATE)
    public boolean updateById(BonusActivityRule bonusActivityRule) {
        return super.updateById(bonusActivityRule);
    }

    public List<BonusActivityRule> selectPage(BonusActivityRulePageParam param) {
        return mapper.selectPage(param);
    }

    public Long countPage(BonusActivityRulePageParam param) {
        return mapper.countPage(param);
    }

    public BonusActivityRule selectById(Long id) {
        return mapper.selectById(id);
    }

    /**
     * 编辑指定消费积分活动规则
     *
     * @param bonusActivityRule 消费积分活动规则实体
     * @return
     */
    @AutoFill(autoFillType = AutoFillTypeEnum.UPDATE)
    public int updateInfo(BonusActivityRule bonusActivityRule) {
        if (bonusActivityRule.getAdditionalGiveBonusMax() == null) {
            bonusActivityRule.setAdditionalGiveBonusMax(new BigDecimal("0.00"));
        }
        if(bonusActivityRule.getPayTypeList()==null || bonusActivityRule.getPayTypeList().size()==0)
        {
            //未配置时，支付方式默认全选
            bonusActivityRule.setAllPayType(1);
            bonusActivityRule.setPayTypeList(new ArrayList<>());
        }
        return mapper.updateInfo(bonusActivityRule);
    }
}
