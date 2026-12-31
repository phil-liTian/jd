package com.example.demo.common.filter;

import jakarta.servlet.FilterChain;
import jakarta.servlet.http.HttpServletRequest;
import jakarta.servlet.http.HttpServletResponse;
import org.junit.jupiter.api.BeforeEach;
import org.junit.jupiter.api.Test;
import org.springframework.mock.web.MockHttpServletRequest;
import org.springframework.mock.web.MockHttpServletResponse;
import org.springframework.mock.web.MockFilterChain;

import org.slf4j.MDC;
import static org.assertj.core.api.Assertions.assertThat;
import static org.junit.jupiter.api.Assertions.assertThrows;
import static org.mockito.Mockito.doThrow;
import static org.mockito.Mockito.mock;
import static org.mockito.ArgumentMatchers.any;

class RequestLoggingFilterTest {

    private RequestLoggingFilter filter;

    @BeforeEach
    void setUp() {
        filter = new RequestLoggingFilter();
    }

    @Test
    void normalRequest_shouldPassThrough() throws Exception {
        MockHttpServletRequest request = new MockHttpServletRequest("GET", "/api/users/list");
        MockHttpServletResponse response = new MockHttpServletResponse();
        MockFilterChain chain = new MockFilterChain();

        filter.doFilterInternal(request, response, chain);

        assertThat(chain.getRequest()).isNotNull();
    }

    @Test
    void swaggerRequest_shouldPassThrough() throws Exception {
        MockHttpServletRequest request = new MockHttpServletRequest("GET", "/doc.html");
        MockHttpServletResponse response = new MockHttpServletResponse();
        MockFilterChain chain = new MockFilterChain();

        filter.doFilterInternal(request, response, chain);

        assertThat(chain.getRequest()).isNotNull();
    }

    @Test
    void v3ApiDocsRequest_shouldPassThrough() throws Exception {
        MockHttpServletRequest request = new MockHttpServletRequest("GET", "/v3/api-docs/swagger-config");
        MockHttpServletResponse response = new MockHttpServletResponse();
        MockFilterChain chain = new MockFilterChain();

        filter.doFilterInternal(request, response, chain);

        assertThat(chain.getRequest()).isNotNull();
    }

    @Test
    void truncate_shouldLimitLongBody() {
        String longStr = "a".repeat(3000);
        String result = RequestLoggingFilter.truncate(longStr, 1000);
        assertThat(result).isEqualTo("a".repeat(1000));
    }

    @Test
    void truncate_shouldNotModifyShortBody() {
        String shortStr = "hello";
        String result = RequestLoggingFilter.truncate(shortStr, 1000);
        assertThat(result).isEqualTo("hello");
    }

    @Test
    void getClientIp_shouldPreferXForwardedFor() {
        MockHttpServletRequest request = new MockHttpServletRequest();
        request.addHeader("X-Forwarded-For", "10.0.0.1");
        request.setRemoteAddr("127.0.0.1");

        String ip = RequestLoggingFilter.getClientIp(request);
        assertThat(ip).isEqualTo("10.0.0.1");
    }

    @Test
    void getClientIp_shouldFallbackToRemoteAddr() {
        MockHttpServletRequest request = new MockHttpServletRequest();
        request.setRemoteAddr("192.168.1.1");

        String ip = RequestLoggingFilter.getClientIp(request);
        assertThat(ip).isEqualTo("192.168.1.1");
    }

    @Test
    void truncate_nullInput_shouldReturnNull() {
        String result = RequestLoggingFilter.truncate(null, 1000);
        assertThat(result).isNull();
    }

    @Test
    void getClientIp_multipleXForwardedFor_shouldReturnFirst() {
        MockHttpServletRequest request = new MockHttpServletRequest();
        request.addHeader("X-Forwarded-For", "10.0.0.1, 192.168.0.1, 172.16.0.1");
        String ip = RequestLoggingFilter.getClientIp(request);
        assertThat(ip).isEqualTo("10.0.0.1");
    }

    @Test
    void doFilterInternal_shouldPutTraceIdInMdcDuringExecution() throws Exception {
        MockHttpServletRequest request = new MockHttpServletRequest("GET", "/api/users/list");
        MockHttpServletResponse response = new MockHttpServletResponse();
        // 在 chain 执行期间捕获 MDC 中的 traceId
        String[] capturedTraceId = new String[1];
        FilterChain chain = (req, resp) -> capturedTraceId[0] = MDC.get(RequestLoggingFilter.TRACE_ID_KEY);

        filter.doFilterInternal(request, response, chain);

        assertThat(capturedTraceId[0]).isNotNull().isNotBlank();
        // 执行完毕后 MDC 应被清理
        assertThat(MDC.get(RequestLoggingFilter.TRACE_ID_KEY)).isNull();
    }

    @Test
    void doFilterInternal_chainThrows_shouldStillClearMdc() throws Exception {
        MockHttpServletRequest request = new MockHttpServletRequest("GET", "/api/test");
        MockHttpServletResponse response = new MockHttpServletResponse();
        FilterChain chain = mock(FilterChain.class);
        doThrow(new RuntimeException("boom")).when(chain).doFilter(any(), any());

        assertThrows(RuntimeException.class, () ->
            filter.doFilterInternal(request, response, chain));

        assertThat(MDC.get(RequestLoggingFilter.TRACE_ID_KEY)).isNull();
    }
}
