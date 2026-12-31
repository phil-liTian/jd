package com.jd.mallcoo.mp.task.core.model;

import java.util.List;

/**
 * 腾讯数据
 */
public class TengXunRegionModel {
    private int status;
    private String message;
    private String dataVersion;
    private List<List<WebRegion>> result;

    public int getStatus() {
        return status;
    }

    public void setStatus(int status) {
        this.status = status;
    }

    public String getMessage() {
        return message;
    }

    public void setMessage(String message) {
        this.message = message;
    }

    public String getDataVersion() {
        return dataVersion;
    }

    public void setDataVersion(String dataVersion) {
        this.dataVersion = dataVersion;
    }

    public List<List<WebRegion>> getResult() {
        return result;
    }

    public void setResult(List<List<WebRegion>> result) {
        this.result = result;
    }
}
