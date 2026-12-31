package com.phil.mall.controller;

import com.phil.mall.common.api.CommonResult;
import com.phil.mall.websocket.WebSocketServer;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.GetMapping;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RequestParam;
import org.springframework.web.bind.annotation.RestController;

import java.util.HashMap;
import java.util.Map;
import java.util.Set;

/**
 * WebSocket 测试接口.
 * 提供 HTTP API 触发服务端主动推送, 便于演示服务端 -> 客户端单向推送场景.
 */
@RestController
@RequestMapping("/ws")
public class WebSocketController {

    private static final Logger LOGGER = LoggerFactory.getLogger(WebSocketController.class);

    @Autowired
    private WebSocketServer webSocketServer;

    /**
     * 群发消息.
     */
    @PostMapping("/broadcast")
    public CommonResult<Map<String, Object>> broadcast(@RequestBody Map<String, Object> body) {
        String message = body == null ? "" : String.valueOf(body.getOrDefault("message", ""));
        webSocketServer.broadcast(buildPushMessage("broadcast", message));
        Map<String, Object> data = new HashMap<>();
        data.put("message", message);
        data.put("onlineCount", webSocketServer.getOnlineCount());
        LOGGER.info("群发消息: msg={}, 在线={}", message, data.get("onlineCount"));
        return CommonResult.success(data);
    }

    /**
     * 推送给指定用户.
     */
    @PostMapping("/send")
    public CommonResult<Map<String, Object>> sendToUser(
            @RequestParam("userId") String userId,
            @RequestBody Map<String, Object> body) {
        String message = body == null ? "" : String.valueOf(body.getOrDefault("message", ""));
        boolean ok = webSocketServer.sendToUser(userId, buildPushMessage("push", message));
        Map<String, Object> data = new HashMap<>();
        data.put("userId", userId);
        data.put("message", message);
        data.put("delivered", ok);
        LOGGER.info("推送消息: userId={}, msg={}, delivered={}", userId, message, ok);
        return CommonResult.success(data);
    }

    /**
     * 查询当前在线用户.
     */
    @GetMapping("/online")
    public CommonResult<Map<String, Object>> online() {
        Set<String> users = webSocketServer.getOnlineUsers();
        Map<String, Object> data = new HashMap<>();
        data.put("onlineCount", webSocketServer.getOnlineCount());
        data.put("users", users);
        return CommonResult.success(data);
    }

    private String buildPushMessage(String type, String message) {
        return "{\"type\":\"" + type + "\",\"message\":\"" + escape(message) + "\",\"timestamp\":" + System.currentTimeMillis() + "}";
    }

    private String escape(String s) {
        if (s == null) return "";
        return s.replace("\\", "\\\\").replace("\"", "\\\"").replace("\n", "\\n");
    }
}
