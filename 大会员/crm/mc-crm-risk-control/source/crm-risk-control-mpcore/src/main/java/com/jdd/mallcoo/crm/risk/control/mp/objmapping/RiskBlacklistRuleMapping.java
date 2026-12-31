package com.jdd.mallcoo.crm.risk.control.mp.objmapping;

import com.jdd.mallcoo.crm.risk.control.entity.RiskBlacklistRule;
import com.jdd.mallcoo.crm.risk.control.mp.domain.RiskBlacklistRulePageParam;
import com.jdd.mallcoo.crm.risk.control.mp.domain.RiskBonusRulePageParam;
import com.jdd.mallcoo.risk.control.mp.contract.request.RiskBlacklistRulePageRequest;
import com.jdd.mallcoo.risk.control.mp.contract.request.RiskBonusRulePageRequest;
import com.jdd.mallcoo.risk.control.mp.contract.response.dto.RiskBlacklistRulePageDTO;
import org.mapstruct.Mapper;
import org.mapstruct.factory.Mappers;

@Mapper
public interface RiskBlacklistRuleMapping {
    RiskBlacklistRuleMapping INSTANCE = Mappers.getMapper(RiskBlacklistRuleMapping.class);

    RiskBlacklistRulePageParam toPageParam(RiskBlacklistRulePageRequest request);

    RiskBlacklistRulePageDTO toWrapperDTO(RiskBlacklistRule obj);

}
