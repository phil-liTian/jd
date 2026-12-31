package com.jd.mallcoo.mp.mp.core.business.mall;

import com.jd.mallcoo.mp.mp.core.repository.mongo.shared.MallRepository;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.MaintenanceRepo;
import com.jd.mallcoo.mp.pojo.entity.group.Mall;
import com.jd.mallcoo.mp.common.enums.Status;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.List;

/**
 * 商场业务服务
 * 对应C#: Mc.Mall.MP.Business.MallBusiness
 */
@Service
public class MallBusiness {

    @Autowired
    private MallRepository mallRepository;

    @Autowired
    private MaintenanceRepo maintenanceRepo;

    /**
     * 获取商场列表
     * @return 商场列表
     */
    public List<Mall> getMallList() {
        return mallRepository.findByStatus(Status.Normal.getCode());
    }

    /**
     * 根据商场ID集合查询商场列表
     * @param idList 商场ID集合
     * @return 商场列表
     */
    public List<Mall> getMallListByIdList(List<Long> idList) {
        return mallRepository.findByIdListAndMallType(idList, 1);
    }

    /**
     * 删除商场
     * @param mid 商场ID
     * @param updatorId 更新人ID
     * @param updator 更新     * @return 是否成功
     */
    public boolean deleteMall(Long mid, Long updatorId, String updator) {
        mallRepository.deleteMall(mid, updatorId, updator);
        // 删除维保
        maintenanceRepo.deleteByMallId(mid);
        return true;
    }
}
