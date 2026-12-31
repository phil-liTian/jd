package com.jd.mallcoo.custom.pojo.mongo.custom.jm;

import com.jd.mallcoo.custom.common.annotations.ExcelAttribute;
import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import com.jd.mallcoo.custom.pojo.mongo.base.OperateLog;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.util.ArrayList;
import java.util.List;

@Document(collection = "JMBounActionMapping")
public class JMBounActionMapping extends BaseMallIdEntity {
    @Field("MallcooActionName")
    private String mallcooActionName;
    @Field("MallcooActionKey")
    private Integer mallcooActionKey;
    @Field("ChangeMethod")
    private Integer changeMethod;
    @Field("TaskId")
    private Long taskId;
    @Field("AccountId")
    private Long accountId;

    @Field("ChannelId")
    private Integer channelId;
    @Field("ChannelName")
    private String channelName;
    @Field("Logs")
    private List<JMBounActionMappingLog> logs =new ArrayList<>();

    @Field("TrdCodeId")
    private Integer trdCodeId;
    @Field("TrdEnName")
    private String trdEnName;
    @Field("TrdDescription")
    private String trdDescription;
    @Field("TrdchannelId")
    private Integer trdchannelId;
    @Field("TrdchannelEnName")
    private String trdchannelEnName;
    @Field("TrdChannelDescription")
    private String trdChannelDescription;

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

    public Integer getChannelId() {
        return channelId;
    }

    public void setChannelId(Integer channelId) {
        this.channelId = channelId;
    }

    public String getChannelName() {
        return channelName;
    }

    public void setChannelName(String channelName) {
        this.channelName = channelName;
    }

    public List<JMBounActionMappingLog> getLogs() {
        return logs;
    }

    public void setLogs(List<JMBounActionMappingLog> logs) {
        this.logs = logs;
    }

    public Integer getTrdCodeId() {
        return trdCodeId;
    }

    public void setTrdCodeId(Integer trdCodeId) {
        this.trdCodeId = trdCodeId;
    }

    public String getTrdEnName() {
        return trdEnName;
    }

    public void setTrdEnName(String trdEnName) {
        this.trdEnName = trdEnName;
    }

    public String getTrdDescription() {
        return trdDescription;
    }

    public void setTrdDescription(String trdDescription) {
        this.trdDescription = trdDescription;
    }

    public Integer getTrdchannelId() {
        return trdchannelId;
    }

    public void setTrdchannelId(Integer trdchannelId) {
        this.trdchannelId = trdchannelId;
    }

    public String getTrdchannelEnName() {
        return trdchannelEnName;
    }

    public void setTrdchannelEnName(String trdchannelEnName) {
        this.trdchannelEnName = trdchannelEnName;
    }

    public String getTrdChannelDescription() {
        return trdChannelDescription;
    }

    public void setTrdChannelDescription(String trdChannelDescription) {
        this.trdChannelDescription = trdChannelDescription;
    }

    public static class JMBounActionMappingLog {
        @Field("LogDescribe")
        private OperateLog log;

        @Field("History")
        private String history;

        @Field("Curr")
        private String curr;


        public String getHistory() {
            return history;
        }

        public void setHistory(String history) {
            this.history = history;
        }

        public OperateLog getLog() {
            return log;
        }

        public void setLog(OperateLog log) {
            this.log = log;
        }

        public String getCurr() {
            return curr;
        }

        public void setCurr(String curr) {
            this.curr = curr;
        }
    }
}
