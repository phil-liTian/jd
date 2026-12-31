package com.jd.mallcoo.crm.repository;

import com.baomidou.mybatisplus.core.conditions.query.LambdaQueryWrapper;
import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jd.mallcoo.crm.enums.ExportStatusEnum;
import com.jd.mallcoo.crm.pojo.CrmReportFormsExport;
import com.jd.mallcoo.crm.pojo.ExportTask;
import com.jd.mallcoo.crm.repository.dao.CrmReportFormsExportMapper;
import org.springframework.stereotype.Repository;

import javax.annotation.Resource;
import java.util.List;

@Repository
public class CrmReportFormsExportRepository extends ServiceImpl<CrmReportFormsExportMapper, CrmReportFormsExport> {
    @Resource
    private CrmReportFormsExportMapper mapper;

    public List<CrmReportFormsExport> selectToDoList(int count) {
        return mapper.selectToDoList(count);
    }

    public boolean updateCreaterStatus(Long id, int createrStatus) {
        return mapper.updateCreaterStatus(id, createrStatus);
    }


}
