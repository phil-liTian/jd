package com.jd.mallcoo.crm.mp.objmapping;

import com.jd.mallcoo.crm.mp.contract.request.GradeChangeRuleUpdateRequest;
import com.jd.mallcoo.crm.mp.contract.response.dto.GradeChangeAvailableConditionDTO;
import com.jd.mallcoo.crm.mp.contract.response.dto.GradeChangeRuleWrapperDTO;
import com.jd.mallcoo.crm.mp.contract.response.dto.GradeConditionSimpleDTO;
import com.jd.mallcoo.crm.mp.domain.GradeChangeAvailableCondition;
import com.jd.mallcoo.crm.mp.domain.GradeChangeRuleUpdateParam;
import com.jd.mallcoo.crm.mp.domain.GradeChangeRuleWrapper;
import com.jd.mallcoo.crm.mp.domain.GradeConditionSimple;
import com.jd.mallcoo.crm.pojo.GradeChangeRule;
import org.mapstruct.Mapper;
import org.mapstruct.factory.Mappers;

import java.util.List;

/**
 * @author YUANCHENGMAN
 * @date 2020-09-03
 */
@Mapper
public interface GradeChangeRuleMapping {
    GradeChangeRuleMapping INSTANCE = Mappers.getMapper(GradeChangeRuleMapping.class);

    GradeConditionSimpleDTO toSimpleConditionDTO(GradeConditionSimple simple);

    List<GradeConditionSimpleDTO> toSimpleConditionDTO(List<GradeConditionSimple> simples);

    List<GradeChangeRuleWrapperDTO> toDTO(List<GradeChangeRuleWrapper> rules);

    List<GradeChangeAvailableConditionDTO> toConditionDTO(List<GradeChangeAvailableCondition> list);

    List<GradeChangeRuleUpdateParam> toParams(List<GradeChangeRuleUpdateRequest> request);
}
