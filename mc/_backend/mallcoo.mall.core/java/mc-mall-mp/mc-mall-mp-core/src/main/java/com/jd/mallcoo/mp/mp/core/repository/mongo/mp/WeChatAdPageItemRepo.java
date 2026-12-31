package com.jd.mallcoo.mp.mp.core.repository.mongo.mp;

import com.jd.mallcoo.mp.mp.core.repository.mongo.base.BaseETRepo;
import com.jd.mallcoo.mp.mp.core.repository.mongo.base.SPMallBaseRepository;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.WeChatAdPageItem;
import org.springframework.stereotype.Repository;

/**
 * 微信广告页面项 Repository
 * 对应 .NET: WeChatAdPageItemRepo
 */
@Repository
public class WeChatAdPageItemRepo extends BaseETRepo<WeChatAdPageItem, Long> {
    // 基础 CRUD 操作已继承自父类
}
