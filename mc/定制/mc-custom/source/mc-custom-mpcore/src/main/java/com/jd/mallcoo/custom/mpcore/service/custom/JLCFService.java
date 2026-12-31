package com.jd.mallcoo.custom.mpcore.service.custom;

import com.alibaba.excel.EasyExcel;
import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.mp.contract.dto.jlcf.ShopInfoExtDto;
import com.jd.mallcoo.custom.mp.contract.request.jlcf.DeleteShopInfoExtRequest;
import com.jd.mallcoo.custom.mp.contract.request.jlcf.ShopInfoExtPageRequest;
import com.jd.mallcoo.custom.mp.contract.request.jlcf.UpdateShopInfoExtRequest;
import com.jd.mallcoo.custom.mpcore.repository.mongo.jlcf.ShopInfoExtRepository;
import com.jd.mallcoo.custom.mpcore.service.AsyncService;
import com.jd.mallcoo.custom.mpcore.service.ServiceBase;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.jlcf.ShopInfoExt;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.multipart.MultipartFile;

import java.io.IOException;
import java.time.LocalDateTime;
import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2025-05-06
 */
@Service
public class JLCFService extends ServiceBase {
    @Autowired
    private ShopInfoExtRepository shopInfoExtRepository;

    @Autowired
    private AsyncService asyncService;

    public BizResult shopInfoExtUpload(MultipartFile file, long mallId) {
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        try {
            // 使用 EasyExcel 读取文件内容
            List<ShopInfoExtDto> dataList = EasyExcel.read(file.getInputStream(), ShopInfoExtDto.class, null).sheet().doReadSync();
            asyncService.asyncDo(() -> {
                for (ShopInfoExtDto data : dataList) {
                    ShopInfoExt shopInfoExt = new ShopInfoExt();
                    shopInfoExt.setShopId(data.getShopId());
                    shopInfoExt.setShopCode(data.getShopCode());
                    shopInfoExt.setShopCode_mc(data.getShopCode_mc());
                    shopInfoExt.setMallId(mallId);
                    shopInfoExt.setCreator(currentUser.getName());
                    shopInfoExt.setCreatorId(currentUser.getId());
                    shopInfoExt.setCreateTime(LocalDateTime.now());
                    shopInfoExt.setUpdater(shopInfoExt.getCreator());
                    shopInfoExt.setUpdaterId(shopInfoExt.getCreatorId());
                    shopInfoExt.setUpdateTime(shopInfoExt.getCreateTime());
                    // 将数据保存到数据库
                    shopInfoExtRepository.findAndUpdate(shopInfoExt);
                }
            });
        } catch (IOException e) {
            e.printStackTrace();
            return new BizResult(0, "文件上传失败：" + e.getMessage());
        }
        return new BizResult(1, "文件上传成功，执行中，请稍后");
    }

    /**
     * 更新新增商户
     *
     * @param request
     * @return
     */
    public BizResult updateShopInfoExt(UpdateShopInfoExtRequest request) {
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        var shopInfoExt = ModelConverterUtil.toVo(request, ShopInfoExt.class);
        shopInfoExt.setMallId(request.getMallID());
        shopInfoExt.setCreator(currentUser.getName());
        shopInfoExt.setCreatorId(currentUser.getId());
        shopInfoExt.setCreateTime(LocalDateTime.now());
        shopInfoExt.setUpdater(shopInfoExt.getCreator());
        shopInfoExt.setUpdaterId(shopInfoExt.getCreatorId());
        shopInfoExt.setUpdateTime(shopInfoExt.getCreateTime());
        var newShopInfoExt = shopInfoExtRepository.findAndUpdate(shopInfoExt);
        if (newShopInfoExt == null) {
            return new BizResult(0, "操作失败");
        }
        return new BizResult(1, "操作成功");
    }

    /**
     * 删除
     * @param deleteShopInfoExtRequest
     * @return
     */
    public BizResult deleteShopInfoExt(DeleteShopInfoExtRequest deleteShopInfoExtRequest) {
       if(!CollectionUtils.isEmpty(deleteShopInfoExtRequest.getIds())){
           CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
           shopInfoExtRepository.delete(deleteShopInfoExtRequest.getIds(),currentUser.getId(),currentUser.getName(),LocalDateTime.now(),deleteShopInfoExtRequest.getMallID());
       }else{
           return new BizResult(0,"参数错误");
       }
       return new BizResult(1,"操作成功");
    }

    /**
     * 分页获取商户信息
     * @param request
     * @return
     */
    public BizResult getShopInfoExtPage(@RequestBody ShopInfoExtPageRequest request){
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID());
        if (StringUtils.isNotEmpty(request.getShopCode())) {
            criteria.and("ShopCode").is(request.getShopCode());
        }
        if (request.getShopId() != null) {
            criteria.and("ShopId").is(request.getShopId());
        }
        var result = shopInfoExtRepository.getPage(request.getPageIndex(), request.getPageSize(),
                criteria, ShopInfoExtDto.class);
        return new BizResult(result);
    }
}
