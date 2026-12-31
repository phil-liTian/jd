package com.jd.mallcoo.crm.mp.objmapping;

import cn.hutool.core.bean.BeanUtil;
import com.jd.mallcoo.crm.mp.contract.request.ConsBonusHistoryPageQueryRequest;
import com.jd.mallcoo.crm.mp.contract.request.ConsBonusLimitRulePageQueryRequest;
import com.jd.mallcoo.crm.mp.contract.response.dto.ConsBonusHistoryWrapperDTO;
import com.jd.mallcoo.crm.mp.contract.response.dto.ConsBonusLimitRuleWrapperDTO;
import com.jd.mallcoo.crm.mp.contract.response.dto.Page;
import com.jd.mallcoo.crm.mp.domain.ConsBonusHistoryPageQueryParam;
import com.jd.mallcoo.crm.mp.domain.ConsBonusHistoryWrapper;
import com.jd.mallcoo.crm.mp.domain.ConsBonusLimitRulePageQueryParam;
import com.jd.mallcoo.crm.mp.domain.ConsBonusLimitRuleWrapper;
import org.mapstruct.Mapper;
import org.mapstruct.factory.Mappers;

@Mapper
public interface ConsBonusLimitRuleMapping {
    ConsBonusLimitRuleMapping INSTANCE = Mappers.getMapper(ConsBonusLimitRuleMapping.class);

    default ConsBonusLimitRulePageQueryParam toParam(ConsBonusLimitRulePageQueryRequest request) {
        ConsBonusLimitRulePageQueryParam param = new ConsBonusLimitRulePageQueryParam();
        BeanUtil.copyProperties(request, param);
        return param;
    }

    Page<ConsBonusLimitRuleWrapperDTO> toPageDTO(Page<ConsBonusLimitRuleWrapper> data);
}
