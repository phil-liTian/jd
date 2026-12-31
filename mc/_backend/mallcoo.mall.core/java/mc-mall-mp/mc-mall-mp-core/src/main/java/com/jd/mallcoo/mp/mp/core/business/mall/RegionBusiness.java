package com.jd.mallcoo.mp.mp.core.business.mall;

import com.jd.mallcoo.mp.mp.core.repository.mongo.mall.RegionRepository;
import com.jd.mallcoo.mp.pojo.entity.Region;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

/**
 * 区域业务服务
 * 对应C#: Mc.Mall.MP.Business.RegionBusiness
 */
@Service
public class RegionBusiness {

    @Autowired
    private RegionRepository regionRepository;

}
