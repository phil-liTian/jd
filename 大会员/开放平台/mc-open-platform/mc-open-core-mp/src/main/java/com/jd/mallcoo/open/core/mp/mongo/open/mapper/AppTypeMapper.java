package com.jd.mallcoo.open.core.mp.mongo.open.mapper;

import com.jd.mallcoo.open.contract.mpapi.AddAppTypeRequest;
import com.jd.mallcoo.open.contract.mpapi.UpdateAppTypeRequest;
import com.jd.mallcoo.open.contract.mpapi.UpdateAppTypeStateRequest;
import com.jd.mallcoo.open.contract.mpapi.dto.AppTypeDTO;
import com.jd.mallcoo.open.contract.mpapi.dto.AppTypeListDTO;
import com.jd.mallcoo.open.contract.mpapi.dto.AppTypeSimDTO;
import com.jd.mallcoo.open.contract.utils.Pager;
import com.jd.mallcoo.open.model.mongo.open.entity.AppType;
import com.jd.mallcoo.open.model.mongo.open.entity.BaseAppType;
import org.mapstruct.Mapper;

import java.util.List;

import static org.mapstruct.factory.Mappers.getMapper;

/**
 * @author zhangzhiheng19
 */
@Mapper
public interface AppTypeMapper {

    AppTypeMapper INSTANCE = getMapper(AppTypeMapper.class);

    Pager<AppTypeListDTO> toAppTypeListDTO(Pager<AppType> pager);

    AppTypeDTO toAppTypeDTO(AppType appType);

    AppType toAppType(AddAppTypeRequest request);

    AppType toAppType(UpdateAppTypeRequest request);

    AppType toAppType(UpdateAppTypeStateRequest request);

    List<AppTypeSimDTO> toAppTypeSimDTO(List<AppType> list);

    List<AppTypeSimDTO> toBaseAppTypeSimDTO(List<BaseAppType> list);
}
