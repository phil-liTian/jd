package com.jd.mallcoo.crm.mp.objmapping;

import com.jd.mallcoo.crm.mp.contract.request.MemberGradingMessageSettingRequest;
import com.jd.mallcoo.crm.mp.contract.response.dto.MemberGradingMessageSettingDTO;
import com.jd.mallcoo.crm.mp.domain.MemberGradingMessageSettingParam;
import com.jd.mallcoo.crm.pojo.MemberGradingMessageSetting;
import org.mapstruct.Mapper;
import org.mapstruct.factory.Mappers;

@Mapper
public interface MemberGradingMessageSettingMapping {
    MemberGradingMessageSettingMapping INSTANCE = Mappers.getMapper(MemberGradingMessageSettingMapping.class);
    //MemberGradingMessageSettingDTO toDTO(MemberGradingMessageSetting setting);
    MemberGradingMessageSetting toEntity(MemberGradingMessageSettingParam param);
    //MemberGradingMessageSettingParam toParam(MemberGradingMessageSettingRequest request);

}
