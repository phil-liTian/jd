package com.example.demo.service;

import com.example.demo.entity.RequestLogEntry;
import org.junit.jupiter.api.Test;
import org.junit.jupiter.api.io.TempDir;

import java.io.IOException;
import java.nio.file.Files;
import java.nio.file.Path;
import java.util.List;

import static org.assertj.core.api.Assertions.assertThat;

class LogQueryServiceTest {

    @TempDir
    Path tempDir;

    private LogQueryService buildService(Path logFile) {
        LogQueryService service = new LogQueryService();
        service.setLogFilePath(logFile.toString());
        return service;
    }

    @Test
    void query_noFilter_returnsAllLogLines() throws IOException {
        Path logFile = tempDir.resolve("spring.log");
        Files.writeString(logFile,
            "2026-06-18 10:00:00.000 INFO  c.e.d.c.f.RequestLoggingFilter - [LOG] traceId=aaa | GET /api/users/list | IP=127.0.0.1 | body= | status=200 | resp={\"code\":200} | cost=5ms\n" +
            "2026-06-18 10:00:01.000 INFO  c.e.d.c.f.RequestLoggingFilter - [LOG] traceId=bbb | POST /api/users | IP=127.0.0.1 | body={\"name\":\"Alice\"} | status=200 | resp={\"code\":200} | cost=12ms\n"
        );

        List<RequestLogEntry> result = buildService(logFile).query(null, 50);

        assertThat(result).hasSize(2);
        assertThat(result.get(0).getTraceId()).isEqualTo("aaa");
        assertThat(result.get(1).getTraceId()).isEqualTo("bbb");
    }

    @Test
    void query_withTraceId_returnsMatchingEntry() throws IOException {
        Path logFile = tempDir.resolve("spring.log");
        Files.writeString(logFile,
            "2026-06-18 10:00:00.000 INFO  c.e.d.c.f.RequestLoggingFilter - [LOG] traceId=aaa | GET /api/users/list | IP=127.0.0.1 | body= | status=200 | resp={\"code\":200} | cost=5ms\n" +
            "2026-06-18 10:00:01.000 INFO  c.e.d.c.f.RequestLoggingFilter - [LOG] traceId=bbb | POST /api/users | IP=127.0.0.1 | body={\"name\":\"Alice\"} | status=200 | resp={\"code\":200} | cost=12ms\n"
        );

        List<RequestLogEntry> result = buildService(logFile).query("bbb", 50);

        assertThat(result).hasSize(1);
        assertThat(result.get(0).getTraceId()).isEqualTo("bbb");
        assertThat(result.get(0).getMethod()).isEqualTo("POST");
        assertThat(result.get(0).getUri()).isEqualTo("/api/users");
        assertThat(result.get(0).getRequestBody()).isEqualTo("{\"name\":\"Alice\"}");
        assertThat(result.get(0).getStatus()).isEqualTo(200);
        assertThat(result.get(0).getCost()).isEqualTo(12L);
    }

    @Test
    void query_withLimit_returnsLastNEntries() throws IOException {
        Path logFile = tempDir.resolve("spring.log");
        StringBuilder sb = new StringBuilder();
        for (int i = 0; i < 10; i++) {
            sb.append("2026-06-18 10:00:0").append(i).append(".000 INFO  c.e.d.c.f.RequestLoggingFilter - [LOG] traceId=id").append(i).append(" | GET /api/test | IP=127.0.0.1 | body= | status=200 | resp={} | cost=1ms\n");
        }
        Files.writeString(logFile, sb.toString());

        List<RequestLogEntry> result = buildService(logFile).query(null, 3);

        assertThat(result).hasSize(3);
        assertThat(result.get(0).getTraceId()).isEqualTo("id7");
        assertThat(result.get(2).getTraceId()).isEqualTo("id9");
    }

    @Test
    void query_fileNotExists_returnsEmptyList() {
        LogQueryService service = new LogQueryService();
        service.setLogFilePath("/nonexistent/path/spring.log");

        List<RequestLogEntry> result = service.query(null, 50);

        assertThat(result).isEmpty();
    }

    @Test
    void query_nonLogLines_areIgnored() throws IOException {
        Path logFile = tempDir.resolve("spring.log");
        Files.writeString(logFile,
            "2026-06-18 10:00:00.000 INFO  com.example.DemoApplication - Started DemoApplication\n" +
            "2026-06-18 10:00:01.000 INFO  c.e.d.c.f.RequestLoggingFilter - [LOG] traceId=aaa | GET /api/users/list | IP=127.0.0.1 | body= | status=200 | resp={} | cost=5ms\n"
        );

        List<RequestLogEntry> result = buildService(logFile).query(null, 50);

        assertThat(result).hasSize(1);
        assertThat(result.get(0).getTraceId()).isEqualTo("aaa");
    }
}
