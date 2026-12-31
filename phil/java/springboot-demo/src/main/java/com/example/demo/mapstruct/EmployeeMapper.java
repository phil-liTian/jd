package com.example.demo.mapstruct;

import com.example.demo.entity.Employee;
import com.example.demo.vo.EmployeeVO;
import org.mapstruct.Mapper;

import java.util.List;

@Mapper(componentModel = "spring")
public interface EmployeeMapper {
    EmployeeVO toVO(Employee employee);
    List<EmployeeVO> toVOList(List<Employee> employees);
}
