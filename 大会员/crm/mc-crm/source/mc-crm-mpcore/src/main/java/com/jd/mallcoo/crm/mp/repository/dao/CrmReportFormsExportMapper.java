package com.jd.mallcoo.crm.mp.repository.dao;

import com.baomidou.mybatisplus.core.mapper.BaseMapper;
import com.jd.mallcoo.crm.mp.domain.CrmReportFormsExportPageQueryParam;
import com.jd.mallcoo.crm.mp.domain.CrmReportFormsExportWrapper;
import com.jd.mallcoo.crm.pojo.CrmReportFormsExport;

import java.util.List;

/**
 * <p>
 * 积分订单化导出任务表 Mapper 接口
 * </p>
 *
 * @author zzc
 * @since 2020-09-30
 */
public interface CrmReportFormsExportMapper extends BaseMapper<CrmReportFormsExport> {

    long selectCountByCondition(CrmReportFormsExportPageQueryParam param);

    List<CrmReportFormsExportWrapper> selectListByCondition(CrmReportFormsExportPageQueryParam param);
}
