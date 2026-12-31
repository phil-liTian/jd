package com.jd.mallcoo.mp.user.pojo;

import com.mongodb.lang.Nullable;
import lombok.Data;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.util.List;

/**
 * @Author: xyy
 * @Date: 2021/1/12 15:05
 */
@Data
@Document(collection = "DataPermission")
public class DataPermission extends EntityBase {
    /**
     * 归属类型  1：个人  2：岗位
     */
    @Field("RefType")
    private int refType;

    /**
     * 归属ID
     */
    @Field("RefID")
    private long refId;

    /**
     * 是否开启数据权限控制
     */
    @Field("IsDataControl")
    private boolean isDataControl;

    /**
     * 开启控制的系统功能点
     */
    @Field("DataControlList")
    private List<Integer> dataControlList;

    /**
     * 是否控制数据查看
     */
    @Field("IsControlQuery")
    private boolean isControlQuery;

    /**
     * 是否控制数据导出
     */
    @Field("IsControlExport")
    private boolean isControlExport;

    /**
     * 多少月内不受控制
     */
    @Field("DataControlByMonth")
    private Integer dataControlByMonth;

    /**
     * 是否开启隐私字段控制
     */
    @Field("IsSensitiveFieldControl")
    private boolean isSensitiveFieldControl;

    /**
     * 需要隐私的字段
     */
    @Field("SensitiveFieldList")
    private List<Integer> sensitiveFieldList;

    /**
     * 是否列表查看脱敏
     */
    @Field("IsSensitiveFieldQuery")
    private boolean isSensitiveFieldQuery;

    /**
     * 是否数据导出脱敏
     */
    @Field("IsSensitiveFieldExport")
    private boolean isSensitiveFieldExport;
}
