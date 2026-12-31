package com.jd.mallcoo.service.service.inference.invoker;

/**
 * 单版本调用结果（fail-soft 信号载体）。
 * 成功携带 content；失败携带 errorCode（CodeEnum code），不抛异常以避免中断其他版本。
 *
 * @author mallcoo
 */
public final class VersionInvokeResult {

    private final String content;
    private final Integer errorCode;

    private VersionInvokeResult(String content, Integer errorCode) {
        this.content = content;
        this.errorCode = errorCode;
    }

    public static VersionInvokeResult success(String content) {
        return new VersionInvokeResult(content, null);
    }

    public static VersionInvokeResult fail(Integer errorCode) {
        return new VersionInvokeResult(null, errorCode);
    }

    public boolean isSuccess() {
        return errorCode == null;
    }

    public String getContent() {
        return content;
    }

    public Integer getErrorCode() {
        return errorCode;
    }
}
