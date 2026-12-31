package com.jd.mallcoo.mp.client.dto;

import java.util.List;

public class LabelTaskCreateRequest {
    private String requestId;
    private String sourceSystem;
    private Long sourceTaskId;
    private String name;
    private String description;
    private String strategyCode;
    private LabelStrategyConfigRequest strategyConfig;
    private LabelWorkflowConfigRequest workflowConfig;
    private Boolean callbackRequired;
    private List<LabelItemCreateRequest> items;

    public String getRequestId() { return requestId; }
    public void setRequestId(String requestId) { this.requestId = requestId; }
    public String getSourceSystem() { return sourceSystem; }
    public void setSourceSystem(String sourceSystem) { this.sourceSystem = sourceSystem; }
    public Long getSourceTaskId() { return sourceTaskId; }
    public void setSourceTaskId(Long sourceTaskId) { this.sourceTaskId = sourceTaskId; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public String getDescription() { return description; }
    public void setDescription(String description) { this.description = description; }
    public String getStrategyCode() { return strategyCode; }
    public void setStrategyCode(String strategyCode) { this.strategyCode = strategyCode; }
    public LabelStrategyConfigRequest getStrategyConfig() { return strategyConfig; }
    public void setStrategyConfig(LabelStrategyConfigRequest strategyConfig) { this.strategyConfig = strategyConfig; }
    public LabelWorkflowConfigRequest getWorkflowConfig() { return workflowConfig; }
    public void setWorkflowConfig(LabelWorkflowConfigRequest workflowConfig) { this.workflowConfig = workflowConfig; }
    public Boolean getCallbackRequired() { return callbackRequired; }
    public void setCallbackRequired(Boolean callbackRequired) { this.callbackRequired = callbackRequired; }
    public List<LabelItemCreateRequest> getItems() { return items; }
    public void setItems(List<LabelItemCreateRequest> items) { this.items = items; }
}
