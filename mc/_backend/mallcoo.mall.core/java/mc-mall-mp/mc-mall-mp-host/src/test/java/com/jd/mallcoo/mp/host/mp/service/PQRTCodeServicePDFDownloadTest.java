package com.jd.mallcoo.mp.host.mp.service;

import com.jd.mallcoo.mp.common.enums.ExportExcelStatus;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mall.GeneratePDFRepository;
import com.jd.mallcoo.mp.pojo.entity.pqrttask.GeneratePDF;
import org.junit.jupiter.api.BeforeEach;
import org.junit.jupiter.api.Test;
import org.springframework.http.HttpStatus;
import org.springframework.test.util.ReflectionTestUtils;
import org.springframework.web.server.ResponseStatusException;

import static org.junit.jupiter.api.Assertions.*;
import static org.mockito.Mockito.*;

public class PQRTCodeServicePDFDownloadTest {
    private PQRTCodeService service;
    private GeneratePDFRepository repository;

    @BeforeEach
    public void setUp() {
        service = new PQRTCodeService();
        repository = mock(GeneratePDFRepository.class);
        ReflectionTestUtils.setField(service, "generatePDFRepository", repository);
    }

    @Test
    public void 本人已生成的文件返回下载地址() {
        GeneratePDF pdf = completedPDF();
        when(repository.findById(10L)).thenReturn(pdf);

        assertEquals("https://oss.example.com/public/ticket.zip", service.getPDFDownloadUrl(10L, 1L));
    }

    @Test
    public void 未登录不能查询文件() {
        assertStatus(HttpStatus.FORBIDDEN, () -> service.getPDFDownloadUrl(10L, null));
        verifyNoInteractions(repository);
    }

    @Test
    public void 他人任务与不存在任务均不可下载() {
        when(repository.findById(10L)).thenReturn(completedPDF());
        assertStatus(HttpStatus.NOT_FOUND, () -> service.getPDFDownloadUrl(10L, 2L));
        assertStatus(HttpStatus.NOT_FOUND, () -> service.getPDFDownloadUrl(11L, 1L));
    }

    @Test
    public void 未生成成功或没有下载地址均不可下载() {
        GeneratePDF pdf = completedPDF();
        when(repository.findById(10L)).thenReturn(pdf);
        pdf.setStatus(ExportExcelStatus.QUEUE.getCode());
        assertStatus(HttpStatus.CONFLICT, () -> service.getPDFDownloadUrl(10L, 1L));
        pdf.setStatus(ExportExcelStatus.EXPORT_SUCCESS.getCode());
        pdf.setIsDownLoad(false);
        assertStatus(HttpStatus.CONFLICT, () -> service.getPDFDownloadUrl(10L, 1L));
        pdf.setIsDownLoad(true);
        pdf.setDownLoadUrl("");
        assertStatus(HttpStatus.CONFLICT, () -> service.getPDFDownloadUrl(10L, 1L));
        pdf.setDownLoadUrl("https://oss.example.com/public/ticket.zip");
        pdf.setDownLoadDesc("上传失败");
        assertStatus(HttpStatus.CONFLICT, () -> service.getPDFDownloadUrl(10L, 1L));
    }

    private GeneratePDF completedPDF() {
        GeneratePDF pdf = new GeneratePDF();
        pdf.setUid(1L);
        pdf.setStatus(ExportExcelStatus.EXPORT_SUCCESS.getCode());
        pdf.setIsDownLoad(true);
        pdf.setDownLoadUrl("https://oss.example.com/public/ticket.zip");
        return pdf;
    }

    private void assertStatus(HttpStatus status, Runnable action) {
        ResponseStatusException exception = assertThrows(ResponseStatusException.class, action::run);
        assertEquals(status, exception.getStatusCode());
    }
}
