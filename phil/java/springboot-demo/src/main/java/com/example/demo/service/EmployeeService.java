package com.example.demo.service;

import com.example.demo.dto.EmployeeQuery;
import com.example.demo.entity.Employee;

import java.util.List;

public interface EmployeeService {

    List<Employee> search(EmployeeQuery query);

    List<Employee> findByIds(List<Long> ids);

    int batchInsert(List<Employee> employees);

    int updateSelective(Employee employee);

    int deleteByIds(List<Long> ids);

    long countByCondition(EmployeeQuery query);
}
