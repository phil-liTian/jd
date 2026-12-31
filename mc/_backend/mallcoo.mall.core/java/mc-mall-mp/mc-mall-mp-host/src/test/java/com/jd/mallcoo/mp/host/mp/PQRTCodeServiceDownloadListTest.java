package com.jd.mallcoo.mp.host.mp;

import com.jd.mallcoo.mp.common.Pager;
import com.jd.mallcoo.mp.host.mp.contract.request.pqrtcode.v2.DownLoadListViewV2Request;
import com.jd.mallcoo.mp.host.mp.service.PQRTCodeService;
import com.jd.mallcoo.mp.mp.contract.response.pqrtcode.v2.DeliveryPointDTOV2;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mall.DeliveryPointRepository;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mall.GenerateQRCodeRepository;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mall.SmallTicketQrCodeInfoRepository;
import com.jd.mallcoo.mp.pojo.entity.pqrtcode.DeliveryPoint;
import com.jd.mallcoo.mp.pojo.entity.pqrttask.GenerateQRCode;
import org.junit.Before;
import org.junit.Test;
import org.springframework.test.util.ReflectionTestUtils;

import java.util.Arrays;
import java.util.Collections;
import java.util.List;

import static org.junit.Assert.*;
import static org.mockito.Mockito.*;

public class PQRTCodeServiceDownloadListTest {
    private PQRTCodeService service;
    private DeliveryPointRepository deliveryPointRepository;
    private GenerateQRCodeRepository generateQRCodeRepository;
    private SmallTicketQrCodeInfoRepository infoRepository;

    @Before
    public void setUp() {
        service = new PQRTCodeService();
        deliveryPointRepository = mock(DeliveryPointRepository.class);
        generateQRCodeRepository = mock(GenerateQRCodeRepository.class);
        infoRepository = mock(SmallTicketQrCodeInfoRepository.class);
        ReflectionTestUtils.setField(service, "deliveryPointRepository", deliveryPointRepository);
        ReflectionTestUtils.setField(service, "generateQRCodeRepository", generateQRCodeRepository);
        ReflectionTestUtils.setField(service, "smallTicketQrCodeInfoRepository", infoRepository);
    }

    @Test
    public void 按投放点关联最新任务并保留数量() {
        DeliveryPoint first = point(10L);
        DeliveryPoint second = point(20L);
        DeliveryPoint third = point(30L);
        when(deliveryPointRepository.getPageList(1L, 1, 10))
                .thenReturn(new Pager<>(1, 10, 3, Arrays.asList(first, second, third)));
        // 仓储按 ID 倒序返回；同一投放点仅使用第一条任务。
        when(generateQRCodeRepository.getByTicketID(1L)).thenReturn(Arrays.asList(
                task(102L, 10L, 2), task(101L, 10L, 1), task(103L, 20L, 1), task(104L, 40L, 1)));
        when(infoRepository.getByDPIDAIsGeneTrue(10L)).thenReturn(new long[]{5, 2});
        when(infoRepository.getByDPIDAIsGeneTrue(20L)).thenReturn(new long[]{0, 0});
        when(infoRepository.getByDPIDAIsGeneTrue(30L)).thenReturn(new long[]{8, 3});

        List<DeliveryPointDTOV2> result = service.downLoadListView(request()).getData();

        assertEquals(Long.valueOf(5), result.get(0).getGenerateCount());
        assertEquals(Long.valueOf(2), result.get(0).getDownloadCount());
        assertEquals(Long.valueOf(102), result.get(0).getGenerateTask().getId());
        assertEquals(Integer.valueOf(2), result.get(0).getGenerateTask().getStatus());
        assertEquals("导出中", result.get(0).getGenerateTask().getStatusDesc());
        assertEquals(Long.valueOf(20), result.get(1).getGenerateTask().getDeliveryPointId());
        assertNull(result.get(2).getGenerateTask());
    }

    @Test
    public void 空页不查询生成任务() {
        when(deliveryPointRepository.getPageList(1L, 1, 10))
                .thenReturn(new Pager<>(1, 10, 0, Collections.emptyList()));

        assertTrue(service.downLoadListView(request()).getData().isEmpty());
        verifyNoInteractions(generateQRCodeRepository, infoRepository);
    }

    private DownLoadListViewV2Request request() {
        DownLoadListViewV2Request request = new DownLoadListViewV2Request();
        request.setTicketId(1L);
        return request;
    }

    private DeliveryPoint point(Long id) {
        DeliveryPoint point = new DeliveryPoint();
        point.setId(id);
        return point;
    }

    private GenerateQRCode task(Long id, Long pointId, int status) {
        GenerateQRCode task = new GenerateQRCode();
        task.setId(id);
        task.setDeliveryPointID(pointId);
        task.setStatus(status);
        return task;
    }
}
