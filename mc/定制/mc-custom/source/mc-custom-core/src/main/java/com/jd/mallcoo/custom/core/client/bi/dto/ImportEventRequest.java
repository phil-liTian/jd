package com.jd.mallcoo.custom.core.client.bi.dto;

import com.alibaba.fastjson.JSON;
import com.fasterxml.jackson.annotation.JsonIgnore;
import com.fasterxml.jackson.annotation.JsonProperty;

import java.util.HashMap;

public class ImportEventRequest extends NTraceIDImportEventRequest {
    @JsonProperty("TraceID")
    private String traceID;

    public String getTraceID() {
        return traceID;
    }

    public void setTraceID(String traceID) {
        this.traceID = traceID;
    }
}
