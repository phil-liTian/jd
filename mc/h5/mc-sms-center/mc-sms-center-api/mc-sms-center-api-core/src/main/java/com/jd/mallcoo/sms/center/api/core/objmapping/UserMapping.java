package com.jd.mallcoo.sms.center.api.core.objmapping;

import org.mapstruct.Mapper;
import com.jd.mallcoo.sms.center.api.contract.response.UserDTO;
import com.jd.mallcoo.sms.center.pojo.mysql.entity.User;

import static org.mapstruct.factory.Mappers.getMapper;

/**
 * student各种dto映射接口
 *
 * @author mallcoo
 */
@Mapper
public interface UserMapping {
    UserMapping INSTANCE = getMapper(UserMapping.class);

    UserDTO toDto(User user);

    UserDTO toDto(com.jd.mallcoo.sms.center.pojo.mongo.User user);
}
