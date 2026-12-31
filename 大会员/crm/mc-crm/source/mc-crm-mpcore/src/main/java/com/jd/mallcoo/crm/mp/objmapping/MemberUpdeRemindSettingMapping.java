package com.jd.mallcoo.crm.mp.objmapping;

import com.jd.mallcoo.crm.mp.contract.request.MemberDeRemindRuleRequestResponse;
import com.jd.mallcoo.crm.mp.contract.request.MemberUpRemindRuleRequest;
import com.jd.mallcoo.crm.mp.contract.request.MemberUpdeRemindSettingUpdateRequest;
import com.jd.mallcoo.crm.mp.contract.response.dto.MemberUpRemindRuleDTO;
import com.jd.mallcoo.crm.mp.contract.response.dto.MemberUpdeRemindSettingDTO;
import com.jd.mallcoo.crm.mp.domain.*;
import com.jd.mallcoo.crm.pojo.MemberUpdeRemindSetting;
import com.jd.mallcoo.crm.pojo.json.MallCardDeRemindRuleSetting;
import com.jd.mallcoo.framework.utils.JsonUtil;
import org.mapstruct.Mapper;
import org.mapstruct.Mapping;
import org.mapstruct.Mappings;
import org.mapstruct.factory.Mappers;
import org.springframework.util.CollectionUtils;

import java.util.ArrayList;
import java.util.List;

/**
 * @author YUANCHENGMAN
 * @date 2020-09-09
 */
@Mapper
public interface MemberUpdeRemindSettingMapping {

    MemberUpdeRemindSettingMapping INSTANCE = Mappers.getMapper(MemberUpdeRemindSettingMapping.class);

    MemberUpdeRemindSetting toEntity(MemberUpdeRemindSettingUpdateParam param);

    MemberUpdeRemindSettingUpdateParam toParam(MemberUpdeRemindSettingUpdateRequest request);

    MemberUpRemindRule toUpRule(MemberUpRemindRuleRequest request);

    MemberDeRemindRule toDeRule(MemberDeRemindRuleRequestResponse request);

    @Mappings({
            @Mapping(source = "upRemindRuleList", target = "upRemindRuleList", ignore = true)
    })
    MemberUpdeRemindSettingDTO toDTO(MemberUpdeRemindSetting setting);

    default String list2JsonUp(List<MemberUpRemindRule> rules) {
        return JsonUtil.serialize(rules);
    }

    default String list2JsonDe(List<MemberDeRemindRule> rules) {
        return JsonUtil.serialize(rules);
    }

    default List<MemberUpRemindRuleRequest> string2ListObjectUp(String value) {
        return JsonUtil.json2List(value, MemberUpRemindRuleRequest.class);
    }

    default List<MemberDeRemindRuleRequestResponse> string2ListObjectDe(String value) {
        return JsonUtil.json2List(value, MemberDeRemindRuleRequestResponse.class);
    }

    MemberUpdeRemindSettingWrapper toWrapper(MemberUpdeRemindSetting setting);

    MemberUpRemindRuleDTO toRuleDTO(MallCardUpRemindRuleSettingWrapper wrapper);

    default MemberUpdeRemindSettingDTO toWrapperDTO(MemberUpdeRemindSettingWrapper setting) {
        if (setting == null) {
            return null;
        }

        MemberUpdeRemindSettingDTO dto = new MemberUpdeRemindSettingDTO();
        dto.setId(setting.getId());
        dto.setGroupId(setting.getGroupId());
        dto.setMemberPoolId(setting.getMemberPoolId());
        dto.setUpRemindSwitch(setting.getUpRemindSwitch());
        dto.setDeRemindSwitch(setting.getDeRemindSwitch());

        List<MemberDeRemindRuleRequestResponse> deRemindRules = new ArrayList<>();
        if (!CollectionUtils.isEmpty(setting.getDeRemindRuleList())) {
            for (MallCardDeRemindRuleSetting item : setting.getDeRemindRuleList()) {
                MemberDeRemindRuleRequestResponse res = new MemberDeRemindRuleRequestResponse();
                res.setDayNum(item.getDayNum());
                res.setTimes(item.getTimes());
                deRemindRules.add(res);
            }
        }
        dto.setDeRemindRuleList(deRemindRules);

        List<MemberUpRemindRuleDTO> upRemindRules = new ArrayList<>();
        if (!CollectionUtils.isEmpty(setting.getUpRemindRuleList())) {
            for (MallCardUpRemindRuleSettingWrapper item : setting.getUpRemindRuleList()) {
                MemberUpRemindRuleDTO res = new MemberUpRemindRuleDTO();
                res.setRuleId(item.getRuleId());
                res.setCurrentMccId(item.getCurrentMccId());
                res.setCurrentMccTitle(item.getCurrentMccTitle());
                res.setPositionMccId(item.getPositionMccId());
                res.setPositionMccTitle(item.getPositionMccTitle());
                res.setSubConditions(item.getSubConditions());
                res.setConditionType(item.getConditionType());
                upRemindRules.add(res);
            }
        }
        dto.setUpRemindRuleList(upRemindRules);

        return dto;
    }
}
