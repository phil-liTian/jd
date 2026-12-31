package com.jd.mallcoo.mp.mp.contract.response.mapper;

import com.jd.mallcoo.mp.common.enums.Status;
import com.jd.mallcoo.mp.mp.contract.response.mall.CommentDTO;
import com.jd.mallcoo.mp.pojo.entity.other.Comment;
import org.mapstruct.Mapper;
import org.mapstruct.Mapping;
import org.mapstruct.factory.Mappers;

import java.util.List;

/**
 * Comment 实体转 DTO Mapper
 */
@Mapper
public interface CommentMapper {

    CommentMapper INSTANCE = Mappers.getMapper(CommentMapper.class);

    @Mapping(target = "statusDesc", source = "status")
    CommentDTO toDto(Comment comment);

    List<CommentDTO> toDtoList(List<Comment> commentList);

    /**
     * Status 枚举转描述
     */
    default String mapStatusToDesc(Integer status) {
        if (status == null) {
            return null;
        }
        Status statusEnum = Status.fromCode(status);
        return statusEnum != null ? statusEnum.getDesc() : null;
    }
}