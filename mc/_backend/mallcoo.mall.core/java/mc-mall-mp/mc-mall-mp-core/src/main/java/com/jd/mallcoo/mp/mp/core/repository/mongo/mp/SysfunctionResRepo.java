package com.jd.mallcoo.mp.mp.core.repository.mongo.mp;

import com.jd.mallcoo.mp.mp.core.repository.mongo.base.SPMallBaseRepository;
import com.jd.mallcoo.mp.pojo.entity.SysfunctionRes;
import org.springframework.stereotype.Repository;

/**
 * 系统功能资源 Repository (MP 管理后台)
 * 原 C#: SysfunctionResRepo
 * 继承: MallBase_OPLog_Repository_Mongo<SysfunctionRes, long>
 * 数据库: SP_Mall (标准版)
 * 
 * 注意：数据库字段名使用 @Field 注解值（PascalCase）
 * Name, Code, MallID, Type, Status, CreateTime, UpdateTime, CmsType, Url, OptionType, OptionLevel1, OptionLevel2,
 * CategoryID, CategoryName, SubCategoryID, SubCategoryName, RefID, RefName, JsEvent, ResDesc, Usage, PublishState, 
 * Remarks, Miniprogram, CustomizeUrls
 */
@Repository
public class SysfunctionResRepo extends SPMallBaseRepository<SysfunctionRes, Long> {
    // 继承基础 CRUD 方法即可，如有需要可在此添加自定义方法
}
