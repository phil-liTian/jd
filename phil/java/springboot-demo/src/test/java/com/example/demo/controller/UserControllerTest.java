package com.example.demo.controller;

import com.example.demo.entity.User;
import com.example.demo.mapstruct.UserMapper;
import com.example.demo.service.UserService;
import com.example.demo.vo.UserVO;
import com.fasterxml.jackson.databind.ObjectMapper;
import org.junit.jupiter.api.Test;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.boot.test.autoconfigure.web.servlet.WebMvcTest;
import org.springframework.boot.test.mock.mockito.MockBean;
import org.springframework.http.MediaType;
import org.springframework.test.web.servlet.MockMvc;

import java.util.List;

import static org.mockito.ArgumentMatchers.any;
import static org.mockito.Mockito.*;
import static org.springframework.test.web.servlet.request.MockMvcRequestBuilders.*;
import static org.springframework.test.web.servlet.result.MockMvcResultMatchers.*;

@WebMvcTest(UserController.class)
class UserControllerTest {

    @Autowired
    private MockMvc mockMvc;

    @Autowired
    private ObjectMapper objectMapper;

    @MockBean
    private UserService userService;

    @MockBean
    private UserMapper userMapper;

    @Test
    void createUser_returnsCode200AndCreatedUser() throws Exception {
        User saved = new User();
        saved.setId(1L);
        saved.setUsername("zhangsan");
        saved.setEmail("z@example.com");
        when(userService.create(any(User.class))).thenReturn(saved);

        UserVO vo = new UserVO();
        vo.setId(1L);
        vo.setUsername("zhangsan");
        when(userMapper.toVO(saved)).thenReturn(vo);

        String body = "{\"username\":\"zhangsan\",\"email\":\"z@example.com\",\"age\":25}";

        mockMvc.perform(post("/api/users")
                .contentType(MediaType.APPLICATION_JSON)
                .content(body))
            .andExpect(status().isOk())
            .andExpect(jsonPath("$.code").value(200))
            .andExpect(jsonPath("$.data.id").value(1))
            .andExpect(jsonPath("$.data.username").value("zhangsan"));
    }

    @Test
    void listUsers_returnsCode200AndAllUsers() throws Exception {
        User u1 = new User(); u1.setUsername("zhangsan");
        User u2 = new User(); u2.setUsername("lisi");
        List<User> users = List.of(u1, u2);
        when(userService.findAll()).thenReturn(users);

        UserVO vo1 = new UserVO(); vo1.setUsername("zhangsan");
        UserVO vo2 = new UserVO(); vo2.setUsername("lisi");
        when(userMapper.toVOList(users)).thenReturn(List.of(vo1, vo2));

        mockMvc.perform(get("/api/users/list"))
            .andExpect(status().isOk())
            .andExpect(jsonPath("$.code").value(200))
            .andExpect(jsonPath("$.data.length()").value(2));
    }

    @Test
    void detailUser_whenExists_returnsCode200AndUser() throws Exception {
        User user = new User();
        user.setId(1L);
        user.setUsername("zhangsan");
        when(userService.findById(1L)).thenReturn(user);

        UserVO vo = new UserVO();
        vo.setId(1L);
        vo.setUsername("zhangsan");
        when(userMapper.toVO(user)).thenReturn(vo);

        mockMvc.perform(get("/api/users/detail").param("id", "1"))
            .andExpect(status().isOk())
            .andExpect(jsonPath("$.code").value(200))
            .andExpect(jsonPath("$.data.username").value("zhangsan"));
    }

    @Test
    void detailUser_whenNotExists_returnsCode400() throws Exception {
        when(userService.findById(99L))
            .thenThrow(new RuntimeException("user not found, id: 99"));

        mockMvc.perform(get("/api/users/detail").param("id", "99"))
            .andExpect(status().isOk())
            .andExpect(jsonPath("$.code").value(400))
            .andExpect(jsonPath("$.message").value("user not found, id: 99"));
    }

    @Test
    void updateUser_returnsCode200AndUpdatedUser() throws Exception {
        User updated = new User();
        updated.setId(1L);
        updated.setUsername("zhangsan-updated");
        when(userService.update(any(User.class))).thenReturn(updated);

        UserVO vo = new UserVO();
        vo.setId(1L);
        vo.setUsername("zhangsan-updated");
        when(userMapper.toVO(updated)).thenReturn(vo);

        String body = "{\"id\":1,\"username\":\"zhangsan-updated\",\"email\":\"z@example.com\",\"age\":26}";

        mockMvc.perform(put("/api/users")
                .contentType(MediaType.APPLICATION_JSON)
                .content(body))
            .andExpect(status().isOk())
            .andExpect(jsonPath("$.code").value(200))
            .andExpect(jsonPath("$.data.username").value("zhangsan-updated"));
    }

    @Test
    void deleteUser_returnsCode200() throws Exception {
        doNothing().when(userService).deleteById(1L);

        mockMvc.perform(delete("/api/users").param("id", "1"))
            .andExpect(status().isOk())
            .andExpect(jsonPath("$.code").value(200));
    }
}
