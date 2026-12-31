package com.example.demo.service.impl;

import com.baomidou.mybatisplus.core.conditions.query.LambdaQueryWrapper;
import com.baomidou.mybatisplus.core.metadata.IPage;
import com.baomidou.mybatisplus.extension.plugins.pagination.Page;
import com.example.demo.dto.MpEmployeeQuery;
import com.example.demo.entity.MpEmployee;
import com.example.demo.mapper.MpEmployeeMapper;
import com.example.demo.service.MpEmployeeService;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;
import org.springframework.util.StringUtils;

@Service
public class MpEmployeeServiceImpl implements MpEmployeeService {

    @Autowired
    private MpEmployeeMapper mpEmployeeMapper;

    @Override
    public IPage<MpEmployee> page(MpEmployeeQuery query) {
        LambdaQueryWrapper<MpEmployee> wrapper = new LambdaQueryWrapper<MpEmployee>()
            .like(StringUtils.hasText(query.getName()), MpEmployee::getName, query.getName())
            .eq(StringUtils.hasText(query.getDepartment()), MpEmployee::getDepartment, query.getDepartment())
            .ge(query.getMinSalary() != null, MpEmployee::getSalary, query.getMinSalary())
            .le(query.getMaxSalary() != null, MpEmployee::getSalary, query.getMaxSalary());
        return mpEmployeeMapper.selectPage(new Page<>(query.getPage(), query.getSize()), wrapper);
    }

    @Override
    public int logicDelete(Long id) {
        return mpEmployeeMapper.deleteById(id);
    }

    @Override
    public int insert(MpEmployee employee) {
        return mpEmployeeMapper.insert(employee);
    }
}
