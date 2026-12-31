package com.jd.mallcoo.crm.repository;

import com.jd.mallcoo.crm.repository.dao.GradeRecordMapper;
import com.jd.mallcoo.crm.repository.dao.GradeRecordRemarkMapper;
import org.springframework.stereotype.Repository;

import javax.annotation.Resource;

@Repository
public class GradeRecordRemarkRepository {
    @Resource
    private GradeRecordRemarkMapper gradeRecordRemarkMapper;
}
