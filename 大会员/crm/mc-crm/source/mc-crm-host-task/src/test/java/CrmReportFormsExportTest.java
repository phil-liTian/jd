import com.alibaba.fastjson.JSON;
import com.jd.mallcoo.crm.business.BonusOrderLockBusiness;
import com.jd.mallcoo.crm.enums.CreaterStatusEnum;
import com.jd.mallcoo.crm.job.ServiceInitializer;
import com.jd.mallcoo.crm.job.service.jobs.CrmReportFormsExportJob;
import com.jd.mallcoo.crm.job.service.jobs.stragetypattern.report.CrmReportFormsExportContext;
import com.jd.mallcoo.crm.job.service.jobs.stragetypattern.report.ReportDataCollector;
import com.jd.mallcoo.crm.pojo.CrmReportFormsExport;
import com.jd.mallcoo.crm.repository.CrmReportFormsExportRepository;
import org.junit.Test;
import org.junit.runner.RunWith;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.boot.test.context.SpringBootTest;
import org.springframework.test.context.junit4.SpringRunner;

import java.util.List;

/**
 * @author yuanchengman
 * @date 2021-01-21
 */
@RunWith(SpringRunner.class)
@SpringBootTest(classes = ServiceInitializer.class)
public class CrmReportFormsExportTest {
    @Autowired
    private CrmReportFormsExportContext context;

    @Autowired
    private CrmReportFormsExportRepository crmReportFormsExportRepository;

    private static final Logger LOGGER = LoggerFactory.getLogger(CrmReportFormsExportJob.class);

    @Autowired
    private BonusOrderLockBusiness bonusOrderLockBusiness;

    @Test
    public void test10() {
        // 查询待处理的任务列表
        CrmReportFormsExport export = crmReportFormsExportRepository.getById(247L);
        LOGGER.info("CrmReportFormsExportJob started: " + JSON.toJSONString(export));
        boolean locked = bonusOrderLockBusiness.isBonusClearUpdateTas(export.getBonusPoolId());
        if (locked) {
            LOGGER.info("CrmReportFormsExportJob积分池被锁定: " + JSON.toJSONString(export));
            return;
        }

        ReportDataCollector instance = context.getInstance(export.getCreaterType());
        if (instance == null) {
            LOGGER.error("CrmReportFormsExportJob生成类型不存在: " + JSON.toJSONString(export));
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

//        List<CrmReportFormsExport> exportList = crmReportFormsExportRepository.selectToDoList(1000);
//
//        for (CrmReportFormsExport export : exportList) {
//            LOGGER.info("CrmReportFormsExportJob started: " + JSON.toJSONString(export));
//            boolean locked = bonusOrderLockBusiness.isBonusClearUpdateTas(export.getBonusPoolId());
//            if (locked) {
//                LOGGER.info("CrmReportFormsExportJob积分池被锁定: " + JSON.toJSONString(export));
//                continue;
//            }
//
//            ReportDataCollector instance = context.getInstance(export.getCreaterType());
//            if (instance == null) {
//                LOGGER.error("CrmReportFormsExportJob生成类型不存在: " + JSON.toJSONString(export));
//                return;
//            }
//
//            // 更新任务状态
//            crmReportFormsExportRepository.updateCreaterStatus(export.getId(), CreaterStatusEnum.UNDERWAY.getCode());
//
//            int createrStatus = CreaterStatusEnum.SUCCEED.getCode();
//            try {
//                // 收集数据生成到表中
//                instance.collectData(export);
//            } catch (Exception e) {
//                LOGGER.error("CollectDataError: " + JSON.toJSONString(export), e);
//                createrStatus = CreaterStatusEnum.FAILED.getCode();
//            }
//
//            // 更新任务状态
//            crmReportFormsExportRepository.updateCreaterStatus(export.getId(), createrStatus);
//        }
    }

    @Test
    public void test1() {
        CrmReportFormsExport export = new CrmReportFormsExport();
        export.setId(7L);
        export.setGroupId(2L);
        export.setBonusPoolId(2L);
        export.setCreaterType(2);

        ReportDataCollector instance = context.getInstance(export.getCreaterType());
        if (instance == null) {
            return;
        }

        instance.collectData(export);
    }

    @Test
    public void test2() {
        CrmReportFormsExport export = new CrmReportFormsExport();
        export.setId(114L);
        export.setGroupId(180L);
        export.setBonusPoolId(227L);
        export.setCreaterType(2);
        export.setEndTime(null);

        ReportDataCollector instance = context.getInstance(export.getCreaterType());
        if (instance == null) {
            return;
        }

        instance.collectData(export);
    }
}
