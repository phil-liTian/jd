package com.jd.mallcoo.mp.task.core.service;


import com.jd.mallcoo.mp.pojo.entity.pqrtcode.SmallTicketQrCodeInfo;
import com.jd.mallcoo.mp.task.core.repository.mongo.SmallTicketQrCodeInfoRepository;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 小票二维码信息服
 */
@Service
public class SmallTicketQrCodeInfoService {

    @Autowired
    private SmallTicketQrCodeInfoRepository smallTicketQrCodeInfoRepository;

    /**
     * 生成16位ID（不含横线）
     *
     * @return 16位ID字符
     */
    private String generateId() {
        String id = java.util.UUID.randomUUID().toString().replace("-", "").substring(0, 16);
        while (id.contains("-")) {
            id = java.util.UUID.randomUUID().toString().replace("-", "").substring(0, 16);
        }
        return id;
    }

    /**
     * 新增
     *
     * @param entity 实体对象
     */
    public void add(SmallTicketQrCodeInfo entity) {
        entity.setId(generateId());
        smallTicketQrCodeInfoRepository.insert(entity);
    }

    /**
     * 根据投放ID查询数量
     *
     * @param pointId 投放ID
     * @return 记录
     */
    public long getCountByPointId(Long pointId) {
        return smallTicketQrCodeInfoRepository.getByPointId(pointId);
    }

    /**
     * 根据投放ID和时间查询是否有记录
     *
     * @param pointId 投放ID
     * @param time    时间
     * @return 是否存在记录
     */
    public boolean hasCreateTimeByPointId(Long pointId, LocalDateTime time) {
        return smallTicketQrCodeInfoRepository.getCreateTimeByPointId(pointId, time);
    }

}
