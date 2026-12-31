package com.jd.mallcoo.crm.objmapping;

import com.jd.mallcoo.crm.client.vo.RiskSettingResult;
import com.jd.mallcoo.crm.contract.response.dto.RiskSettingResultDTO;
import org.mapstruct.Mapper;
import org.mapstruct.factory.Mappers;

@Mapper
public interface GroupMapping {
    GroupMapping INSTANCE = Mappers.getMapper(GroupMapping.class);

    RiskSettingResultDTO toRiskSettingResultDTO(RiskSettingResult result);

}
