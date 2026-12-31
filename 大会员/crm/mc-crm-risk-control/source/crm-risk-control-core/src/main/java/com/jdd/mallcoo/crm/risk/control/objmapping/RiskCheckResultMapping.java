package com.jdd.mallcoo.crm.risk.control.objmapping;

import com.jdd.mallcoo.crm.risk.control.contract.request.RiskCheckResultDTO;
import com.jdd.mallcoo.crm.risk.control.contract.request.RiskSettingResultDTO;
import com.jdd.mallcoo.crm.risk.control.entity.RiskSetting;
import com.jdd.mallcoo.crm.risk.control.enums.RiskBonusHandleTypeEnum;
import com.jdd.mallcoo.crm.risk.control.service.riskcheck.RiskCheckResult;
import org.mapstruct.Mapper;
import org.mapstruct.factory.Mappers;

/**
 * @author yuanchengman
 * @date 2020-12-29
 */
@Mapper
public interface RiskCheckResultMapping {
    RiskCheckResultMapping INSTANCE = Mappers.getMapper(RiskCheckResultMapping.class);

    default Integer toIntEnum(RiskBonusHandleTypeEnum source) {
        if (source == null) {
            return null;
        }
        return source.getCode();
    }

    RiskCheckResultDTO toDTO(RiskCheckResult result);

    RiskSettingResultDTO toRiskSettingDTO(RiskSetting res);

}
