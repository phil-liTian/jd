package com.jdd.mallcoo.risk.control.mp.web;

import org.hamcrest.Matchers;
import org.junit.Test;
import org.springframework.http.MediaType;
import org.springframework.test.web.servlet.ResultActions;
import org.springframework.test.web.servlet.request.MockMvcRequestBuilders;
import org.springframework.test.web.servlet.result.MockMvcResultMatchers;

import javax.servlet.http.Cookie;
import java.util.List;
import java.util.Optional;

/**
 * @author yuanchengman
 * @date 2021-01-04
 */
public class UserControllerTest extends AbstractControllerTest {
    /**
     * 按手机号查询 - 正常返回用户
     *
     * @throws Exception
     */
    @Test
    public void getUserSimple() throws Exception {
        ResultActions resultActions = mockMvc.perform(
                MockMvcRequestBuilders.get("/user/simple")
                        .contentType(MediaType.APPLICATION_JSON)
                        .cookie(new Cookie(pubConfig.getCookieName(), pubConfig.getCookieValue()))
                        .param("groupId", Optional.ofNullable(pubConfig.getGroupId()).orElse(0L).toString())
                        .param("projectId", Optional.ofNullable(pubConfig.getProjectId()).orElse(0L).toString())
                        .param("mobile", pubConfig.getMobile())
        );

        super.expect(resultActions);

        // 311:用户不存在或已冻结
        resultActions.andExpect(
                MockMvcResultMatchers.jsonPath("$.d.bizCode", Matchers.in(List.of(1, 311)))
        );
    }

    /**
     * 按手机号查询 - 用户不存在或已冻结
     *
     * @throws Exception
     */
    @Test
    public void getUserSimpleNotExist() throws Exception {
        ResultActions resultActions = mockMvc.perform(
                MockMvcRequestBuilders.get("/user/simple")
                        .contentType(MediaType.APPLICATION_JSON)
                        .cookie(new Cookie(pubConfig.getCookieName(), pubConfig.getCookieValue()))
                        .param("groupId", Optional.ofNullable(pubConfig.getGroupId()).orElse(0L).toString())
                        .param("projectId", Optional.ofNullable(pubConfig.getProjectId()).orElse(0L).toString())
                        .param("mobile", "19191919199")
        );

        super.expect(resultActions);

        // 311:用户不存在或已冻结
        resultActions.andExpect(
                MockMvcResultMatchers.jsonPath("$.d.bizCode", Matchers.equalTo(311))
        );
    }

    /**
     * 查询登录用户信息 - 正常返回
     *
     * @throws Exception
     */
    @Test
    public void getUserInfo() throws Exception {
        ResultActions resultActions = mockMvc.perform(
                MockMvcRequestBuilders.post("/user/get")
                        .contentType(MediaType.APPLICATION_JSON)
                        .cookie(new Cookie(pubConfig.getCookieName(), pubConfig.getCookieValue()))
        );

        super.expect(resultActions);

        resultActions.andExpect(
                MockMvcResultMatchers.jsonPath("$.d.ID", Matchers.greaterThan(0))
        );
    }

    /**
     * 查询登录用户权限列表 - 正常返回
     *
     * @throws Exception
     */
    @Test
    public void getPermissions() throws Exception {
        ResultActions resultActions = mockMvc.perform(
                MockMvcRequestBuilders.post("/user/getPermissions")
                        .contentType(MediaType.APPLICATION_JSON)
                        .cookie(new Cookie(pubConfig.getCookieName(), pubConfig.getCookieValue()))
        );

        super.expect(resultActions);

        resultActions.andExpect(
                MockMvcResultMatchers.jsonPath("$.d.length()", Matchers.greaterThan(0))
        );
    }
}
