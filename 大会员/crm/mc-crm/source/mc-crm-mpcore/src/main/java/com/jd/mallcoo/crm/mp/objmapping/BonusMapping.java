package com.jd.mallcoo.crm.mp.objmapping;

import com.jd.mallcoo.crm.mp.contract.request.WrapperBonusPageQueryRequest;
import com.jd.mallcoo.crm.mp.contract.response.dto.BonusWrapperDTO;
import com.jd.mallcoo.crm.mp.contract.response.dto.Page;
import com.jd.mallcoo.crm.mp.domain.BonusWrapper;
import com.jd.mallcoo.crm.mp.domain.BonusWrapperPageQueryParam;
import com.jd.mallcoo.crm.mp.es.entity.ESBonus;
import org.mapstruct.Mapper;
import org.mapstruct.factory.Mappers;

/**
 * @author YUANCHENGMAN
 * @date 2020-09-10
 */
@Mapper
public interface BonusMapping {

    BonusMapping INSTANCE = Mappers.getMapper(BonusMapping.class);

    BonusWrapperPageQueryParam toPageParam(WrapperBonusPageQueryRequest request);

    Page<BonusWrapperDTO> toPageResponse(Page<BonusWrapper> bonus);

    BonusWrapperDTO toDTO(BonusWrapper wrapper);

    BonusWrapper toBonusWrapper(ESBonus item);
}
