package com.jd.mallcoo.custom.mp.contract.dto.jm;

import com.jd.mallcoo.custom.common.annotations.ExcelAttribute;
import com.jd.mallcoo.custom.mp.contract.base.BaseDto;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

public class JmBounActionMappingListResponse extends BaseDto {
    @ExcelAttribute(order = 1, headerName = "猫酷积分方式")
    private String mallcooActionName;
    private Integer mallcooActionKey;
    private Integer changeMethod;
    @ExcelAttribute(order = 3, headerName = "增减类型")
    private String txtchangeMethod;
    @ExcelAttribute(order = 4, headerName = "大会员积分类型任务id")
    private Long taskId;
    @ExcelAttribute(order = 5, headerName = "大会员积分账户id")
    private Long accountId;
    private Long channelId;
    @ExcelAttribute(order = 6, headerName = "猫酷积分渠道Id")
    private String channelName;
    private List<JMBounActionMappingLog> logs = new ArrayList<>();

    public String getMallcooActionName() {
        return mallcooActionName;
    }

    public void setMallcooActionName(String mallcooActionName) {
        this.mallcooActionName = mallcooActionName;
    }

    public Integer getMallcooActionKey() {
        return mallcooActionKey;
    }

    public void setMallcooActionKey(Integer mallcooActionKey) {
        this.mallcooActionKey = mallcooActionKey;
    }

    public Integer getChangeMethod() {
        return changeMethod;
    }

    public void setChangeMethod(Integer changeMethod) {
        if(changeMethod==0){
            txtchangeMethod="减少";
        }else {
            txtchangeMethod="增加";
        }

        this.changeMethod = changeMethod;
    }

    public Long getTaskId() {
        return taskId;
    }

    public void setTaskId(Long taskId) {
        this.taskId = taskId;
    }

    public Long getAccountId() {
        return accountId;
    }

    public void setAccountId(Long accountId) {
        this.accountId = accountId;
    }

    public List<JMBounActionMappingLog> getLogs() {
        return logs;
    }

    public Long getChannelId() {
        return channelId;
    }

    public void setChannelId(Long channelId) {
        this.channelId = channelId;
    }

    public String getChannelName() {
        return channelName;
    }

    public void setChannelName(String channelName) {
        this.channelName = channelName;
    }

    public void setLogs(List<JMBounActionMappingLog> logs) {
        this.logs = logs;
    }

    public static class JMBounActionMappingLog {
        private OperateLog log;
        private String history;
        private String curr;

        public OperateLog getLog() {
            return log;
        }

        public void setLog(OperateLog log) {
            this.log = log;
        }

        public String getHistory() {
            return history;
        }

        public void setHistory(String history) {
            this.history = history;
        }

        public String getCurr() {
            return curr;
        }

        public void setCurr(String curr) {
            this.curr = curr;
        }
    }

    private static class OperateLog {
        /**
         * 操作人ID
         */
        private long operatorID ;
        /**
         * 操作人名称
         */
        private String operatorName;
        /**
         * 操作时间
         */
        private LocalDateTime operatorTime;
        /**
         * 备注
         */
        private  String remarks;

        public long getOperatorID() {
            return operatorID;
        }

        public void setOperatorID(long operatorID) {
            this.operatorID = operatorID;
        }

        public String getOperatorName() {
            return operatorName;
        }

        public void setOperatorName(String operatorName) {
            this.operatorName = operatorName;
        }

        public LocalDateTime getOperatorTime() {
            return operatorTime;
        }

        public void setOperatorTime(LocalDateTime operatorTime) {
            this.operatorTime = operatorTime;
        }

        public String getRemarks() {
            return remarks;
        }

        public void setRemarks(String remarks) {
            this.remarks = remarks;
        }
    }
}
