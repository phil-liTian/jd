package com.jd.mallcoo.open.core.mp.mongo.open.mapper;

import com.jd.mallcoo.open.contract.mpapi.AddBaseAppTypeRequest;
import com.jd.mallcoo.open.contract.mpapi.UpdateBaseAppTypeRequest;
import com.jd.mallcoo.open.contract.mpapi.UpdateBaseAppTypeStateRequest;
import com.jd.mallcoo.open.contract.mpapi.dto.AppTypeSimDTO;
import com.jd.mallcoo.open.contract.mpapi.dto.BaseAppTypeDTO;
import com.jd.mallcoo.open.contract.mpapi.dto.BaseAppTypeListDTO;
import com.jd.mallcoo.open.contract.utils.Pager;
import com.jd.mallcoo.open.model.mongo.open.entity.BaseAppType;
import org.mapstruct.Mapper;

import java.util.List;

import static org.mapstruct.factory.Mappers.getMapper;

/**
 * @author zhangzhiheng19
 */
@Mapper
public interface BaseAppTypeMapper {

    BaseAppTypeMapper INSTANCE = getMapper(BaseAppTypeMapper.class);

    Pager<BaseAppTypeListDTO> toBaseAppTypeListDTO(Pager<BaseAppType> pager);

    BaseAppTypeDTO toBaseAppTypeDTO(BaseAppType baseAppType);

    BaseAppType toBaseAppType(AddBaseAppTypeRequest request);

    BaseAppType toBaseAppType(UpdateBaseAppTypeRequest request);

    BaseAppType toBaseAppType(UpdateBaseAppTypeStateRequest request);

    List<AppTypeSimDTO> toAppTypeSimDTO(List<BaseAppType> list);
}
