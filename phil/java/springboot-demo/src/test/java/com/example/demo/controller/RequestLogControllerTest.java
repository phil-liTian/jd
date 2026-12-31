package com.example.demo.controller;

import com.example.demo.entity.RequestLogEntry;
import com.example.demo.service.LogQueryService;
import org.junit.jupiter.api.Test;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.boot.test.autoconfigure.web.servlet.WebMvcTest;
import org.springframework.boot.test.mock.mockito.MockBean;
import org.springframework.test.web.servlet.MockMvc;

import java.util.List;

import static org.mockito.Mockito.verify;
import static org.mockito.Mockito.when;
import static org.springframework.test.web.servlet.request.MockMvcRequestBuilders.get;
import static org.springframework.test.web.servlet.result.MockMvcResultMatchers.*;

@WebMvcTest(RequestLogController.class)
class RequestLogControllerTest {

    @Autowired
    private MockMvc mockMvc;

    @MockBean
    private LogQueryService logQueryService;

    @Test
    void queryLogs_noParams_returnsCode200AndList() throws Exception {
        RequestLogEntry entry = new RequestLogEntry();
        entry.setTraceId("abc-123");
        entry.setMethod("GET");
        entry.setUri("/api/users/list");
        entry.setIp("127.0.0.1");
        entry.setStatus(200);
        entry.setCost(5L);
        when(logQueryService.query(null, 50)).thenReturn(List.of(entry));

        mockMvc.perform(get("/api/logs"))
            .andExpect(status().isOk())
            .andExpect(jsonPath("$.code").value(200))
            .andExpect(jsonPath("$.data[0].traceId").value("abc-123"))
            .andExpect(jsonPath("$.data[0].method").value("GET"));
    }

    @Test
    void queryLogs_withTraceId_callsServiceWithTraceId() throws Exception {
        RequestLogEntry entry = new RequestLogEntry();
        entry.setTraceId("xyz-999");
        entry.setMethod("POST");
        entry.setUri("/api/users");
        entry.setStatus(200);
        entry.setCost(10L);
        when(logQueryService.query("xyz-999", 50)).thenReturn(List.of(entry));

        mockMvc.perform(get("/api/logs").param("traceId", "xyz-999"))
            .andExpect(status().isOk())
            .andExpect(jsonPath("$.code").value(200))
            .andExpect(jsonPath("$.data[0].traceId").value("xyz-999"));
    }

    @Test
    void queryLogs_withLimit_callsServiceWithLimit() throws Exception {
        when(logQueryService.query(null, 10)).thenReturn(List.of());

        mockMvc.perform(get("/api/logs").param("limit", "10"))
            .andExpect(status().isOk())
            .andExpect(jsonPath("$.code").value(200));
    }

    @Test
    void queryLogs_limitExceeds200_usesMax200() throws Exception {
        when(logQueryService.query(null, 200)).thenReturn(List.of());

        mockMvc.perform(get("/api/logs").param("limit", "999"))
            .andExpect(status().isOk())
            .andExpect(jsonPath("$.code").value(200));
        verify(logQueryService).query(null, 200);
    }
}
