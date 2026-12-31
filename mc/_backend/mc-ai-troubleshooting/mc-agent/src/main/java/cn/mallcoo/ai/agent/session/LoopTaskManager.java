package cn.mallcoo.ai.agent.session;

import org.springframework.stereotype.Component;

import java.util.concurrent.CompletableFuture;
import java.util.concurrent.ConcurrentHashMap;
import java.util.concurrent.atomic.AtomicBoolean;

/**
 * 按 taskId 登记当前 ReAct Loop 的 Future，支持用户主动停止。
 * <p>
 * 取消语义：
 * <ul>
 *   <li>Loop 已 {@link #begin}：置 cancelled + {@code future.cancel(true)}</li>
 *   <li>Loop 尚未 begin（SSE 未连上）：写入 preempt 时间戳，{@link #begin} 在短窗内短路</li>
 * </ul>
 * 已结束的 Loop 不会长期占用 preempt，避免污染下一轮追问。
 */
@Component
public class LoopTaskManager {

    /** stop 早于 begin 时仅在此窗口内生效，防 IDLE 后误点污染下一轮 */
    private static final long PREEMPT_TTL_MS = 15_000L;

    private final ConcurrentHashMap<String, LoopHandle> handles = new ConcurrentHashMap<>();
    private final ConcurrentHashMap<String, Long> preemptAt = new ConcurrentHashMap<>();

    public LoopHandle begin(String taskId) {
        LoopHandle handle = new LoopHandle();
        Long at = preemptAt.remove(taskId);
        if (at != null && System.currentTimeMillis() - at <= PREEMPT_TTL_MS) {
            handle.cancelled.set(true);
        }
        LoopHandle prev = handles.put(taskId, handle);
        if (prev != null) {
            prev.cancelled.set(true);
            CompletableFuture<?> f = prev.future;
            if (f != null) {
                f.cancel(true);
            }
        }
        return handle;
    }

    public void attach(LoopHandle handle, CompletableFuture<?> future) {
        handle.future = future;
    }

    /**
     * 取消正在跑的 Loop。
     * @return true 表示当时有活跃 handle 并已发出取消；false 表示无活跃（调用方可选择 preempt）
     */
    public boolean cancelActive(String taskId) {
        if (taskId == null || taskId.isBlank()) {
            return false;
        }
        LoopHandle handle = handles.get(taskId);
        if (handle == null) {
            return false;
        }
        handle.cancelled.set(true);
        CompletableFuture<?> f = handle.future;
        if (f != null) {
            f.cancel(true);
        }
        return true;
    }

    /** 登记「即将 begin 前的抢跑取消」，仅短窗有效 */
    public void preempt(String taskId) {
        if (taskId == null || taskId.isBlank()) {
            return;
        }
        preemptAt.put(taskId, System.currentTimeMillis());
    }

    public void finish(String taskId, LoopHandle handle) {
        handles.remove(taskId, handle);
        preemptAt.remove(taskId);
    }

    /** 单次 Loop 的取消句柄；cancelled 一旦为 true 不可逆 */
    public static final class LoopHandle {
        private final AtomicBoolean cancelled = new AtomicBoolean(false);
        private volatile CompletableFuture<?> future;

        public boolean isCancelled() {
            return cancelled.get();
        }
    }
}
