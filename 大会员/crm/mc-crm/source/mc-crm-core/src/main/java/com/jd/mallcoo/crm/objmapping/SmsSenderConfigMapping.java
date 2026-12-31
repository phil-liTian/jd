package com.jd.mallcoo.crm.objmapping;

import com.jd.mallcoo.crm.contract.response.dto.SmsSenderConfigDTO;
import com.jd.mallcoo.crm.contract.response.dto.SmsSenderConfigtItemDTO;
import com.jd.mallcoo.crm.pojo.SmsSenderConfig;
import com.jd.mallcoo.crm.pojo.json.SmsSenderConfigItem;
import org.mapstruct.Mapper;
import org.mapstruct.factory.Mappers;

/**
 * @author yuanchengman
 * @date 2020-12-21
 */
@Mapper
public interface SmsSenderConfigMapping {
    SmsSenderConfigMapping INSTANCE = Mappers.getMapper(SmsSenderConfigMapping.class);

    SmsSenderConfigtItemDTO toSmsSenderConfigtItemDTO(SmsSenderConfigItem item);

    SmsSenderConfigDTO toDTO(SmsSenderConfig config);
}
