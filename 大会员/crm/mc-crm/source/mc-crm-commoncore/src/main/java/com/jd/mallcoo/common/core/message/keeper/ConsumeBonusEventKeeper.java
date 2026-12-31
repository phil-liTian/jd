package com.jd.mallcoo.common.core.message.keeper;

import java.math.BigDecimal;
import java.time.LocalDateTime;

import com.jd.mallcoo.common.core.objmapping.EventMapping;
import com.jd.mallcoo.crm.common.encode.UrlEncode;
import com.jd.mallcoo.crm.enums.MessageTypeEnum;
import com.jd.mallcoo.crm.message.api.BonusActivityRuleInfoApiEvent;
import com.jd.mallcoo.crm.message.api.ConsumeBonusApiEvent;
import com.jd.mallcoo.crm.message.model.ConsumeBonusEvent;
import com.jd.mallcoo.crm.message.mq.BonusActivityRuleInfoMqEvent;
import com.jd.mallcoo.crm.message.mq.ConsumeBonusMqEvent;
import org.springframework.stereotype.Component;
import org.springframework.util.CollectionUtils;

import java.util.ArrayList;
import java.util.List;

/**
 * 消费积分事件处理者。
 *
 * @author yuanchengman
 * @date 2021-08-26
 */
@Component
public class ConsumeBonusEventKeeper extends AbstractMessageKeeper<ConsumeBonusEvent, ConsumeBonusMqEvent, ConsumeBonusApiEvent> {

    @Override
    public MessageTypeEnum getMessageType() {
        return MessageTypeEnum.CONSUME_BONUS_EVENT;
    }

    @Override
    protected ConsumeBonusMqEvent toMqMsg(ConsumeBonusEvent event) {
        ConsumeBonusMqEvent mqEvent = EventMapping.INSTANCE.toConsumeBonusMqEvent(event);
        if (mqEvent != null) {
            mqEvent.setUserRefId(getUserRefId(mqEvent.getUserId()));
            List<BonusActivityRuleInfoMqEvent> bonusActivityRuleInfoMqEventList = new ArrayList<>();
            if (!CollectionUtils.isEmpty(event.getBonusActivityRuleInfoList())) {
                for (var item : event.getBonusActivityRuleInfoList()) {
                    BonusActivityRuleInfoMqEvent bonusActivityRuleInfoMqEvent = new BonusActivityRuleInfoMqEvent();
                    bonusActivityRuleInfoMqEvent.setMultiple(item.getMultiple());
                    bonusActivityRuleInfoMqEvent.setBonus(item.getBonus());
                    bonusActivityRuleInfoMqEvent.setmBonusActivityRuleId(item.getmBonusActivityRuleId());
                    bonusActivityRuleInfoMqEvent.setRuleName(item.getRuleName());
                    bonusActivityRuleInfoMqEvent.setEnjoyAlone(item.getEnjoyAlone());
                    bonusActivityRuleInfoMqEvent.setActivityClearTimeType(item.getActivityClearTimeType());
                    bonusActivityRuleInfoMqEvent.setBonusClearTime(item.getBonusClearTime());
                    bonusActivityRuleInfoMqEvent.setAdditionalGiveBonusMax(item.getAdditionalGiveBonusMax());
                    bonusActivityRuleInfoMqEvent.setBasicsBonus(item.getBasicsBonus());
                    bonusActivityRuleInfoMqEvent.setAdditionalBonus(item.getAdditionalBonus());
                    bonusActivityRuleInfoMqEvent.setBonusType(item.getBonusType());
                    bonusActivityRuleInfoMqEventList.add(bonusActivityRuleInfoMqEvent);

                }
            }
            mqEvent.setBonusActivityRuleInfoList(bonusActivityRuleInfoMqEventList);
        }
        return mqEvent;
    }

    @Override
    @UrlEncode
    protected ConsumeBonusApiEvent toApiMsg(ConsumeBonusEvent event) {
        ConsumeBonusApiEvent consumeBonusApiEvent = EventMapping.INSTANCE.toConsumeBonusApiEvent(event);
        if (consumeBonusApiEvent != null) {
            List<BonusActivityRuleInfoApiEvent> bonusActivityRuleInfoApiEventArrayList = new ArrayList<>();
            if (!CollectionUtils.isEmpty(event.getBonusActivityRuleInfoList())) {
                for (var item : event.getBonusActivityRuleInfoList()) {
                    BonusActivityRuleInfoApiEvent bonusActivityRuleInfoApiEvent = new BonusActivityRuleInfoApiEvent();
                    bonusActivityRuleInfoApiEvent.setMultiple(item.getMultiple());
                    bonusActivityRuleInfoApiEvent.setBonus(item.getBonus());
                    bonusActivityRuleInfoApiEvent.setmBonusActivityRuleId(item.getmBonusActivityRuleId());
                    bonusActivityRuleInfoApiEvent.setRuleName(item.getRuleName());
                    bonusActivityRuleInfoApiEvent.setEnjoyAlone(item.getEnjoyAlone());
                    bonusActivityRuleInfoApiEvent.setActivityClearTimeType(item.getActivityClearTimeType());
                    bonusActivityRuleInfoApiEvent.setBonusClearTime(item.getBonusClearTime());
                    bonusActivityRuleInfoApiEvent.setAdditionalGiveBonusMax(item.getAdditionalGiveBonusMax());
                    bonusActivityRuleInfoApiEvent.setBasicsBonus(item.getBasicsBonus());
                    bonusActivityRuleInfoApiEvent.setAdditionalBonus(item.getAdditionalBonus());
                    bonusActivityRuleInfoApiEvent.setBonusType(item.getBonusType());
                    bonusActivityRuleInfoApiEventArrayList.add(bonusActivityRuleInfoApiEvent);
                }
            }
            consumeBonusApiEvent.setBonusActivityRuleInfoList(bonusActivityRuleInfoApiEventArrayList);
        }
        return consumeBonusApiEvent;
    }
}
