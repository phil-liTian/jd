package com.phil.learning;

import org.junit.jupiter.api.*;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.boot.test.context.SpringBootTest;
import org.springframework.boot.test.autoconfigure.web.servlet.AutoConfigureMockMvc;
import org.springframework.jdbc.core.JdbcTemplate;
import org.springframework.test.web.servlet.MockMvc;
import org.springframework.http.MediaType;
import org.slf4j.MDC;
import static org.assertj.core.api.Assertions.*;
import static org.springframework.test.web.servlet.request.MockMvcRequestBuilders.*;
import static org.springframework.test.web.servlet.result.MockMvcResultMatchers.*;

@SpringBootTest
@AutoConfigureMockMvc
class UserApiIntegrationTest {
    @Autowired MockMvc mvc;
    @Autowired JdbcTemplate jdbc;
    private static final String AUTH = "Bearer learning-token";
    @BeforeEach void resetUsers() {
        jdbc.update("DELETE FROM user_role"); jdbc.update("DELETE FROM learning_user");
        jdbc.execute("ALTER TABLE learning_user ALTER COLUMN id RESTART WITH 1");
        jdbc.update("INSERT INTO learning_user(username,email) VALUES('张三','zhang@example.com'),('李四','li@example.com')");
        jdbc.update("INSERT INTO user_role(user_id,role_id) VALUES(1,1),(1,2),(2,1)");
    }
    @Test void unauthenticatedResponseHasTraceIdAndMdcIsCleaned() throws Exception {
        mvc.perform(get("/api/users").header("X-Trace-Id", "test-trace"))
                .andExpect(status().isUnauthorized()).andExpect(jsonPath("$.code").value("UNAUTHORIZED"))
                .andExpect(jsonPath("$.traceId").value("test-trace")).andExpect(header().string("X-Trace-Id", "test-trace"));
        assertThat(MDC.get("traceId")).isNull();
    }
    @Test void validationRejectsBadBodyAndPage() throws Exception {
        mvc.perform(post("/api/users").header("Authorization", AUTH).contentType(MediaType.APPLICATION_JSON)
                .content("{\"username\":\"\",\"email\":\"bad\"}"))
                .andExpect(status().isBadRequest()).andExpect(jsonPath("$.code").value("INVALID_ARGUMENT"));
        mvc.perform(get("/api/users?page=0").header("Authorization", AUTH)).andExpect(status().isBadRequest());
        mvc.perform(get("/api/users?page=abc").header("Authorization", AUTH)).andExpect(status().isBadRequest());
    }
    @Test void crudAndLogicalDeletion() throws Exception {
        mvc.perform(post("/api/users").header("Authorization", AUTH).contentType(MediaType.APPLICATION_JSON)
                .content("{\"username\":\"新同学\",\"email\":\"new@example.com\"}"))
                .andExpect(status().isCreated()).andExpect(jsonPath("$.data.id").value(3));
        mvc.perform(put("/api/users/3").header("Authorization", AUTH).contentType(MediaType.APPLICATION_JSON)
                .content("{\"username\":\"改名\",\"email\":\"new@example.com\"}"))
                .andExpect(status().isOk()).andExpect(jsonPath("$.data.username").value("改名"));
        mvc.perform(delete("/api/users/3").header("Authorization", AUTH)).andExpect(status().isOk());
        mvc.perform(get("/api/users/3").header("Authorization", AUTH)).andExpect(status().isNotFound());
        assertThat(jdbc.queryForObject("SELECT deleted FROM learning_user WHERE id=3", Boolean.class)).isTrue();
    }
    @Test void duplicateEmailDoesNotInsertUser() throws Exception {
        mvc.perform(post("/api/users").header("Authorization", AUTH).contentType(MediaType.APPLICATION_JSON)
                .content("{\"username\":\"重复\",\"email\":\"zhang@example.com\"}"))
                .andExpect(status().isConflict()).andExpect(jsonPath("$.code").value("DUPLICATE_EMAIL"));
        assertThat(jdbc.queryForObject("SELECT COUNT(*) FROM learning_user", Long.class)).isEqualTo(2);
    }
    @Test void paginationAndJoinedRoles() throws Exception {
        mvc.perform(get("/api/users?page=2&size=1").header("Authorization", AUTH))
                .andExpect(status().isOk()).andExpect(jsonPath("$.data.total").value(2))
                .andExpect(jsonPath("$.data.records[0].id").value(2));
        mvc.perform(get("/api/users/1/detail").header("Authorization", AUTH))
                .andExpect(status().isOk()).andExpect(jsonPath("$.data.roles.length()").value(2));
        mvc.perform(get("/api/users/1/assignments").header("Authorization", AUTH))
                .andExpect(status().isOk()).andExpect(jsonPath("$.data.length()").value(2))
                .andExpect(jsonPath("$.data[0].user.id").value(1))
                .andExpect(jsonPath("$.data[0].role.name").value("reader"));
    }
    @Test void boundParameterTreatsSqlInjectionAsData() throws Exception {
        mvc.perform(get("/api/users").param("keyword", "' OR 1=1 --").header("Authorization", AUTH))
                .andExpect(status().isOk()).andExpect(jsonPath("$.data.total").value(0));
    }
    @Test void paginationPluginCountsAndLimitsRows() throws Exception {
        mvc.perform(get("/api/users/plugin-page?page=2&size=1").header("Authorization", AUTH))
                .andExpect(status().isOk()).andExpect(jsonPath("$.data.total").value(2))
                .andExpect(jsonPath("$.data.records.length()").value(1))
                .andExpect(jsonPath("$.data.records[0].id").value(2));
        mvc.perform(get("/api/users").header("Authorization", AUTH))
                .andExpect(status().isOk()).andExpect(jsonPath("$.data.records.length()").value(2));
    }
    @Test void swaggerAndStarterEndpointAreAvailable() throws Exception {
        mvc.perform(get("/v3/api-docs")).andExpect(status().isOk()).andExpect(jsonPath("$.openapi").exists());
        mvc.perform(get("/api/learning/config")).andExpect(status().isOk()).andExpect(jsonPath("$.beanCreated").value(true));
    }
}
