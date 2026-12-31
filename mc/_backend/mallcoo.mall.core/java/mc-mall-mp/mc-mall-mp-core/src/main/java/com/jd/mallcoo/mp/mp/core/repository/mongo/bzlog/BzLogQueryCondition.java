package com.jd.mallcoo.mp.mp.core.repository.mongo.bzlog;

import lombok.Getter;
import lombok.Setter;

import java.time.LocalDateTime;

/**
 * 业务日志查询条件
 * 对应 .NET: BzLogRepository.GetBzLogList / GetLogList 的查询参数
 * <p>
 * 用于封装业务日志列表查询的条件参数，支持分页。
 *
 * @author mallcoo
 */
@Getter
@Setter
public class BzLogQueryCondition {

    /** 商场ID（列表查询时必填，对比查询时可选） */
    private Long mallId;

    /** 操作开始时间 */
    private LocalDateTime startTime;

    /** 操作结束时间 */
    private LocalDateTime endTime;

    /** 业务类型ID */
    private Integer bzTypeId;

    /** 关联业务实体ID */
    private String bzRefId;

    /** 表名 */
    private String tableName;

    /** 操作人账号名称（模糊查询） */
    private String operator;

    /** 页码（从1开始） */
    private int pageIndex = 1;

    /** 每页大小 */
    private int pageSize = 10;

    /**
     * 快速创建查询条件
     *
     * @return 查询条件对象
     */
    public static BzLogQueryCondition builder() {
        return new BzLogQueryCondition();
    }

    public BzLogQueryCondition mallId(Long mallId) {
        this.mallId = mallId;
        return this;
    }

    public BzLogQueryCondition startTime(LocalDateTime startTime) {
        this.startTime = startTime;
        return this;
    }

    public BzLogQueryCondition endTime(LocalDateTime endTime) {
        this.endTime = endTime;
        return this;
    }

    public BzLogQueryCondition bzTypeId(Integer bzTypeId) {
        this.bzTypeId = bzTypeId;
        return this;
    }

    public BzLogQueryCondition bzRefId(String bzRefId) {
        this.bzRefId = bzRefId;
        return this;
    }

    public BzLogQueryCondition tableName(String tableName) {
        this.tableName = tableName;
        return this;
    }

    public BzLogQueryCondition operator(String operator) {
        this.operator = operator;
        return this;
    }

    public BzLogQueryCondition pageIndex(int pageIndex) {
        this.pageIndex = pageIndex;
        return this;
    }

    public BzLogQueryCondition pageSize(int pageSize) {
        this.pageSize = pageSize;
        return this;
    }
}
