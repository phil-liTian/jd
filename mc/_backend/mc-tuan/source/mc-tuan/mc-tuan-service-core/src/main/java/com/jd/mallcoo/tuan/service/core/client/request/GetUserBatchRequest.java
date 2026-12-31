package com.jd.mallcoo.tuan.service.core.client.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.tuan.service.core.client.dto.GetUserBatchModel;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

@Data
public class GetUserBatchRequest {

    @JsonProperty("GetList")
    @Schema(description = "获取用户列表")
    private List<GetUserBatchModel> getList;
}
