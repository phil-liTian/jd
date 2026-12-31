package com.jdd.mallcoo.crm.risk.control.objmapping;

import com.jdd.mallcoo.crm.risk.control.contract.request.RiskConsumeRequest;
import com.jdd.mallcoo.crm.risk.control.contract.request.RiskUserAuditHistoryInsertRequest;
import com.jdd.mallcoo.crm.risk.control.entity.RiskUserAuditHistory;
import com.jdd.mallcoo.crm.risk.control.entity.json.RiskConsume;
import org.mapstruct.Mapper;
import org.mapstruct.factory.Mappers;

/**
 * @author YUANCHENGMAN
 * @date 2020-12-03
 */
@Mapper
public interface RiskUserAuditHistoryMapping {
    RiskUserAuditHistoryMapping INSTANCE = Mappers.getMapper(RiskUserAuditHistoryMapping.class);

    RiskUserAuditHistory toEntity(RiskUserAuditHistoryInsertRequest request);

    RiskConsume toRiskConsume(RiskConsumeRequest request);
}
