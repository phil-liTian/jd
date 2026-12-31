package com.jd.mallcoo.crm.repository;

import com.jd.mallcoo.crm.pojo.ExportTask;
import com.jd.mallcoo.crm.repository.dao.ExportTaskMapper;
import com.jd.mallcoo.crm.repository.dao.GradeChangeRuleMapper;
import org.springframework.stereotype.Service;

import javax.annotation.Resource;

@Service
public class ExportTaskRepository {

    @Resource
    private ExportTaskMapper exportTaskMapper;

    public void insert(ExportTask obj) {
        exportTaskMapper.insert(obj);
    }
}
