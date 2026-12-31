package cn.mallcoo.ai.agent.master;

import cn.mallcoo.ai.storage.document.FaultCategory;

import java.util.List;

/**
 * 消息持久化回调接口（mc-agent 定义，mc-gateway 实现，避免循环依赖）。
 *
 * 设计原则（参考千问/豆包）：
 *   - 消息立即写入，不依赖 conclusion 批量落库
 *   - 每次写入自动续 seq，天然幂等
 */
public interface ChatPersistenceCallback {

    /** 用户消息立即写入（/start 初始问题、/answer 追问） */
    void saveUserMessage(String chatSessionId, String text, List<String> images);

    /** AI 结论立即写入 */
    void saveAIMessage(String chatSessionId, String text, FaultCategory faultCategory, int confidenceScore, String operationRecordId);

    /** 更新会话元数据（故障分类、置信度、状态） */
    void updateSession(String chatSessionId, FaultCategory faultCategory, int confidenceScore, String status);
}
