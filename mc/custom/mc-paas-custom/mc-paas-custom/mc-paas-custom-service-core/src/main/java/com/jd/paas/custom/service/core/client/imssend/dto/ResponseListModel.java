package com.jd.paas.custom.service.core.client.imssend.dto;

import com.fasterxml.jackson.annotation.JsonProperty;

import java.util.List;

/**
 * @author : penghaiqing3
 * @date : 2024/6/12 14:32
 * @desc : 文件描述
 */
public class ResponseListModel<TData> {

    @JsonProperty("Code")
    private Integer code;
    @JsonProperty("List")
    private List<TData> data;
    @JsonProperty("Message")
    private String message;


    public Integer getCode() {
        return code;
    }

    public void setCode(Integer code) {
        this.code = code;
    }

    public List<TData> getData() {
        return data;
    }

    public void setData(List<TData> data) {
        this.data = data;
    }

    public String getMessage() {
        return message;
    }

    public void setMessage(String message) {
        this.message = message;
    }
}
