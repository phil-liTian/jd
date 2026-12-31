package com.jdd.mallcoo.crm.risk.control.mp.objmapping;

import com.jdd.mallcoo.crm.risk.control.entity.RiskUserRecord;
import com.jdd.mallcoo.crm.risk.control.mp.domain.RiskUserRecordPageParam;
import com.jdd.mallcoo.risk.control.common.Page;
import com.jdd.mallcoo.risk.control.mp.contract.request.RiskUserRecordPageRequest;
import com.jdd.mallcoo.risk.control.mp.contract.response.dto.RiskUserRecordDTO;
import org.mapstruct.Mapper;
import org.mapstruct.Mapping;
import org.mapstruct.factory.Mappers;

import java.util.List;

/**
 * @author YUANCHENGMAN
 * @date 2020-12-02
 */
@Mapper
public interface RiskUserRecordMapping {
    RiskUserRecordMapping INSTANCE = Mappers.getMapper(RiskUserRecordMapping.class);
    @Mapping(target = "ruleIds",ignore = true)
    RiskUserRecordDTO toDTO(RiskUserRecord data);

    RiskUserRecordPageParam toPageParam(RiskUserRecordPageRequest request);

    List<RiskUserRecordDTO> toDTOList(List<RiskUserRecord> list);
}
