package com.jd.mallcoo.mp.mp.contract.response.page;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 初始化页面JSON响应DTO
 * 对应 initPageJson 返回
 */
@Data
@Schema(description = "初始化页面JSON响应")
public class InitPageJsonResponse {
    
    @Schema(description = "操作日志列表")
    private List<String> logList;
}
