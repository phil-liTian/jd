package com.jd.mallcoo.custom.core.repository.mongo.advertise;

import com.jd.mallcoo.contract.Pager;
import com.jd.mallcoo.custom.contract.request.advertise.DataBoardQueryRequest;
import com.jd.mallcoo.custom.core.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.advertise.AdvertiseSharingRecord;
import org.apache.commons.lang3.StringUtils;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.time.LocalDate;
import java.time.LocalDateTime;
import java.time.LocalTime;
import java.util.ArrayList;
import java.util.List;
import java.util.Optional;

/**
 * @Description 广告收益数据看板数据库操作
 * @Author qianbingshun.1
 * @Date 2026/1/5 17:23
 **/
@Repository
public class AdvertiseSharingRecordRepository extends BaseRepository<AdvertiseSharingRecord> {

    public void removeBySharingDate(LocalDate sharingDate) {
        // 获取指定日期的开始时间（00:00:00）和结束时间（23:59:59.999999999）
        LocalDateTime startOfDay = sharingDate.atStartOfDay();
        LocalDateTime endOfDay = sharingDate.atTime(LocalTime.MAX);
        
        // 使用日期范围查询替代精确匹配
        Criteria criteria = Criteria.where("SharingDate")
                .gte(startOfDay)
                .lte(endOfDay)
                .and("IsDel").ne(true);
        
        List<AdvertiseSharingRecord> existData = query(criteria);
        Optional.ofNullable(existData).orElse(new ArrayList<>()).forEach(x -> delById(x.getId()));
    }

    public void batchSave(List<AdvertiseSharingRecord> addList) {
        Optional.ofNullable(addList).orElse(new ArrayList<>()).forEach(this::saveEntity);
    }

}
