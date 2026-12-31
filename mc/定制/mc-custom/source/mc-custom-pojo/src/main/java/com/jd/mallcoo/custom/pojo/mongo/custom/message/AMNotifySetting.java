package com.jd.mallcoo.custom.pojo.mongo.custom.message;

import com.jd.mallcoo.custom.common.enums.message.NotifyNodeEnum;
import com.jd.mallcoo.custom.common.enums.message.PeriodTypeEnum;
import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;

import java.time.LocalDateTime;
import java.util.List;

/**
 * @author : penghaiqing3
 * @date : 2024/6/6 13:25
 * @desc : 客户经理通知配置 AccountManager
 */
@Document(collection = "AMNotifySetting")
public class AMNotifySetting extends BaseMallIdEntity {
    /**
     * 发送任务No
     */
    private String taskNo;

    /**
     * 任务名称
     */
    private String taskName;

    /**
     * 有效期类型 1:长期有效 2:自定义有效期
     */
    private Integer periodType  = PeriodTypeEnum.LongValid.getCode();

    /**
     * 有效期类型 1:长期有效 2:自定义有效期
     */
    private String periodTypeName  = PeriodTypeEnum.LongValid.getDesc();

    /**
     * 开始时间
     */
    private LocalDateTime startTime;

    /**
     * 结束时间
     */
    private LocalDateTime endTime;

    /**
     * 通知对象
     */
    private List<NotifyRecipient> notifyRecipients;

    /**
     * 通知节点 1:重要客户到店
     */
    private Integer notifyNode = NotifyNodeEnum.VIPVisit.getCode();

    /**
     * 通知节点 1:重要客户到店
     */
    private String notifyNodeName = NotifyNodeEnum.VIPVisit.getDesc();

    /**
     * 通知模板
     */
    private List<NotifyTemplate>templates;

    public String getTaskNo() {
        return taskNo;
    }

    public void setTaskNo(String taskNo) {
        this.taskNo = taskNo;
    }

    public String getTaskName() {
        return taskName;
    }

    public void setTaskName(String taskName) {
        this.taskName = taskName;
    }

    public Integer getPeriodType() {
        return periodType;
    }

    public void setPeriodType(Integer periodType) {
        this.periodType = periodType;
    }

    public String getPeriodTypeName() {
        return periodTypeName;
    }

    public void setPeriodTypeName(String periodTypeName) {
        this.periodTypeName = periodTypeName;
    }

    public LocalDateTime getStartTime() {
        return startTime;
    }

    public void setStartTime(LocalDateTime startTime) {
        this.startTime = startTime;
    }

    public LocalDateTime getEndTime() {
        return endTime;
    }

    public void setEndTime(LocalDateTime endTime) {
        this.endTime = endTime;
    }

    public List<NotifyRecipient> getNotifyRecipients() {
        return notifyRecipients;
    }

    public void setNotifyRecipients(List<NotifyRecipient> notifyRecipients) {
        this.notifyRecipients = notifyRecipients;
    }

    public Integer getNotifyNode() {
        return notifyNode;
    }

    public void setNotifyNode(Integer notifyNode) {
        this.notifyNode = notifyNode;
    }

    public String getNotifyNodeName() {
        return notifyNodeName;
    }

    public void setNotifyNodeName(String notifyNodeName) {
        this.notifyNodeName = notifyNodeName;
    }

    public List<NotifyTemplate> getTemplates() {
        return templates;
    }

    public void setTemplates(List<NotifyTemplate> templates) {
        this.templates = templates;
    }
}
