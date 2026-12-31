package com.jdd.mallcoo.crm.risk.control.mp.objmapping;

import com.jdd.mallcoo.crm.risk.control.entity.RiskBonusRule;
import com.jdd.mallcoo.crm.risk.control.mp.domain.RiskBonusRulePageParam;
import com.jdd.mallcoo.risk.control.mp.contract.request.RiskBonusRuleInsertRequest;
import com.jdd.mallcoo.risk.control.mp.contract.request.RiskBonusRulePageRequest;
import com.jdd.mallcoo.risk.control.mp.contract.request.RiskBonusRuleUpdateRequest;
import com.jdd.mallcoo.risk.control.mp.contract.response.dto.RiskBonusRuleWrapperDTO;
import org.mapstruct.Mapper;
import org.mapstruct.factory.Mappers;

/**
 * @author YUANCHENGMAN
 * @date 2020-12-02
 */
@Mapper
public interface RiskBonusRuleMapping {
    RiskBonusRuleMapping INSTANCE = Mappers.getMapper(RiskBonusRuleMapping.class);

    RiskBonusRulePageParam toPageParam(RiskBonusRulePageRequest request);

    RiskBonusRule toEntity(RiskBonusRuleInsertRequest request);

    RiskBonusRule toEntityByUpdate(RiskBonusRuleUpdateRequest request);

    RiskBonusRuleWrapperDTO toWrapperDTO(RiskBonusRule riskBonusRule);
}
