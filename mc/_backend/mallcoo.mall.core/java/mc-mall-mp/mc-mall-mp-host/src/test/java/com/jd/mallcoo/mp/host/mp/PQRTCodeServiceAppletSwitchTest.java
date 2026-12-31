package com.jd.mallcoo.mp.host.mp;

import com.jd.mallcoo.mp.host.mp.contract.request.pqrtcode.DataChangeV2Request;
import com.jd.mallcoo.mp.host.mp.service.PQRTCodeService;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mall.DeliveryPointRepository;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mall.SmallTicketQrCodeRepository;
import com.jd.mallcoo.mp.pojo.entity.pqrtcode.SmallTicketQrCode;
import org.junit.jupiter.api.BeforeEach;
import org.junit.jupiter.api.Test;
import org.mockito.ArgumentCaptor;
import org.springframework.test.util.ReflectionTestUtils;

import java.util.Collections;

import static org.junit.jupiter.api.Assertions.*;
import static org.mockito.Mockito.*;

public class PQRTCodeServiceAppletSwitchTest {
    private PQRTCodeService service;
    private SmallTicketQrCodeRepository ticketRepository;

    @BeforeEach
    public void setUp() {
        service = new PQRTCodeService();
        ticketRepository = mock(SmallTicketQrCodeRepository.class);
        ReflectionTestUtils.setField(service, "smallTicketQrCodeRepository", ticketRepository);
        ReflectionTestUtils.setField(service, "deliveryPointRepository", mock(DeliveryPointRepository.class));
    }

    @Test
    public void 第三方小程序清除原有领券配置并保留新链接() {
        DataChangeV2Request request = request();
        DataChangeV2Request.Ticket ticket = request.getTicket();
        ticket.setJumpApplet("-100");
        ticket.setThirdAppID("third-app");
        ticket.setJumpLink("https://example.com/page");
        ticket.setJumpType(2);
        ticket.setThirdPartyID("123");
        ticket.setThirdPartyName("旧券");
        ticket.setThirdPartyTypeID(1);
        ticket.setThirdPartyUrl("https://example.com/old");
        ticket.setCardType(1);
        ticket.setPoints(10);
        ticket.setEpCount(3);
        DataChangeV2Request.JumpContent content = new DataChangeV2Request.JumpContent();
        content.setType(2);
        ticket.setJumpContent(content);

        assertTrue(service.dataChange(request).getSuccess());

        ArgumentCaptor<SmallTicketQrCode> captor = ArgumentCaptor.forClass(SmallTicketQrCode.class);
        verify(ticketRepository).insert(captor.capture());
        SmallTicketQrCode saved = captor.getValue();
        assertEquals("-100", saved.getJumpApplet());
        assertEquals("third-app", saved.getThirdAppID());
        assertEquals("https://example.com/page", saved.getJumpLink());
        assertEquals(Integer.valueOf(0), saved.getJumpType());
        assertEquals("", saved.getThirdPartyID());
        assertEquals("", saved.getThirdPartyName());
        assertEquals(Integer.valueOf(0), saved.getThirdPartyTypeID());
        assertEquals("", saved.getThirdPartyUrl());
        assertEquals(Integer.valueOf(0), saved.getCardType());
        assertEquals(Integer.valueOf(0), saved.getPoints());
        assertEquals(Integer.valueOf(0), saved.getEpCount());
        assertNull(saved.getJumpContent());
    }

    @Test
    public void 项目小程序不保留第三方AppId() {
        DataChangeV2Request request = request();
        request.getTicket().setJumpApplet("project-app");
        request.getTicket().setThirdAppID("old-third-app");
        request.getTicket().setJumpType(6);
        request.getTicket().setJumpLink("https://example.com/project");

        assertTrue(service.dataChange(request).getSuccess());

        ArgumentCaptor<SmallTicketQrCode> captor = ArgumentCaptor.forClass(SmallTicketQrCode.class);
        verify(ticketRepository).insert(captor.capture());
        assertEquals("", captor.getValue().getThirdAppID());
        assertEquals(Integer.valueOf(6), captor.getValue().getJumpType());
        assertEquals("https://example.com/project", captor.getValue().getJumpLink());
    }

    private DataChangeV2Request request() {
        DataChangeV2Request request = new DataChangeV2Request();
        DataChangeV2Request.Ticket ticket = new DataChangeV2Request.Ticket();
        ticket.setMallID(1L);
        ticket.setDpType(2);
        ticket.setMessageType(3);
        request.setTicket(ticket);
        DataChangeV2Request.DeliveryPoint point = new DataChangeV2Request.DeliveryPoint();
        point.setThirdPartyName("投放点");
        point.setStoreCount(1);
        request.setDeliveryPoints(Collections.singletonList(point));
        return request;
    }
}
