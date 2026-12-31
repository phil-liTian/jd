package com.jd.mallcoo.custom.mpcore.repository.mongo.advertise;

import com.jd.mallcoo.contract.Pager;
import com.jd.mallcoo.custom.contract.request.advertise.DataBoardQueryRequest;
import com.jd.mallcoo.custom.contract.response.advertise.DataBoardResponse;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.ISortFunction;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.advertise.AdvertiseSharingRecord;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;
import org.apache.commons.lang3.StringUtils;

import java.time.LocalDate;
import java.util.List;
import java.util.Objects;

/**
 * @Description 广告收益数据看板数据库操作
 * @Author qianbingshun.1
 * @Date 2026/1/5 17:23
 **/
@Repository
public class AdvertiseSharingRecordRepository extends BaseRepository<AdvertiseSharingRecord> {

    /**
     * 根据查询条件分页查询广告收益数据
     *
     * @param request 查询请求参数
     * @return 分页结果
     */
    public Pager<AdvertiseSharingRecord> queryDataBoardByPage(DataBoardQueryRequest request) {
        Criteria criteria = new Criteria();
        criteria.and("IsDel").ne(true);

        // 项目层过滤掉无效数据
        if (Boolean.TRUE.equals(request.getProjectView())) {
            criteria.and("ValidFlag").is(true);
        }

        // 添加日期范围条件
        if (request.getStartDate() != null && request.getEndDate() != null) {
            criteria.and("SharingDate").gte(request.getStartDate()).lte(request.getEndDate());
        }

        // 添加项目ID条件
        if (request.getMallId() != null && request.getMallId() > 0) {
            criteria.and("MallId").is(request.getMallId());
        }

        // 添加小程序名称条件
        if (StringUtils.isNotBlank(request.getMiniProgramName())) {
            criteria.and("MiniProgramName").is(request.getMiniProgramName());
        }

        // 添加小程序APPID条件
        if (StringUtils.isNotBlank(request.getMiniProgramAppId())) {
            criteria.and("MiniProgramAppId").is(request.getMiniProgramAppId());
        }

        // 添加广告类型条件
        if (StringUtils.isNotBlank(request.getAdvertiseType())) {
            criteria.and("Type").is(request.getAdvertiseType());
        }

        // 添加广告Code条件
        if (StringUtils.isNotBlank(request.getAdvertiseCode())) {
            criteria.and("AdvertiseCode").is(request.getAdvertiseCode());
        }


        Query query = new Query(criteria);
        long totalCount = mongoTemplate.count(query, getClassT());
        if (request.getPageIndex() > 0) {
            query.skip((long) (request.getPageIndex() - 1) * request.getPageSize());
            query.limit(request.getPageSize());
        }
        query.with(Sort.by(Sort.Direction.DESC, "SharingDate", DBConsts.ID));
        var list = mongoTemplate.find(query, getClassT());
        return new Pager<>(request.getPageIndex(), request.getPageSize(), totalCount, list);
    }

    /**
     * 根据查询条件查询所有广告收益数据（不分页）
     *
     * @param request 查询请求参数
     * @return 数据列表
     */
    public List<AdvertiseSharingRecord> queryDataBoardData(DataBoardQueryRequest request) {
        Criteria criteria = new Criteria();
        criteria.and("IsDel").ne(true);

        // 项目层过滤掉无效数据
        if (Boolean.TRUE.equals(request.getProjectView())) {
            criteria.and("ValidFlag").is(true);
        }

        // 添加日期范围条件
        if (request.getStartDate() != null && request.getEndDate() != null) {
            criteria.and("SharingDate").gte(request.getStartDate()).lte(request.getEndDate());
        }

        // 添加项目ID条件
        if (request.getMallId() != null && request.getMallId() > 0) {
            criteria.and("MallId").is(request.getMallId());
        }

        // 添加小程序名称条件
        if (StringUtils.isNotBlank(request.getMiniProgramName())) {
            criteria.and("MiniProgramName").is(request.getMiniProgramName());
        }

        // 添加小程序APPID条件
        if (StringUtils.isNotBlank(request.getMiniProgramAppId())) {
            criteria.and("MiniProgramAppId").is(request.getMiniProgramAppId());
        }

        // 添加广告类型条件
        if (StringUtils.isNotBlank(request.getAdvertiseType())) {
            criteria.and("Type").is(request.getAdvertiseType());
        }

        // 添加广告Code条件
        if (StringUtils.isNotBlank(request.getAdvertiseCode())) {
            criteria.and("AdvertiseCode").is(request.getAdvertiseCode());
        }

        Query query = new Query(criteria);
        query.with(Sort.by(Sort.Direction.DESC, "SharingDate", DBConsts.ID));
        return mongoTemplate.find(query, getClassT());
    }

}
