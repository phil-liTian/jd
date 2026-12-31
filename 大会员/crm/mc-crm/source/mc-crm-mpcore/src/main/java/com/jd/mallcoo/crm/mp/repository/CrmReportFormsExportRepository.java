package com.jd.mallcoo.crm.mp.repository;

import com.baomidou.mybatisplus.core.conditions.query.LambdaQueryWrapper;
import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jd.mallcoo.crm.enums.CreaterStatusEnum;
import com.jd.mallcoo.crm.mp.aspect.AutoFill;
import com.jd.mallcoo.crm.mp.aspect.AutoFillTypeEnum;
import com.jd.mallcoo.crm.mp.domain.CrmReportFormsExportPageQueryParam;
import com.jd.mallcoo.crm.mp.domain.CrmReportFormsExportWrapper;
import com.jd.mallcoo.crm.mp.repository.dao.CrmReportFormsExportMapper;
import com.jd.mallcoo.crm.pojo.CrmReportFormsExport;
import org.springframework.stereotype.Repository;

import javax.annotation.Resource;
import java.util.List;

@Repository
public class CrmReportFormsExportRepository extends ServiceImpl<CrmReportFormsExportMapper, CrmReportFormsExport> {
    @Resource
    private CrmReportFormsExportMapper mapper;

    public long getCount(Long bonusPoolId) {
        if (bonusPoolId == null) {
            return 0L;
        }
        LambdaQueryWrapper<CrmReportFormsExport> queryWrapper = new QueryWrapper<CrmReportFormsExport>().lambda();
        queryWrapper.eq(CrmReportFormsExport::getBonusPoolId, bonusPoolId);
        queryWrapper.and(t -> t.eq(CrmReportFormsExport::getCreaterStatus, CreaterStatusEnum.NOT_GENERATE.getCode()).or().eq(CrmReportFormsExport::getCreaterStatus, CreaterStatusEnum.UNDERWAY.getCode()));
        Integer count = mapper.selectCount(queryWrapper);
        return count;
    }

    @AutoFill(autoFillType = AutoFillTypeEnum.INSERT)
    public boolean insert(CrmReportFormsExport export) {
        return super.save(export);
    }

    public long selectCountByCondition(CrmReportFormsExportPageQueryParam param) {
        return mapper.selectCountByCondition(param);
    }

    public List<CrmReportFormsExportWrapper> selectListByCondition(CrmReportFormsExportPageQueryParam param) {
        return mapper.selectListByCondition(param);
    }

    public void updatePath(long id, String path) {
        CrmReportFormsExport objUpdate = mapper.selectById(id);
        if (objUpdate == null) {
            return;
        }
        objUpdate.setFilepath(path);
        LambdaQueryWrapper<CrmReportFormsExport> queryWrapper = new QueryWrapper<CrmReportFormsExport>().lambda();
        queryWrapper.eq(CrmReportFormsExport::getId, id);
        mapper.update(objUpdate, queryWrapper);
    }
}
