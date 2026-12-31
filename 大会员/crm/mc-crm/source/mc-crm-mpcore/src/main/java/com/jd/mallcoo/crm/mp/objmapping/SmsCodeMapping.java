package com.jd.mallcoo.crm.mp.objmapping;

import com.jd.mallcoo.crm.mp.contract.response.dto.Page;
import com.jd.mallcoo.crm.mp.contract.response.dto.SmsCodeDTO;
import com.jd.mallcoo.crm.mp.domain.SmsCodeWrapper;
import com.jd.mallcoo.crm.pojo.SmsCode;
import org.mapstruct.Mapper;
import org.mapstruct.factory.Mappers;

/**
 * @author yuanchengman
 * @date 2021-05-11
 */
@Mapper
public interface SmsCodeMapping {
    SmsCodeMapping INSTANCE = Mappers.getMapper(SmsCodeMapping.class);

    SmsCodeWrapper toWrapper(SmsCode smsCode);

    Page<SmsCodeDTO> toPageResponse(Page<SmsCodeWrapper> pageData);
}
