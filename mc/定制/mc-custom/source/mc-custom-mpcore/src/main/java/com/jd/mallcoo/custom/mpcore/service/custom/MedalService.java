package com.jd.mallcoo.custom.mpcore.service.custom;

import com.jd.mallcoo.custom.mpcore.client.medal.MedalClient;
import com.jd.mallcoo.custom.mpcore.client.medal.dto.MedalDTO;
import com.jd.mallcoo.custom.mpcore.client.medal.dto.MedalPager;
import com.jd.mallcoo.custom.mpcore.client.medal.dto.MedalRequest;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

/**
 * @author liuxiaoqing45
 * @date 2023-07-04
 */
@Service
public class MedalService {

    @Autowired
     private MedalClient medalClient;

    /**
     *根据条件分页获取商场下的勋章列表
     * @param request
     * @return
     */
    public ResultVO<MedalPager<MedalDTO>> getMedalList(MedalRequest request) {
        return medalClient.getMedalList(request);
    }
}
