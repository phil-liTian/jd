//package com.jd.mallcoo.cardvoucher.ts.hostweb.dto;
//
//import com.fasterxml.jackson.annotation.JsonProperty;
//import io.swagger.v3.oas.annotations.media.Schema;
//
///**
// * 任务响应封装类
// * 对应C#中的 JobResponse<T>
// *
// * @author mallcoo
// */
//@Schema(description = "任务响应")
//public class JobResponse<T> {
//
//    @JsonProperty("Code")
//    @Schema(description = "响应码")
//    private String code;
//
//    @JsonProperty("Message")
//    @Schema(description = "响应消息")
//    private String message;
//
//    @JsonProperty("Data")
//    @Schema(description = "响应数据")
//    private T data;
//
//    @JsonProperty("IsSuccess")
//    @Schema(description = "是否成功")
//    private Boolean isSuccess;
//
//    public JobResponse() {
//    }
//
//    public JobResponse(String code, String message, T data, Boolean isSuccess) {
//        this.code = code;
//        this.message = message;
//        this.data = data;
//        this.isSuccess = isSuccess;
//    }
//
//    public static <T> JobResponse<T> success(T data) {
//        return new JobResponse<>("0", "Success", data, true);
//    }
//
//    public static <T> JobResponse<T> success() {
//        return new JobResponse<>("0", "Success", null, true);
//    }
//
//    public static <T> JobResponse<T> error(String code, String message) {
//        return new JobResponse<>(code, message, null, false);
//    }
//
//    public static <T> JobResponse<T> error(String message) {
//        return new JobResponse<>("-1", message, null, false);
//    }
//
//    // Getters and Setters
//    public String getCode() {
//        return code;
//    }
//
//    public void setCode(String code) {
//        this.code = code;
//    }
//
//    public String getMessage() {
//        return message;
//    }
//
//    public void setMessage(String message) {
//        this.message = message;
//    }
//
//    public T getData() {
//        return data;
//    }
//
//    public void setData(T data) {
//        this.data = data;
//    }
//
//    public Boolean getIsSuccess() {
//        return isSuccess;
//    }
//
//    public void setIsSuccess(Boolean isSuccess) {
//        this.isSuccess = isSuccess;
//    }
//}
