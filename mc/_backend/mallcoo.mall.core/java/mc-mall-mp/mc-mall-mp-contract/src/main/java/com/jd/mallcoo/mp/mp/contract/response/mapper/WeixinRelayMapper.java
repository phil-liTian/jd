package com.jd.mallcoo.mp.mp.contract.response.mapper;

import com.jd.mallcoo.mp.mp.contract.response.user.WeixinRelayDTO;
import com.jd.mallcoo.mp.pojo.entity.common.WeixinRelay;
import org.mapstruct.Mapper;
import org.mapstruct.factory.Mappers;

/**
 * WeixinRelay 实体转 DTO Mapper
 */
@Mapper
public interface WeixinRelayMapper {

    WeixinRelayMapper INSTANCE = Mappers.getMapper(WeixinRelayMapper.class);

    WeixinRelayDTO toDto(WeixinRelay weixinRelay);
}