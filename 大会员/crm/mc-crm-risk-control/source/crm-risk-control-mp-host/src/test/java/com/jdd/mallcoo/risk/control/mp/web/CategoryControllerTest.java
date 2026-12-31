package com.jdd.mallcoo.risk.control.mp.web;

import org.hamcrest.Matchers;
import org.junit.Test;
import org.springframework.http.MediaType;
import org.springframework.test.web.servlet.ResultActions;
import org.springframework.test.web.servlet.request.MockMvcRequestBuilders;
import org.springframework.test.web.servlet.result.MockMvcResultMatchers;

import javax.servlet.http.Cookie;
import java.util.Optional;

/**
 * @author yuanchengman
 * @date 2021-01-04
 */
public class CategoryControllerTest extends AbstractControllerTest {

    /**
     * 查询业态列表 - 正常返回
     *
     * @throws Exception
     */
    @Test
    public void getCategoryList() throws Exception {
        ResultActions resultActions = mockMvc.perform(
                MockMvcRequestBuilders.get("/category/simple/top/list")
                        .contentType(MediaType.APPLICATION_JSON)
                        .cookie(new Cookie(pubConfig.getCookieName(), pubConfig.getCookieValue()))
                        .param("projectId", Optional.ofNullable(pubConfig.getProjectId()).orElse(0L).toString())
        );


        super.expect(resultActions);

        resultActions.andExpect(
                MockMvcResultMatchers.jsonPath("$.d.length()", Matchers.greaterThan(0))
        );
    }
}
