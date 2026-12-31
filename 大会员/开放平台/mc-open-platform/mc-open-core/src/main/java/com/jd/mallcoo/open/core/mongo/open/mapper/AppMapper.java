package com.jd.mallcoo.open.core.mongo.open.mapper;

import com.jd.mallcoo.open.contract.service.dto.AppDTO;
import com.jd.mallcoo.open.contract.service.dto.AppSimDTO;
import com.jd.mallcoo.open.contract.utils.Pager;
import com.jd.mallcoo.open.model.mongo.open.entity.App;
import org.mapstruct.Mapper;

import java.util.List;

import static org.mapstruct.factory.Mappers.getMapper;

/**
 * @author zhangzhiheng19
 */
@Mapper
public interface AppMapper {

    AppMapper INSTANCE = getMapper(AppMapper.class);

    Pager<AppSimDTO> toAppListDTO(Pager<App> appPager);

    List<AppSimDTO> toAppListDTO(List<App> list);

    AppSimDTO toAppListDTO(App app);

    AppDTO toAppDTO(App app);

}
