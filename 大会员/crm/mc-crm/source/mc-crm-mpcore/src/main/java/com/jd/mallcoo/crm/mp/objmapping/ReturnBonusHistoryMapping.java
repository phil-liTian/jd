package com.jd.mallcoo.crm.mp.objmapping;

import com.jd.mallcoo.crm.contract.response.dto.ReturnConsumeDTO;
import com.jd.mallcoo.crm.mp.contract.request.ReturnBonusHistoryPageQueryRequest;
import com.jd.mallcoo.crm.mp.contract.response.dto.Page;
import com.jd.mallcoo.crm.mp.contract.response.dto.ReturnBonusHistoryDTO;
import com.jd.mallcoo.crm.mp.contract.response.dto.ReturnBonusHistoryWrapperDTO;
import com.jd.mallcoo.crm.mp.contract.response.dto.ReturnConsumeStatusDTO;
import com.jd.mallcoo.crm.mp.domain.ReturnBonusHistoryPageQueryParam;
import com.jd.mallcoo.crm.mp.domain.ReturnBonusHistoryWrapper;
import com.jd.mallcoo.crm.mp.export.ReturnBonusHistoryGroupExport;
import com.jd.mallcoo.crm.mp.export.ReturnBonusHistoryProjectExport;
import com.jd.mallcoo.crm.pojo.ReturnBonusHistory;
import org.mapstruct.Mapper;
import org.mapstruct.factory.Mappers;

import java.util.List;

/**
 * @author YUANCHENGMAN
 * @date 2020-09-18
 */
@Mapper
public interface ReturnBonusHistoryMapping {

    ReturnBonusHistoryMapping INSTANCE = Mappers.getMapper(ReturnBonusHistoryMapping.class);

    ReturnBonusHistoryPageQueryParam toParam(ReturnBonusHistoryPageQueryRequest request);

    Page<ReturnBonusHistoryWrapperDTO> toPageDTO(Page<ReturnBonusHistoryWrapper> data);

    ReturnBonusHistoryWrapperDTO toPageDTO(ReturnBonusHistoryWrapper wrapper);

    ReturnBonusHistoryDTO toDTO(ReturnBonusHistory returnBonusHistory);

    ReturnConsumeStatusDTO toReturnConsumeStatusDTO(ReturnConsumeDTO data);
    
    ReturnBonusHistoryProjectExport toProject(ReturnBonusHistoryGroupExport data);

    List<ReturnBonusHistoryProjectExport> toProjectList(List<ReturnBonusHistoryGroupExport> list);
}
