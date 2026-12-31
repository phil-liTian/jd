package com.jd.mallcoo.mp.host.mp;

import com.jd.mallcoo.mp.common.exception.BizException;
import com.jd.mallcoo.mp.host.mp.config.WebAppConfig;
import com.jd.mallcoo.mp.host.mp.controller.pqr.PQRTCodeV2Controller;
import com.jd.mallcoo.mp.host.mp.service.PQRTCodeService;
import com.jd.mallcoo.mp.user.auth.filters.LoginInterceptor;
import com.jd.mallcoo.mp.user.auth.filters.UserPermissionInterceptor;
import com.jd.mallcoo.multimedia.upload.client.DownLoadUtil;
import com.jd.mallcoo.multimedia.upload.client.enums.AuthTypeEnum;
import com.jd.mallcoo.multimedia.upload.client.filter.UploadInterceptorV3;
import com.jd.mallcoo.multimedia.upload.client.util.CookieUtil;
import org.junit.jupiter.api.AfterEach;
import org.junit.jupiter.api.BeforeEach;
import org.junit.jupiter.api.Test;
import org.springframework.mock.web.MockHttpServletRequest;
import org.springframework.mock.web.MockHttpServletResponse;
import org.springframework.test.util.ReflectionTestUtils;
import org.springframework.util.AntPathMatcher;
import org.springframework.web.servlet.config.annotation.InterceptorRegistry;
import org.springframework.web.servlet.handler.MappedInterceptor;

import java.util.List;

import static org.junit.jupiter.api.Assertions.assertNull;
import static org.junit.jupiter.api.Assertions.assertSame;
import static org.junit.jupiter.api.Assertions.assertThrows;
import static org.junit.jupiter.api.Assertions.assertTrue;
import static org.mockito.Mockito.doAnswer;
import static org.mockito.Mockito.mock;
import static org.mockito.Mockito.verify;
import static org.mockito.Mockito.verifyNoInteractions;
import static org.mockito.Mockito.when;

public class PQRTCodeV2PDFDownloadTest {
    private static final String DOWNLOAD_URL = "https://oss.example.com/public/ticket.zip";

    private PQRTCodeV2Controller controller;
    private PQRTCodeService service;
    private DownLoadUtil downLoadUtil;
    private UploadInterceptorV3 interceptor;

    @BeforeEach
    public void setUp() {
        CookieUtil.remove();
        controller = new PQRTCodeV2Controller();
        service = mock(PQRTCodeService.class);
        downLoadUtil = mock(DownLoadUtil.class);
        interceptor = new UploadInterceptorV3();
        ReflectionTestUtils.setField(controller, "pqrtCodeService", service);
        ReflectionTestUtils.setField(controller, "downLoadUtil", downLoadUtil);
    }

    @AfterEach
    public void tearDown() {
        CookieUtil.remove();
    }

    @Test
    public void 下载接口注册了上传组件的响应拦截器() {
        WebAppConfig config = new WebAppConfig();
        ReflectionTestUtils.setField(config, "loginInterceptor", mock(LoginInterceptor.class));
        ReflectionTestUtils.setField(config, "permissionInterceptor", mock(UserPermissionInterceptor.class));
        ReflectionTestUtils.setField(config, "uploadInterceptor", interceptor);
        InterceptorRegistry registry = new InterceptorRegistry();
        config.addInterceptors(registry);

        List<?> registrations = ReflectionTestUtils.invokeMethod(registry, "getInterceptors");
        assertTrue(registrations.stream().filter(MappedInterceptor.class::isInstance)
                .map(MappedInterceptor.class::cast)
                .anyMatch(mapped -> mapped.getInterceptor() == interceptor
                        && mapped.matches("/PQRTCodeV2/downloadPDF", new AntPathMatcher())
                        && !mapped.matches("/PQRTCodeV2/pdfListView", new AntPathMatcher())));
    }

    @Test
    public void 下载时组件取得响应并在请求结束时清理() throws Exception {
        MockHttpServletRequest request = new MockHttpServletRequest();
        MockHttpServletResponse response = new MockHttpServletResponse();
        when(service.getPDFDownloadUrl(10L)).thenReturn(DOWNLOAD_URL);
        doAnswer(invocation -> {
            assertSame(response, CookieUtil.getResponse());
            return null;
        }).when(downLoadUtil).download(DOWNLOAD_URL, AuthTypeEnum.SECRET, null);

        interceptor.preHandle(request, response, controller);
        try {
            controller.downloadPDF(10L, response);
            verify(downLoadUtil).download(DOWNLOAD_URL, AuthTypeEnum.SECRET, null);
        } finally {
            interceptor.afterCompletion(request, response, controller, null);
        }
        assertNull(CookieUtil.getResponse());
    }

    @Test
    public void 无权下载时不调用组件() {
        when(service.getPDFDownloadUrl(10L)).thenThrow(new BizException(0, "PDF任务不存在"));
        assertThrows(BizException.class, () -> controller.downloadPDF(10L, new MockHttpServletResponse()));
        verifyNoInteractions(downLoadUtil);
    }
}
