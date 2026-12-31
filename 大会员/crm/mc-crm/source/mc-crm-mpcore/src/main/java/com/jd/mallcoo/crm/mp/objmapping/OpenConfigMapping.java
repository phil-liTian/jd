package com.jd.mallcoo.crm.mp.objmapping;

import com.jd.mallcoo.crm.mp.contract.request.OpenConfigPageQueryRequest;
import com.jd.mallcoo.crm.mp.contract.response.dto.OpenConfigDTO;
import com.jd.mallcoo.crm.mp.contract.response.dto.OpenConfigItemDTO;
import com.jd.mallcoo.crm.mp.contract.response.dto.OpenConfigWrapperDTO;
import com.jd.mallcoo.crm.mp.domain.OpenConfigPageQueryParam;
import com.jd.mallcoo.crm.mp.domain.OpenConfigWrapper;
import com.jd.mallcoo.crm.pojo.OpenConfig;
import com.jd.mallcoo.framework.utils.JsonUtil;
import org.mapstruct.Mapper;
import org.mapstruct.factory.Mappers;

import java.util.List;

/**
 * @author YUANCHENGMAN
 * @date 2020-09-07
 */
@Mapper
public interface OpenConfigMapping {

    OpenConfigMapping INSTANCE = Mappers.getMapper(OpenConfigMapping.class);

    OpenConfigDTO toDTO(OpenConfig config);

    List<OpenConfigDTO> toDTO(List<OpenConfig> list);

    OpenConfigPageQueryParam toParam(OpenConfigPageQueryRequest request);

    default OpenConfigItemDTO string2Item(String s){
        return JsonUtil.parseObject(s, OpenConfigItemDTO.class);
    }

    List<OpenConfigWrapperDTO> toWrapperDTO(List<OpenConfigWrapper> list);
}
