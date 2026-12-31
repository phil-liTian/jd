package com.jd.paas.custom.mp.core.repository.mongo.page;

import com.jd.paas.custom.common.utils.ModelConverterUtil;
import com.jd.paas.custom.mp.contract.response.page.PageListResponse;
import com.jd.paas.custom.mp.core.repository.mongo.GrandJoyBaseRepository;
import com.jd.paas.custom.pojo.mongo.page.PageTemplate;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.List;

@Repository
public class PageTemplateRepository extends GrandJoyBaseRepository<PageTemplate,Long> {

    public List<PageListResponse> getByPageListMallId(Criteria where, Class<PageListResponse> pageListResponseClass) {
        List<PageTemplate> list = getList(new Query(where));
        return ModelConverterUtil.toVos(list,PageListResponse.class);
    }
}
