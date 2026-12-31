package com.example.demo.service;

import com.example.demo.entity.User;
import com.example.demo.mapper.UserMapper;
import com.example.demo.service.impl.UserServiceImpl;
import org.junit.jupiter.api.Test;
import org.junit.jupiter.api.extension.ExtendWith;
import org.mockito.InjectMocks;
import org.mockito.Mock;
import org.mockito.junit.jupiter.MockitoExtension;

import java.util.List;
import java.util.Optional;

import static org.junit.jupiter.api.Assertions.*;
import static org.mockito.ArgumentMatchers.any;
import static org.mockito.Mockito.*;

@ExtendWith(MockitoExtension.class)
class UserServiceTest {

    @Mock
    private UserMapper userMapper;

    @InjectMocks
    private UserServiceImpl userService;

    @Test
    void create_insertsUserAndReturnsWithId() {
        doAnswer(inv -> {
            User u = inv.getArgument(0);
            u.setId(1L);
            return 1;
        }).when(userMapper).insert(any(User.class));

        User input = new User();
        input.setUsername("张三");
        input.setEmail("z@example.com");

        User result = userService.create(input);

        assertEquals(1L, result.getId());
        verify(userMapper).insert(input);
    }

    @Test
    void findAll_returnsAllUsers() {
        User u1 = new User(); u1.setUsername("张三");
        User u2 = new User(); u2.setUsername("李四");
        when(userMapper.findAll()).thenReturn(List.of(u1, u2));

        List<User> result = userService.findAll();

        assertEquals(2, result.size());
        assertEquals("张三", result.get(0).getUsername());
    }

    @Test
    void findById_whenExists_returnsUser() {
        User user = new User();
        user.setId(1L);
        user.setUsername("张三");
        when(userMapper.findById(1L)).thenReturn(Optional.of(user));

        User result = userService.findById(1L);

        assertEquals("张三", result.getUsername());
    }

    @Test
    void findById_whenNotExists_throwsRuntimeException() {
        when(userMapper.findById(99L)).thenReturn(Optional.empty());

        RuntimeException ex = assertThrows(RuntimeException.class,
            () -> userService.findById(99L));
        assertTrue(ex.getMessage().contains("用户不存在"));
    }

    @Test
    void update_whenExists_updatesAndReturnsUser() {
        User existing = new User();
        existing.setId(1L);
        existing.setUsername("张三");

        User updated = new User();
        updated.setId(1L);
        updated.setUsername("张三改");

        when(userMapper.findById(1L))
            .thenReturn(Optional.of(existing))
            .thenReturn(Optional.of(updated));

        User result = userService.update(updated);

        assertEquals("张三改", result.getUsername());
        verify(userMapper).update(updated);
    }

    @Test
    void update_whenNotExists_throwsRuntimeException() {
        User user = new User();
        user.setId(99L);
        when(userMapper.findById(99L)).thenReturn(Optional.empty());

        assertThrows(RuntimeException.class, () -> userService.update(user));
        verify(userMapper, never()).update(any());
    }

    @Test
    void deleteById_whenExists_callsMapper() {
        User user = new User(); user.setId(1L);
        when(userMapper.findById(1L)).thenReturn(Optional.of(user));

        userService.deleteById(1L);

        verify(userMapper).deleteById(1L);
    }

    @Test
    void deleteById_whenNotExists_throwsRuntimeException() {
        when(userMapper.findById(99L)).thenReturn(Optional.empty());

        assertThrows(RuntimeException.class, () -> userService.deleteById(99L));
        verify(userMapper, never()).deleteById(any());
    }
}
