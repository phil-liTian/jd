package com.jd.mallcoo.task.evaluation;

/** mc-model-engine 返回的识别结果。 */
public class InferenceFieldResult {
    private Object value;
    private String planVersion;
    private String routeVersion;
    private Integer status;
    private String errorCode;

    public Object getValue() { return value; }
    public void setValue(Object value) { this.value = value; }
    public String getPlanVersion() { return planVersion; }
    public void setPlanVersion(String planVersion) { this.planVersion = planVersion; }
    public String getRouteVersion() { return routeVersion; }
    public void setRouteVersion(String routeVersion) { this.routeVersion = routeVersion; }
    public Integer getStatus() { return status; }
    public void setStatus(Integer status) { this.status = status; }
    public String getErrorCode() { return errorCode; }
    public void setErrorCode(String errorCode) { this.errorCode = errorCode; }
}
