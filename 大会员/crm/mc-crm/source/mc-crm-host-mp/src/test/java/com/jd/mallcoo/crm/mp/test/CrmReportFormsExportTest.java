package com.jd.mallcoo.crm.mp.test;

import com.jd.mallcoo.crm.mp.contract.request.CrmReportFormsExportPageRequest;
import com.jd.mallcoo.crm.mp.contract.response.dto.CrmReportFormsExportWrapperDTO;
import com.jd.mallcoo.crm.mp.contract.response.dto.Page;
import com.jd.mallcoo.crm.mp.domain.CrmReportFormsExportPageQueryParam;
import com.jd.mallcoo.crm.mp.domain.CrmReportFormsExportWrapper;
import com.jd.mallcoo.crm.mp.objmapping.CrmReportFormsExportMapping;
import com.jd.mallcoo.crm.mp.repository.dao.ProjectMapper;
import com.jd.mallcoo.crm.mp.service.CrmReportFormsExportService;
import com.jd.mallcoo.crm.mp.web.ServiceInitializer;
import com.jd.mallcoo.crm.pojo.Project;
import org.junit.Test;
import org.junit.runner.RunWith;
import org.springframework.boot.test.context.SpringBootTest;
import org.springframework.test.context.junit4.SpringJUnit4ClassRunner;

import javax.annotation.Resource;

@RunWith(SpringJUnit4ClassRunner.class)
@SpringBootTest(classes = ServiceInitializer.class, webEnvironment = SpringBootTest.WebEnvironment.MOCK)
public class CrmReportFormsExportTest {
    @Resource
    private CrmReportFormsExportService crmReportFormsExportService;

    @Test
    public void testRun() {
        CrmReportFormsExportPageRequest request=new CrmReportFormsExportPageRequest();
        request.setProjectId(3L);
        request.setGroupId(2L);
        request.setPageIndex(1);
        request.setPageSize(10);
        request.setPrePageIndex(1);

        CrmReportFormsExportPageQueryParam param = CrmReportFormsExportMapping.INSTANCE.toParam(request);
        param.setType(4);
        if (param.getCreateTimeEnd() != null) {
            param.setCreateTimeEnd(param.getCreateTimeEnd().plusSeconds(1));
        }
        Page<CrmReportFormsExportWrapper> data = crmReportFormsExportService.getPage(param);
        Page<CrmReportFormsExportWrapperDTO> dto = CrmReportFormsExportMapping.INSTANCE.toPageWrapperDTO(data);

    }
}
