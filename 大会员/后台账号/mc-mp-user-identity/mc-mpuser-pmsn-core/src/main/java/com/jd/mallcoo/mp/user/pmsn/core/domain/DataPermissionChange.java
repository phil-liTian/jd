package com.jd.mallcoo.mp.user.pmsn.core.domain;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.mp.user.contract.pmsn.UpdateUserRequest;
import lombok.Data;

import java.util.List;

/**
 * @Author: xyy
 * @Date: 2021/1/18 14:56
 */
@Data
public class DataPermissionChange {
    /**
     * 是否开启数据权限控制
     */
    private boolean isDataControl;

    /**
     * 开启控制的系统功能点
     */
    private List<Integer> dataControlList;

    /**
     * 是否控制数据查看
     */
    private boolean isControlQuery;

    /**
     * 是否控制数据导出
     */
    private boolean isControlExport;

    /**
     * 多少月内不受控制
     */
    private Integer dataControlByMonth;

    /**
     * 是否开启隐私字段控制
     */
    private boolean isSensitiveFieldControl;

    /**
     * 需要隐私的字段
     */
    private List<Integer> sensitiveFieldList;

    /**
     * 是否列表查看脱敏
     */
    private boolean isSensitiveFieldQuery;

    /**
     * 是否数据导出脱敏
     */
    private boolean isSensitiveFieldExport;

    public DataPermissionChange(UpdateUserRequest request) {
        this.isDataControl = request.isDataControl();
        this.dataControlList = request.getDataControlList();
        this.isControlQuery = request.isControlQuery();
        this.isControlExport = request.isControlExport();
        this.dataControlByMonth = request.getDataControlByMonth();
        this.isSensitiveFieldControl = request.isSensitiveFieldControl();
        this.sensitiveFieldList = request.getSensitiveFieldList();
        this.isSensitiveFieldQuery = request.isSensitiveFieldQuery();
        this.isSensitiveFieldExport = request.isSensitiveFieldExport();
    }
}
