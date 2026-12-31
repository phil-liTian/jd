package com.jd.mallcoo.crm.mp.objmapping;

import com.jd.mallcoo.crm.common.utils.BooleanIntegerMapper;
import com.jd.mallcoo.crm.mp.contract.request.MemberServiceDesk.CustomJumpConfigDTO;
import com.jd.mallcoo.crm.mp.contract.response.dto.MemberServiceDesk.MemberServiceDeskConfigDto;
import com.jd.mallcoo.crm.pojo.CustomJumpConfig;
import com.jd.mallcoo.crm.pojo.MemberServiceDeskConfig;
import org.mapstruct.Mapper;
import org.mapstruct.factory.Mappers;

import java.util.List;

/**
 * 会员客服台Mapping
 * @author wangchongfei
 * @date 2024/04/24 11:58
 */
@Mapper(uses = BooleanIntegerMapper.class)
public interface MemberServiceDeskMapping {
    MemberServiceDeskMapping INSTANCE = Mappers.getMapper(MemberServiceDeskMapping.class);

    MemberServiceDeskConfigDto toDTO(MemberServiceDeskConfig entity);

    List<CustomJumpConfig> toCustomJumpConfigs(List<CustomJumpConfigDTO> customJumpConfigDTOs);

    List<CustomJumpConfigDTO> toCustomJumpConfigDtos(List<CustomJumpConfig> customJumpConfigs);
}
