package com.jdd.mallcoo.crm.risk.control.objmapping;

import com.jdd.mallcoo.crm.risk.control.client.vo.v2.Comsume2VO;
import com.jdd.mallcoo.crm.risk.control.client.vo.v3.ComsumeVO;
import com.jdd.mallcoo.crm.risk.control.domain.Comsume;
import org.mapstruct.Mapper;
import org.mapstruct.factory.Mappers;

import java.util.List;

/**
 * @author yuanchengman
 * @date 2020-12-18
 */
@Mapper
public interface ComsumeMapping {
    ComsumeMapping INSTANCE = Mappers.getMapper(ComsumeMapping.class);

    List<Comsume> toComsumeList(List<ComsumeVO> data);

    List<Comsume> toComsumeList2(List<Comsume2VO> data);
}
