package com.jd.mallcoo.tuan.task.core.client.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

import java.util.List;

/**
 * @Author: xyy
 * @Date: 2021/1/12 16:02
 */
@Data
public class DataPermissionDTO {
    /**
     * 归属类型  1：个人  2：岗位
     */
    @JsonProperty("RefType")
    private int refType;

    /**
     * 归属ID
     */
    @JsonProperty("RefID")
    private long refId;

    /**
     * 是否开启数据权限控制
     */
    @JsonProperty("IsDataControl")
    private boolean isDataControl;

    /**
     * 开启控制的系统功能点
     */
    @JsonProperty("DataControlList")
    private List<Integer> dataControlList;

    /**
     * 是否控制数据查看
     */
    @JsonProperty("IsControlQuery")
    private boolean isControlQuery;

    /**
     * 是否控制数据导出
     */
    @JsonProperty("IsControlExport")
    private boolean isControlExport;

    /**
     * 多少月内不受控制
     */
    @JsonProperty("DataControlByMonth")
    private Integer dataControlByMonth;
    /**
     * 是否开启隐私字段控制
     */
    @JsonProperty("IsSensitiveFieldControl")
    private boolean isSensitiveFieldControl;
    /**
     * 需要隐私的字段
     */
    @JsonProperty("SensitiveFieldList")
    private List<Integer> sensitiveFieldList;
    /**
     * 需要隐私的字段【字段描述】
     */
    @JsonProperty("SensitiveFieldNameList")
    private List<String> sensitiveFieldNameList;
    /**
     * 是否列表查看脱敏
     */
    @JsonProperty("IsSensitiveFieldQuery")
    private boolean isSensitiveFieldQuery;

    /**
     * 是否数据导出脱敏
     */
    @JsonProperty("IsSensitiveFieldExport")
    private boolean isSensitiveFieldExport;


}
