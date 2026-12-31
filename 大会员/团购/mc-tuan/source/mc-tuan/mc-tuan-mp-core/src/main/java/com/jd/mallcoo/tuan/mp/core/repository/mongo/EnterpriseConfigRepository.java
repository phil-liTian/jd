package com.jd.mallcoo.tuan.mp.core.repository.mongo;

import com.jd.mallcoo.tuan.common.enums.BizStatusEnum;
import com.jd.mallcoo.tuan.common.enums.GoodsJoinType;
import com.jd.mallcoo.tuan.common.enums.PeriodType;
import com.jd.mallcoo.tuan.mp.core.repository.mongo.base.TuanBaseRepository;
import com.jd.mallcoo.tuan.pojo.mongo.EnterpriseConfig;
import org.apache.commons.lang3.StringUtils;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.data.util.Pair;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;
import java.util.regex.Pattern;

@Repository
public class EnterpriseConfigRepository extends TuanBaseRepository<EnterpriseConfig, Long> {

    public Pair<List<EnterpriseConfig>, Long> getListPage(long mallID, String name, String status, int pageIndex, int pageSize) {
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
        long count = count(query);
        List<EnterpriseConfig> list = new ArrayList<>();
        if (count > 0) {
            query.skip((long) (pageIndex - 1) * pageSize).limit(pageSize);
            query.with(Sort.by(Sort.Direction.DESC, ID));
            list = getList(query);
        }
        return Pair.of(list, count);
    }

    /**
     * 改变营销活动状态
     */
    public boolean changeStatus(Long id, String updator, long userId, Integer status) {
        Query query = new Query(Criteria.where(ID).is(id));

        Update update = new Update()
                .set(Status, status)
                .set(UpdatorID, userId)
                .set(Updator, updator)
                .set(UpdateTime, LocalDateTime.now());

        return findOneAndUpdate(query, update) != null;
    }

    /**
     * 更改企微配置版本号
     */
    public void updateConfigVersion(Long id) {
        Query query = new Query(Criteria.where(ID).is(id));

        Update update = new Update().inc("Version", 1);

        findOneAndUpdate(query, update);
    }

    /**
     * 判断是否存在全部团购长期有效得企微配置
     */
    public boolean isExistAllTuanLongTerm(EnterpriseConfig config) {
        Criteria criteria = Criteria.where(MallId).is(config.getMallId())
                .and("Status").ne(BizStatusEnum.DELETED.getCode())
                .and("Type").is(GoodsJoinType.AllJoined.getDesc())
                .and("PeriodType").is(PeriodType.LongTerm.getCode());

        if (config.getId() > 0) {
            criteria.and(ID).ne(config.getId());
        }
        return exist(Query.query(criteria));
    }

    /**
     * 判断全部团购是否存在重合(日期段重合，或者长期有效)
     */
    public boolean isExistAllTuanSame(EnterpriseConfig config) {
        Criteria criteria = Criteria.where(MallId).is(config.getMallId())
                .and(Status).ne(BizStatusEnum.DELETED.getCode())
                .and("Type").is(GoodsJoinType.AllJoined.getCode());

        // 如果是固定期限,判断时间重叠
        if (config.getPeriodType() == PeriodType.LimitedValidity.getCode()) {
            // 添加时间重叠判断条件
            criteria.andOperator(
                    // 必须是固定期限类型
                    Criteria.where("PeriodType").is(PeriodType.LimitedValidity.getCode()),
                    // 时间重叠的三种情况
                    new Criteria().orOperator(
                            // 情况1: 配置结束时间在现有区间内
                            Criteria.where("ShowBeginTime").lt(config.getShowEndTime())
                                    .and("ShowEndTime").gt(config.getShowEndTime()),
                            // 情况2: 配置时间段完全包含现有区间
                            Criteria.where("ShowBeginTime").lte(config.getShowBeginTime())
                                    .and("ShowEndTime").gt(config.getShowEndTime()),
                            // 情况3: 配置开始时间在现有区间内
                            Criteria.where("ShowBeginTime").lte(config.getShowBeginTime())
                                    .and("ShowEndTime").gt(config.getShowBeginTime())
                    )
            );
        }
        //长期有效,//一：判断是否存在全部团购长期有效得企微配置
    /*else {
        criteria.and("PeriodType").is(PeriodType.LONG_TERM);
    }*/

        // 排除当前配置
        if (config.getId() > 0) {
            criteria.and(ID).ne(config.getId());
        }
        return exist(Query.query(criteria));
    }
}
