package com.jd.mallcoo.service.core.repository.basic;

import com.jd.mallcoo.enums.basic.PlatformType;
import com.jd.mallcoo.enums.basic.StandardType;
import com.jd.mallcoo.pojo.basic.PlatformConfig;
import com.jd.mallcoo.service.core.repository.base.CouponCenterBaseRepository;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * 券模块配置 仓储
 */
@Repository
public class PlatformConfigRepository extends CouponCenterBaseRepository<PlatformConfig, String> {

    /**
     * 获取所有券模块集合对应的配置集合
     *
     * @param platformTypes 券模块类别集合
     * @return
     */
    public List<PlatformConfig> getListByPlatformTypes(List<Integer> platformTypes) {
        Query query = new Query(Criteria.where("PlatformType").in(platformTypes));
        return getList(query);
    }

    /**
     * 获取指定券模块的配置
     *
     * @param platformType 券模块类别
     * @return
     */
    public PlatformConfig getByPlatformType(PlatformType platformType) {
        Query query = new Query(Criteria.where("PlatformType").is(platformType.getCode()));
        return get(query);
    }

    /**
     * 获取指定商场的可用券模板
     *
     * @param mallID
     * @return
     */
    public List<PlatformConfig> getListByMall(long mallID) {
        // 标准渠道 或者 定制渠道但是包含当前商场
        Query query = new Query(new Criteria().orOperator(
                Criteria.where("StandardType").is(StandardType.Standard.getCode()),
                Criteria.where("StandardType").is(StandardType.Custom.getCode()).and("MallIDList").in(mallID)
        ));
        return getList(query);
    }
}
