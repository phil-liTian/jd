package com.jd.mallcoo.custom.pojo.mongo.custom.community;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import com.jd.mallcoo.custom.pojo.mongo.base.OperateLog;
import org.springframework.data.mongodb.core.mapping.Field;

import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2022-12-02
 */
public class CommunityLabel  extends BaseMallIdEntity {
    /**
     * 标签名称
     */
    @Field(value = "Name")
    private String name;
    /**
     * 状态
     */
    @Field(value = "Status")
    private int status;
    /**
     * 1，大标签
     * 2.小标签
     */
    @Field(value = "Type")
    private int type;
    /**
     * 有效期
     * 单位：天
     */
    @Field(value = "Validity")
    private int  validity;
    /**
     * 日志
     */
    @Field(value = "Logs")
    private List<OperateLog> logs;
    /**
     * 最后一次人工日志
     */
    @Field(value = "ManualLog")
    private OperateLog manualLog;

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public int getStatus() {
        return status;
    }

    public void setStatus(int status) {
        this.status = status;
    }

    public int getType() {
        return type;
    }

    public void setType(int type) {
        this.type = type;
    }

    public int getValidity() {
        return validity;
    }

    public void setValidity(int validity) {
        this.validity = validity;
    }

    public List<OperateLog> getLogs() {
        return logs;
    }

    public void setLogs(List<OperateLog> logs) {
        this.logs = logs;
    }

    public OperateLog getManualLog() {
        return manualLog;
    }

    public void setManualLog(OperateLog manualLog) {
        this.manualLog = manualLog;
    }
}
