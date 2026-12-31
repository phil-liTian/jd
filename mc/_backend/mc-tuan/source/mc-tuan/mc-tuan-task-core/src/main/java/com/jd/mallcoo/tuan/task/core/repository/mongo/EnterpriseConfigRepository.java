package com.jd.mallcoo.tuan.task.core.repository.mongo;

import com.jd.mallcoo.tuan.common.enums.BizStatusEnum;
import com.jd.mallcoo.tuan.pojo.mongo.EnterpriseConfig;
import com.jd.mallcoo.tuan.task.core.repository.mongo.base.TuanBaseRepository;
import org.apache.commons.lang3.StringUtils;
import org.springframework.data.domain.Sort;
import org.springframework.data.domain.Sort.Direction;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.util.List;
import java.util.regex.Pattern;

@Repository
public class EnterpriseConfigRepository extends TuanBaseRepository<EnterpriseConfig, Long> {

    public List<EnterpriseConfig> getListPage(long mallID, String name, String status, int pageIndex, int pageSize) {
        Criteria criteria = Criteria.where(MallId).is(mallID).and(Status).ne(BizStatusEnum.DELETED.getCode());

        if (!StringUtils.isEmpty(name)) {
            Pattern pattern = Pattern.compile(Pattern.quote(name), Pattern.CASE_INSENSITIVE);
            criteria.and("Name").regex(pattern);
        }

        if (!StringUtils.isEmpty(status)) {
            criteria.and(Status).is(Integer.parseInt(status));
        } else {
            criteria.and(Status).ne(BizStatusEnum.DELETED.getCode());
        }

        Query query = new Query(criteria);
        query.skip((long) (pageIndex - 1) * pageSize).limit(pageSize);
        query.with(Sort.by(Direction.ASC, ID));
        return getList(query);
    }
}
