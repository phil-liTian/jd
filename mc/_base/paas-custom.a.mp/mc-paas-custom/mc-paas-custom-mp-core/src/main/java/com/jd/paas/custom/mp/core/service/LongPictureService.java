package com.jd.paas.custom.mp.core.service;

import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.paas.custom.common.Pager;
import com.jd.paas.custom.common.enums.DBConst;
import com.jd.paas.custom.common.utils.ModelConverterUtil;
import com.jd.paas.custom.mp.contract.base.GetByIdAndMallIdRequest;
import com.jd.paas.custom.mp.contract.request.longPicture.LongPicturePageListRequest;
import com.jd.paas.custom.mp.contract.request.longPicture.UpdateLongPictureRequest;
import com.jd.paas.custom.mp.contract.request.longPicture.UpdateLongPictureStatusRequest;
import com.jd.paas.custom.mp.contract.response.longPicture.LongPictureDto;
import com.jd.paas.custom.mp.core.repository.mongo.LongPictureRepository;
import com.jd.paas.custom.pojo.mongo.longPicture.LongPicture;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Service;

import java.time.LocalDateTime;

/**
 * @author liuxiaoqing45
 * @date 2025-03-27
 */
@Service
public class LongPictureService{
    @Autowired
    private LongPictureRepository longPictureRepository;

    /**
     * 分页获取数据
     * @param request
     * @return
     */
    public BizResult<Pager<LongPictureDto>> getLongPicturePageList(LongPicturePageListRequest request) {
        var where = Criteria.where("MallID").is(request.getMallId());
        if (!StringUtils.isEmpty(request.getTitle())) {
            where.and("Title").regex(".*" + request.getTitle() + ".*", "i");
        }
        if (!StringUtils.isEmpty(request.getShopName())) {
            where.and("ShopName").regex(".*" + request.getShopName() + ".*", "i");
        }
        return new BizResult<>(longPictureRepository.getPageList(where, request, DBConst.ID, Sort.Direction.DESC,
                LongPictureDto.class, null)) ;
    }

    /**
     * 获取详情
     * @param request
     * @return
     */
    public  BizResult<LongPictureDto> getLongPicture(GetByIdAndMallIdRequest request) {
        var  longPicture = longPictureRepository.get(request.getId());
        if (longPicture == null || longPicture.isHasDel()) {
            return new BizResult<LongPictureDto>(0, "数据不存在");
        }
        return new BizResult<>(ModelConverterUtil.toVo(longPicture, LongPictureDto.class));
    }

    /**
     * 更新状态
     * @return
     */

    public BizResult updateLongPictureStatus(UpdateLongPictureStatusRequest request){
        if(request.getStatus()!=-1){
            return new BizResult(0, "操作异常");
        }
        var  longPicture = longPictureRepository.get(request.getId());
        if (longPicture == null || longPicture.isHasDel()||longPicture.getMallId()!=request.getMallId()) {
            return new BizResult(0, "数据不存在");
        }
        longPicture=longPictureRepository.deleteByIdAndMallId(longPicture.getMallId(), longPicture.getId());
        if(longPicture==null){
            return new BizResult(0,"处理失败");
        }
        return new BizResult();
    }

    /**
     * 编辑
     * @return
     */
    public BizResult updateLongPicture(UpdateLongPictureRequest request){
        LongPicture newLongPicture=ModelConverterUtil.toVo(request,LongPicture.class);
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        newLongPicture.setUpdater(currentUser.getName());
        newLongPicture.setUpdaterId(currentUser.getId());
        newLongPicture.setUpdateTime(LocalDateTime.now());
        if(request.getId()>0){
            var  longPicture = longPictureRepository.get(request.getId());
            if (longPicture == null || longPicture.isHasDel()||longPicture.getMallId()!=request.getMallId()) {
                return new BizResult(0, "数据不存在");
            }
            longPictureRepository.updateLongPicture(newLongPicture);
        }else{
            newLongPicture.setCreator(currentUser.getName());
            newLongPicture.setCreatorId(currentUser.getId());
            newLongPicture.setCreateTime(LocalDateTime.now());
            newLongPicture.setHasDel(false);
            longPictureRepository.save(newLongPicture);
            if(newLongPicture.getId()<=0){
                return new BizResult(0,"操作异常");
            }
        }
        return new BizResult();
    }
}
