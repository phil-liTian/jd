package cn.mallcoo.ai.storage.replay;

/** 单用例回放结果状态 */
public enum ItemStatus {
    PENDING,
    RUNNING,
    PASSED,
    FAILED,
    ERROR,
    SKIPPED
}
