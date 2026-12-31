package com.jd.mallcoo.open.core.mp.mongo.open.mapper;

import com.jd.mallcoo.open.contract.mpapi.pojo.CallbackParam;
import com.jd.mallcoo.open.model.mongo.open.entity.ApiCallbackParam;
import org.mapstruct.Mapper;

import java.util.List;

import static org.mapstruct.factory.Mappers.getMapper;

/**
 * @author zhangzhiheng19
 */
@Mapper
public interface CallbackMapper {

    CallbackMapper INSTANCE = getMapper(CallbackMapper.class);

    CallbackParam toCallbackParam(ApiCallbackParam apiCallbackParam);

    ApiCallbackParam toApiCallbackParam(CallbackParam callbackParam);

    List<ApiCallbackParam> toApiCallbackParamList(List<CallbackParam> callbackParamList);
}
