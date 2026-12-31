package com.example.demo.controller;

import com.example.demo.entity.DemoResult;
import com.example.demo.service.IsolationDemoService;
import org.junit.jupiter.api.Test;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.boot.test.autoconfigure.web.servlet.WebMvcTest;
import org.springframework.boot.test.mock.mockito.MockBean;
import org.springframework.test.web.servlet.MockMvc;

import static org.mockito.Mockito.when;
import static org.springframework.test.web.servlet.request.MockMvcRequestBuilders.get;
import static org.springframework.test.web.servlet.result.MockMvcResultMatchers.jsonPath;
import static org.springframework.test.web.servlet.result.MockMvcResultMatchers.status;

@WebMvcTest(IsolationDemoController.class)
class IsolationDemoControllerTest {

    @Autowired
    private MockMvc mockMvc;

    @MockBean
    private IsolationDemoService isolationDemoService;

    private DemoResult mockResult(boolean hasProblem) {
        return new DemoResult("脏读", "READ UNCOMMITTED",
                "txA action", "txB action", 99, 20, hasProblem, "explanation");
    }

    @Test
    void dirtyReadProblem_returns200WithHasProblemTrue() throws Exception {
        when(isolationDemoService.dirtyReadProblem()).thenReturn(mockResult(true));
        mockMvc.perform(get("/api/isolation-demo/dirty-read/problem"))
            .andExpect(status().isOk())
            .andExpect(jsonPath("$.code").value(200))
            .andExpect(jsonPath("$.data.hasProblem").value(true));
    }

    @Test
    void dirtyReadSolution_returns200WithHasProblemFalse() throws Exception {
        when(isolationDemoService.dirtyReadSolution()).thenReturn(mockResult(false));
        mockMvc.perform(get("/api/isolation-demo/dirty-read/solution"))
            .andExpect(status().isOk())
            .andExpect(jsonPath("$.code").value(200))
            .andExpect(jsonPath("$.data.hasProblem").value(false));
    }

    @Test
    void nonRepeatableReadProblem_returns200() throws Exception {
        when(isolationDemoService.nonRepeatableReadProblem()).thenReturn(mockResult(true));
        mockMvc.perform(get("/api/isolation-demo/non-repeatable-read/problem"))
            .andExpect(status().isOk())
            .andExpect(jsonPath("$.code").value(200));
    }

    @Test
    void nonRepeatableReadSolution_returns200() throws Exception {
        when(isolationDemoService.nonRepeatableReadSolution()).thenReturn(mockResult(false));
        mockMvc.perform(get("/api/isolation-demo/non-repeatable-read/solution"))
            .andExpect(status().isOk())
            .andExpect(jsonPath("$.code").value(200));
    }

    @Test
    void phantomReadProblem_returns200() throws Exception {
        when(isolationDemoService.phantomReadProblem()).thenReturn(mockResult(true));
        mockMvc.perform(get("/api/isolation-demo/phantom-read/problem"))
            .andExpect(status().isOk())
            .andExpect(jsonPath("$.code").value(200));
    }

    @Test
    void phantomReadSolution_returns200() throws Exception {
        when(isolationDemoService.phantomReadSolution()).thenReturn(mockResult(false));
        mockMvc.perform(get("/api/isolation-demo/phantom-read/solution"))
            .andExpect(status().isOk())
            .andExpect(jsonPath("$.code").value(200));
    }
}
