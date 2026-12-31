package com.jd.mallcoo.crm.job.service.jobs.stragetypattern.report;

import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.Map;

/**
 * @author yuanchengman
 * @date 2021-01-13
 */
@Service
public class CrmReportFormsExportContext {
    private static final String POLICY_PRE_FIX = "ReportDataCollector-";

    @Autowired
    private Map<String, ReportDataCollector> policyMap;

    public ReportDataCollector getInstance(int policyType) {
        return policyMap.get(POLICY_PRE_FIX + policyType);
    }
}
