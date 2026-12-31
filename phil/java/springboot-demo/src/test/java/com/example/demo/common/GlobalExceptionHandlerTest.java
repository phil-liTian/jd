package com.example.demo.common;

import com.example.demo.common.exception.BusinessException;
import com.example.demo.common.exception.ResourceNotFoundException;
import org.junit.jupiter.api.Test;
import org.springframework.http.HttpHeaders;
import org.springframework.validation.FieldError;
import org.springframework.validation.BindingResult;
import org.springframework.web.HttpRequestMethodNotSupportedException;
import org.springframework.web.bind.MethodArgumentNotValidException;
import org.springframework.web.servlet.NoHandlerFoundException;

import java.util.List;

import static org.junit.jupiter.api.Assertions.*;
import static org.mockito.Mockito.*;

class GlobalExceptionHandlerTest {

    private final GlobalExceptionHandler handler = new GlobalExceptionHandler();

    @Test
    void resourceNotFoundException_returns404Code() {
        ResourceNotFoundException ex = new ResourceNotFoundException("用户不存在，id: 1");
        Result<Void> result = handler.handleResourceNotFound(ex);
        assertEquals(404, result.getCode());
        assertEquals("用户不存在，id: 1", result.getMessage());
    }

    @Test
    void businessException_returnsCustomCode() {
        BusinessException ex = new BusinessException(422, "库存不足");
        Result<Void> result = handler.handleBusinessException(ex);
        assertEquals(422, result.getCode());
        assertEquals("库存不足", result.getMessage());
    }

    @Test
    void noHandlerFoundException_returns404WithPath() {
        NoHandlerFoundException ex = new NoHandlerFoundException("GET", "/api/nonexistent", new HttpHeaders());
        Result<Void> result = handler.handleNoHandlerFound(ex);
        assertEquals(404, result.getCode());
        assertTrue(result.getMessage().contains("/api/nonexistent"));
    }

    @Test
    void methodNotSupported_returns405WithMethod() {
        HttpRequestMethodNotSupportedException ex = new HttpRequestMethodNotSupportedException("DELETE");
        Result<Void> result = handler.handleMethodNotSupported(ex);
        assertEquals(405, result.getCode());
        assertTrue(result.getMessage().contains("DELETE"));
    }

    @Test
    void validationException_returns400WithFieldError() {
        FieldError fieldError = new FieldError("userDTO", "username", "不能为空");
        BindingResult bindingResult = mock(BindingResult.class);
        when(bindingResult.getFieldErrors()).thenReturn(List.of(fieldError));
        MethodArgumentNotValidException ex = mock(MethodArgumentNotValidException.class);
        when(ex.getBindingResult()).thenReturn(bindingResult);
        Result<Void> result = handler.handleValidationException(ex);
        assertEquals(400, result.getCode());
        assertEquals("username: 不能为空", result.getMessage());
    }

    @Test
    void unknownException_returns500() {
        Exception ex = new Exception("数据库连接失败");
        Result<Void> result = handler.handleException(ex);
        assertEquals(500, result.getCode());
        assertEquals("服务器内部错误", result.getMessage());
    }
}
