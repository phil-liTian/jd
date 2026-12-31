package com.jd.mallcoo.crm.objmapping;

import java.time.LocalDateTime;

import com.jd.mallcoo.crm.contract.response.dto.BonusActivityRuleInfoDTO;
import com.jd.mallcoo.crm.domain.BonusCenterEntity;
import com.jd.mallcoo.crm.message.model.BonusActivityRuleInfoEvent;
import com.jd.mallcoo.crm.message.model.ConsumeBonusEvent;
import org.mapstruct.Mapper;
import org.mapstruct.factory.Mappers;
import org.springframework.util.CollectionUtils;

import java.math.BigDecimal;
import java.util.ArrayList;
import java.util.List;

/**
 * @author yuanchengman
 * @date 2021-08-27
 */
@Mapper
public interface EventMapping {
    EventMapping INSTANCE = Mappers.getMapper(EventMapping.class);

    default ConsumeBonusEvent toConsumeBonusEvent(BonusCenterEntity entity, BigDecimal updatedBonus, BigDecimal currentBonus, BigDecimal basidConsumeBonus, List<BonusActivityRuleInfoDTO> bonusActivityRuleInfoList) {
        ConsumeBonusEvent event = new ConsumeBonusEvent();
        event.setUserId(entity.getUserID());
        event.setRefId(entity.getConsumeRefId());
        event.setUpdatedBonus(updatedBonus);
        event.setCurrentBonus(currentBonus);
        event.setChangeTime(entity.getBonusTime());
        event.setShopId(entity.getShopID());
        event.setAmount(entity.getCost());
        event.setTradeId(entity.getRefId());
        event.setTradeNo(entity.getTradeNo());
        event.setTradeSerialNo(entity.getTradeSerialNo());
        event.setDeviceId(entity.getDeviceID());
        event.setTradeTime(entity.getTradeTime());
        event.setConsBonusOrigin(entity.getConsBonusOrigin());
        event.setAppChannelId(entity.getAppChannelId());
        event.setAppChannelName(entity.getAppChannelName());
        event.setRemark(entity.getReason());
        event.setBusinessSourceId(entity.getBusinessSourceID());
        event.setBusinessSourceData(entity.getBusinessSourceData());
        event.setCardTypeId(entity.getCardTypeId());
        event.setConsumePhotoList(entity.getConsumePhotoList());
        event.setBasicConsumeBonus(basidConsumeBonus);
        event.setGroupId(entity.getGroupID());
        event.setProjectId(entity.getProjectID());
        List<BonusActivityRuleInfoEvent> bonusActivityRuleInfoEventList = new ArrayList<>();
        if (!CollectionUtils.isEmpty(bonusActivityRuleInfoList)) {
            for (var item : bonusActivityRuleInfoList) {
                BonusActivityRuleInfoEvent bonusActivityRuleInfoEvent = new BonusActivityRuleInfoEvent();
                bonusActivityRuleInfoEvent.setMultiple(item.getMultiple());
                bonusActivityRuleInfoEvent.setBonus(item.getBonus());
                bonusActivityRuleInfoEvent.setmBonusActivityRuleId(item.getmBonusActivityRuleId());
                bonusActivityRuleInfoEvent.setRuleName(item.getRuleName());
                bonusActivityRuleInfoEvent.setEnjoyAlone(item.getEnjoyAlone());
                bonusActivityRuleInfoEvent.setActivityClearTimeType(item.getActivityClearTimeType());
                bonusActivityRuleInfoEvent.setBonusClearTime(item.getBonusClearTime());
                bonusActivityRuleInfoEvent.setAdditionalGiveBonusMax(item.getAdditionalGiveBonusMax());
                bonusActivityRuleInfoEvent.setBasicsBonus(item.getBasicsBonus());
                bonusActivityRuleInfoEvent.setAdditionalBonus(item.getAdditionalBonus());
                bonusActivityRuleInfoEvent.setBonusType(item.getBonusType());
                bonusActivityRuleInfoEventList.add(bonusActivityRuleInfoEvent);
            }
        }
        event.setBonusActivityRuleInfoList(bonusActivityRuleInfoEventList);
        return event;
    }
}
