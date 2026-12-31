package com.jd.mallcoo.custom.core.service.custom;


import com.jd.mallcoo.custom.contract.base.Pager;
import com.jd.mallcoo.custom.contract.dto.receipt.ReceiptActivityPageRequest;
import com.jd.mallcoo.custom.contract.dto.receipt.ReceiptActivityResponse;
import com.jd.mallcoo.custom.core.repository.mongo.ISortFunction;
import com.jd.mallcoo.custom.core.repository.mongo.receipt.ReceiptActivityRepository;
import com.jd.mallcoo.custom.core.service.ServiceBase;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Service;

import java.time.LocalDateTime;

@Service
public class ReceiptService extends ServiceBase {

    @Autowired
    private ReceiptActivityRepository receiptRepository;

    public Pager<ReceiptActivityResponse> pageReceiptActivity(ReceiptActivityPageRequest request) {
        // 处理分页参数：如果不传或者数量大于200，最终只返回200条数据
        int pageIndex = request.getPageIndex();
        int pageSize = request.getPageSize();
        // 如果pageIndex不传或小于等于0，默认为第1页
        if (pageIndex <= 0) {
            pageIndex = 1;
        }
        // 如果pageSize不传、小于等于0或大于200，设置为200
        if (pageSize <= 0 || pageSize > 200) {
            pageSize = 200;
        }
        Criteria criteria = Criteria.where("MallID").is(request.getMallID());
        // 活动名称模糊查询
        if (StringUtils.isNotBlank(request.getActivityName())) {
            criteria.and("activityName").regex(request.getActivityName(), "i");
        }
            criteria.and("status").is(1);
            criteria.and("effectiveStartTime").lte(LocalDateTime.now());
            criteria.and("effectiveEndTime").gte(LocalDateTime.now());
        ISortFunction sortFunction = x -> x.with(Sort.by(Sort.Direction.DESC, DBConsts.ID));
        return receiptRepository.getPage(pageIndex, pageSize, criteria, ReceiptActivityResponse.class, sortFunction, null);
    }
}
