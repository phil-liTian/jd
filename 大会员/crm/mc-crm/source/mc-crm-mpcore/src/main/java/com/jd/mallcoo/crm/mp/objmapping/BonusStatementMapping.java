package com.jd.mallcoo.crm.mp.objmapping;

import com.jd.mallcoo.crm.mp.client.model.bonusStatementClient.*;
import com.jd.mallcoo.crm.mp.contract.request.bonusstatement.*;
import com.jd.mallcoo.crm.mp.contract.response.dto.bonusstatement.BonusStatementDTO;
import com.jd.mallcoo.crm.mp.contract.response.dto.bonusstatement.GlobalConfigDTO;
import com.jd.mallcoo.crm.mp.contract.response.dto.bonusstatement.StatementUnitDTO;
import org.mapstruct.Mapper;
import org.mapstruct.factory.Mappers;

import java.util.List;

/**
 * @author zhongjianxian
 * @date 2023-03-13
 */
@Mapper
public interface BonusStatementMapping {
    BonusStatementMapping INSTANCE = Mappers.getMapper(BonusStatementMapping.class);


    GetStatementUnitListRequest toGetStatementUnitListRequest(StatementUnitPageRequest request);

    List<StatementUnitDTO> toStatementUnitDTOList(List<StatementUnitDto> data);

    GetStatementUnitRequest toGetStatementUnitRequest(StatementUnitGetRequest request);

    SaveStatementUnitRequest toSaveStatementUnitRequest(StatementUnitSaveRequest request);

    DelStatementUnitRequest toDelStatementUnitRequest(StatementUnitDelRequest request);

    SaveStatementUnitRateConfigRequest toSaveStatementUnitRateConfigRequest(StatementUnitRateConfigSaveRequest request);

    ReCalculteBonusStatementRequest toReCalculteBonusStatementRequest(BonusStatementReCalculteRequest request);

    List<BonusStatementDTO> toBonusStatementDtoList(List<BonusStatementDto> data);

    GetBonusStatementListRequest toGetBonusStatementListRequest(BonusStatementListGetRequest request);

    ExportExcelsBonusStatementRequest toExportExcelsBonusStatementRequest(BonusStatementexportExcelsRequest request);

    SaveGlobalConfigRequest toSaveGlobalConfigRequest(GlobalConfigSaveRequest request);

    GetGlobalConfigRequest toGetGlobalConfigRequest(GlobalConfigGetRequest request);

    GlobalConfigDTO toGlobalConfigDTO(GlobalConfigDto data);

    StatementUnitDTO toStatementUnitDTO(StatementUnitDto data);
}
