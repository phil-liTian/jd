package com.jd.mallcoo.crm.job.service.jobs;

import com.alibaba.fastjson.JSON;
import com.jd.mallcoo.crm.business.BonusOrderLockBusiness;
import com.jd.mallcoo.crm.enums.CreaterStatusEnum;
import com.jd.mallcoo.crm.job.service.jobs.stragetypattern.report.CrmReportFormsExportContext;
import com.jd.mallcoo.crm.job.service.jobs.stragetypattern.report.ReportDataCollector;
import com.jd.mallcoo.crm.pojo.CrmReportFormsExport;
import com.jd.mallcoo.crm.repository.CrmReportFormsExportRepository;
import org.quartz.DisallowConcurrentExecution;
import org.quartz.JobExecutionContext;
import org.quartz.JobExecutionException;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.scheduling.quartz.QuartzJobBean;
import org.springframework.stereotype.Component;

import java.util.List;

/**
 * 积分对账单定时任务，定时生成数据
 *
 * @author yuanchengman
 * @date 2021-01-13
 */
@Component
@DisallowConcurrentExecution
public class CrmReportFormsExportJob extends QuartzJobBean {

    private static final Logger LOGGER = LoggerFactory.getLogger(CrmReportFormsExportJob.class);

    @Autowired
    private CrmReportFormsExportRepository crmReportFormsExportRepository;

    @Autowired
    private BonusOrderLockBusiness bonusOrderLockBusiness;

    @Autowired
    private CrmReportFormsExportContext context;

    @Override
    protected void executeInternal(JobExecutionContext jobExecutionContext) throws JobExecutionException {
        try {
            LOGGER.info("CrmReportFormsExportJob fired!");

            var isStop = bonusOrderLockBusiness.isOrderTaskStop();
            if (!isStop) {
                doJob();
            }
        } catch (Exception ex) {
            LOGGER.error("CrmReportFormsExportJobError", ex);
        }
    }

    private void doJob() {
        // 查询待处理的任务列表
        List<CrmReportFormsExport> exportList = crmReportFormsExportRepository.selectToDoList(1000);

        for (CrmReportFormsExport export : exportList) {
            LOGGER.info("CrmReportFormsExportJob started: " + JSON.toJSONString(export));
            boolean locked = bonusOrderLockBusiness.isBonusClearUpdateTas(export.getBonusPoolId());
            if (locked) {
                LOGGER.info("CrmReportFormsExportJob积分池被锁定: "+ JSON.toJSONString(export));
                continue;
            }

            ReportDataCollector instance = context.getInstance(export.getCreaterType());
            if (instance == null) {
                LOGGER.error("CrmReportFormsExportJob生成类型不存在: "+ JSON.toJSONString(export));
                return;
            }

            // 更新任务状态
            crmReportFormsExportRepository.updateCreaterStatus(export.getId(), CreaterStatusEnum.UNDERWAY.getCode());

            int createrStatus = CreaterStatusEnum.SUCCEED.getCode();
            try {
                // 收集数据生成到表中
                instance.collectData(export);
            } catch (Exception e) {
                LOGGER.error("CollectDataError: " + JSON.toJSONString(export), e);
                createrStatus = CreaterStatusEnum.FAILED.getCode();
            }

            // 更新任务状态
            crmReportFormsExportRepository.updateCreaterStatus(export.getId(), createrStatus);
        }
    }
}
