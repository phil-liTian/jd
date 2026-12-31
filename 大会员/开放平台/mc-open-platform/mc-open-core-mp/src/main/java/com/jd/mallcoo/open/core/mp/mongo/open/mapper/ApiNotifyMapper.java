package com.jd.mallcoo.open.core.mp.mongo.open.mapper;

import com.jd.mallcoo.open.contract.mpapi.AddApiNotifyRequest;
import com.jd.mallcoo.open.contract.mpapi.UpdateApiNotifyRequest;
import com.jd.mallcoo.open.contract.mpapi.UpdateApiNotifyStatusRequest;
import com.jd.mallcoo.open.contract.mpapi.dto.ApiNotifyDTO;
import com.jd.mallcoo.open.contract.mpapi.dto.ApiNotifyListDTO;
import com.jd.mallcoo.open.contract.mpapi.pojo.NotifyParam;
import com.jd.mallcoo.open.contract.utils.Pager;
import com.jd.mallcoo.open.model.mongo.open.entity.ApiNotify;
import com.jd.mallcoo.open.model.mongo.open.entity.ApiNotifyParam;
import org.mapstruct.Mapper;

import java.util.List;

import static org.mapstruct.factory.Mappers.getMapper;

@Mapper
public interface ApiNotifyMapper {

    ApiNotifyMapper INSTANCE = getMapper(ApiNotifyMapper.class);

    ApiNotify toApiNotify(UpdateApiNotifyRequest request);

    ApiNotify toApiNotify(UpdateApiNotifyStatusRequest request);

    ApiNotify toApiNotify(AddApiNotifyRequest request);

    Pager<ApiNotifyListDTO> toApiNotifyListDTO(Pager<ApiNotify> pager);

    List<ApiNotifyListDTO> toApiNotifyListDTO(List<ApiNotify> list);

    ApiNotifyDTO toApiNotifyDTO(ApiNotify apiNotify);

    NotifyParam toNotifyParam(ApiNotifyParam apiNotifyParam);

    ApiNotifyParam toApiNotifyParam(NotifyParam notifyParam);

    List<ApiNotifyParam> toApiNotifyParamList(List<NotifyParam> notifyParamList);
}
