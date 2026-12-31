package com.jd.mallcoo.custom.mpcore.repository.mongo.bahq;

import com.jd.mallcoo.contract.Pager;
import com.jd.mallcoo.custom.common.enums.BizStatusEnum;
import com.jd.mallcoo.custom.mp.contract.request.bahq.OwnerVerifyRecordRequest;
import com.jd.mallcoo.custom.mp.contract.response.bahq.OwnerVerifyRecordResponse;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.custom.bahq.OwnerVerifyRecord;
import org.apache.commons.lang3.StringUtils;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.util.ArrayList;
import java.util.List;
import java.util.Optional;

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

    public Pager<OwnerVerifyRecord> pageQueryOwnerVerifyRecord(OwnerVerifyRecordRequest request) {
        // 构建查询条件
        Criteria criteria = Criteria.where("IsDel").ne(true);

        // 添加商场ID条件
        if (request.getMallID() != null && request.getMallID() > 0) {
            criteria.and("MallID").is(request.getMallID());
        }

        // 添加业主姓名条件（模糊查询）
        if (StringUtils.isNotBlank(request.getOwnerName())) {
            criteria.and("OwnerName").regex(".*" + request.getOwnerName() + ".*");
        }

        // 添加小区名称条件（模糊查询）
        if (StringUtils.isNotBlank(request.getCommunityName())) {
            criteria.and("CommunityName").regex(".*" + request.getCommunityName() + ".*");
        }

        // 添加楼栋名称条件（模糊查询）
        if (StringUtils.isNotBlank(request.getBuildingName())) {
            criteria.and("BuildingName").regex(".*" + request.getBuildingName() + ".*");
        }

        // 添加楼层条件
        if (StringUtils.isNotBlank(request.getFloor())) {
            criteria.and("Floor").regex(".*" + request.getFloor() + ".*");
        }

        // 添加室号条件
        if (StringUtils.isNotBlank(request.getRoomNo())) {
            criteria.and("RoomNo").is(request.getRoomNo());
        }

        // 添加审核状态条件
        if (request.getReviewStatus() != null) {
            criteria.and("ReviewStatus").is(request.getReviewStatus());
        }

        // 添加创建时间范围条件
        if (request.getCreateTimeStart() != null && request.getCreateTimeEnd() != null) {
            criteria.and("CreateTime").gte(request.getCreateTimeStart()).lte(request.getCreateTimeEnd());
        }

        // 添加审核时间范围条件
        if (request.getApproveTimeStart() != null && request.getApproveTimeEnd() != null) {
            criteria.and("ReviewTime").gte(request.getApproveTimeStart()).lte(request.getApproveTimeEnd());
        }

        // 仅查询业务含义未删除的数据（删除业主操作会将数据标记为删除，但不删除记录）
        if (request.getQueryType() != null && request.getQueryType() == 1) {
            criteria.and("BizStatus").is(BizStatusEnum.NORMAL.getCode());
        }

        // 添加手机号筛选
        if (StringUtils.isNotBlank(request.getOwnerPhone())) {
            criteria.and("OwnerPhone").regex(".*" + request.getOwnerPhone() + ".*");
        }

        return getPage(
                request.getPageIndex(),
                request.getPageSize(),
                criteria,
                OwnerVerifyRecord.class,
                "CreateTime"
        );
    }

}