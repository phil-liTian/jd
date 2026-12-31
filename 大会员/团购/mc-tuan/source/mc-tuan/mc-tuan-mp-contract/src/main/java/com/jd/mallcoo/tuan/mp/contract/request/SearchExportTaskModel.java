package com.jd.mallcoo.tuan.mp.contract.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.tuan.mp.contract.base.BasePageRequest;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.time.LocalDateTime;

@Data
@Schema(description = "导出任务查询模型")
public class SearchExportTaskModel extends BasePageRequest {

    private SearchExportTaskItemModel searchModel;

}