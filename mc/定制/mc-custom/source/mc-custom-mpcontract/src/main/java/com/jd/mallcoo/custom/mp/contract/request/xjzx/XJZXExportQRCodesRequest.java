package com.jd.mallcoo.custom.mp.contract.request.xjzx;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;

/**
 * 新嘉中心 - 批量生成并导出二维码请求
 */
public class XJZXExportQRCodesRequest extends BaseMallIDRequest {

    /**
     * 活动配置ID
     */
    @JsonProperty("ConfigID")
    private long configID;

    /**
     * 本次导出数量
     */
    @JsonProperty("ExportNum")
    private int exportNum;

    public long getConfigID() {
        return configID;
    }

    public void setConfigID(long configID) {
        this.configID = configID;
    }

    public int getExportNum() {
        return exportNum;
    }

    public void setExportNum(int exportNum) {
        this.exportNum = exportNum;
    }
}