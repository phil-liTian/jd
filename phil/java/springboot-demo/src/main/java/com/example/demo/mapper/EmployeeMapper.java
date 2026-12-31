package com.example.demo.mapper;

import com.example.demo.dto.EmployeeQuery;
import com.example.demo.entity.Employee;
import org.apache.ibatis.annotations.Mapper;
import org.apache.ibatis.annotations.Param;

import java.util.List;

@Mapper
public interface EmployeeMapper {

    List<Employee> search(EmployeeQuery query);

    List<Employee> findByIds(@Param("ids") List<Long> ids);

    int batchInsert(@Param("list") List<Employee> employees);

    int updateSelective(Employee employee);

    int deleteByIds(@Param("ids") List<Long> ids);

    long countByCondition(EmployeeQuery query);
}
