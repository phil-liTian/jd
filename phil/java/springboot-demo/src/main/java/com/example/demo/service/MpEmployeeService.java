package com.example.demo.service;

import com.baomidou.mybatisplus.core.metadata.IPage;
import com.example.demo.dto.MpEmployeeQuery;
import com.example.demo.entity.MpEmployee;

public interface MpEmployeeService {
    IPage<MpEmployee> page(MpEmployeeQuery query);
    int logicDelete(Long id);
    int insert(MpEmployee employee);
}
