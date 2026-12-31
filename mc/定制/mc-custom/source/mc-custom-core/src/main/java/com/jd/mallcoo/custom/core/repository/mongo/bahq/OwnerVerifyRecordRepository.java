package com.jd.mallcoo.custom.core.repository.mongo.bahq;

import com.jd.mallcoo.custom.core.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.core.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.custom.bahq.OwnerVerifyRecord;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * @Description 宝安华强业主认证记录数据库操作
 * @Author qianbingshun.1
 * @Date 2025/10/17 17:20
 **/
@Repository
public class OwnerVerifyRecordRepository extends BaseRepository<OwnerVerifyRecord> {

    /**
     * 根据用户ID查询认证记录
     * @param ownerUid 用户ID
     * @return 认证记录列表
     */
    public List<OwnerVerifyRecord> findByOwnerUid(long mallId, String ownerUid) {
        Criteria criteria = Criteria.where("OwnerUid").is(ownerUid);
        criteria.and("MallID").is(mallId);
        criteria.and("IsDel").is(false);
        Query query = new Query(criteria);
        return mongoTemplate.find(query, OwnerVerifyRecord.class);
    }

    /**
     * 根据地址信息查询认证记录
     * @param communityCode 小区编码
     * @param buildingCode 楼栋编码
     * @param floor 楼层
     * @param roomNo 室号
     * @return 认证记录列表
     */
    public List<OwnerVerifyRecord> findByAddress(long mallId, String communityCode, String buildingCode, String floor, String roomNo) {
        Criteria criteria = Criteria.where("CommunityCode").is(communityCode)
                .and("BuildingCode").is(buildingCode)
                .and("Floor").is(floor)
                .and("RoomNo").is(roomNo)
                .and("MallID").is(mallId)
                .and("IsDel").is(false);
        Query query = new Query(criteria);
        return mongoTemplate.find(query, OwnerVerifyRecord.class);
    }

    /**
     * 查询用户审核中的认证记录
     * @param ownerUid 用户ID
     * @return 认证记录列表
     */
    public List<OwnerVerifyRecord> findPendingByOwnerUid(long mallId, String ownerUid) {
        Criteria criteria = Criteria.where("OwnerUid").is(ownerUid)
                .and("MallID").is(mallId)
                .and("ReviewStatus").is(0)
                .and("IsDel").is(false);
        Query query = new Query(criteria);
        return mongoTemplate.find(query, OwnerVerifyRecord.class);
    }

    /**
     * 查询用户已认证成功的记录
     * @param ownerUid 用户ID
     * @return 认证记录列表
     */
    public List<OwnerVerifyRecord> findApprovedByOwnerUid(long mallId, String ownerUid) {
        Criteria criteria = Criteria.where("OwnerUid").is(ownerUid)
                .and("MallID").is(mallId)
                .and("ReviewStatus").is(2)
                .and("IsDel").is(false);
        Query query = new Query(criteria);
        return mongoTemplate.find(query, OwnerVerifyRecord.class);
    }

    /**
     * 查询地址已认证成功的记录
     * @param communityCode 小区编码
     * @param buildingCode 楼栋编码
     * @param floor 楼层
     * @param roomNo 室号
     * @return 认证记录列表
     */
    public List<OwnerVerifyRecord> findApprovedByAddress(long mallId, String communityCode, String buildingCode, String floor, String roomNo) {
        Criteria criteria = Criteria.where("CommunityCode").is(communityCode)
                .and("BuildingCode").is(buildingCode)
                .and("Floor").is(floor)
                .and("RoomNo").is(roomNo)
                .and("MallID").is(mallId)
                .and("ReviewStatus").is(2)
                .and("IsDel").is(false);
        Query query = new Query(criteria);
        return mongoTemplate.find(query, OwnerVerifyRecord.class);
    }

    /**
     * 查询地址审核中的认证记录
     * @param communityCode 小区编码
     * @param buildingCode 楼栋编码
     * @param floor 楼层
     * @param roomNo 室号
     * @return 认证记录列表
     */
    public List<OwnerVerifyRecord> findPendingByAddress(long mallId, String communityCode, String buildingCode, String floor, String roomNo) {
        Criteria criteria = Criteria.where("CommunityCode").is(communityCode)
                .and("BuildingCode").is(buildingCode)
                .and("Floor").is(floor)
                .and("RoomNo").is(roomNo)
                .and("MallID").is(mallId)
                .and("ReviewStatus").is(0)
                .and("IsDel").is(false);
        Query query = new Query(criteria);
        return mongoTemplate.find(query, OwnerVerifyRecord.class);
    }
}