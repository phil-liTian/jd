package com.jd.mallcoo.mp.user.auth.web.controllers;

import com.jd.mallcoo.mall.service.MallShopService;
import com.jd.mallcoo.mp.user.contract.dto.PlatformDTO;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.validation.annotation.Validated;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RequestMethod;
import org.springframework.web.bind.annotation.RequestParam;
import org.springframework.web.bind.annotation.RestController;

/**
 * @Author: JIANGTAIZHOU
 * @Date: 2020/8/24 14:53
 */
@RestController
@RequestMapping("/platform")
@Validated
public class PlatformController {

    @Autowired
    private MallShopService mallShopService;

    /**
     * @return
     */
    @RequestMapping(value = "/getInfo", method = {RequestMethod.GET, RequestMethod.POST})
    public PlatformDTO getInfo(@RequestParam("shopId") Long shopId,
                               @RequestParam("mallId") Long mallId,
                               @RequestParam("mgroupId") Long mGroupId) {
        return mallShopService.getPlatform(shopId, mallId, mGroupId);
    }
}
