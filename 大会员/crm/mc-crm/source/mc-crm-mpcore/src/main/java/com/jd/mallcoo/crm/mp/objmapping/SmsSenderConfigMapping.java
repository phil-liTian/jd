package com.jd.mallcoo.crm.mp.objmapping;

import com.jd.mallcoo.crm.mp.contract.request.SmsSenderConfigPageQueryRequest;
import com.jd.mallcoo.crm.mp.contract.response.dto.Page;
import com.jd.mallcoo.crm.mp.contract.response.dto.SmsSenderConfigDTO;
import com.jd.mallcoo.crm.mp.contract.response.dto.SmsSenderConfigWrapperDTO;
import com.jd.mallcoo.crm.mp.contract.response.dto.SmsSenderConfigtItemDTO;
import com.jd.mallcoo.crm.mp.domain.SmsSenderConfigPageQueryParam;
import com.jd.mallcoo.crm.mp.domain.SmsSenderConfigWrapper;
import com.jd.mallcoo.crm.pojo.SmsSenderConfig;
import com.jd.mallcoo.crm.pojo.json.SmsSenderConfigItem;
import com.jd.mallcoo.framework.utils.JsonUtil;
import org.mapstruct.Mapper;
import org.mapstruct.factory.Mappers;

import java.util.List;

/**
 * @author YUANCHENGMAN
 * @date 2020-09-07
 */
@Mapper
public interface SmsSenderConfigMapping {
    SmsSenderConfigMapping INSTANCE = Mappers.getMapper(SmsSenderConfigMapping.class);

    SmsSenderConfigDTO toDTO(SmsSenderConfig config);

    List<SmsSenderConfigDTO> toDTO(List<SmsSenderConfig> list);

    SmsSenderConfigPageQueryParam toParam(SmsSenderConfigPageQueryRequest request);

    default SmsSenderConfigtItemDTO string2Object(String item) {
        return JsonUtil.parseObject(item, SmsSenderConfigtItemDTO.class);
    }

    Page<SmsSenderConfigWrapperDTO> toWrapperPageDTO(Page<SmsSenderConfigWrapper> configs);

    SmsSenderConfigtItemDTO toConfigItemDTO(SmsSenderConfigItem item);
}
