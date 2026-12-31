package com.jd.mallcoo.open.core.mongo.open.annotation;

import com.jd.mallcoo.open.contract.service.CheckOpenAuthRequest;
import com.jd.mallcoo.open.core.mongo.open.service.ApiLogService;
import com.jd.mallcoo.trace.utility.MyThreadLocalHelper;
import org.junit.jupiter.api.BeforeEach;
import org.junit.jupiter.api.Test;
import org.junit.jupiter.api.extension.ExtendWith;
import org.mockito.InjectMocks;
import org.mockito.Mock;
import org.mockito.junit.jupiter.MockitoExtension;
import org.springframework.web.context.request.RequestContextHolder;
import org.springframework.web.context.request.ServletRequestAttributes;

import javax.servlet.http.HttpServletRequest;
import java.time.LocalDateTime;

import static org.mockito.ArgumentMatchers.any;
import static org.mockito.ArgumentMatchers.anyString;
import static org.mockito.Mockito.*;

/**
 * ApiLogAspectHandler测试类
 */
@ExtendWith(MockitoExtension.class)
public class ApiLogAspectHandlerTest {

//    @InjectMocks
//    private ApiLogAspectHandler apiLogAspectHandler;
//
//    @Mock
//    private ApiLogService apiLogService;
//
//    @Mock
//    private HttpServletRequest request;
//
//    @Mock
//    private ServletRequestAttributes requestAttributes;
//
//    @BeforeEach
//    void setUp() {
//        // 设置模拟的请求上下文
//        when(requestAttributes.getRequest()).thenReturn(request);
//        RequestContextHolder.setRequestAttributes(requestAttributes);
//
//        // 设置模拟的请求信息
//        when(request.getRequestURI()).thenReturn("/test/api");
//    }
//
//    @Test
//    void testDoBefore_WithAuthRequest() {
//        // 准备测试数据
//        CheckOpenAuthRequest authRequest = new CheckOpenAuthRequest();
//        authRequest.setAppId("testAppId");
//        authRequest.setPublicKey("testPublicKey");
//        authRequest.setApiName("/test/api");
//        authRequest.setJsonData("{\"test\": \"data\"}");
//        authRequest.setRequestTime(LocalDateTime.now());
//
//        // 设置ThreadLocal中的认证信息
//        MyThreadLocalHelper.set("OpenRequest", authRequest);
//
//        // 创建模拟的JoinPoint
//        org.aspectj.lang.JoinPoint joinPoint = mock(org.aspectj.lang.JoinPoint.class);
//        org.aspectj.lang.Signature signature = mock(org.aspectj.lang.Signature.class);
//
//        when(joinPoint.getSignature()).thenReturn(signature);
//        when(signature.getDeclaringTypeName()).thenReturn("com.jd.mallcoo.open.api.web.controllers.TestController");
//        when(signature.getName()).thenReturn("testMethod");
//        when(joinPoint.getArgs()).thenReturn(new Object[]{"testParam"});
//
//        // 执行测试
//        apiLogAspectHandler.doBefore(joinPoint);
//
//        // 验证ApiLogService被调用
//        verify(apiLogService, times(1)).addApiLog(any(CheckOpenAuthRequest.class), anyString(), anyString());
//
//        // 清理ThreadLocal
//        MyThreadLocalHelper.remove("OpenRequest");
//    }
//
//    @Test
//    void testDoBefore_WithoutAuthRequest() {
//        // 确保ThreadLocal中没有认证信息
//        MyThreadLocalHelper.remove("OpenRequest");
//
//        // 创建模拟的JoinPoint
//        org.aspectj.lang.JoinPoint joinPoint = mock(org.aspectj.lang.JoinPoint.class);
//        org.aspectj.lang.Signature signature = mock(org.aspectj.lang.Signature.class);
//
//        when(joinPoint.getSignature()).thenReturn(signature);
//        when(signature.getDeclaringTypeName()).thenReturn("com.jd.mallcoo.open.api.web.controllers.TestController");
//        when(signature.getName()).thenReturn("testMethod");
//        when(joinPoint.getArgs()).thenReturn(new Object[]{"testParam"});
//
//        // 执行测试
//        apiLogAspectHandler.doBefore(joinPoint);
//
//        // 验证ApiLogService没有被调用（因为没有认证信息）
//        verify(apiLogService, never()).addApiLog(any(CheckOpenAuthRequest.class), anyString(), anyString());
//    }
//
//    @Test
//    void testDoAfterReturning_WithAuthRequest() {
//        // 准备测试数据
//        CheckOpenAuthRequest authRequest = new CheckOpenAuthRequest();
//        authRequest.setAppId("testAppId");
//        authRequest.setPublicKey("testPublicKey");
//        authRequest.setApiName("/test/api");
//        authRequest.setJsonData("{\"test\": \"request\"}");
//        authRequest.setRequestTime(LocalDateTime.now());
//
//        // 设置ThreadLocal中的认证信息
//        MyThreadLocalHelper.set("OpenRequest", authRequest);
//
//        // 创建模拟的JoinPoint
//        org.aspectj.lang.JoinPoint joinPoint = mock(org.aspectj.lang.JoinPoint.class);
//        org.aspectj.lang.Signature signature = mock(org.aspectj.lang.Signature.class);
//
//        when(joinPoint.getSignature()).thenReturn(signature);
//        when(signature.getDeclaringTypeName()).thenReturn("com.jd.mallcoo.open.api.web.controllers.TestController");
//        when(signature.getName()).thenReturn("testMethod");
//
//        // 模拟响应结果
//        Object result = new Object();
//
//        // 执行测试
//        apiLogAspectHandler.doAfterReturning(joinPoint, result);
//
//        // 验证ApiLogService被调用
//        verify(apiLogService, times(1)).addApiLog(any(CheckOpenAuthRequest.class), anyString(), anyString());
//
//        // 清理ThreadLocal
//        MyThreadLocalHelper.remove("OpenRequest");
//    }
//
//    @Test
//    void testDoAfterThrowing_WithAuthRequest() {
//        // 准备测试数据
//        CheckOpenAuthRequest authRequest = new CheckOpenAuthRequest();
//        authRequest.setAppId("testAppId");
//        authRequest.setPublicKey("testPublicKey");
//        authRequest.setApiName("/test/api");
//        authRequest.setJsonData("{\"test\": \"request\"}");
//        authRequest.setRequestTime(LocalDateTime.now());
//
//        // 设置ThreadLocal中的认证信息
//        MyThreadLocalHelper.set("OpenRequest", authRequest);
//
//        // 创建模拟的JoinPoint
//        org.aspectj.lang.JoinPoint joinPoint = mock(org.aspectj.lang.JoinPoint.class);
//        org.aspectj.lang.Signature signature = mock(org.aspectj.lang.Signature.class);
//
//        when(joinPoint.getSignature()).thenReturn(signature);
//        when(signature.getDeclaringTypeName()).thenReturn("com.jd.mallcoo.open.api.web.controllers.TestController");
//        when(signature.getName()).thenReturn("testMethod");
//        when(joinPoint.getArgs()).thenReturn(new Object[]{"testParam"});
//
//        // 模拟异常
//        Exception exception = new RuntimeException("Test exception");
//
//        // 执行测试
//        apiLogAspectHandler.doAfterThrowing(joinPoint, exception);
//
//        // 验证ApiLogService被调用
//        verify(apiLogService, times(1)).addApiLog(any(CheckOpenAuthRequest.class), anyString(), anyString());
//
//        // 清理ThreadLocal
//        MyThreadLocalHelper.remove("OpenRequest");
//    }
}