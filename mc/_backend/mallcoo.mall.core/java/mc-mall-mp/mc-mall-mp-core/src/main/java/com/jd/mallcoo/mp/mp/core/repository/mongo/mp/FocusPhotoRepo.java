package com.jd.mallcoo.mp.mp.core.repository.mongo.mp;

import com.jd.mallcoo.mp.mp.core.repository.mongo.base.SPMallBaseRepository;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.FocusPhotos;
import com.jd.mallcoo.mp.common.enums.Status;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;

/**
 * 轮播图 Repository
 * 对应 .NET: FocusPhotosRepo
 */
@Repository
public class FocusPhotoRepo extends SPMallBaseRepository<FocusPhotos, Long> {

    public void insert(FocusPhotos entity, Long userID, String userName) {
        LocalDateTime now = LocalDateTime.now();
        entity.setCreateTime(now);
        entity.setCreatorID(userID);
        entity.setCreator(userName);
        entity.setUpdateTime(now);
        entity.setUpdatorID(userID);
        entity.setUpdator(userName);
        insert(entity);
    }

    public void update(FocusPhotos entity, Long userID, String userName) {
        LocalDateTime now = LocalDateTime.now();
        entity.setUpdateTime(now);
        entity.setUpdatorID(userID);
        entity.setUpdator(userName);
        update(entity.getId(),entity);
    }

    public void delete(Long id, Long userID, String userName) {
        FocusPhotos entity = findById(id);
        if (entity == null) {
            return;
        }
        LocalDateTime now = LocalDateTime.now();
        entity.setStatus(Status.Deleted.getCode());
        entity.setUpdateTime(now);
        entity.setUpdatorID(userID);
        entity.setUpdator(userName);
        update(entity.getId(),entity);
    }
}
