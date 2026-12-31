package cn.mallcoo.ai.storage.replay;

/** 回放批次状态 */
public enum RunStatus {
    PENDING,
    RUNNING,
    COMPLETED,
    FAILED,
    CANCELLED
}
