package com.example.demo.mapstruct;

import com.example.demo.entity.MpEmployee;
import com.example.demo.vo.MpEmployeeVO;
import org.mapstruct.Mapper;
import org.mapstruct.Mapping;

@Mapper(componentModel = "spring")
public interface MpEmployeeMapper {

    @Mapping(target = "statusLabel",
             expression = "java(e.getStatus() != null && e.getStatus() == 1 ? \"正常\" : \"已删除\")")
    MpEmployeeVO toVO(MpEmployee e);
}
