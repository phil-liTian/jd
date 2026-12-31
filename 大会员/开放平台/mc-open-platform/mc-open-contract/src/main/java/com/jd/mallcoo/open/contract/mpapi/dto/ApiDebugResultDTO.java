package com.jd.mallcoo.open.contract.mpapi.dto;

import java.util.Map;

/**
 * 在线调试执行结果。
 */
public class ApiDebugResultDTO {

    /** 本次调试的唯一编号。 */
    private String executionId;

    /** 开始时间。 */
    private String startedAt;

    /** 调试耗时，单位毫秒。 */
    private long durationMs;

    /** 执行结果：RESPONSE_RECEIVED 或 EXECUTION_FAILED。 */
    private String outcome;

    /** 签名时间戳。 */
    private String timeStamp;

    /** 生成的签名。 */
    private String sign;

    /** 实际发送的请求快照。 */
    private RequestSnapshot request;

    /** 目标接口返回内容。 */
    private ResponseSnapshot response;

    /** 调用失败错误码。 */
    private String errorCode;

    /** 调用失败说明。 */
    private String errorMessage;

    /** 失败阶段。 */
    private String errorStage;

    public String getExecutionId() { return executionId; }
    public void setExecutionId(String executionId) { this.executionId = executionId; }

    public String getStartedAt() { return startedAt; }
    public void setStartedAt(String startedAt) { this.startedAt = startedAt; }

    public long getDurationMs() { return durationMs; }
    public void setDurationMs(long durationMs) { this.durationMs = durationMs; }

    public String getOutcome() { return outcome; }
    public void setOutcome(String outcome) { this.outcome = outcome; }

    public String getTimeStamp() { return timeStamp; }
    public void setTimeStamp(String timeStamp) { this.timeStamp = timeStamp; }

    public String getSign() { return sign; }
    public void setSign(String sign) { this.sign = sign; }

    public RequestSnapshot getRequest() { return request; }
    public void setRequest(RequestSnapshot request) { this.request = request; }

    public ResponseSnapshot getResponse() { return response; }
    public void setResponse(ResponseSnapshot response) { this.response = response; }

    public String getErrorCode() { return errorCode; }
    public void setErrorCode(String errorCode) { this.errorCode = errorCode; }

    public String getErrorMessage() { return errorMessage; }
    public void setErrorMessage(String errorMessage) { this.errorMessage = errorMessage; }

    public String getErrorStage() { return errorStage; }
    public void setErrorStage(String errorStage) { this.errorStage = errorStage; }

    /**
     * 签名后的请求快照，用于页面展示“实际请求”。
     */
    public static class RequestSnapshot {

        /** 请求地址。 */
        private String url;

        /** 请求方法。 */
        private String method;

        /** 请求头。 */
        private Map<String, String> headers;

        /** 请求体 JSON。 */
        private String bodyText;

        public String getUrl() { return url; }
        public void setUrl(String url) { this.url = url; }

        public String getMethod() { return method; }
        public void setMethod(String method) { this.method = method; }

        public Map<String, String> getHeaders() { return headers; }
        public void setHeaders(Map<String, String> headers) { this.headers = headers; }

        public String getBodyText() { return bodyText; }
        public void setBodyText(String bodyText) { this.bodyText = bodyText; }
    }

    /**
     * 目标接口响应。原调用链返回 Map，因此这里只提供响应体内容。
     */
    public static class ResponseSnapshot {

        /** 响应体 JSON。 */
        private String bodyText;

        /** 响应体字节数。 */
        private long sizeBytes;

        public String getBodyText() { return bodyText; }
        public void setBodyText(String bodyText) { this.bodyText = bodyText; }

        public long getSizeBytes() { return sizeBytes; }
        public void setSizeBytes(long sizeBytes) { this.sizeBytes = sizeBytes; }
    }
}
