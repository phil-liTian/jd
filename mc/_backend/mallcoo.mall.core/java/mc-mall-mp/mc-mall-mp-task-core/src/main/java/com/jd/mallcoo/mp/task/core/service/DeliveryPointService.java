package com.jd.mallcoo.mp.task.core.service;


import com.jd.mallcoo.mp.pojo.entity.pqrtcode.DeliveryPoint;
import com.jd.mallcoo.mp.task.core.repository.mongo.DeliveryPointRepository;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

/**
 * 投放点服
 */
@Service
public class DeliveryPointService {

    @Autowired
    private DeliveryPointRepository deliveryPointRepository;

    /**
     * 根据ID查询
     *
     * @param id 记录ID
     * @return 投放点记
     */
    public DeliveryPoint getById(Long id) {
        return deliveryPointRepository.get(id);
    }

}
