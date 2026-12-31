package com.jd.mallcoo.open.core.mp.mongo.open.mapper;

import com.jd.mallcoo.open.contract.mpapi.AddDeveloperInfoRequest;
import com.jd.mallcoo.open.contract.mpapi.UpdateDeveloperInfoRequest;
import com.jd.mallcoo.open.contract.mpapi.UpdateDeveloperInfoStateRequest;
import com.jd.mallcoo.open.contract.mpapi.dto.DeveloperInfoDTO;
import com.jd.mallcoo.open.contract.mpapi.dto.DeveloperInfoListDTO;
import com.jd.mallcoo.open.contract.utils.Pager;
import com.jd.mallcoo.open.model.mongo.open.entity.DeveloperInfo;
import org.mapstruct.Mapper;

import java.util.List;

import static org.mapstruct.factory.Mappers.getMapper;

@Mapper
public interface DeveloperInfoMapper {

    DeveloperInfoMapper INSTANCE = getMapper(DeveloperInfoMapper.class);

    Pager<DeveloperInfoListDTO> toDeveloperInfoPager(Pager<DeveloperInfo> pager);

    List<DeveloperInfoListDTO> toDeveloperInfoList(List<DeveloperInfo> list);

    DeveloperInfoDTO toDeveloperInfoDTO(DeveloperInfo developerInfo);

    DeveloperInfo toDeveloperInfo(AddDeveloperInfoRequest request);

    DeveloperInfo toDeveloperInfo(UpdateDeveloperInfoRequest request);

    DeveloperInfo toDeveloperInfo(UpdateDeveloperInfoStateRequest request);
}
