package com.jd.mallcoo.mp.user.contract.pmsn.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

import java.util.List;

/**
 * @Author: xyy
 * @Date: 2021/1/18 15:39
 */
@Data
public class DataPermissionDetailDTO {
    /**
     * 是否开启数据权限控制
     */
    @JsonProperty("isDataControl")
    private boolean isDataControl;

    /**
     * 开启控制的系统功能点
     */
    @JsonProperty("dataControlList")
    private List<Integer> dataControlList;

    /**
     * 是否控制数据查看
     */
    @JsonProperty("isControlQuery")
    private boolean isControlQuery;

    /**
     * 是否控制数据导出
     */
    @JsonProperty("isControlExport")
    private boolean isControlExport;

    /**
     * 多少月内不受控制
     */
    @JsonProperty("dataControlByMonth")
    private Integer dataControlByMonth;

    /**
     * 是否开启隐私字段控制
     */
    @JsonProperty("isSensitiveFieldControl")
    private boolean isSensitiveFieldControl;

    /**
     * 需要隐私的字段
     */
    @JsonProperty("sensitiveFieldList")
    private List<Integer> sensitiveFieldList;

    /**
     * 是否列表查看脱敏
     */
    @JsonProperty("isSensitiveFieldQuery")
    private boolean isSensitiveFieldQuery;

    /**
     * 是否数据导出脱敏
     */
    @JsonProperty("isSensitiveFieldExport")
    private boolean isSensitiveFieldExport;
}
