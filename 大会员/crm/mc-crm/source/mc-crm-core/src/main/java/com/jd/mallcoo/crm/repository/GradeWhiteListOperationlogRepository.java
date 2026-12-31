package com.jd.mallcoo.crm.repository;

import com.jd.mallcoo.crm.repository.dao.GradeWhiteListMapper;
import com.jd.mallcoo.crm.repository.dao.GradeWhiteListOperationlogMapper;
import org.springframework.stereotype.Repository;

import javax.annotation.Resource;

@Repository
public class GradeWhiteListOperationlogRepository {
    @Resource
    private GradeWhiteListOperationlogMapper gradeWhiteListOperationlogMapper;
}
