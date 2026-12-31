package com.jd.mallcoo.crm.job.service.jobs.stragetypattern.report;

import com.jd.mallcoo.crm.pojo.CrmReportFormsExport;

/**
 * @author yuanchengman
 * @date 2021-01-13
 */
public interface ReportDataCollector {
    /**
     * 数据收集，生成结果到表。
     *
     * @param export
     */
    void collectData(CrmReportFormsExport export);
}
