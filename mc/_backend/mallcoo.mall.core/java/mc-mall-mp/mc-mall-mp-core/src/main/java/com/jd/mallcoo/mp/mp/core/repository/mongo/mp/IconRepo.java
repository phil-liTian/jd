package com.jd.mallcoo.mp.mp.core.repository.mongo.mp;

import com.jd.mallcoo.mp.mp.core.repository.mongo.base.SPMallBaseRepository;
import com.jd.mallcoo.mp.pojo.entity.picks.Icon;
import org.springframework.stereotype.Repository;

/**
 * 图标 Repository (MP 管理后台)
 * 原 C#: IconRepo
 * 继承: MallBase_OPLog_Repository_Mongo<Icon, long>
 * 数据库: SP_Mall (标准版)
 * 
 * 注意：数据库字段名使用 @Field 注解值（PascalCase）
 * MallID, Name, IconURL, Width, Height, Status, CreateTime, CreatorID, Creator, UpdateTime, UpdatorID, Updator
 */
@Repository
public class IconRepo extends SPMallBaseRepository<Icon, Long> {
    // 继承基础 CRUD 方法即可，如有需要可在此添加自定义方法
}
