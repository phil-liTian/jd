package com.jd.mallcoo.mp.mp.core.repository.mongo.mp;

import com.jd.mallcoo.mp.mp.core.repository.mongo.base.SPMallBaseRepository;
import com.jd.mallcoo.mp.pojo.entity.weixin.WeixinText;
import org.springframework.stereotype.Repository;

/**
 * 微信文本 Repository
 * 对应 .NET: WeixinTextRepo
 */
@Repository
public class WeixinTextRepo extends SPMallBaseRepository<WeixinText, Long> {
    // 基础 CRUD 操作已继承自父类
}
