package com.jd.mallcoo.custom.pojo.mongo.custom.suning;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import org.springframework.data.mongodb.core.mapping.Document;

import java.time.LocalDateTime;

/**
 * @author : penghaiqing3
 * @date : 2024/6/12 10:40
 * @desc : 券使用记录
 */
@Document("TradeOpLog")
public class RecordOpLog extends BaseIDEntity {
    /**
     * 来源业务id
     */
    private String refId;

    /**
     * 来源业务表
     */
    private String refTable;

    /**
     * 操作时间
     */
    private LocalDateTime opTime;

    /**
     * 操作信息
     */
    private String opMsg;

    public String getRefId() {
        return refId;
    }

    public void setRefId(String refId) {
        this.refId = refId;
    }

    public String getRefTable() {
        return refTable;
    }

    public void setRefTable(String refTable) {
        this.refTable = refTable;
    }

    public LocalDateTime getOpTime() {
        return opTime;
    }

    public void setOpTime(LocalDateTime opTime) {
        this.opTime = opTime;
    }

    public String getOpMsg() {
        return opMsg;
    }

    public void setOpMsg(String opMsg) {
        this.opMsg = opMsg;
    }
}
