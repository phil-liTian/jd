package com.phil.mall.websocket;

import com.fasterxml.jackson.core.JsonProcessingException;
import com.fasterxml.jackson.databind.ObjectMapper;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Component;

import javax.websocket.OnClose;
import javax.websocket.OnError;
import javax.websocket.OnMessage;
import javax.websocket.OnOpen;
import javax.websocket.Session;
import javax.websocket.server.PathParam;
import javax.websocket.server.ServerEndpoint;
import java.io.IOException;
import java.util.HashMap;
import java.util.Map;
import java.util.concurrent.ConcurrentHashMap;
import java.util.concurrent.atomic.AtomicInteger;

/**
 * WebSocket 端点.
 * 连接路径: ws://host:8089/ws/{userId}
 * <p>
 * 特性:
 * - 多客户端连接管理（userId 维度）
 * - 服务端主动推送（群发 / 指定用户）
 * - 心跳保活（客户端 ping, 服务端 pong）
 * - 连接/断开事件日志
 */
@Component
@ServerEndpoint("/ws/{userId}")
public class WebSocketServer {

    private static final Logger LOGGER = LoggerFactory.getLogger(WebSocketServer.class);

    /**
     * 在线连接数.
     */
    private static final AtomicInteger ONLINE_COUNT = new AtomicInteger(0);

    /**
     * 会话池: userId -> Session. 同一 userId 多端登录会覆盖（保留最新）.
     * 若需多端并存，可改为 userId -> Set&lt;Session&gt;.
     */
    private static final ConcurrentHashMap<String, Session> SESSION_POOL = new ConcurrentHashMap<>();

    /**
     * 会话 -> userId 反向索引，断开时根据 session 找到 userId 清理.
     */
    private static final ConcurrentHashMap<Session, String> SESSION_USER_MAP = new ConcurrentHashMap<>();

    private static final ObjectMapper MAPPER = new ObjectMapper();

    /**
     * Spring 注入到 @ServerEndpoint 实例需通过 @PostConstruct 或 setter;
     * 但 WebSocketServer 是单例 prototype, 这里用静态注入方式.
     * 为了 demo 简单，直接用静态 ObjectMapper 即可.
     */

    @OnOpen
    public void onOpen(Session session, @PathParam("userId") String userId) {
        // 同 userId 旧连接踢下线
        Session old = SESSION_POOL.put(userId, session);
        if (old != null && old.isOpen()) {
            try {
                old.close();
            } catch (IOException e) {
                LOGGER.warn("踢下线旧连接失败: userId={}, err={}", userId, e.getMessage());
            }
        }
        SESSION_USER_MAP.put(session, userId);
        int count = ONLINE_COUNT.incrementAndGet();
        LOGGER.info("WebSocket 连接建立: userId={}, sessionId={}, 在线人数={}", userId, session.getId(), count);

        // 推送欢迎消息
        sendToUser(userId, buildSystemMessage("connect", "连接成功，userId=" + userId + "，当前在线 " + count + " 人"));
        // 广播上线通知
        broadcast(buildSystemMessage("online", Map.of(
                "userId", userId,
                "onlineCount", count
        )));
    }

    @OnClose
    public void onClose(Session session) {
        String userId = SESSION_USER_MAP.remove(session);
        if (userId != null) {
            // 只在当前 session 仍是该 userId 的最新 session 时才移除
            SESSION_POOL.remove(userId, session);
            int count = ONLINE_COUNT.decrementAndGet();
            LOGGER.info("WebSocket 连接关闭: userId={}, sessionId={}, 在线人数={}", userId, session.getId(), count);
            broadcast(buildSystemMessage("offline", Map.of(
                    "userId", userId,
                    "onlineCount", count
            )));
        }
    }

    @OnMessage
    public void onMessage(String message, Session session) {
        String userId = SESSION_USER_MAP.get(session);
        LOGGER.info("收到消息: userId={}, msg={}", userId, message);

        // 简单协议: 收到 "ping" 回 "pong" (心跳)
        if ("ping".equalsIgnoreCase(message)) {
            try {
                session.getBasicRemote().sendText("pong");
            } catch (IOException e) {
                LOGGER.warn("发送 pong 失败: {}", e.getMessage());
            }
            return;
        }

        // 其他消息原样回显 + 时间戳
        Map<String, Object> echo = new HashMap<>();
        echo.put("type", "echo");
        echo.put("from", userId);
        echo.put("msg", message);
        echo.put("timestamp", System.currentTimeMillis());
        try {
            session.getBasicRemote().sendText(MAPPER.writeValueAsString(echo));
        } catch (Exception e) {
            LOGGER.warn("发送 echo 失败: {}", e.getMessage());
        }
    }

    @OnError
    public void onError(Session session, Throwable error) {
        String userId = SESSION_USER_MAP.get(session);
        LOGGER.error("WebSocket 错误: userId={}, sessionId={}", userId, session.getId(), error);
    }

    // ============ 主动推送 API（供 Controller / Service 调用） ============

    /**
     * 推送给指定用户.
     */
    public boolean sendToUser(String userId, String message) {
        Session session = SESSION_POOL.get(userId);
        if (session == null || !session.isOpen()) {
            return false;
        }
        try {
            synchronized (session) {
                session.getBasicRemote().sendText(message);
            }
            return true;
        } catch (IOException e) {
            LOGGER.warn("推送给用户失败: userId={}, err={}", userId, e.getMessage());
            return false;
        }
    }

    /**
     * 群发.
     */
    public void broadcast(String message) {
        SESSION_POOL.forEach((userId, session) -> {
            if (session.isOpen()) {
                try {
                    synchronized (session) {
                        session.getBasicRemote().sendText(message);
                    }
                } catch (IOException e) {
                    LOGGER.warn("群发失败: userId={}, err={}", userId, e.getMessage());
                }
            }
        });
    }

    /**
     * 获取在线用户列表.
     */
    public java.util.Set<String> getOnlineUsers() {
        return SESSION_POOL.keySet();
    }

    public int getOnlineCount() {
        return ONLINE_COUNT.get();
    }

    // ============ 消息构造 ============

    private String buildSystemMessage(String type, Object data) {
        Map<String, Object> msg = new HashMap<>();
        msg.put("type", type);
        msg.put("data", data);
        msg.put("timestamp", System.currentTimeMillis());
        try {
            return MAPPER.writeValueAsString(msg);
        } catch (JsonProcessingException e) {
            return "{\"type\":\"" + type + "\",\"error\":\"encode failed\"}";
        }
    }
}
