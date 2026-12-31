package cn.mallcoo.ai.agent.session;

import lombok.extern.slf4j.Slf4j;
import org.springframework.stereotype.Component;

import java.util.concurrent.ConcurrentHashMap;
import java.util.concurrent.SynchronousQueue;
import java.util.concurrent.TimeUnit;

/**
 * 管理 ask_user 挂起/唤醒机制。
 * 每个 taskId 对应一个 SynchronousQueue；Agent 调用 waitForAnswer() 阻塞，
 * 用户 POST /answer 时调用 provideAnswer() 唤醒。
 */
@Slf4j
@Component
public class AskUserBroker {

    private static final long WAIT_TIMEOUT_MINUTES = 5;

    private final ConcurrentHashMap<String, SynchronousQueue<String>> waitQueues = new ConcurrentHashMap<>();

    /**
     * Agent 端调用：挂起等待用户回答，超时返回 null。
     */
    public String waitForAnswer(String taskId) {
        SynchronousQueue<String> queue = new SynchronousQueue<>();
        waitQueues.put(taskId, queue);
        try {
            String answer = queue.poll(WAIT_TIMEOUT_MINUTES, TimeUnit.MINUTES);
            if (answer == null) {
                log.warn("[AskUserBroker] taskId={} wait timed out after {}min", taskId, WAIT_TIMEOUT_MINUTES);
            }
            return answer;
        } catch (InterruptedException e) {
            Thread.currentThread().interrupt();
            return null;
        } finally {
            waitQueues.remove(taskId);
        }
    }

    /**
     * 用户端调用：将答案放入队列唤醒 Agent。
     * @return false 表示 taskId 不在等待中
     */
    public boolean provideAnswer(String taskId, String answer) {
        SynchronousQueue<String> queue = waitQueues.get(taskId);
        if (queue == null) {
            log.warn("[AskUserBroker] No waiting session for taskId={}", taskId);
            return false;
        }
        try {
            boolean offered = queue.offer(answer, 3, TimeUnit.SECONDS);
            if (!offered) log.warn("[AskUserBroker] offer to taskId={} failed (Agent not waiting?)", taskId);
            return offered;
        } catch (InterruptedException e) {
            Thread.currentThread().interrupt();
            return false;
        }
    }

    public boolean isWaiting(String taskId) {
        return waitQueues.containsKey(taskId);
    }

    /**
     * 用户主动停止时：若不存在 wait 则 no-op；存在则用哨兵回答唤醒卡在 {@link #waitForAnswer} 的 Agent。
     * @return true 若当时确有等待队列
     */
    public boolean cancelWaiting(String taskId) {
        SynchronousQueue<String> queue = waitQueues.get(taskId);
        if (queue == null) {
            return false;
        }
        try {
            // 哨兵串：工具侧应将其当作用户取消而非正常答案
            return queue.offer(CANCEL_SENTINEL, 1, TimeUnit.SECONDS);
        } catch (InterruptedException e) {
            Thread.currentThread().interrupt();
            return false;
        }
    }

    /** ask_user 被 stop 打断时放入队列的哨兵值 */
    public static final String CANCEL_SENTINEL = "__MC_ASK_USER_CANCELLED__";
}
