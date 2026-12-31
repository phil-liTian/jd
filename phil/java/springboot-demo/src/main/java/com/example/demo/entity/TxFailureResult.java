package com.example.demo.entity;

public class TxFailureResult {
    private String scenario;
    private String failureReason;
    private String fix;
    private boolean rolledBack;
    private String dbState;
    private String explanation;

    public TxFailureResult(String scenario, String failureReason, String fix,
                           boolean rolledBack, String dbState, String explanation) {
        this.scenario = scenario;
        this.failureReason = failureReason;
        this.fix = fix;
        this.rolledBack = rolledBack;
        this.dbState = dbState;
        this.explanation = explanation;
    }

    public String getScenario()       { return scenario; }
    public String getFailureReason()  { return failureReason; }
    public String getFix()            { return fix; }
    public boolean isRolledBack()     { return rolledBack; }
    public String getDbState()        { return dbState; }
    public String getExplanation()    { return explanation; }
}
