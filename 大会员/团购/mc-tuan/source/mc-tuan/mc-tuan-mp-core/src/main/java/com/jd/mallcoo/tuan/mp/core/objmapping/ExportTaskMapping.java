package com.jd.mallcoo.tuan.mp.core.objmapping;

import com.jd.mallcoo.tuan.mp.contract.response.ExportTaskDto;
import com.jd.mallcoo.tuan.pojo.mongo.ExportTask;
import org.mapstruct.Mapper;

import java.util.List;

import static org.mapstruct.factory.Mappers.getMapper;

@Mapper
public interface ExportTaskMapping {
    ExportTaskMapping INSTANCE = getMapper(ExportTaskMapping.class);

    ExportTaskDto toDto(ExportTask data);

    List<ExportTaskDto> toDto(List<ExportTask> data);
}
