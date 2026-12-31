package com.jdd.mallcoo.crm.risk.control.mp.objmapping;

import com.jdd.mallcoo.crm.risk.control.entity.RiskUserHistory;
import com.jdd.mallcoo.crm.risk.control.mp.domain.RiskUserHistoryPageParam;
import com.jdd.mallcoo.risk.control.common.Page;
import com.jdd.mallcoo.risk.control.mp.contract.request.RiskUserHistoryPageRequest;
import com.jdd.mallcoo.risk.control.mp.contract.response.dto.RiskUserHistoryDTO;
import org.mapstruct.Mapper;
import org.mapstruct.Mapping;
import org.mapstruct.factory.Mappers;

import java.util.List;

/**
 * @author YUANCHENGMAN
 * @date 2020-12-02
 */
@Mapper
public interface RiskUserHistoryMapping {
    RiskUserHistoryMapping INSTANCE = Mappers.getMapper(RiskUserHistoryMapping.class);

    @Mapping(target = "ruleIds",ignore = true)
    RiskUserHistoryDTO toDTO(RiskUserHistory data);

    RiskUserHistoryPageParam toPageParam(RiskUserHistoryPageRequest request);

    List<RiskUserHistoryDTO> toDTOList(List<RiskUserHistory> list);
}
