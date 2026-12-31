package com.jd.mallcoo.open.core.mp.mongo.open.mapper;

import com.jd.mallcoo.open.contract.mpapi.AddOpenRoleRequest;
import com.jd.mallcoo.open.contract.mpapi.UpdateOpenRoleOtherRequest;
import com.jd.mallcoo.open.contract.mpapi.UpdateOpenRoleRequest;
import com.jd.mallcoo.open.contract.mpapi.dto.OpenRoleAuthorityDTO;
import com.jd.mallcoo.open.contract.mpapi.dto.OpenRoleDetailDTO;
import com.jd.mallcoo.open.contract.mpapi.dto.OpenRoleListDTO;
import com.jd.mallcoo.open.contract.utils.Pager;
import com.jd.mallcoo.open.model.mongo.open.entity.OpenRole;
import com.jd.mallcoo.open.model.mongo.open.entity.OpenRoleAuthority;
import org.mapstruct.Mapper;

import java.util.List;

import static org.mapstruct.factory.Mappers.getMapper;

/**
 * @author zhangzhiheng19
 */
@Mapper
public interface OpenRoleMapper {

    OpenRoleMapper INSTANCE = getMapper(OpenRoleMapper.class);

    OpenRole toOpenRole(AddOpenRoleRequest request);

    OpenRole toOpenRole(UpdateOpenRoleRequest request);

    OpenRole toOpenRole(UpdateOpenRoleOtherRequest request);

    Pager<OpenRoleListDTO> toOpenRolePager(Pager<OpenRole> pager);

    List<OpenRoleAuthorityDTO> toOpenRoleAuthorityDTO(List<OpenRoleAuthority> openRoleAuthorityList);

    OpenRoleDetailDTO toOpenRoleDetailDTO(OpenRole openRole);

    List<OpenRoleAuthority> toOpenRoleAuthority(List<OpenRoleAuthorityDTO> openRoleAuthorityList);

    List<OpenRoleListDTO> toOpenRoleLisDTO(List<OpenRole> list);
}
