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

@WebMvcTest(LambdaStreamController.class)
class LambdaStreamControllerTest {

    @Autowired
    private MockMvc mockMvc;

    @MockBean
    private LambdaDemoService lambdaDemoService;

    @Test
    void filter_returns200WithData() throws Exception {
        when(lambdaDemoService.filterDemo()).thenReturn(Map.of("activeEmployees", List.of("张三")));
        mockMvc.perform(get("/api/lambda/stream/filter"))
            .andExpect(status().isOk())
            .andExpect(jsonPath("$.code").value(200))
            .andExpect(jsonPath("$.data.activeEmployees[0]").value("张三"));
    }

    @Test
    void map_returns200WithData() throws Exception {
        when(lambdaDemoService.mapDemo()).thenReturn(Map.of("names", List.of("张三")));
        mockMvc.perform(get("/api/lambda/stream/map"))
            .andExpect(status().isOk())
            .andExpect(jsonPath("$.code").value(200))
            .andExpect(jsonPath("$.data.names[0]").value("张三"));
    }

    @Test
    void group_returns200WithData() throws Exception {
        when(lambdaDemoService.groupDemo()).thenReturn(
            Map.of("countByDepartment", Map.of("工程", 4L)));
        mockMvc.perform(get("/api/lambda/stream/group"))
            .andExpect(status().isOk())
            .andExpect(jsonPath("$.code").value(200))
            .andExpect(jsonPath("$.data.countByDepartment.工程").value(4));
    }

    @Test
    void stats_returns200WithData() throws Exception {
        when(lambdaDemoService.statsDemo()).thenReturn(
            Map.of("salaryStats", Map.of("count", 8L)));
        mockMvc.perform(get("/api/lambda/stream/stats"))
            .andExpect(status().isOk())
            .andExpect(jsonPath("$.code").value(200))
            .andExpect(jsonPath("$.data.salaryStats.count").value(8));
    }

    @Test
    void sort_returns200WithData() throws Exception {
        when(lambdaDemoService.sortDemo()).thenReturn(
            Map.of("bySalaryDesc", List.of("吴九(35000)")));
        mockMvc.perform(get("/api/lambda/stream/sort"))
            .andExpect(status().isOk())
            .andExpect(jsonPath("$.code").value(200))
            .andExpect(jsonPath("$.data.bySalaryDesc[0]").value("吴九(35000)"));
    }

    @Test
    void flatmap_returns200WithData() throws Exception {
        when(lambdaDemoService.flatMapDemo()).thenReturn(
            Map.of("uniqueSkills_sorted", List.of("Java")));
        mockMvc.perform(get("/api/lambda/stream/flatmap"))
            .andExpect(status().isOk())
            .andExpect(jsonPath("$.code").value(200))
            .andExpect(jsonPath("$.data.uniqueSkills_sorted[0]").value("Java"));
    }

    @Test
    void reduce_returns200WithData() throws Exception {
        when(lambdaDemoService.reduceDemo()).thenReturn(
            Map.of("highestPaid", "吴九(35000)"));
        mockMvc.perform(get("/api/lambda/stream/reduce"))
            .andExpect(status().isOk())
            .andExpect(jsonPath("$.code").value(200))
            .andExpect(jsonPath("$.data.highestPaid").value("吴九(35000)"));
    }
}
