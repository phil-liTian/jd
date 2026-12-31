package com.jd.mallcoo.custom.core.service.comm;

import com.jd.mallcoo.auto.repository.BaseRepository;
import com.jd.mallcoo.custom.common.utils.DateTimeUtil;
import com.jd.mallcoo.custom.core.service.ServiceBase;
import com.jd.mallcoo.custom.pojo.mongo.base.CustomRequests;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Service;

import java.time.LocalDateTime;

@Service
public class CustomRequestsService extends ServiceBase {
    @Autowired
    private BaseRepository<CustomRequests> CustomRequestsRepository;


    public boolean CustomRequestsInc(String path) {
        asyncService.asyncDo(() -> {
            var now = DateTimeUtil.getLocalDateTimeToStr(LocalDateTime.now(), DateTimeUtil.YEAR_MONTH_DAY_FORMAT);
            String key = String.format("CustomRequest_%s_%s", path, now);
            try {
                if (redisUtils.getLock(key, 1000, 10000L)) {
                    var requestData = CustomRequestsRepository.queryOne(Criteria.where("Path").is(path).and("Day").is(now));
                    var count = 0L;
                    if (requestData == null) {
                        requestData = CustomRequests.CreateEntity(CustomRequests.class);
                        requestData.setDay(now);
                        requestData.setPath(path);
                    } else {
                        count = requestData.getCount();
                        requestData = requestData.CreateEntity();
                    }
                    count += 1;
                    requestData.setCount(count);
                    CustomRequestsRepository.saveEntity(requestData);
                }
            } finally {
                redisUtils.releaseLock(key);
            }
        });
        return true;
    }
}
