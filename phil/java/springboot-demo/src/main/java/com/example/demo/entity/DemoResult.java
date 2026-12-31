package com.example.demo.entity;

public class DemoResult {
    private String phenomenon;
    private String isolationLevel;
    private String txAAction;
    private String txBAction;
    private Object txBRead;
    private Object expected;
    private boolean hasProblem;
    private String explanation;

    public DemoResult(String phenomenon, String isolationLevel,
                      String txAAction, String txBAction,
                      Object txBRead, Object expected,
                      boolean hasProblem, String explanation) {
        this.phenomenon = phenomenon;
        this.isolationLevel = isolationLevel;
        this.txAAction = txAAction;
        this.txBAction = txBAction;
        this.txBRead = txBRead;
        this.expected = expected;
        this.hasProblem = hasProblem;
        this.explanation = explanation;
    }

    public String getPhenomenon()     { return phenomenon; }
    public String getIsolationLevel() { return isolationLevel; }
    public String getTxAAction()      { return txAAction; }
    public String getTxBAction()      { return txBAction; }
    public Object getTxBRead()        { return txBRead; }
    public Object getExpected()       { return expected; }
    public boolean isHasProblem()     { return hasProblem; }
    public String getExplanation()    { return explanation; }
}
