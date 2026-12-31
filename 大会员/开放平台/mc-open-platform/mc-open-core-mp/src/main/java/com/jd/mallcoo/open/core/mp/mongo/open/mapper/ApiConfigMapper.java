package com.jd.mallcoo.open.core.mp.mongo.open.mapper;

import com.jd.mallcoo.open.contract.mpapi.AddApiConfigRequest;
import com.jd.mallcoo.open.contract.mpapi.UpdateApiConfigRequest;
import com.jd.mallcoo.open.contract.mpapi.UpdateApiConfigStatusRequest;
import com.jd.mallcoo.open.contract.mpapi.UpdateSimApiConfigRequest;
import com.jd.mallcoo.open.contract.mpapi.dto.ApiConfigDTO;
import com.jd.mallcoo.open.contract.mpapi.dto.ApiConfigDetailDTO;
import com.jd.mallcoo.open.contract.utils.Pager;
import com.jd.mallcoo.open.model.mongo.open.entity.ApiConfig;
import org.mapstruct.Mapper;

import java.util.List;

import static org.mapstruct.factory.Mappers.getMapper;

@Mapper
public interface ApiConfigMapper {

    ApiConfigMapper INSTANCE = getMapper(ApiConfigMapper.class);

    Pager<ApiConfigDTO> toPagerApiConfigDTO(Pager<ApiConfig> apiConfigPager);

    ApiConfig toApiConfig(AddApiConfigRequest request);

    ApiConfig toApiConfig(UpdateApiConfigRequest request);

    ApiConfig toApiConfig(UpdateSimApiConfigRequest request);

    ApiConfig toApiConfig(UpdateApiConfigStatusRequest request);

    ApiConfigDetailDTO toApiConfigDetailDTO(ApiConfig apiConfig);

    List<ApiConfigDTO> toApiConfigDTOList(List<ApiConfig> apiConfigList);

}
