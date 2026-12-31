package com.jd.mallcoo.crm.repository;

import com.jd.mallcoo.crm.repository.dao.OpenConfigMapper;
import org.springframework.stereotype.Repository;

import javax.annotation.Resource;

@Repository
public class OpenConfigRepository {
    @Resource
    private OpenConfigMapper mapper;
}
