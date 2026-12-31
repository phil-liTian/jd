//package com.jd.mallcoo.cardvoucher.ts.hostweb.dto;
//
//import com.fasterxml.jackson.annotation.JsonProperty;
//import io.swagger.v3.oas.annotations.media.Schema;
//
///**
// * 字符串类型任务请求封装类
// * 对应C#中的 JobRequestString
// *
// * @author mallcoo
// */
//@Schema(description = "字符串类型任务请求")
//public class JobRequestString {
//
//    @JsonProperty("RequestData")
//    @Schema(description = "请求数据")
//    private String requestData;
//
//    @JsonProperty("JobId")
//    @Schema(description = "任务ID")
//    private String jobId;
//
//    @JsonProperty("TaskType")
//    @Schema(description = "任务类型")
//    private Integer taskType;
//
//    public JobRequestString() {
//    }
//
//    public JobRequestString(String requestData) {
//        this.requestData = requestData;
//    }
//
//    public JobRequestString(String requestData, String jobId, Integer taskType) {
//        this.requestData = requestData;
//        this.jobId = jobId;
//        this.taskType = taskType;
//    }
//
//    // Getters and Setters
//    public String getRequestData() {
//        return requestData;
//    }
//
//    public void setRequestData(String requestData) {
//        this.requestData = requestData;
//    }
//
//    public String getJobId() {
//        return jobId;
//    }
//
//    public void setJobId(String jobId) {
//        this.jobId = jobId;
//    }
//
//    public Integer getTaskType() {
//        return taskType;
//    }
//
//    public void setTaskType(Integer taskType) {
//        this.taskType = taskType;
//    }
//}
