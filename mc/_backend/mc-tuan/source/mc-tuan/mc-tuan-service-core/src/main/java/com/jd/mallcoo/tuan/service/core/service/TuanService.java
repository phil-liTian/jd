package com.jd.mallcoo.tuan.service.core.service;

import com.jd.mallcoo.tuan.service.core.repository.mongo.TuanRepository;
import com.jd.mallcoo.tuan.common.enums.CodeEnum;
import com.jd.mallcoo.tuan.common.utils.ResponseModel;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

@Service
public class TuanService {

    private final static Logger log = LoggerFactory.getLogger(TuanService.class);

    @Autowired
    private TuanRepository tuanRepository;

    public ResponseModel<Void> increTuanSaled(Long tuanId, Integer saled) {
        try {
            tuanRepository.increSaled(tuanId, saled);
            return new ResponseModel<>(CodeEnum.SUCCESS);
        } catch (Exception ex) {
            log.error("increTuanSaled error", ex);
            return new ResponseModel<>(CodeEnum.FAIL);
        }
    }
}
