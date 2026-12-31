package com.example.demo.service;

import com.example.demo.entity.RequestLogEntry;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.stereotype.Service;

import java.io.IOException;
import java.nio.charset.StandardCharsets;
import java.nio.file.Files;
import java.nio.file.Path;
import java.util.ArrayList;
import java.util.Collections;
import java.util.List;
import java.util.stream.Stream;

@Service
public class LogQueryService {

    @Value("${logging.file.name:logs/spring.log}")
    private String logFilePath;

    // 供测试注入路径
    void setLogFilePath(String logFilePath) {
        this.logFilePath = logFilePath;
    }

    public List<RequestLogEntry> query(String traceId, int limit) {
        Path path = Path.of(logFilePath);
        if (!Files.exists(path)) {
            return Collections.emptyList();
        }

        List<RequestLogEntry> all = new ArrayList<>();
        try (Stream<String> lines = Files.lines(path, StandardCharsets.UTF_8)) {
            lines.filter(line -> line.contains("[LOG]"))
                 .map(this::parseLine)
                 .filter(entry -> entry != null)
                 .filter(entry -> traceId == null || traceId.equals(entry.getTraceId()))
                 .forEach(all::add);
        } catch (IOException e) {
            return Collections.emptyList();
        }

        int fromIndex = Math.max(0, all.size() - limit);
        return new ArrayList<>(all.subList(fromIndex, all.size()));
    }

    private RequestLogEntry parseLine(String line) {
        try {
            int logIdx = line.indexOf("[LOG]");
            String content = line.substring(logIdx + 5).trim();
            String[] parts = content.split(" \\| ");

            if (parts.length < 7) return null;

            RequestLogEntry entry = new RequestLogEntry();
            // 从左端解析固定字段
            entry.setTraceId(extractValue(parts[0], "traceId="));
            String[] methodUri = parts[1].trim().split(" ", 2);
            entry.setMethod(methodUri[0]);
            entry.setUri(methodUri[1]);
            entry.setIp(extractValue(parts[2], "IP="));

            // 从右端解析固定字段（cost 最后，resp 倒数第2，status 倒数第3）
            String costStr = extractValue(parts[parts.length - 1], "cost=").replace("ms", "");
            entry.setCost(Long.parseLong(costStr));
            entry.setStatus(Integer.parseInt(extractValue(parts[parts.length - 3], "status=")));
            entry.setResponseBody(extractValue(parts[parts.length - 2], "resp="));

            // body 是中间剩余部分（从 parts[3] 到 parts[length-4]），重新拼接
            int bodyEnd = parts.length - 3;
            String bodyRaw = String.join(" | ", java.util.Arrays.copyOfRange(parts, 3, bodyEnd));
            entry.setRequestBody(extractValue(bodyRaw, "body="));

            return entry;
        } catch (Exception e) {
            return null;
        }
    }

    private String extractValue(String segment, String prefix) {
        String trimmed = segment.trim();
        if (trimmed.startsWith(prefix)) {
            return trimmed.substring(prefix.length());
        }
        return "";
    }
}
