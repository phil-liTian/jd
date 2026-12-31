package com.jd.mallcoo.crm.objmapping;

import com.jd.mallcoo.crm.contract.request.ReturnConsumeForOpenRequest;
import com.jd.mallcoo.crm.contract.request.ReturnConsumeRequest;
import org.mapstruct.Mapper;
import org.mapstruct.factory.Mappers;

@Mapper
public interface ReturnConsumeRequestMapping {
    ReturnConsumeRequestMapping INSTANCE = Mappers.getMapper(ReturnConsumeRequestMapping.class);

    ReturnConsumeRequest toRequest(ReturnConsumeForOpenRequest r);
}
