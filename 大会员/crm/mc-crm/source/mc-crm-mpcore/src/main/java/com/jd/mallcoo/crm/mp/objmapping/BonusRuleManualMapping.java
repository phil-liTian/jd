package com.jd.mallcoo.crm.mp.objmapping;

import com.alibaba.fastjson.JSON;
import com.jd.mallcoo.crm.common.utils.BooleanIntegerMapper;
import com.jd.mallcoo.crm.mp.contract.response.dto.BonusRule.*;
import com.jd.mallcoo.crm.pojo.BonusActivityRule;
import com.jd.mallcoo.crm.pojo.BonusRule;
import com.jd.mallcoo.crm.pojo.MemberCardConfig;
import com.jd.mallcoo.crm.pojo.json.BarShopMallCategory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Component;

import java.sql.Date;
import java.time.ZoneId;
import java.util.ArrayList;
import java.util.LinkedHashMap;
import java.util.List;
import java.util.stream.Collectors;

/**
 * @author gelian
 * @date 2020/9/9 14:59
 */
@Component
public class BonusRuleManualMapping {

    @Autowired
    private BooleanIntegerMapper booleanIntegerMapper;

    //region 消费积分规则

    public BonusRuleDTO toBonusRuleDTO(BonusRule bonusRule){
        BonusRuleDTO bonusRuleDTO = new BonusRuleDTO();
        bonusRuleDTO.setId(bonusRule.getId());
        bonusRuleDTO.setGroupId(bonusRule.getGroupId());
        bonusRuleDTO.setBonusPoolId(bonusRule.getBonusPoolId());
        bonusRuleDTO.setProjectId(bonusRule.getProjectId());
        bonusRuleDTO.setRuleName(bonusRule.getRuleName());
        bonusRuleDTO.setRuleLevel(bonusRule.getRuleLevel());
        bonusRuleDTO.setEffectiveTime(bonusRule.getEffectiveTime());
        bonusRuleDTO.setIsSimpleRuleMode(booleanIntegerMapper.integerToBoolean(bonusRule.getIsSimpleRuleMode()));
        bonusRuleDTO.setComputingMode(bonusRule.getComputingMode());
        bonusRuleDTO.setDesc(bonusRule.getMbrDesc());
        bonusRuleDTO.setUpdater(bonusRule.getUpdater());
        bonusRuleDTO.setUpdateTime(bonusRule.getUpdateTime());
        bonusRuleDTO.setBizStatus(bonusRule.getBizStatus());


        return bonusRuleDTO;
    }

    public List<BonusRuleDTO> toBonusRuleDTOs(List<BonusRule> bonusRules){
        if(bonusRules == null){
            return null;
        }
        List<BonusRuleDTO> bonusRuleDTOS = new ArrayList<>();
        bonusRules.forEach(bonusRule ->{
            BonusRuleDTO bonusRuleDTO = toBonusRuleDTO(bonusRule);
            bonusRuleDTOS.add(bonusRuleDTO);
        });

        return bonusRuleDTOS;
    }

    //endregion

    //region 消费积分活动规则

    public BonusActivityRuleDTO toBonusActivityRuleDTO(BonusActivityRule bonusActivityRule){
        BonusActivityRuleDTO bonusActivityRuleDTO = new BonusActivityRuleDTO();
        bonusActivityRuleDTO.setId(bonusActivityRule.getId());
        bonusActivityRuleDTO.setGroupId(bonusActivityRule.getGroupId());
        bonusActivityRuleDTO.setBonusPoolId(bonusActivityRule.getBonusPoolId());
        bonusActivityRuleDTO.setProjectId(bonusActivityRule.getProjectId());
        bonusActivityRuleDTO.setRuleName(bonusActivityRule.getRuleName());
        bonusActivityRuleDTO.setStartTime(bonusActivityRule.getStartTime());
        bonusActivityRuleDTO.setEndTime(bonusActivityRule.getEndTime());
        bonusActivityRule.setIsFilialBirthday(bonusActivityRule.getIsFilialBirthday());
        bonusActivityRuleDTO.setEnjoyAlone(booleanIntegerMapper.integerToBoolean(bonusActivityRule.getEnjoyAlone()));
        bonusActivityRuleDTO.setMultiple(bonusActivityRule.getMultiple());
        bonusActivityRuleDTO.setUpdater(bonusActivityRule.getUpdater());
        bonusActivityRuleDTO.setUpdateTime(bonusActivityRule.getUpdateTime());
        bonusActivityRuleDTO.setBizStatus(bonusActivityRule.getBizStatus());

        return bonusActivityRuleDTO;
    }

    public BonusActivityRuleDetailDTO toBonusActivityRuleDetailDTO(BonusActivityRule bonusActivityRule){
        BonusActivityRuleDetailDTO ruleDTO = new BonusActivityRuleDetailDTO();
        ruleDTO.setAdditionalGiveBonusMax(bonusActivityRule.getAdditionalGiveBonusMax());
        ruleDTO.setId(bonusActivityRule.getId());
        ruleDTO.setGroupId(bonusActivityRule.getGroupId());
        ruleDTO.setBonusPoolId(bonusActivityRule.getBonusPoolId());
        ruleDTO.setProjectId(bonusActivityRule.getProjectId());
        ruleDTO.setRuleName(bonusActivityRule.getRuleName());
        ruleDTO.setStartTime(bonusActivityRule.getStartTime());
        ruleDTO.setEndTime(bonusActivityRule.getEndTime());
        ruleDTO.setJoinTimeType(bonusActivityRule.getJoinTimeType());
        ruleDTO.setJoinTimeDetail(bonusActivityRule.getJoinTimeDetail());
        ruleDTO.setIsBirthday(booleanIntegerMapper.integerToBoolean(bonusActivityRule.getIsBirthday()));
        ruleDTO.setBirthdayType(bonusActivityRule.getBirthdayType());
        ruleDTO.setIsFilialBirthday(booleanIntegerMapper.integerToBoolean(bonusActivityRule.getIsFilialBirthday()));
        ruleDTO.setFilialBirthdayType(bonusActivityRule.getFilialBirthdayType());
        ruleDTO.setMccIdList(bonusActivityRule.getMccIdList());
        ruleDTO.setEnjoyAlone(booleanIntegerMapper.integerToBoolean(bonusActivityRule.getEnjoyAlone()));
        ruleDTO.setMultiple(bonusActivityRule.getMultiple());
        ruleDTO.setActivityClearTimeType(bonusActivityRule.getActivityClearTimeType());
        ruleDTO.setActivityClearTime(bonusActivityRule.getActivityClearTime());
        ruleDTO.setClearDelayDays(bonusActivityRule.getClearDelayDays());
        ruleDTO.setIsLimiteNum(booleanIntegerMapper.integerToBoolean(bonusActivityRule.getIsLimiteNum()));
        ruleDTO.setLimiteType(bonusActivityRule.getLimiteType());
        ruleDTO.setLimiteNum(bonusActivityRule.getLimiteNum());
        ruleDTO.setAllPayType(bonusActivityRule.getAllPayType());
        ruleDTO.setPayTypeList(bonusActivityRule.getPayTypeList());

        ruleDTO.setExternalSystems(BonusRuleMapping.INSTANCE.toExternalSystemDTOS(bonusActivityRule.getExternalSystemList()));

        return ruleDTO;
    }

    //endregion
}
