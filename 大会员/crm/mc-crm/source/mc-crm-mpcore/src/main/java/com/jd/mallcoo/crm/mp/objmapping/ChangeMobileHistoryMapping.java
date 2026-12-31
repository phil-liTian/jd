package com.jd.mallcoo.crm.mp.objmapping;

import com.jd.mallcoo.crm.mp.contract.request.UserChangeMobileHistoryPageQueryRequest;
import com.jd.mallcoo.crm.mp.contract.response.dto.ChangeMobileHistoryDTO;
import com.jd.mallcoo.crm.mp.contract.response.dto.Page;
import com.jd.mallcoo.crm.mp.domain.ChangeMobileHistoryPageQueryParam;
import com.jd.mallcoo.crm.pojo.ChangeMobileHistory;
import org.mapstruct.Mapper;
import org.mapstruct.factory.Mappers;

/**
 * @author YUANCHENGMAN
 * @date 2020-09-15
 */
@Mapper
public interface ChangeMobileHistoryMapping {

    ChangeMobileHistoryMapping INSTANCE = Mappers.getMapper(ChangeMobileHistoryMapping.class);

    ChangeMobileHistoryPageQueryParam toParam(UserChangeMobileHistoryPageQueryRequest request);

    Page<ChangeMobileHistoryDTO> toPageDTO(Page<ChangeMobileHistory> data);

    ChangeMobileHistoryDTO toPageDTO(ChangeMobileHistory history);
}
