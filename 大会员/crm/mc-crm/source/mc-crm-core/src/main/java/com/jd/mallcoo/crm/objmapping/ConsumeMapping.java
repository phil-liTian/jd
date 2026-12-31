package com.jd.mallcoo.crm.objmapping;

import com.jd.mallcoo.crm.contract.request.DiscardConsBonusHistoryRequest;
import com.jd.mallcoo.crm.contract.request.DiscardConsForOpenRequest;
import com.jd.mallcoo.crm.contract.request.ReturnConsumeForOpenRequest;
import com.jd.mallcoo.crm.contract.request.ReturnConsumeRequest;
import com.jd.mallcoo.crm.contract.response.dto.Consume2DTO;
import com.jd.mallcoo.crm.pojo.Consume;
import org.mapstruct.Mapper;
import org.mapstruct.factory.Mappers;

import java.util.List;

@Mapper
public interface ConsumeMapping {
    ConsumeMapping INSTANCE = Mappers.getMapper(ConsumeMapping.class);

    List<Consume2DTO> toDTO(List<Consume> list);

    DiscardConsBonusHistoryRequest toRequest(DiscardConsForOpenRequest r);
}
