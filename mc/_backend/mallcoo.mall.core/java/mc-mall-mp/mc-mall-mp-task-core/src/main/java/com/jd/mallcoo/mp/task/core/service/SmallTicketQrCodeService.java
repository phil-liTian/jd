package com.jd.mallcoo.mp.task.core.service;

import com.jd.mallcoo.mp.pojo.entity.pqrtcode.SmallTicketQrCode;
import com.jd.mallcoo.mp.task.core.repository.mongo.SmallTicketQrCodeRepository;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

/**
 * 小票二维码主表服
 */
@Service
public class SmallTicketQrCodeService {

    @Autowired
    private SmallTicketQrCodeRepository smallTicketQrCodeRepository;

    /**
     * 通过ID查询
     *
     * @param id 记录ID
     * @return 小票二维码记
     */
    public SmallTicketQrCode getById(Long id) {
        return smallTicketQrCodeRepository.get(id);
    }

}
