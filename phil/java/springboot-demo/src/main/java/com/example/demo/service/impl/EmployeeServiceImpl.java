package com.example.demo.service.impl;

import com.example.demo.dto.EmployeeQuery;
import com.example.demo.entity.Employee;
import com.example.demo.mapper.EmployeeMapper;
import com.example.demo.service.EmployeeService;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.List;

@Service
public class EmployeeServiceImpl implements EmployeeService {

    @Autowired
    private EmployeeMapper employeeMapper;

    @Override
    public List<Employee> search(EmployeeQuery query) {
        return employeeMapper.search(query);
    }

    @Override
    public List<Employee> findByIds(List<Long> ids) {
        return employeeMapper.findByIds(ids);
    }

    @Override
    public int batchInsert(List<Employee> employees) {
        return employeeMapper.batchInsert(employees);
    }

    @Override
    public int updateSelective(Employee employee) {
        return employeeMapper.updateSelective(employee);
    }

    @Override
    public int deleteByIds(List<Long> ids) {
        return employeeMapper.deleteByIds(ids);
    }

    @Override
    public long countByCondition(EmployeeQuery query) {
        return employeeMapper.countByCondition(query);
    }
}
