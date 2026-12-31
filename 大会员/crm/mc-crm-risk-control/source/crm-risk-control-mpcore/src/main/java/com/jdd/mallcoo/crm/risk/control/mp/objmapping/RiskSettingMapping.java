package com.jdd.mallcoo.crm.risk.control.mp.objmapping;

import com.jdd.mallcoo.crm.risk.control.entity.RiskSetting;
import com.jdd.mallcoo.risk.control.mp.contract.request.RiskSettingInsertOrUpdateRequest;
import com.jdd.mallcoo.risk.control.mp.contract.response.dto.RiskSettingDTO;
import org.mapstruct.Mapper;
import org.mapstruct.factory.Mappers;

/**
 * @author YUANCHENGMAN
 * @date 2020-12-02
 */
@Mapper
public interface RiskSettingMapping {
    RiskSettingMapping INSTANCE = Mappers.getMapper(RiskSettingMapping.class);

    RiskSettingDTO toDTO(RiskSetting riskSetting);

    RiskSetting toEntity(RiskSettingInsertOrUpdateRequest request);
}
