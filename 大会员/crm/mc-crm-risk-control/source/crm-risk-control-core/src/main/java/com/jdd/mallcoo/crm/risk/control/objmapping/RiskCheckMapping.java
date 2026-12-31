package com.jdd.mallcoo.crm.risk.control.objmapping;

import com.jdd.mallcoo.crm.risk.control.contract.request.RiskCheckRequest;
import com.jdd.mallcoo.crm.risk.control.enums.CommonEnum;
import com.jdd.mallcoo.crm.risk.control.enums.UserActionEnum;
import com.jdd.mallcoo.crm.risk.control.enums.UserRiskTypeEnum;
import com.jdd.mallcoo.crm.risk.control.service.riskcheck.RiskCheckParam;
import org.mapstruct.Mapper;
import org.mapstruct.factory.Mappers;

/**
 * @author yuanchengman
 * @date 2020-12-15
 */
@Mapper
public interface RiskCheckMapping {
    RiskCheckMapping INSTANCE = Mappers.getMapper(RiskCheckMapping.class);

    default UserRiskTypeEnum toUserRiskTypeEnum(Integer type) {
        return CommonEnum.getEnum(type, UserRiskTypeEnum.class);
    }

    default UserActionEnum toUserActionEnum(Integer type) {
        return CommonEnum.getEnum(type, UserActionEnum.class);
    }

    RiskCheckParam toParam(RiskCheckRequest request);
}
