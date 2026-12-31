package mc.jd.mallcoo.mp.core.objmapping;

import org.mapstruct.Mapper;
import mc.jd.mallcoo.mp.contract.response.UserDto;
import mc.jd.mallcoo.pojo.mysql.entity.User;

import static org.mapstruct.factory.Mappers.getMapper;

/**
 * student各种dto映射接口
 *
 * @author mallcoo
 */
@Mapper
public interface UserMapping {
    UserMapping INSTANCE = getMapper(UserMapping.class);

    UserDto toDto(User user);

    UserDto toDto(mc.jd.mallcoo.pojo.mongo.User user);
}
