package com.jd.mallcoo.custom.mpcore.repository.mongo.xtd.bindcar;

import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.xtd.bindcar.XTDBindCar;
import org.apache.commons.lang3.StringUtils;
import org.springframework.data.mongodb.core.FindAndModifyOptions;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 新天地 - 车牌绑定数据访问层
 * @author liuxiaoqing45
 * @date 2024-11-19
 */
@Repository
public class XTDBindCarRepository extends BaseRepository<XTDBindCar> {

    /**
     * 根据车牌号查询绑定信息
     * @param plateNo 车牌号
     * @return 车牌绑定信息
     */
    public XTDBindCar queryByPlateNo(String plateNo) {
        Criteria criteria = Criteria.where("PlateNo").is(plateNo);
        return queryOne(criteria);
    }

    /**
     * 根据用户ID查询绑定信息
     * @param userId 用户ID
     * @return 车牌绑定信息列表
     */
    public List<XTDBindCar> queryByUserId(long userId) {
        Criteria criteria = Criteria.where("UserId").is(userId);
        return query(criteria);
    }

    /**
     * 根据车牌号和用户ID查询绑定信息
     * @param plateNo 车牌号
     * @param userId 用户ID
     * @return 车牌绑定信息
     */
    public XTDBindCar queryByPlateNoAndUserId(long groupId,String plateNo, long userId) {
        Criteria criteria = Criteria.where("PlateNo").is(plateNo)
                .and("UserId").is(userId).and("GroupId").is(groupId);
        return queryOne(criteria);
    }

    /**
     * 根据商场ID和车牌号查询绑定信息
     * @param mallId 商场ID
     * @param plateNo 车牌号
     * @return 车牌绑定信息
     */
    public XTDBindCar queryByMallIdAndPlateNo(long mallId, String plateNo) {
        Criteria criteria = Criteria.where("MallId").is(mallId)
                .and("PlateNo").is(plateNo);
        return queryOne(criteria);
    }

    /**
     * 根据商场ID和用户ID查询绑定信息
     * @param mallId 商场ID
     * @param userId 用户ID
     * @return 车牌绑定信息列表
     */
    public List<XTDBindCar> queryByMallIdAndUserId(long mallId, long userId) {
        Criteria criteria = Criteria.where("MallId").is(mallId)
                .and("UserId").is(userId);
        return query(criteria);
    }


    /**
     * 根据车牌号和用户ID查询绑定信息
     * @param isBind 车牌号
     * @param userId 用户ID
     * @return 车牌绑定信息
     */
    public long queryCountByUserIdAndHasBind(long userId,boolean isBind) {
        Criteria criteria = Criteria.where("IsBind").is(isBind)
                .and("UserId").is(userId);
        return count(criteria);
    }


    /**
     * 根据车牌号和用户ID查询绑定信息
     * @param isBind 车牌号
     * @param userId 用户ID
     * @return 车牌绑定信息
     */
    public List<XTDBindCar> queryByUserIdAndHasBind(long userId,boolean isBind) {
        Criteria criteria = Criteria.where("IsBind").is(isBind)
                .and("UserId").is(userId);
        return query(criteria);
    }

    /**
     * 根据集团ID、车牌输入类型和车牌号查询绑定信息
     * @param groupId 集团ID
     * @param carInputType 车牌输入类型
     * @param plateNo 车牌号
     * @return 车牌绑定信息列表
     */
    public List<XTDBindCar> queryByPlateNoAndGroupId(long groupId, int carInputType, String plateNo) {
        Criteria criteria = Criteria.where("GroupId").is(groupId)
                .and("CarInputType").is(carInputType)
                .and("PlateNo").is(plateNo)
                .and("IsBind").is(true);
        return query(criteria);
    }

    /**
     * 根据集团ID、车牌输入类型和车牌号查询绑定信息
     * @param groupId 集团ID
     * @param carInputType 车牌输入类型
     * @param plateNo 车牌号
     * @return 车牌绑定信息列表
     */
    public List<XTDBindCar> queryByPlateNoAndUserIdAndGroupId(long groupId, int carInputType, String plateNo,long userId) {
        Criteria criteria = Criteria.where("GroupId").is(groupId)
                .and("IsBind").is(true);
        criteria.orOperator(Criteria.where("UserId").is(userId),Criteria.where("PlateNo").is(plateNo).and("CarInputType").is(carInputType));
        return query(criteria);
    }


    /**
     * 根据集团ID、车牌输入类型和车牌号查询绑定信息
     * @param groupId 集团ID
     * @return 车牌绑定信息列表
     */
    public long queryCountByUserIdAndBinTime(long groupId, long userId, LocalDateTime startTime,LocalDateTime endTime) {
        Criteria criteria = Criteria.where("GroupId").is(groupId)
                .and("UserId").is(userId).and("BindTime").gte(startTime).lt(endTime);
        return count(criteria);
    }
    /**
     * 获取该用户在当前集团下绑定的所有车牌
     * @return
     */
    public List<XTDBindCar> getPlateNoByGroupId(long groupId, long userId, String plateNo){
        var where = Criteria.where("GroupId").is(groupId).and("UserId").is(userId)
                .and("IsBind").is(true).and("PlateNo").is(plateNo).and(DBConsts.IS_DEL).is(false);
        return mongoTemplate.find(new Query(where), XTDBindCar.class);
    }

    /**
     * 批量解绑车牌
     * @param plateNo
     * @return
     */
    public void BatchUnBind(List<Long> idList, XTDBindCar plateNo){
        var where = Criteria.where(DBConsts.ID).in(idList).and("IsBind").is(true);
        Update update = new Update();
        update.set("UnBindTime", plateNo.getUnBindTime());
        update.set("UnBindMallId", plateNo.getUnBindMallId());
        update.set("UnBindType", plateNo.getUnBindType());
        update.set("HasBind", plateNo.isHasBind());
        update.set("UnBindOperatorId", plateNo.getUnBindOperatorId());
        update.set("UnBindOperator", plateNo.getUnBindOperator());
        update.set("UnBindRemarks", plateNo.getUnBindRemarks());
        var options = new FindAndModifyOptions();
        options.returnNew(true);
        mongoTemplate.updateMulti(new Query(where), update, XTDBindCar.class);
    }
    /**
     * 批量解绑车牌
     * @param bindCar
     * @return
     */
    public XTDBindCar UnBind(long id, XTDBindCar bindCar){
        var where = Criteria.where(DBConsts.ID).in(id).and("IsBind").is(true);
        Update update = new Update();
        update.set("UnBindTime", bindCar.getUnBindTime());
        update.set("UnBindMallId", bindCar.getUnBindMallId());
        update.set("UnBindType", bindCar.getUnBindType());
        update.set("IsBind", bindCar.isHasBind());
        update.set("UnBindOperatorId", bindCar.getUnBindOperatorId());
        update.set("UnBindOperator", bindCar.getUnBindOperator());
        update.set("UnBindRemarks", bindCar.getUnBindRemarks());
        var options = new FindAndModifyOptions();
        options.returnNew(true);
       return  mongoTemplate.findAndModify(new Query(where), update, XTDBindCar.class);
    }
    /**
     * 更新日志
     * @return
     */
    public XTDBindCar updateLog(long id, String bindLog, String unBindLog){
        var where = Criteria.where(DBConsts.ID).is(id);
        Update update = new Update();
        if(!StringUtils.isEmpty(bindLog)){
            update.set("BindLog", bindLog);
        }
        if(!StringUtils.isEmpty(unBindLog)){
            update.set("UnBindLog", unBindLog);
        }
        var options = new FindAndModifyOptions();
        options.returnNew(true);
        return mongoTemplate.findAndModify(new Query(where), update, XTDBindCar.class);
    }
}