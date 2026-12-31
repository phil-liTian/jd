package com.jd.mallcoo.crm.mp.objmapping;

import com.jd.mallcoo.crm.mp.contract.request.CrmReportFormsExportPageRequest;
import com.jd.mallcoo.crm.mp.contract.response.dto.CrmReportFormsExportDTO;
import com.jd.mallcoo.crm.mp.contract.response.dto.CrmReportFormsExportWrapperDTO;
import com.jd.mallcoo.crm.mp.contract.response.dto.Page;
import com.jd.mallcoo.crm.mp.domain.CrmReportFormsExportPageQueryParam;
import com.jd.mallcoo.crm.mp.domain.CrmReportFormsExportWrapper;
import com.jd.mallcoo.crm.pojo.CrmReportFormsExport;
import org.mapstruct.Mapper;
import org.mapstruct.factory.Mappers;

/**
 * @author YUANCHENGMAN
 * @date 2020-10-10
 */
@Mapper
public interface CrmReportFormsExportMapping {
    CrmReportFormsExportMapping INSTANCE = Mappers.getMapper(CrmReportFormsExportMapping.class);

    CrmReportFormsExportPageQueryParam toParam(CrmReportFormsExportPageRequest request);

    Page<CrmReportFormsExportDTO> toPageDTO(Page<CrmReportFormsExport> data);

    Page<CrmReportFormsExportWrapperDTO> toPageWrapperDTO(Page<CrmReportFormsExportWrapper> data);
}
