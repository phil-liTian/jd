package com.jd.mallcoo.crm.objmapping;

import com.jd.mallcoo.crm.contract.response.dto.Consume2DTO;
import com.jd.mallcoo.crm.contract.response.dto.GetMemberMemberPoolBonusHistoryDTO;
import com.jd.mallcoo.crm.pojo.ConsBonusHistory;
import org.mapstruct.Mapper;
import org.mapstruct.factory.Mappers;

import java.util.List;

@Mapper
public interface ConsBonusHistoryMapping {
    ConsBonusHistoryMapping INSTANCE = Mappers.getMapper(ConsBonusHistoryMapping.class);

    List<GetMemberMemberPoolBonusHistoryDTO> toDTO(List<ConsBonusHistory> list);
}
