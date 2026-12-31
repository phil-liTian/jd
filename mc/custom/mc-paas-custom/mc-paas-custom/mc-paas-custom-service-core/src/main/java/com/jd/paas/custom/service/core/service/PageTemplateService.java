package com.jd.paas.custom.service.core.service;

import cn.hutool.core.collection.CollUtil;
import com.jd.paas.custom.common.enums.DBConst;
import com.jd.paas.custom.common.utils.ModelConverterUtil;
import com.jd.paas.custom.pojo.mongo.page.PageModule;
import com.jd.paas.custom.pojo.mongo.page.PageModuleDraft;
import com.jd.paas.custom.pojo.mongo.page.PageTemplateConfig;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.BeanUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Qualifier;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Service;

import java.util.ArrayList;
import java.util.Date;
import java.util.List;

@Service
@Slf4j
public class PageTemplateService {
    @Autowired
    @Qualifier("customV2MongoTemplate")
    private MongoTemplate customV2MongoTemplate;

    /**
     * 批量上线到期模板
     * 查询所有上线时间小于当前时间且状态不为上线、未删除的数据，将状态置为上线
     *
     * @return 处理成功的模板ID集合
     */
    public List<Long> batchOnlineTemplates() {
        // 查询条件：上线时间小于当前时间 且 状态不为上线(2) 且 未删除
        Criteria criteria = Criteria.where("OnlineDate").lt(new Date())
                .and("IsDel").ne(true);

        List<Long> successIds = new ArrayList<>();
        int pageSize = 100;
        int skip = 0;
        boolean hasMore = true;

        while (hasMore) {
            Query query = new Query(criteria).skip(skip).limit(pageSize);
            List<PageTemplateConfig> templates = customV2MongoTemplate.find(query, PageTemplateConfig.class);

            if (CollUtil.isEmpty(templates)) {
                break;
            }

            for (PageTemplateConfig template : templates) {
                try {
                    // 将草稿模块复制到正式模块
                    Query draftQuery = new Query(Criteria
                            .where("ConfigId").is(template.getId())
                            .and("MallID").is(template.getMallid())
                            .and(DBConst.IS_DEL).is(false));
                    List<PageModuleDraft> drafts = customV2MongoTemplate.find(draftQuery, PageModuleDraft.class);
                    if (CollUtil.isEmpty(drafts)) {
                        continue;
                    }

                    // 删除旧的正式模块
                    Query officialQuery = new Query(Criteria.where("ConfigId").is(template.getId()).and("MallID").is(template.getMallid()));
                    Update update = Update.update("IsDel", true);
                    customV2MongoTemplate.updateMulti(officialQuery, update, PageModule.class);
                    // 删除草稿
                    customV2MongoTemplate.updateMulti(officialQuery, update, PageModuleDraft.class);

                    // 创建新的正式模块
                    for (PageModuleDraft draft : drafts) {
                        PageModule official = ModelConverterUtil.toVo(draft, PageModule.class);
                        official.setDel(false);
                        official.setId(0);
                        customV2MongoTemplate.insert(official, "PageModule");
                    }

                    // 更新模板状态为上线
                    template.setStatus(2);
                    customV2MongoTemplate.save(template, "PageTemplateConfig");

                    // 记录成功处理的模板ID
                    successIds.add(template.getId());
                } catch (Exception e) {
                    log.error("批量上线到期模板失败，模板ID：{}", template.getId(), e);
                }
            }

            skip += pageSize;
            if (templates.size() < pageSize) {
                hasMore = false;
            }
        }

        return successIds;
    }
}
