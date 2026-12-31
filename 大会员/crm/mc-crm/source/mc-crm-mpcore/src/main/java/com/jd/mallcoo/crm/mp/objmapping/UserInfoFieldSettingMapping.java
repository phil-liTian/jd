package com.jd.mallcoo.crm.mp.objmapping;

import com.jd.mallcoo.crm.mp.contract.response.dto.UserInfoFieldSettingDTO;
import com.jd.mallcoo.crm.pojo.UserInfoFieldSetting;
import org.mapstruct.Mapper;
import org.mapstruct.factory.Mappers;

import java.util.List;

/**
 * @author yuanchengman
 * @date 2021-04-19
 */
@Mapper
public interface UserInfoFieldSettingMapping {
    UserInfoFieldSettingMapping INSTANCE = Mappers.getMapper(UserInfoFieldSettingMapping.class);

    List<UserInfoFieldSettingDTO> toDTOList(List<UserInfoFieldSetting> list);
}
