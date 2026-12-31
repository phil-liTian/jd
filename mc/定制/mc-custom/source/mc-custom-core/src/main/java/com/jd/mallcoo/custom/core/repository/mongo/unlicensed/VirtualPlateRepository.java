package com.jd.mallcoo.custom.core.repository.mongo.unlicensed;

import com.jd.mallcoo.custom.core.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.pojo.mongo.custom.unlicensed.VirtualPlate;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * 虚拟车牌Repository
 * 
 * @author mallcoo
 */
@Repository
public class VirtualPlateRepository extends BaseIDRepository<VirtualPlate> {

    /**
     * 根据车牌号查询
     * 
     * @param plateNumber 车牌号
     * @return 虚拟车牌
     */
    public VirtualPlate queryByPlateNumber(String plateNumber) {
        Criteria criteria = Criteria.where("PlateNumber").is(plateNumber);
        return queryOne(criteria);
    }

    /**
     * 根据用户ID和状态查询
     * 
     * @param userId 用户ID
     * @param status 状态
     * @return 虚拟车牌列表
     */
    public List<VirtualPlate> queryByUserIdAndStatus(String userId, Integer status) {
        Criteria criteria = Criteria.where("UserID").is(userId);
        if (status != null) {
            criteria.and("Status").is(status);
        }
        return query(criteria);
    }

    /**
     * 根据用户ID查询活跃状态的虚拟车牌
     * 
     * @param userId 用户ID
     * @return 虚拟车牌列表
     */
    public List<VirtualPlate> queryActivePlatesByUserId(String userId) {
        Criteria criteria = Criteria.where("UserID").is(userId)
                .and("Status").is(1);
        return query(criteria);
    }

    /**
     * 根据停车场ID查询
     *
     * @param parkingLotId 停车场ID
     * @return 虚拟车牌列表
     */
    public List<VirtualPlate> queryByParkingLotId(String parkingLotId) {
        Criteria criteria = Criteria.where("ParkingLotID").is(parkingLotId);
        return query(criteria);
    }

    /**
     * 根据状态查询
     *
     * @param status 状态
     * @return 虚拟车牌列表
     */
    public List<VirtualPlate> queryByStatus(Integer status) {
        Criteria criteria = Criteria.where("Status").is(status);
        return query(criteria);
    }
}