package com.jd.mallcoo.crm.objmapping;

import com.jd.mallcoo.crm.contract.request.AddUserActiveRequest;
import com.jd.mallcoo.crm.pojo.UserActive;
import org.mapstruct.Mapper;
import org.mapstruct.factory.Mappers;

@Mapper
public interface UserActiveMapping {

    UserActiveMapping INSTANCE = Mappers.getMapper(UserActiveMapping.class);

    UserActive toEntity(AddUserActiveRequest request);
}
