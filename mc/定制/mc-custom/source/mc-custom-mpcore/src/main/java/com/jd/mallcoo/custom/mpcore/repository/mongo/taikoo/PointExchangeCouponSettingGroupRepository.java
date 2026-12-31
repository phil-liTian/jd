package com.jd.mallcoo.custom.mpcore.repository.mongo.taikoo;

import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.taikoo.PointExchangeCouponSetting;
import com.jd.mallcoo.custom.pojo.mongo.custom.taikoo.PointExchangeCouponSettingGroup;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Repository;

/**
 * @Author penghaiqing3
 * @Date 2024/12/30 14:43
 * @Desc 太古里 积分兑券配置分组
 */
@Repository
public class PointExchangeCouponSettingGroupRepository extends BaseRepository<PointExchangeCouponSettingGroup> {

    public boolean existGroupCode(long id, String groupCode) {
        Criteria criteria = Criteria.where(DBConsts.ID).ne(id)
                .and("groupCode").is(groupCode);
        return exist(criteria);
    }
}
