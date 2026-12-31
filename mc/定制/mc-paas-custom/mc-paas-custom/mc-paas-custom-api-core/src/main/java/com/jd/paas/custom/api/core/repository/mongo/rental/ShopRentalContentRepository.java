package com.jd.paas.custom.api.core.repository.mongo.rental;

import com.jd.paas.custom.api.core.repository.mongo.GrandJoyBaseRepository;
import com.jd.paas.custom.common.Pager;
import com.jd.paas.custom.common.enums.DBConst;
import com.jd.paas.custom.common.utils.DateTimeUtil;
import com.jd.paas.custom.pojo.mongo.rental.ShopRentalContent;
import org.apache.commons.lang3.StringUtils;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Repository;

/**
 * @Author penghaiqing3
 * @Date 2025/3/14 13:55
 * @Desc TODO
 */
@Repository
public class ShopRentalContentRepository extends GrandJoyBaseRepository<ShopRentalContent, Long> {


}
