package com.jdd.mallcoo.crm.risk.control.mp.objmapping;

import com.jdd.mallcoo.crm.risk.control.entity.RiskUserAuditHistory;
import com.jdd.mallcoo.crm.risk.control.entity.json.RiskConsume;
import com.jdd.mallcoo.crm.risk.control.mp.domain.RiskUserAuditHistoryPageParam;
import com.jdd.mallcoo.risk.control.common.Page;
import com.jdd.mallcoo.risk.control.mp.contract.request.RiskUserAuditHistoryPageRequest;
import com.jdd.mallcoo.risk.control.mp.contract.response.dto.RiskConsumeDTO;
import com.jdd.mallcoo.risk.control.mp.contract.response.dto.RiskUserAuditHistoryDTO;
import org.mapstruct.Mapper;
import org.mapstruct.factory.Mappers;

import java.util.List;

/**
 * @author YUANCHENGMAN
 * @date 2020-12-02
 */
@Mapper
public interface RiskUserAuditHistoryMapping {
    RiskUserAuditHistoryMapping INSTANCE = Mappers.getMapper(RiskUserAuditHistoryMapping.class);

    RiskUserAuditHistoryDTO toDTO(RiskUserAuditHistory data);

    Page<RiskUserAuditHistoryDTO> toPageDTO(Page<RiskUserAuditHistory> pageData);

    RiskUserAuditHistoryPageParam toPageParam(RiskUserAuditHistoryPageRequest request);

    List<RiskUserAuditHistoryDTO> toDTOList(List<RiskUserAuditHistory> list);

    RiskConsumeDTO toRiskConsumeDTO(RiskConsume data);
}
