package com.jd.mallcoo.mp.pojo.dto;

import com.jd.mallcoo.mp.pojo.entity.index.Todo;
import org.mapstruct.Mapper;
import org.mapstruct.Mapping;
import org.mapstruct.factory.Mappers;

import java.util.List;

/**
 * Todo Entity 与 DTO 转换器
 */
@Mapper
public interface TodoMapper {

    TodoMapper INSTANCE = Mappers.getMapper(TodoMapper.class);

    TodoDTO toDTO(Todo entity);

    List<TodoDTO> toDTOList(List<Todo> entityList);

    /**
     * DTO转Entity，使用手動映射避免IAutoIncr接口问题
     */
    default Todo toEntity(TodoDTO dto) {
        if (dto == null) {
            return null;
        }
        Todo todo = new Todo();
        todo.setId(dto.getId());
        todo.setCode(dto.getCode());
        todo.setName(dto.getName());
        todo.setDesc(dto.getDesc());
        todo.setUrl(dto.getUrl());
        todo.setStatus(dto.getStatus());
        todo.setCreateTime(dto.getCreateTime());
        todo.setCreaterId(dto.getCreaterId());
        todo.setCreater(dto.getCreater());
        todo.setUpdateTime(dto.getUpdateTime());
        todo.setUpdatorId(dto.getUpdatorId());
        todo.setUpdator(dto.getUpdator());
        return todo;
    }
}