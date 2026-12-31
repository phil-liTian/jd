package com.jd.paas.custom.service.core.client.coupon.dto;

import java.util.List;

public class GetMyCouponListBaseParam {
    /**
     * 项目ID【必填】
     */
    public long MallID;

    /**
     * 用户ID【必填】
     */
    public long UserID;

    /**
     * 查询类别【选填】 1：可用券（与券包"可用券"列表一致）， 2：当前有效券（此时此刻该用户可以使用的券）， 3：历史券（不可用的券，已过期、已使用、已作废、已删除等），
     * 注：若此类别有值，则所有选填的查询条件，全部基于此类别下做查询
     */
    public int SearchType;

    /**
     * 券模板ID集合【选填，不传默认查所有类别】
     */
    public List<Long> CVRIDList;

    /**
     * 券类别集合【选填，不传默认查所有类别】
     * 无意义的，防止某些序列化工具在序列化时报错|0
     * 代金券|1
     * 折扣券|2
     * 兑换券|3
     * 优惠券|4
     * 停车券|5
     * 团购券|6
     * 入场券|7
     */
    public List<Integer> CouponTypeList;

    /**
     * 券过期开始时间【选填】
     */
    public String OverdueTimeBegin;

    /**
     * 券过期结束时间【选填】
     */
    public String OverdueTimeEnd;

    /**
     * 券使用状态【选填】
     *无意义的，防止某些序列化工具在序列化时报错|0
     *已使用|1
     *已过期|2
     *未使用|3
     *转赠|4
     *领取撤销（券作废）|5
     *废弃|6(发券时选择必须全部成功才能成功，但是有部分失败。成功的那部分状态就变为废弃啦)
     */
    public Integer UseState;

    /**
     * 投放ID集合【选填】
     */
    public List<Long> PICMIDList;

    /**
     * 一级渠道ID集合【选填】
     */
    public List<String> ThirdPartyIDList;

    /**
     * 二级渠道ID集合【选填】
     */
    public List<String> ThirdPartyItemIDList;

    /**
     * 三级渠道ID集合【选填】
     */
    public List<String> BusinessIDList;

    /**
     * 业务来源【选填（当“SearchType = 2”时，才会使用此列查询数据，筛选能被当前业务来源核销的券）】
     * 无意义的，防止某些序列化工具在序列化时报错|0
     * 猫管家|1
     * 后台|2
     * 口令核销|3
     * 会员系统|4
     * 停车|5
     * 开放平台|6
     * 团购|7
     * C端用户|8
     * 活动|9
     * 优惠|10
     * 抽奖|11
     * 签到|12
     * 打印发券|13
     * 后台发券|14
     * 积分换礼|15
     * 问卷调查|16
     * 兑换码|17
     * 满赠|18
     * 盒子|19
     * 收单|20
     * 礼品卡促销
     * 智能营销 | 22
     * 运动云勋章 | 23
     * 邀请 | 24
     * 电子印章 | 25
     * 电影院 | 26
     * 生日礼 | 27
     * 升级礼 | 28
     * 微信券系统 | 29
     * 开卡 | 30
     * IMS主动 | 31
     * IMS自动实时 | 32
     * IMS自动定时 | 33
     * 电商 | 34
     * 青蛙券 | 35
     * 社群-圈子 | 36
     * IMS主动(集团) | 37
     * IMS自动实时(集团) | 38
     * IMS自动定时(集团) | 39
     * 满赠(集团)|40
     * 套餐大礼包 | 41
     * 买单 | 42
     * 定制扫码积分 | 43
     * 营销游戏 | 44
     * 白得 | 45
     * 领券中心 | 46
     * 定制任务机制系统 | 47
     * 天环广场试用商品券 | 48
     * 天环广场试用奖励 | 48
     * 勋章 | 50
     * 音乐喷泉 | 51 注：只核销，不发券
     * IFS定制消费积分换券 | 52
     * park1903储值卡券核销 | 53 注：只核销，不发券
     * 前滩太古里-智能跑道 | 54
     */
    public Integer ChangeChannel;

    /**
     * 核销方【选填】【当“SearchType = 2”时，才会使用此列查询数据】
     *无意义的，防止某些序列化工具在序列化时报错|0
     *不用核销|1
     *项目核销|2
     *商家核销|3
     */
    public Integer Verification;

    /**
     * 可核销商户ID集合【选填，当Verification为ShopVerification时，此列才有效】【当“SearchType = 2”时，才会使用此列查询数据】
     */
    public List<Long> JoinShopIDList;

    /**
     * 券平台集合【选填，指定要显示哪些平台的券，如果不填，则表示全平台】
     *无意义的，防止某些序列化工具在序列化时报错|0
     *猫酷券 | 1 猫酷券 改名为 项目券
     *微信券 | 3
     *武商券 | 5
     */
    public List<Integer> PlatformTypeList;

    /**
     * 券码集合【选填、此列有值时，建议其它选填列都别传入】
     */
    public List<String> VCodeList;

    /**
     * 是否第三方券（true：第三方券，false：非第三方券）
     */
    public Boolean IsThirdVCode;
}
