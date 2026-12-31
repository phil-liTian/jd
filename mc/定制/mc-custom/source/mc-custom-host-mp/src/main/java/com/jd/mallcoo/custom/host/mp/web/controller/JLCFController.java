package com.jd.mallcoo.custom.host.mp.web.controller;

import com.jd.mallcoo.custom.mp.contract.request.jlcf.DeleteShopInfoExtRequest;
import com.jd.mallcoo.custom.mp.contract.request.jlcf.ShopInfoExtPageRequest;
import com.jd.mallcoo.custom.mp.contract.request.jlcf.UpdateShopInfoExtRequest;
import com.jd.mallcoo.custom.mpcore.service.custom.JLCFService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;
import org.springframework.web.multipart.MultipartFile;

/**
 * @author liuxiaoqing45
 * @date 2025-05-06
 */
@RestController
@RequestMapping("JLCF")
public class JLCFController extends BaseController {
    @Autowired
    private JLCFService jlcfService;

    /**
     * 上传店铺信息
     * @param file
     * @param mallId
     * @return
     */
    @PostMapping("/ShopInfoExt/Upload")
    public BizResult shopInfoExtUpload(@RequestParam("file") MultipartFile file,@RequestParam("mallId") long mallId) {
       return jlcfService.shopInfoExtUpload(file,mallId);
    }

    /**
     * 更新新增商户
     * @param request
     * @return
     */
    @PostMapping("/ShopInfoExt/Update")
    public BizResult updateShopInfoExt(@RequestBody  UpdateShopInfoExtRequest request) {
        return jlcfService.updateShopInfoExt(request);
    }

    /**
     * 删除新增商户
     * @param request
     * @return
     */
    @PostMapping("/ShopInfoExt/Delete")
    public BizResult deleteShopInfoExt(@RequestBody DeleteShopInfoExtRequest request) {
        return jlcfService.deleteShopInfoExt(request);
    }

    /**
     * 分页获取信息
     * @param request
     * @return
     */
    @PostMapping("/ShopInfoExt/GetPage")
    public BizResult getShopInfoExtPage(@RequestBody ShopInfoExtPageRequest request){
        return jlcfService.getShopInfoExtPage(request);
    }
}
