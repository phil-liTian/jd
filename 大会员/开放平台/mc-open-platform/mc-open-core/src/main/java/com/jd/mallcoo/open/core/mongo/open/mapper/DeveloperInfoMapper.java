package com.jd.mallcoo.open.core.mongo.open.mapper;

import com.jd.mallcoo.open.contract.service.dto.DeveloperInfoDTO;
import com.jd.mallcoo.open.contract.service.dto.DeveloperInfoSimDTO;
import com.jd.mallcoo.open.contract.utils.Pager;
import com.jd.mallcoo.open.model.mongo.open.entity.DeveloperInfo;
import org.mapstruct.Mapper;

import java.util.List;

import static org.mapstruct.factory.Mappers.getMapper;

@Mapper
public interface DeveloperInfoMapper {

    DeveloperInfoMapper INSTANCE = getMapper(DeveloperInfoMapper.class);

    Pager<DeveloperInfoSimDTO> toDeveloperInfoPager(Pager<DeveloperInfo> pager);

    List<DeveloperInfoSimDTO> toDeveloperInfoList(List<DeveloperInfo> list);

    DeveloperInfoDTO toDeveloperInfoDTO(DeveloperInfo developerInfo);
}
