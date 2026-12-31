package com.jd.mallcoo.mp.host.mp.contract.response.mallregapply;

import com.jd.mallcoo.mp.pojo.entity.app.MallApply;
import com.jd.mallcoo.mp.pojo.entity.group.Mall;
import com.jd.mallcoo.mp.pojo.entity.other.OperationLog;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 审核信息编辑页面V2响应
 */
@Data
@Schema(description = "审核信息编辑页面V2响应")
public class AuditInfoEditV2Response {

    @Schema(description = "商场申请信息")
    private MallApply mallApply;

    @Schema(description = "商场信息")
    private Mall mall;

    @Schema(description = "操作日志列表")
    private List<OperationLog> operationLogList;

    @Schema(description = "视图名称")
    private String viewName;

    @Schema(description = "页面标题")
    private String title;
}
