package com.jd.mallcoo.custom.core.repository.mongo.hj.energy;

import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.contract.base.Pager;
import com.jd.mallcoo.custom.contract.request.hjEnergy.GetEnergyRankListRequest;
import com.jd.mallcoo.custom.contract.response.hjenergy.GetEnergyRankResponse;
import com.jd.mallcoo.custom.core.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.core.repository.mongo.ISortFunction;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.energy.HJEnergyQuarterlyRanking;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.energy.HJUserEnergy;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.hj_lease.HJLeaseOrder;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;
import org.springframework.util.CollectionUtils;

import java.time.LocalDateTime;
import java.util.List;
import java.util.OptionalInt;
import java.util.stream.IntStream;


@Repository
public class HJEnergyQuarterlyRankRepository extends BaseIDRepository<HJEnergyQuarterlyRanking> {

    public void delete(Integer year,Integer quarter){
        Criteria criteria = Criteria.where("Year").is(year).and("Quarter").is(quarter).and("IsDel").is(false);
        Update update = new Update();
        update.set("IsDel",true);
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());

        mongoTemplate.updateMulti(new Query(criteria), update, HJEnergyQuarterlyRanking.class);
    }


    public Pager<GetEnergyRankResponse> qryEnergyRankListPage(Long mallId, Integer year,Integer quarter, Integer pageIndex, Integer pageSize) {
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallId).and("Year").is(year).and("Quarter").is(quarter).and("OfficeMember").is(true);

        ISortFunction sortFunction = x -> x.with(Sort.by(Sort.Direction.DESC, "TotalEnergyValue")).with(Sort.by(Sort.Direction.ASC, DBConsts.ID));

        return getPage(pageIndex, pageSize, criteria, GetEnergyRankResponse.class, sortFunction, null);
    }


    public long getQuarterlyRankOrOffice(long mallId, long userId, Integer year,Integer quarter, long totalEnergyValue){

        var whereCount = Criteria.where(DBConsts.MAll_ID).is(mallId).and("Year").is(year).and("Quarter").is(quarter)
                .and("TotalEnergyValue").gt(totalEnergyValue);
        long count = count(whereCount);

        var whereEnergy = Criteria.where(DBConsts.MAll_ID).is(mallId).and("Year").is(year).and("Quarter").is(quarter)
                .and("TotalEnergyValue").is(totalEnergyValue);
        ISortFunction sortFunction = x -> x.with(Sort.by(Sort.Direction.ASC, DBConsts.ID));
        List<HJEnergyQuarterlyRanking> userEnergyList = query(new Query(whereEnergy), sortFunction);
        if(!CollectionUtils.isEmpty(userEnergyList)){
            OptionalInt index = IntStream.range(0, userEnergyList.size())
                    .filter(i -> userEnergyList.get(i).getUserId() == userId)
                    .findFirst();
            if(index.isPresent()){
                count += index.getAsInt();
            }
        }

        return count;

    }

}
