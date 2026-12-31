package com.jd.mallcoo.mp.mp.core.repository.mongo.bi;

import com.jd.mallcoo.mp.pojo.entity.bi.CardVoucherTypeCount;
import com.jd.mallcoo.mp.mp.core.repository.mongo.base.BIBaseRepository;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.Arrays;
import java.util.List;

/**
 * CardVoucherTypeCount浠撳偍
 *
 * @author mallcoo
 */
@Repository
public class CardVoucherTypeCountRepository extends BIBaseRepository<CardVoucherTypeCount, String> {

    /**
     * GetListByDate
     *
     * @param mallID    鍟嗗満ID
     * @param startDate 寮?濮嬫棩鏈?
     * @param endDate   缁撴潫鏃ユ湡
     * @return CardVoucherTypeCount鍒楄〃
     */
    public List<CardVoucherTypeCount> getListByDate(Long mallID, LocalDateTime startDate, LocalDateTime endDate) {
        List<Integer> listType = Arrays.asList(1, 2, 3, 4, 5, 7);

        Criteria criteria = Criteria.where("MallID").is(mallID)
                .and("Type").in(listType)
                .and("DateType").is(1)
                .and("RecieveCount").ne(null)
                .and("VerificateCount").ne(null);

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