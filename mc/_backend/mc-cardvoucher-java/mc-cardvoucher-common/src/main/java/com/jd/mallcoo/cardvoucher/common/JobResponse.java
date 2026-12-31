package com.jd.mallcoo.cardvoucher.common;

import com.fasterxml.jackson.annotation.JsonProperty;

public class JobResponse<T> {

    @JsonProperty("m")
    public Integer Code;
    @JsonProperty("e")
    public String Message;
    @JsonProperty("d")
    public T Data;

    public JobResponse()
    {
        new JobResponse<>(null,1,null);
    }

    public JobResponse(T data, int code, String message)
    {
        Code = code;
        Data = data;
        Message = message;
    }

    public static <T> JobResponse<T> create(T data, int code, String message)
    {
        return new JobResponse<T>(data, code, message);
    }

    public static <T> JobResponse<T> ok(T data)
    {
        return ok(data, "");
    }

    public static <T> JobResponse<T> ok(T data, String message)
    {
        return create(data, 1, message);
    }

    public static <T> JobResponse<T> bad(T data)
    {
        return bad(data, "");
    }

    public static <T> JobResponse<T> bad(T data, String message)
    {
        return create(data, -1, message);
    }
}
