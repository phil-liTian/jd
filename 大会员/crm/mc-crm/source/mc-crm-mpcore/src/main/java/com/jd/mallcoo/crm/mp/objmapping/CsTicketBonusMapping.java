package com.jd.mallcoo.crm.mp.objmapping;

import com.jd.mallcoo.crm.contract.request.consume.ConsumePayCModel;
import com.jd.mallcoo.crm.mp.contract.request.ConsumePayMPModel;
import com.jd.mallcoo.crm.mp.contract.request.CsTicketBonusInsertRequest;
import com.jd.mallcoo.crm.mp.contract.request.CsTicketBonusPageQueryRequest;
import com.jd.mallcoo.crm.mp.contract.response.dto.ConsumePayDTO;
import com.jd.mallcoo.crm.mp.contract.response.dto.CsTicketBonusDTO;
import com.jd.mallcoo.crm.mp.contract.response.dto.CsTicketBonusDetailDTO;
import com.jd.mallcoo.crm.mp.contract.response.dto.Page;
import com.jd.mallcoo.crm.mp.domain.CsTicketBonusExportWrapper;
import com.jd.mallcoo.crm.mp.domain.CsTicketBonusInsertParam;
import com.jd.mallcoo.crm.mp.domain.CsTicketBonusPageQueryParam;
import com.jd.mallcoo.crm.mp.export.CsTicketBonusExport;
import com.jd.mallcoo.crm.pojo.ConsumePay;
import com.jd.mallcoo.crm.pojo.CsTicketBonus;
import org.mapstruct.Mapper;
import org.mapstruct.factory.Mappers;

import java.util.List;

/**
 * @author YUANCHENGMAN
 * @date 2020-09-21
 */
@Mapper
public interface CsTicketBonusMapping {

    CsTicketBonusMapping INSTANCE = Mappers.getMapper(CsTicketBonusMapping.class);

    CsTicketBonusPageQueryParam toParam(CsTicketBonusPageQueryRequest request);

    Page<CsTicketBonusDTO> toPageDTO(Page<CsTicketBonus> data);

    CsTicketBonusInsertParam toInsertParam(CsTicketBonusInsertRequest request);

    CsTicketBonusDetailDTO toDetailDTO(CsTicketBonus csTicketBonus);

    CsTicketBonusExport toExport(CsTicketBonusExportWrapper data);

    List<ConsumePayCModel> toConsumePayList(List<ConsumePayMPModel> list);

    List<ConsumePayDTO> toConsumePayDTOlList(List<ConsumePay> list);

    List<CsTicketBonusExport> toExportList(List<CsTicketBonusExportWrapper> list);
}
