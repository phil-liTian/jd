package com.example.demo.controller;

import com.example.demo.service.LambdaDemoService;
import org.junit.jupiter.api.Test;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.boot.test.autoconfigure.web.servlet.WebMvcTest;
import org.springframework.boot.test.mock.mockito.MockBean;
import org.springframework.test.web.servlet.MockMvc;

import java.util.List;
import java.util.Map;

import static org.mockito.Mockito.when;
import static org.springframework.test.web.servlet.request.MockMvcRequestBuilders.get;
import static org.springframework.test.web.servlet.result.MockMvcResultMatchers.*;

@WebMvcTest(LambdaBasicController.class)
class LambdaBasicControllerTest {

    @Autowired
    private MockMvc mockMvc;

    @MockBean
    private LambdaDemoService lambdaDemoService;

    @Test
    void function_returns200WithData() throws Exception {
        when(lambdaDemoService.functionDemo()).thenReturn(Map.of("upperCase", "HELLO"));
        mockMvc.perform(get("/api/lambda/basic/function"))
            .andExpect(status().isOk())
            .andExpect(jsonPath("$.code").value(200))
            .andExpect(jsonPath("$.data.upperCase").value("HELLO"));
    }

    @Test
    void predicate_returns200() throws Exception {
        when(lambdaDemoService.predicateDemo()).thenReturn(Map.of("negate", true));
        mockMvc.perform(get("/api/lambda/basic/predicate"))
            .andExpect(status().isOk())
            .andExpect(jsonPath("$.code").value(200))
            .andExpect(jsonPath("$.data.negate").value(true));
    }

    @Test
    void consumer_returns200() throws Exception {
        when(lambdaDemoService.consumerDemo()).thenReturn(Map.of("upperNames", List.of("ALICE")));
        mockMvc.perform(get("/api/lambda/basic/consumer"))
            .andExpect(status().isOk())
            .andExpect(jsonPath("$.code").value(200))
            .andExpect(jsonPath("$.data.upperNames[0]").value("ALICE"));
    }

    @Test
    void supplier_returns200() throws Exception {
        when(lambdaDemoService.supplierDemo()).thenReturn(Map.of("greeting", "Hello, World!"));
        mockMvc.perform(get("/api/lambda/basic/supplier"))
            .andExpect(status().isOk())
            .andExpect(jsonPath("$.code").value(200))
            .andExpect(jsonPath("$.data.greeting").value("Hello, World!"));
    }

    @Test
    void bifunction_returns200() throws Exception {
        when(lambdaDemoService.bifunctionDemo()).thenReturn(Map.of("repeat", "hahaha"));
        mockMvc.perform(get("/api/lambda/basic/bifunction"))
            .andExpect(status().isOk())
            .andExpect(jsonPath("$.code").value(200))
            .andExpect(jsonPath("$.data.repeat").value("hahaha"));
    }

    @Test
    void comparator_returns200() throws Exception {
        when(lambdaDemoService.comparatorDemo()).thenReturn(Map.of("naturalOrder", List.of("apple")));
        mockMvc.perform(get("/api/lambda/basic/comparator"))
            .andExpect(status().isOk())
            .andExpect(jsonPath("$.code").value(200))
            .andExpect(jsonPath("$.data.naturalOrder[0]").value("apple"));
    }
}
