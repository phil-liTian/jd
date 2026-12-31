package com.jd.paas.custom.mp.core.client.mp;

import io.swagger.annotations.ApiModelProperty;
import lombok.Data;

/**
 * @Author penghaiqing3
 * @Date 2025/3/12 20:23
 * @Desc TODO
 */
@Data
public class ExportResultDTO {
    @ApiModelProperty("主键")
    private Long id;
    @ApiModelProperty("用户ID")
    private Long userID;
    @ApiModelProperty("用户名")
    private String userName;
    @ApiModelProperty("商场ID")
    private Long mallID;
    @ApiModelProperty("集团ID")
    private Long groupID;
    @ApiModelProperty("导出任务类型")
    private Integer exportType;
    @ApiModelProperty("查询条件")
    private String filterExp;
    @ApiModelProperty("下载地址")
    private String downloadUrl;
    @ApiModelProperty("导出状态 0,无意义的 1,排队中 2,导出中 3,导出成功 4,导出失败 5,已失效")
    private Integer status;
    @ApiModelProperty("描述")
    private String desc;
}
