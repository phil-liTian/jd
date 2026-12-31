package com.jd.mallcoo.crm.mp.service.oplog;

import cn.hutool.core.collection.CollUtil;
import com.jd.mallcoo.crm.mp.service.OpLogService;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.stereotype.Component;

import java.util.List;

/**
 * @author yuanchengman
 * @date 2022-09-14
 */
@Component
public class OpLogContext {
    @Value("${cloud.deploy:false}")
    private boolean cloud;

    @Autowired
    private List<OpLogService> opLogServices;

    public OpLogService getInstance() {
        if (CollUtil.isEmpty(opLogServices)) {
            return null;
        }

        for (OpLogService service : opLogServices) {
            if (service.isCloudDeploy() == cloud) {
                return service;
            }
        }

        return null;
    }
}
