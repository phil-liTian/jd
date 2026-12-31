package com.jd.mallcoo.custom.mp.contract.response.taikoo.vic;

import com.alibaba.excel.annotation.ExcelIgnore;
import com.fasterxml.jackson.annotation.JsonFormat;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalTime;
import java.util.List;

/**
 * @Author penghaiqing3
 * @Date 2025/10/14 16:58
 * @Desc 预约记录-日历
 */
public class ReservationRecordListByCalendarDayResponse {
    /**
     * 桌台ID
     */
    @ApiModelProperty(value = "桌台ID", example = "table123")
    private String tableId;

    /**
     * 桌台名称
     */
    @ApiModelProperty(value = "桌台名称", example = "VIP桌台1")
    private String tableName;

    /**
     * 可容纳人数
     */
    @ApiModelProperty(value = "可容纳人数", example = "4")
    private Integer capacity;

    @ApiModelProperty(value = "预约记录列表")
    private List<ReservationRecordByCalendarDay> recordList;

    public static class ReservationRecordByCalendarDay{
        /**
         * 预约记录ID
         */
        @ApiModelProperty(value = "预约记录ID", example = "123456")
        private Long id;

        /**
         * 预约场次
         */
        @ApiModelProperty(value = "预约场次开始时间", example = "14:00")
        @JsonFormat(pattern = "HH:mm")
        private LocalTime sessionStart;

        /**
         * 预约场次结束时间
         */
        @ApiModelProperty(value = "预约场次结束时间", example = "16:00")
        @JsonFormat(pattern = "HH:mm")
        private LocalTime sessionEnd;

        /**
         * 是否预约下午茶
         */
        @ApiModelProperty(value = "是否预约下午茶", example = "true")
        private Boolean hasAfternoonTea;

        /**
         * 预约状态（1:待使用, 2:使用中, 3:已使用, 4:已取消, 5:已过期, 6:预约失败）
         */
        @ApiModelProperty(value = "预约状态（1:待使用, 2:使用中, 3:已使用, 4:已取消, 5:已过期, 6:预约失败）", example = "1")
        private Integer status;


        public Long getId() {
            return id;
        }

        public void setId(Long id) {
            this.id = id;
        }

        public LocalTime getSessionStart() {
            return sessionStart;
        }

        public void setSessionStart(LocalTime sessionStart) {
            this.sessionStart = sessionStart;
        }

        public LocalTime getSessionEnd() {
            return sessionEnd;
        }

        public void setSessionEnd(LocalTime sessionEnd) {
            this.sessionEnd = sessionEnd;
        }

        public Boolean getHasAfternoonTea() {
            return hasAfternoonTea;
        }

        public void setHasAfternoonTea(Boolean hasAfternoonTea) {
            this.hasAfternoonTea = hasAfternoonTea;
        }

        public Integer getStatus() {
            return status;
        }

        public void setStatus(Integer status) {
            this.status = status;
        }
    }

    public String getTableId() {
        return tableId;
    }

    public void setTableId(String tableId) {
        this.tableId = tableId;
    }

    public String getTableName() {
        return tableName;
    }

    public void setTableName(String tableName) {
        this.tableName = tableName;
    }

    public Integer getCapacity() {
        return capacity;
    }

    public void setCapacity(Integer capacity) {
        this.capacity = capacity;
    }

    public List<ReservationRecordByCalendarDay> getRecordList() {
        return recordList;
    }

    public void setRecordList(List<ReservationRecordByCalendarDay> recordList) {
        this.recordList = recordList;
    }
}
