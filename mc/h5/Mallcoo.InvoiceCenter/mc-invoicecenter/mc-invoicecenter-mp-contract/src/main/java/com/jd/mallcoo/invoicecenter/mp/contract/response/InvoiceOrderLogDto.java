package com.jd.mallcoo.invoicecenter.mp.contract.response;

import java.time.LocalDateTime;

/**
 * @author : penghaiqing3
 * @date : 2023/8/15 11:12
 * @desc : 文件描述
 */
public class InvoiceOrderLogDto {
    /**
     * 第三方接口日志
     */
    private String InterfaceLog;

    /**
     * 备注
     */
    private String LogMsg;

    /**
     * 日志记录时间
     */
    private LocalDateTime LogTime;

    /**
     * 操作方
     */
    private String Operator;

    public String getInterfaceLog() {
        return InterfaceLog;
    }

    public void setInterfaceLog(String interfaceLog) {
        InterfaceLog = interfaceLog;
    }

    public String getLogMsg() {
        return LogMsg;
    }

    public void setLogMsg(String logMsg) {
        LogMsg = logMsg;
    }

    public LocalDateTime getLogTime() {
        return LogTime;
    }

    public void setLogTime(LocalDateTime logTime) {
        LogTime = logTime;
    }

    public String getOperator() {
        return Operator;
    }

    public void setOperator(String operator) {
        Operator = operator;
    }
}
