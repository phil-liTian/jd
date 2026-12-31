package com.jd.mallcoo.mp.mp.contract.response.mapper;

import com.jd.mallcoo.mp.mp.contract.request.mall.MallQAFastReplyRequest;
import com.jd.mallcoo.mp.mp.contract.response.mall.MallQAFastReplyDto;
import com.jd.mallcoo.mp.pojo.entity.MallQAFastReply;
import org.mapstruct.Mapper;
import org.mapstruct.factory.Mappers;

import java.util.List;

/**
 * MallQAFastReply 实体转 DTO Mapper
 */
@Mapper
public interface MallQAFastReplyMapper {

    MallQAFastReplyMapper INSTANCE = Mappers.getMapper(MallQAFastReplyMapper.class);

    MallQAFastReply toEntity(MallQAFastReplyRequest request);

    MallQAFastReplyDto toDto(MallQAFastReply mallQAFastReply);

    List<MallQAFastReplyDto> toDtoList(List<MallQAFastReply> fastReplyList);
}