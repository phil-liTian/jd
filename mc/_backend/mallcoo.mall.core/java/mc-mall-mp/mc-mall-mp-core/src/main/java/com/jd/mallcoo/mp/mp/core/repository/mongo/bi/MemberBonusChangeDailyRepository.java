package com.jd.mallcoo.mp.mp.core.repository.mongo.bi;

import com.jd.mallcoo.mp.pojo.entity.bi.MemberBonusChangeDaily;
import com.jd.mallcoo.mp.mp.core.repository.mongo.base.BIBaseRepository;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.List;

/**
 * MemberBonusChangeDaily浠撳偍
 *
 * @author mallcoo
 */
@Repository
public class MemberBonusChangeDailyRepository extends BIBaseRepository<MemberBonusChangeDaily, String> {

    /**
     * GetListByDate
     *
     * @param mallID    鍟嗗満ID
     * @param startDate 寮?濮嬫棩鏈?
     * @param endDate   缁撴潫鏃ユ湡
     * @return MemberBonusChangeDaily鍒楄〃
     */
    public List<MemberBonusChangeDaily> getListByDate(Long mallID, LocalDateTime startDate, LocalDateTime endDate) {
        Criteria criteria = Criteria.where("MallID").is(mallID)
                .and("AddBonus").ne(null)
                .and("UseBonus").ne(null);

        if (startDate != null && endDate != null) {
            criteria = criteria.and("Date").gte(startDate).lte(endDate);
        } else if (startDate != null) {
            criteria = criteria.and("Date").gte(startDate);
        } else if (endDate != null) {
            criteria = criteria.and("Date").lte(endDate);
        }

        Query query = Query.query(criteria);
        return getList(query);
    }
}