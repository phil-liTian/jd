package com.jd.mallcoo.crm.mp.objmapping;

import com.jd.mallcoo.crm.mp.contract.request.ExportTaskPageQueryRequest;
import com.jd.mallcoo.crm.mp.contract.response.dto.DownloadRecordDTO;
import com.jd.mallcoo.crm.mp.contract.response.dto.ExportTaskDTO;
import com.jd.mallcoo.crm.mp.contract.response.dto.ExportTaskDetailDTO;
import com.jd.mallcoo.crm.mp.domain.ExportTaskPageQueryParam;
import com.jd.mallcoo.crm.pojo.DownloadRecord;
import com.jd.mallcoo.crm.pojo.ExportTask;
import org.mapstruct.Mapper;
import org.mapstruct.factory.Mappers;

import java.util.List;

@Mapper
public interface ExportTaskMapping {
    ExportTaskMapping INSTANCE = Mappers.getMapper(ExportTaskMapping.class);

    ExportTaskPageQueryParam toParam(ExportTaskPageQueryRequest request);

    List<ExportTaskDTO> toDTO(List<ExportTask> records);

    List<DownloadRecordDTO> toDownloadDTO(List<DownloadRecord> downloadRecordList);

    ExportTaskDetailDTO toDetail(ExportTask exportTask);
}
