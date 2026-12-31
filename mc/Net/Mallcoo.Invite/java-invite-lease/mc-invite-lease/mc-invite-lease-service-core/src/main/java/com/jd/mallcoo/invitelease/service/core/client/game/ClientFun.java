package com.jd.mallcoo.invitelease.service.core.client.game;

import com.github.lianjiatech.retrofit.spring.boot.core.RetrofitClient;
import com.github.lianjiatech.retrofit.spring.boot.interceptor.Intercept;
import com.jd.mallcoo.invitelease.service.core.client.base.BaseMcAPIResponse;
import com.jd.mallcoo.invitelease.service.core.client.game.dto.AddUserChanceParam;
import com.jd.mallcoo.invitelease.service.core.client.game.dto.UserAddChanceParam;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import retrofit2.http.Body;
import retrofit2.http.POST;

@RetrofitClient(baseUrl = "${fun.service.url:http://fun.service.mallcoo.cn/}")
@Intercept(handler = TraceInterceptor.class)
public interface ClientFun {

    /**
     * 添加抽奖机会，异步接口
     * 抽奖类型:登录0,分享查看1,二维码2,初始规则3,积分兑换4,机会清零5,赠送6,玩抽奖7,接口调用赠送8,用户手动赠送9,签到2.010,1.0送游戏机会11,注册用户12,开通或绑定会员卡13,1.0问卷网14,满赠15
     * @param param
     * @return
     */
    @POST("Lottery/V1/Lottery/SendChance")
    BaseMcAPIResponse SendUserChance(@Body UserAddChanceParam param);

}
