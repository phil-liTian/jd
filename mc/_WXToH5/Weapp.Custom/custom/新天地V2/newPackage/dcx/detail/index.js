const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      detail: null,
      scollTop: false,
      showDialog: false,
      ruleLogo: '',
      ruleBtn: '',
      markImgIndex: 0,
      showPage: false,
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function(options) {
      let initData = [
        {
          MallID: 10764,
          MallName: '上海新天地',
          PageBlock: [
            'https://i1.mallcoo.cn/sp_mall/61g7ba7c-cc61-4312-b2e3-686437ada01e.png',
            'https://i1.mallcoo.cn/sp_mall/6fgdb79a-f18f-4d14-9ca2-cc8f7825ed60.png',
            'https://i1.mallcoo.cn/sp_mall/62g6b1c8-fef1-42af-8bde-bae1524ecfd4.png',
            'https://i1.mallcoo.cn/sp_mall/6ag4b17b-8ccc-498b-9869-63275c79778d.png',
            'https://i1.mallcoo.cn/sp_mall/66g6b6dc-1d6d-48e4-a35a-2560c71cd9f2.png',
            'https://i1.mallcoo.cn/sp_mall/6fgbb2df-8d4f-4cdc-8d45-8819a896d378.png',
            'https://i1.mallcoo.cn/sp_mall/6eg2c454-3b37-4feb-90df-7e74a453f27d.png',
          ],
          Tuan1Link:
            'https://m.mallcoo.cn/a/liteapp/10764/navigateToMiniProgram?appId=wxe986651a1a5080f0&path=packages%2fgoods%2fdetail%2findex%3falias%3d2x47o9uwignk7',
          Tuan2Link:
            'https://m.mallcoo.cn/a/liteapp/10764/navigateToMiniProgram?appId=wxe986651a1a5080f0&path=packages%2fgoods%2fdetail%2findex%3falias%3d2xli86jf385mf',
          GiftListLink: [
            'https://m.mallcoo.cn/a/gift/10764/detail?gid=50334',
            'https://m.mallcoo.cn/a/gift/10764/detail?gid=50315',
            'https://m.mallcoo.cn/a/gift/10764/detail?gid=50313',
            'https://m.mallcoo.cn/a/gift/10764/detail?gid=50319',
          ],
          GiftLink: 'https://m.mallcoo.cn/a/gift/10764/list',
          QuanLink: 'https://m.mallcoo.cn/a/coupon/10764/mycoupon/index',
          SignLink: 'https://m.mallcoo.cn/a/user/10764/checkin/detail',
          HomeLink:
            'https://m.mallcoo.cn/a/liteapp/10764/navigateToMiniProgram?appId=wxe986651a1a5080f0&path=pages/common/blank-page/index?&params=weappSharePath%3dpages%252Fhome%252Fdashboard%252Findex%253Fkdt_id%253D42161623',
          rule: [
            {
              title: '三人拼团',
              desc: `1、活动时间
                2019年11月28日00:00:00-2019年12月8日23:59:59
                2、活动参与对象
                iTiandi会员
                3、活动方式
                69元团100元零售现金券，拼团人数达到3人方可购买，一套3张：
                （1）本券可至合作商户消费抵用100元，每消费100元可使用1张
                （2）可与i天地100元团购券同时使用，每单最多叠加10张，不与其他活动同享
                （3）兑换时请打开兑换券，出示兑换券二维码，截图无效。
                （4）本券不可兑换现金、不找零、不开发票
                （5）请在卡券有效期内使用，过期无法使用
                （6）具体条款以商场活动规则为准`,
            },
            {
              title: '79元团100元',
              desc: `1、活动时间
                2019年11月28日00:00:00-2019年12月8日23:59:59
                2、活动参与对象
                iTiandi会员
                3、活动方式
                79团100元零售现金券：
                （1）本券可至合作商户消费抵用100元，每消费100元可使用1张
                （2）可与i天地100元团购券同时使用，每单最多叠加10张，不与其他活动同享
                （3）兑换时请打开兑换券，出示兑换券二维码，截图无效。
                （4）本券不可兑换现金、不找零、不开发票
                （5）请在卡券有效期内使用，过期无法使用
                （6）具体条款以商场活动规则为准`,
            },
            {
              title: '积分兑礼',
              desc: `1、活动时间
                2019年11月28日00:00:00-2019年12月8日23:59:59
                2、活动参与对象
                iTiandi会员
                3、活动方式
                活动期间iTiandi会员可凭积分兑换商城中的礼品（物品或优惠券），具体兑换所需的积分以页面实际显示为准。积分兑换商品数量有限，兑完即止：
                （1）i天地会员凭本券可兑换指定商品
                （2）兑换时请打开兑换券，出示兑换券二维码，截图无效
                （3）本券不可兑换现金、不找零、不开发票
                （4）请在卡券有效期内使用，过期无法使用，不退不换
                （5）具体条款以商场活动规则为准，不与其他活动同享
                *若经核实会员存在违规积分，商场将按规定要求原价退回`,
            },
            {
              title: '限时秒杀',
              desc: `1、活动时间
                2019年11月28日00:00:00-2019年12月5日23:59:59
                2、活动参与对象
                iTiandi会员
                3、活动方式
                活动期间用户可通过现金购买的方式参与活动，具体购买的价格以页面实际显示为准，领取商品的方式以商品介绍页面的规则为准。秒杀好物数量有限，秒完即止：
                （1）i天地会员凭本券至合作商户消费可抵用指定金额
                （2）兑换时请打开兑换券，出示兑换券二维码，截图无效
                （3）本券不可兑换现金、不找零、不开发票
                （4）请在卡券有效期内使用，过期无法使用，不退不换
                （5）具体条款以商场活动规则为准，不与其他活动同享`,
            },
          ],
        },
        {
          MallID: 10743,
          MallName: '虹桥天地',
          PageBlock: [
            'https://i1.mallcoo.cn/sp_mall/61g7ba7c-cc61-4312-b2e3-686437ada01e.png',
            'https://i1.mallcoo.cn/sp_mall/6cg6bbb3-c748-433e-a8a1-3c96cdb1cf0e.png',
            'https://i1.mallcoo.cn/sp_mall/60g8bf45-ebf2-41d2-88f0-abf90b886626.png',
            'https://i1.mallcoo.cn/sp_mall/64gfb888-d2aa-47bc-bc93-0f27336ed0f2.png',
            'https://i1.mallcoo.cn/sp_mall/66g6b6dc-1d6d-48e4-a35a-2560c71cd9f2.png',
            'https://i1.mallcoo.cn/sp_mall/6fgbb2df-8d4f-4cdc-8d45-8819a896d378.png',
            'https://i1.mallcoo.cn/sp_mall/6eg9cf54-3000-41b3-a343-aca165e5b3ce.png',
          ],
          Tuan1Link:
            'https://m.mallcoo.cn/a/liteapp/10743/navigateToMiniProgram?appId=wx58d7dc8be5765e64&path=packages%2fgoods%2fdetail%2findex%3falias%3d3nqlkh6f50wty',
          Tuan2Link:
            'https://m.mallcoo.cn/a/liteapp/10743/navigateToMiniProgram?appId=wx58d7dc8be5765e64&path=packages%2fgoods%2fdetail%2findex%3falias%3d36ad4vq7pna12',
          GiftListLink: [
            'https://m.mallcoo.cn/a/gift/10743/detail?gid=50318',
            'https://m.mallcoo.cn/a/gift/10743/detail?gid=50308',
            'https://m.mallcoo.cn/a/gift/10743/detail?gid=50314',
            'https://m.mallcoo.cn/a/gift/10743/detail?gid=50316',
          ],
          GiftLink: 'https://m.mallcoo.cn/a/gift/10743/list',
          QuanLink: 'https://m.mallcoo.cn/a/coupon/10743/mycoupon/index',
          SignLink: 'https://m.mallcoo.cn/a/user/10743/checkin/detail',
          HomeLink:
            'https://m.mallcoo.cn/a/liteapp/10743/navigateToMiniProgram?appId=wx58d7dc8be5765e64&path=pages/common/blank-page/index?&params=weappSharePath%3dpages%252Fhome%252Fdashboard%252Findex%253Fkdt_id%253D41915766',
          rule: [
            {
              title: '三人拼团',
              desc: `1、活动时间
                2019年11月28日00:00:00-2019年12月8日21:59:59
                2、活动参与对象
                每位自然人用户仅能使用一个账号参与活动，iTiandi账号、微信账号、有赞账号、手机号码等任一信息一致的，视为同一用户，则首次参与本活动的账号参与结果有效，其余账号参与结果均视为无效。
                3、活动方式
                活动期间用户通过购买拼团产品的方式参与拼团，当参与拼团的人数达到三人时方可成团购买100元抵用券。具体购买的价格以页面实际显示为准，抵用券使用规则与有效期以券面显示及iTiandi有赞平台为准。拼团产品数量有限，售完即止。`,
            },
            {
              title: '79元团100元',
              desc: `1、活动时间
                2019年11月28日00:00:00-2019年12月8日21:59:59
                2、活动参与对象
                每位自然人用户仅能使用一个账号参与活动，iTiandi账号、微信账号、有赞账号、手机号码等任一信息一致的，视为同一用户，则首次参与本活动的账号参与结果有效，其余账号参与结果均视为无效。
                3、活动方式
                活动期间用户可通过购买团购产品的方式获得100元抵用券，具体购买的价格以页面实际显示为准，抵用券使用规则与有效期以券面显示及iTiandi有赞平台为准。团购产品数量有限，售完即止。`,
            },
            {
              title: '积分兑礼',
              desc: `1、活动时间
                2019年11月28日00:00:00-2019年12月8日21:59:59
                2、活动参与对象
                每位自然人用户仅能使用一个账号参与活动，iTiandi账号、微信账号、有赞账号、手机号码等任一信息一致的，视为同一用户，则首次参与本活动的账号参与结果有效，其余账号参与结果均视为无效。
                3、活动方式
                活动期间用户可通过iTiandi积分兑换商城中的礼品（物品或优惠券），具体兑换所需的积分以页面实际显示为准，领取礼品的方式以礼品介绍页面的规则为准。礼品数量有限，兑完即止。`,
            },
            {
              title: '限时秒杀',
              desc: `1、活动时间
                2019年11月28日00:00:00-2019年12月8日21:59:59
                2、活动参与对象
                每位自然人用户仅能使用一个账号参与活动，iTiandi账号、微信账号、有赞账号、手机号码等任一信息一致的，视为同一用户，则首次参与本活动的账号参与结果有效，其余账号参与结果均视为无效。
                3、活动方式
                活动期间用户可通过现金购买的方式参与活动，具体购买的价格以页面实际显示为准，领取商品的方式以商品介绍页面的规则为准。秒杀好物数量有限，秒完即止。`,
            },
          ],
        },
        {
          MallID: 10775,
          MallName: '瑞虹天地',
          PageBlock: [
            'https://i1.mallcoo.cn/sp_mall/61g7ba7c-cc61-4312-b2e3-686437ada01e.png',
            'https://i1.mallcoo.cn/sp_mall/67g1b888-1d66-4653-a144-25fe43ef1560.png',
            'https://i1.mallcoo.cn/sp_mall/6cgfb56a-4bdb-4922-8555-00744a9086e2.png',
            'https://i1.mallcoo.cn/sp_mall/61g7b528-e83b-4c17-8627-04bf7615cf5a.png',
            'https://i1.mallcoo.cn/sp_mall/66g6b6dc-1d6d-48e4-a35a-2560c71cd9f2.png',
            'https://i1.mallcoo.cn/sp_mall/6fgbb2df-8d4f-4cdc-8d45-8819a896d378.png',
            'https://i1.mallcoo.cn/sp_mall/61gbca4e-b24f-44dc-94c0-d6e73b4f29c5.png',
          ],
          Tuan1Link:
            'https://m.mallcoo.cn/a/liteapp/10775/navigateToMiniProgram?appId=wxc7def782a6360ba0&path=pages/common/blank-page/index?&params=weappSharePath%3dpages%252Fhome%252Fdashboard%252Findex%253Fkdt_id%253D43162458',
          Tuan2Link:
            'https://m.mallcoo.cn/a/liteapp/10775/navigateToMiniProgram?appId=wxc7def782a6360ba0&path=pages/common/blank-page/index?&params=weappSharePath%3dpages%252Fhome%252Fdashboard%252Findex%253Fkdt_id%253D43162458',
          GiftListLink: [
            'https://m.mallcoo.cn/a/gift/10775/detail?gid=50446',
            'https://m.mallcoo.cn/a/gift/10775/detail?gid=50696',
            'https://m.mallcoo.cn/a/gift/10775/detail?gid=50443',
            'https://m.mallcoo.cn/a/gift/10775/detail?gid=50444',
          ],
          GiftLink: 'https://m.mallcoo.cn/a/gift/10775/list',
          QuanLink: 'https://m.mallcoo.cn/a/coupon/10775/mycoupon/index',
          SignLink: 'https://m.mallcoo.cn/a/user/10775/checkin/detail',
          HomeLink:
            'https://m.mallcoo.cn/a/liteapp/10775/navigateToMiniProgram?appId=wxc7def782a6360ba0&path=pages/common/blank-page/index?&params=weappSharePath%3dpages%252Fhome%252Fdashboard%252Findex%253Fkdt_id%253D43162458',
          rule: [
            {
              title: '69元团100元早鸟三人拼团',
              desc: `1、活动时间
                2019年11月28日10:00:00-2019年12月8日21:59:59
                2、活动参与对象
                每位自然人用户仅能使用一个账号参与活动，iTiandi账号、微信账号、有赞账号、手机号码等任一信息一致的，视为同一用户，则首次参与本活动的账号参与结果有效，其余账号参与结果均视为无效。
                3、活动方式
                活动期间用户通过购买拼团产品的方式参与拼团，当参与拼团的人数达到三人时方可成团购买100元抵用券。具体购买的价格以页面实际显示为准，抵用券使用规则与有效期以券面显示及iTiandi有赞平台为准。拼团产品数量有限，售完即止。
                每个ID最多参与两次拼团（发起+参团），每个ID至多购买2张团购券（零售餐饮各1张）。`,
            },
            {
              title: '79元团100元',
              desc: `1、活动时间
                2019年12月5日10:00:00-2019年12月8日21:59:59
                2、活动参与对象
                每位自然人用户仅能使用一个账号参与活动，iTiandi账号、微信账号、有赞账号、手机号码等任一信息一致的，视为同一用户，则首次参与本活动的账号参与结果有效，其余账号参与结果均视为无效。
                3、活动方式
                活动期间用户可通过购买团购产品的方式获得100元抵用券，具体购买的价格以页面实际显示为准，抵用券使用规则与有效期以券面显示及iTiandi有赞平台为准。团购产品数量有限，售完即止。
                每个ID至多购买6张团购券（零售餐饮各3张）。`,
            },
            {
              title: '积分兑礼',
              desc: `1、活动时间
                2019年12月6日10:00:00-2019年12月8日21:59:59
                2、活动参与对象
                每位自然人用户仅能使用一个账号参与活动，iTiandi账号、微信账号、有赞账号、手机号码等任一信息一致的，视为同一用户，则首次参与本活动的账号参与结果有效，其余账号参与结果均视为无效。
                3、活动方式
                活动期间用户可通过iTiandi积分兑换商城中的礼品（物品或优惠券），具体兑换所需的积分以页面实际显示为准，领取礼品的方式以礼品介绍页面的规则为准。礼品数量有限，兑完即止。`,
            },
            {
              title: '限时超值秒杀',
              desc: `1、活动时间
                2019年12月6日12:00:00-2019年12月8日21:59:59
                2、活动参与对象
                每位自然人用户仅能使用一个账号参与活动，iTiandi账号、微信账号、有赞账号、手机号码等任一信息一致的，视为同一用户，则首次参与本活动的账号参与结果有效，其余账号参与结果均视为无效。
                3、活动方式
                活动期间用户可通过赞平台抢购的1元秒杀“50元至1000元不等满额立减”券，1元即抵50元至1000元！于指定商户消费，满额即享现金立减。现金购买的方式参与活动，具体购买的价格以页面实际显示为准，领取商品的方式以商品介绍页面的规则为准。秒杀好物数量有限，秒完即止。`,
            },
          ],
        },
        {
          MallID: 10776,
          MallName: '创智天地',
          PageBlock: [
            'https://i1.mallcoo.cn/sp_mall/61g7ba7c-cc61-4312-b2e3-686437ada01e.png',
            'https://i1.mallcoo.cn/sp_mall/69geba19-6c3c-453d-bf67-bdbe73499df5.png',
            'https://i1.mallcoo.cn/sp_mall/6ageb486-1187-49f8-b7db-a8f352e056a7.png',
            'https://i1.mallcoo.cn/sp_mall/6cg1b8a4-23de-42ad-b493-67b246ffb1a6.png',
            'https://i1.mallcoo.cn/sp_mall/66g6b6dc-1d6d-48e4-a35a-2560c71cd9f2.png',
            'https://i1.mallcoo.cn/sp_mall/6fgbb2df-8d4f-4cdc-8d45-8819a896d378.png',
            'https://i1.mallcoo.cn/sp_mall/65gdceb3-85d5-4e94-a1dd-9db994809434.png',
          ],
          Tuan1Link:
            'https://m.mallcoo.cn/a/liteapp/10776/navigateToMiniProgram?appId=wx4fec5e242e9583ea&path=packages%2fgoods%2fdetail%2findex%3falias%3d36e0n5b9m2n4y',
          Tuan2Link:
            'https://m.mallcoo.cn/a/liteapp/10776/navigateToMiniProgram?appId=wx4fec5e242e9583ea&path=packages%2fgoods%2fdetail%2findex%3falias%3d3nvit005ioyoy',
          GiftListLink: [
            'https://m.mallcoo.cn/a/gift/10776/detail?gid=50422',
            'https://m.mallcoo.cn/a/gift/10776/detail?gid=50279',
            'https://m.mallcoo.cn/a/gift/10776/detail?gid=50286',
            'https://m.mallcoo.cn/a/gift/10776/detail?gid=50407',
          ],
          GiftLink: 'https://m.mallcoo.cn/a/gift/10776/list',
          QuanLink: 'https://m.mallcoo.cn/a/coupon/10776/mycoupon/index',
          SignLink: 'https://m.mallcoo.cn/a/user/10776/checkin/detail',
          HomeLink:
            'https://m.mallcoo.cn/a/liteapp/10776/navigateToMiniProgram?appId=wx4fec5e242e9583ea&path=pages/common/blank-page/index?&params=weappSharePath%3dpages%252Fhome%252Ffeature%252Findex%253Falias%253DAQJ4HO39tk%2526kdt_id%253D44820914',
          rule: [
            {
              title: '三人拼团',
              desc: `1、活动时间
                2019年11月28日00:00:00-2019年12月8日21:59:59
                2、活动参与对象
                每位自然人用户仅能使用一个账号参与活动，iTiandi账号、微信账号、有赞账号、手机号码等任一信息一致的，视为同一用户，则首次参与本活动的账号参与结果有效，其余账号参与结果均视为无效。
                3、活动方式
                活动期间用户通过购买拼团产品的方式参与拼团，当参与拼团的人数达到三人时方可成团购买100元抵用券。69元购买100元抵用券，抵用券使用规则与有效期以券面显示及iTiandi有赞平台为准。360份售完即止。`,
            },
            {
              title: '79元团100元',
              desc: `1、活动时间
                2019年11月28日00:00:00-2019年12月8日21:59:59
                2、活动参与对象
                每位自然人用户仅能使用一个账号参与活动，iTiandi账号、微信账号、有赞账号、手机号码等任一信息一致的，视为同一用户，则首次参与本活动的账号参与结果有效，其余账号参与结果均视为无效。
                3、活动方式
                活动期间用户可通过购买团购产品的方式获得100元抵用券，79元购买购买100元抵用券，抵用券使用规则与有效期以券面显示及iTiandi有赞平台为准。2000张售完即止。`,
            },
            {
              title: '积分兑礼',
              desc: `1、活动时间
                2019年11月28日00:00:00-2019年12月8日21:59:59
                2、活动参与对象
                每位自然人用户仅能使用一个账号参与活动，iTiandi账号、微信账号、有赞账号、手机号码等任一信息一致的，视为同一用户，则首次参与本活动的账号参与结果有效，其余账号参与结果均视为无效。
                3、活动方式
                活动期间用户可通过iTiandi积分兑换商城中的礼品（物品或优惠券），具体兑换所需的积分以页面实际显示为准，领取礼品的方式以礼品介绍页面的规则为准。礼品数量有限，兑完即止。`,
            },
            {
              title: '限时一元秒杀',
              desc: `1、活动时间
                2019年11月28日00:00:00-2019年12月8日21:59:59
                2、活动参与对象
                每位自然人用户仅能使用一个账号参与活动，iTiandi账号、微信账号、有赞账号、手机号码等任一信息一致的，视为同一用户，则首次参与本活动的账号参与结果有效，其余账号参与结果均视为无效。
                3、活动方式
                活动期间用户可通过1元购买的方式参与活动，领取商品的方式以商品介绍页面的规则为准。秒杀好物数量有限，秒完即止。`,
            },
            {
              title: '限时积分秒杀',
              desc: `1、活动时间
                2019年11月28日00:00:00-2019年12月8日21:59:59
                2、活动参与对象
                每位自然人用户仅能使用一个账号参与活动，iTiandi账号、微信账号、有赞账号、手机号码等任一信息一致的，视为同一用户，则首次参与本活动的账号参与结果有效，其余账号参与结果均视为无效。
                3、活动方式
                活动期间用户可通过10积分抽奖的方式参与活动，领取奖品的方式以商品介绍页面的规则为准。奖品数量有限，兑完即止。`,
            },
          ],
        },
        {
          MallID: 10780,
          MallName: '武汉天地',
          PageBlock: [
            'https://i1.mallcoo.cn/sp_mall/61g7ba7c-cc61-4312-b2e3-686437ada01e.png',
            'https://i1.mallcoo.cn/sp_mall/6dgab913-6de8-47c5-b1c3-981a50954eb3.png',
            'https://i1.mallcoo.cn/sp_mall/6cgabb95-2336-4609-99b5-0fbd124f7957.png',
            'https://i1.mallcoo.cn/sp_mall/6dgeia1b-8e19-40d5-a127-55c72a686188.png',
            'https://i1.mallcoo.cn/sp_mall/66g6b6dc-1d6d-48e4-a35a-2560c71cd9f2.png',
            '',
            'https://i1.mallcoo.cn/sp_mall/6cgfce3e-c69d-436b-b91f-5347c581070b.png',
          ],
          Tuan1Link:
            'https://m.mallcoo.cn/a/liteapp/10780/navigateToMiniProgram?appId=wx84de1421e401213e&path=packages%2fgoods%2fdetail%2findex%3falias%3d26xw074cl1vfs',
          Tuan2Link:
            'https://m.mallcoo.cn/a/liteapp/10780/navigateToMiniProgram?appId=wx84de1421e401213e&path=packages%2fgoods%2fdetail%2findex%3falias%3d2xhspa234l4ko',
          GiftListLink: [
            'https://m.mallcoo.cn/a/gift/10780/detail?gid=50371',
            'https://m.mallcoo.cn/a/gift/10780/detail?gid=50372',
            'https://m.mallcoo.cn/a/gift/10780/detail?gid=50380',
            'https://m.mallcoo.cn/a/gift/10780/detail?gid=50381',
          ],
          GiftLink: 'https://m.mallcoo.cn/a/gift/10780/list',
          QuanLink: 'https://m.mallcoo.cn/a/coupon/10780/mycoupon/index',
          SignLink: 'https://m.mallcoo.cn/a/user/10780/checkin/detail',
          HomeLink:
            'https://m.mallcoo.cn/a/liteapp/10780/navigateToMiniProgram?appId=wx84de1421e401213e&path=pages/common/blank-page/index?&params=weappSharePath%3dpages%252Fhome%252Fdashboard%252Findex%253Fkdt_id%253D44645288',
          rule: [
            {
              title: '三人拼团',
              desc: `1、活动时间
                2019年11月28日10:00:00-2019年12月8日21:59:59
                2、活动参与对象
                每位自然人用户仅能使用一个账号参与活动，iTiandi账号、微信账号、有赞账号、手机号码等任一信息一致的，视为同一用户，则首次参与本活动的账号参与结果有效，其余账号参与结果均视为无效。
                3、活动方式
                活动期间用户通过购买拼团产品的方式参与拼团，当参与拼团的人数达到三人时方可成团购买100元抵用券。团长享60元团100，团员享65团100，每位用户限参与拼团团长团员各一次，具体购买的价格以页面实际显示为准，抵用券使用规则与有效期以券面显示及iTiandi有赞平台为准。三人拼团限量1000组，售完即止。`,
            },
            {
              title: '69元团100元',
              desc: `1、活动时间
                2019年11月28日18:00:00-2019年12月8日21:59:59
                2、活动参与对象
                每位自然人用户仅能使用一个账号参与活动，iTiandi账号、微信账号、有赞账号、手机号码等任一信息一致的，视为同一用户，则首次参与本活动的账号参与结果有效，其余账号参与结果均视为无效。
                3、活动方式
                活动期间用户可通过购买团购产品的方式获得100元抵用券，具体购买的价格以页面实际显示为准，每位用户限购买3张，抵用券使用规则与有效期以券面显示及iTiandi有赞平台为准。69团100限量3000张，售完即止。`,
            },
            {
              title: '限时秒杀',
              desc: `1、活动时间
                2019年11月28日18:00:00-2019年12月8日21:59:59
                2、活动参与对象
                每位自然人用户仅能使用一个账号参与活动，iTiandi账号、微信账号、有赞账号、手机号码等任一信息一致的，视为同一用户，则首次参与本活动的账号参与结果有效，其余账号参与结果均视为无效。
                3、活动方式
                活动期间用户可通过现金购买的方式参与活动，具体购买的价格以页面实际显示为准，领取商品的方式以商品介绍页面的规则为准。秒杀好物数量有限，秒完即止。`,
            },
            {
              title: '积分兑礼',
              desc: `1、活动时间
                2019年11月28日18:00:00-2019年12月8日21:59:59
                2、活动参与对象
                每位自然人用户仅能使用一个账号参与活动，iTiandi账号、微信账号、有赞账号、手机号码等任一信息一致的，视为同一用户，则首次参与本活动的账号参与结果有效，其余账号参与结果均视为无效。
                3、活动方式
                活动期间用户可通过iTiandi积分兑换商城中的礼品（物品或优惠券），具体兑换所需的积分以页面实际显示为准，领取礼品的方式以礼品介绍页面的规则为准。礼品数量有限，兑完即止。`,
            },
          ],
        },
        {
          MallID: 10782,
          MallName: '重庆天地',
          PageBlock: [
            'https://i1.mallcoo.cn/sp_mall/61g7ba7c-cc61-4312-b2e3-686437ada01e.png',
            'https://i1.mallcoo.cn/sp_mall/63g9b3c5-dbab-4dba-b89f-b1527a5fa295.png',
            'https://i1.mallcoo.cn/sp_mall/63g1b204-7325-435a-8636-c76ec8681895.png',
            'https://i1.mallcoo.cn/sp_mall/66g7b780-6520-430b-9f21-9ff40979a2b9.png',
            'https://i1.mallcoo.cn/sp_mall/66g6b6dc-1d6d-48e4-a35a-2560c71cd9f2.png',
            'https://i1.mallcoo.cn/sp_mall/6fgbb2df-8d4f-4cdc-8d45-8819a896d378.png',
            'https://i1.mallcoo.cn/sp_mall/62g5cd37-9265-42fe-b673-ebc84bb1fd24.png',
          ],
          Tuan1Link:
            'https://m.mallcoo.cn/a/liteapp/10782/navigateToMiniProgram?appId=wxe24303fc9df7d6f9&path=packages%2fgoods%2fdetail%2findex%3falias%3d2fsxoexixty3k',
          Tuan2Link:
            'https://m.mallcoo.cn/a/liteapp/10782/navigateToMiniProgram?appId=wxe24303fc9df7d6f9&path=packages%2fgoods%2fdetail%2findex%3falias%3d2fmrsc345idk0',
          GiftListLink: [
            'https://m.mallcoo.cn/a/gift/10782/detail?gid=50574',
            'https://m.mallcoo.cn/a/gift/10782/detail?gid=50305',
            'https://m.mallcoo.cn/a/gift/10782/detail?gid=49550',
            'https://m.mallcoo.cn/a/gift/10782/detail?gid=49564',
          ],
          GiftLink: 'https://m.mallcoo.cn/a/gift/10782/list',
          QuanLink: 'https://m.mallcoo.cn/a/coupon/10782/mycoupon/index',
          SignLink: 'https://m.mallcoo.cn/a/user/10782/checkin/detail',
          HomeLink:
            'https://m.mallcoo.cn/a/liteapp/10782/navigateToMiniProgram?appId=wxe24303fc9df7d6f9&path=pages/common/blank-page/index?&params=weappSharePath%3dpages%252Fhome%252Fdashboard%252Findex%253Fkdt_id%253D45037472',
          rule: [
            {
              title: '三人拼团',
              desc: `1、活动时间
                2019年11月28日00:00:00-2019年12月8日21:59:59
                2、活动参与对象
                每位自然人用户仅能使用一个账号参与活动，iTiandi账号、微信账号、有赞账号、手机号码等任一信息一致的，视为同一用户，则首次参与本活动的账号参与结果有效，其余账号参与结果均视为无效。
                3、活动方式
                （1）i天地会员三人成团，拼团成功后，每人均可以59元购得100元抵用券电子券，购买成功后须前往重庆天地游客中心或嘉陵中心服务台核销兑换100元抵用券纸质券后方可到店使用，拼团成功后不可退换，每个ID限参与1次；
                （2）餐饮及酒店参与，用券金额不计入活动消费累计中；
                （3）抵用券不折现、不找零，使用范围以活动期间接券商家名单为准；
                （4）酒店使用时须提前与酒店进行预订；
                （5）抵用券限2019年12月6日-8日期间使用，逾期无效，数量有限，售完即止。`,
            },
            {
              title: '69元团100元',
              desc: `1、活动时间
                2019年11月28日00:00:00-2019年12月8日21:59:59
                2、活动参与对象
                每位自然人用户仅能使用一个账号参与活动，iTiandi账号、微信账号、有赞账号、手机号码等任一信息一致的，视为同一用户，则首次参与本活动的账号参与结果有效，其余账号参与结果均视为无效。
                3、活动方式
                （1）消费者在以69元购买100元抵用券电子券，购买成功后须前往重庆天地游客中心或嘉陵中心服务台核销兑换100元抵用券纸质券后方可到店使用，核销后不可退换，每个ID限购5张；
                （2）餐饮及酒店参与，用券金额不计入活动消费累计金额中；
                抵用券不折现、不找零，使用范围以活动期间接券商家名单为准；
                （3）酒店使用时须提前与酒店进行预订；
                （4）抵用券限2019年12月6日-8日期间使用，逾期无效，数量有限，售完即止。`,
            },
            {
              title: '39元团50元',
              desc: `1、活动时间
                2019年11月28日00:00:00-2019年12月8日21:59:59
                2、活动参与对象
                每位自然人用户仅能使用一个账号参与活动，iTiandi账号、微信账号、有赞账号、手机号码等任一信息一致的，视为同一用户，则首次参与本活动的账号参与结果有效，其余账号参与结果均视为无效。
                3、活动方式
                （1）消费者以39元购买50元抵用券电子券，购买成功后须前往重庆天地游客中心或嘉陵中心服务台核销兑换50元抵用券纸质券后方可到店使用，核销后不可退换，每个ID限购5张；
                （2）餐饮及酒店参与，用券金额不计入活动消费累计金额中；
                （3）抵用券不折现、不找零，使用范围以活动期间接券商家名单为准；
                （4）酒店使用时须提前与酒店进行预订；
                （5）抵用券限2019年12月6日-8日期间使用，逾期无效，数量有限，售完即止。`,
            },
            {
              title: '满999返100',
              desc: `1、活动时间
                2019年12月6日00:00:00-2019年12月8日21:59:59
                2、活动参与对象
                每位自然人用户仅能使用一个账号参与活动，iTiandi账号、微信账号、有赞账号、手机号码等任一信息一致的，视为同一用户，则首次参与本活动的账号参与结果有效，其余账号参与结果均视为无效。
                3、活动方式
                （1）大促期间，单笔或单日累计消费金额达999元，可凭有效消费凭证兑换100元天地现金券；
                （2）兑换地点：重庆天地游客中心或嘉陵中心服务台
                （3）全业态均参与，单张消费小票最多限兑5张100元现金券；
                （4）用券金额不计入活动消费累计中，即以实收金额为依据；
                （5）现金券不折现、不找零，使用范围以活动期间接券商家名单为准；
                （6）现金券限2019年12月6日-8日期间使用，逾期无效，数量有限，兑完即止。`,
            },
            {
              title: '积分兑礼',
              desc: `1、活动时间
                2019年11月28日00:00:00-2019年12月8日21:59:59
                2、活动参与对象
                每位自然人用户仅能使用一个账号参与活动，iTiandi账号、微信账号、有赞账号、手机号码等任一信息一致的，视为同一用户，则首次参与本活动的账号参与结果有效，其余账号参与结果均视为无效。
                3、活动方式
                活动期间用户可通过iTiandi积分兑换商城中的礼品（物品或优惠券），具体兑换所需的积分以页面实际显示为准，领取礼品的方式以礼品介绍页面的规则为准。礼品数量有限，兑完即止。`,
            },
            {
              title: '限时秒杀',
              desc: `1、活动时间
                2019年11月28日00:00:00-2019年12月8日21:59:59
                2、活动参与对象
                每位自然人用户仅能使用一个账号参与活动，iTiandi账号、微信账号、有赞账号、手机号码等任一信息一致的，视为同一用户，则首次参与本活动的账号参与结果有效，其余账号参与结果均视为无效。
                3、活动方式
                活动期间用户可通过现金购买的方式参与活动，具体购买的价格以页面实际显示为准，领取商品的方式以商品介绍页面的规则为准。秒杀好物数量有限，秒完即止。`,
            },
          ],
        },
        {
          MallName: '佛山岭南天地',
          MallID: 10778,
          PageBlock: [
            'https://i1.mallcoo.cn/sp_mall/61g7ba7c-cc61-4312-b2e3-686437ada01e.png',
            'https://i1.mallcoo.cn/sp_mall/6ag2f735-d100-40d2-8722-91b06c0a44c9.png',
            'https://i1.mallcoo.cn/sp_mall/6dg1f85b-4738-45f6-a20f-e59cc2ad97af.png',
            'https://i1.mallcoo.cn/sp_mall/68g9b620-a217-4fb5-b23c-96b6ca5a6d9e.png',
            'https://i1.mallcoo.cn/sp_mall/66g6b6dc-1d6d-48e4-a35a-2560c71cd9f2.png',
            'https://i1.mallcoo.cn/sp_mall/6fgbb2df-8d4f-4cdc-8d45-8819a896d378.png',
            'https://i1.mallcoo.cn/sp_mall/64g8c534-1ec7-4556-883e-cdae43e69e7e.png',
          ],
          GiftListLink: [
            'https://m.mallcoo.cn/a/gift/10778/detail?gid=50761',
            'https://m.mallcoo.cn/a/gift/10778/detail?gid=50040',
            'https://m.mallcoo.cn/a/gift/10778/detail?gid=50041',
            'https://m.mallcoo.cn/a/gift/10778/detail?gid=50043',
          ],
          GiftLink: 'https://m.mallcoo.cn/a/gift/10778/list',
          GiftLink2: 'https://m.mallcoo.cn/a/gift/10778?cid=3526',
          QuanLink: 'https://m.mallcoo.cn/a/coupon/10778/mycoupon/index',
          SignLink: 'https://m.mallcoo.cn/a/user/10778/checkin/detail',
          DiscountLink:
            'https://m.mallcoo.cn/a/liteapp/10778/navigateToMiniProgram?appId=wx1d5c63d8acf17001&path=pages/common/blank-page/index?&params=weappSharePath%3dpages%252Fhome%252Ffeature%252Findex%253Falias%253D8932vhmmUM%2526kdt_id%253D42164118',
          HomeLink: 'https://m.mallcoo.cn/a/home/10778',
          rule: [
            {
              title: '积分兑礼',
              desc: `1、活动时间
                2019年11月28日00:00:00-2019年12月8日21:59:59
                2、活动参与对象
                每位自然人用户仅能使用一个账号参与活动，iTiandi账号、微信账号、有赞账号、手机号码等任一信息一致的，视为同一用户，则首次参与本活动的账号参与结果有效，其余账号参与结果均视为无效。
                3、活动方式
                活动期间用户可通过iTiandi积分兑换商城中的礼品（物品或优惠券），具体兑换所需的积分以页面实际显示为准，领取礼品的方式以礼品介绍页面的规则为准。礼品数量有限，兑完即止。`,
            },
            {
              title: '限时秒杀',
              desc: `1、活动时间
                2019年11月28日00:00:00-2019年12月8日21:59:59
                2、活动参与对象
                每位自然人用户仅能使用一个账号参与活动，iTiandi账号、微信账号、有赞账号、手机号码等任一信息一致的，视为同一用户，则首次参与本活动的账号参与结果有效，其余账号参与结果均视为无效。
                3、活动方式
                活动期间用户可通过现金购买的方式参与活动，具体购买的价格以页面实际显示为准，领取商品的方式以商品介绍页面的规则为准。秒杀好物数量有限，秒完即止。`,
            },
            {
              title: '¥50现金直减',
              desc: `1、活动时间
                2019年11月28日00:00:00-2019年12月8日21:59:59
                2、活动参与对象
                每位自然人用户仅能使用一个账号参与活动，iTiandi账号、微信账号、有赞账号、手机号码等任一信息一致的，视为同一用户，则首次参与本活动的账号参与结果有效，其余账号参与结果均视为无效。
                3、活动方式
                活动期间用户可通过积分兑换的方式兑换50元现金直减券，到指定快时尚、美妆、珠宝、名表类商户消费满额即可使用。具体规则及使用门店以页面实际显示列表为准，凭电子直减券到指定门店，消费前向店员出示即可。现金直减券数量有限，兑完即止。`,
            },
            {
              title: '¥200 / ¥500现金直减',
              desc: `1、活动时间
                2019年11月28日00:00:00-2019年12月8日21:59:59
                2、活动参与对象
                每位自然人用户仅能使用一个账号参与活动，iTiandi账号、微信账号、有赞账号、手机号码等任一信息一致的，视为同一用户，则首次参与本活动的账号参与结果有效，其余账号参与结果均视为无效。
                3、活动方式
                活动期间用户可通过积分兑换的方式兑换200元或500元现金直减券，到指定服务、培训、体验类商户消费满额即可使用。具体规则及使用门店以页面实际显示列表为准，凭电子直减券到指定门店，消费前向店员出示即可。现金直减券数量有限，兑完即止。`,
            },
          ],
        },
      ]
      wx.showLoading({
        title: '加载中',
        mask: true,
      })
      this.setData({
        ruleLogo: 'https://i1.mallcoo.cn/sp_mall/62gbbc9c-adbc-4c19-b5e9-81e57a22f2c9.png',
        ruleBtn: 'https://i1.mallcoo.cn/sp_mall/6bg2b7b9-0b1b-4f5e-9327-430cc4a73bae.png',
        detail: initData.filter(item => item.MallID == getApp().globalData.mallId)[0],
      })
    },
    /**
     * 用户点击右上角分享
     */
    onShareAppMessage: function() {
      return {
        title: this.data.detail.MallName,
        path: common.getShareUrl(this.domain + 'a/custom/' + getApp().globalData.mallId + '/dcx/detail'),
      }
    },
    loadImg: function() {
      let len = this.data.detail.PageBlock.filter(item => item != '').length
      this.setData({
        markImgIndex: this.data.markImgIndex + 1,
      })
      if (this.data.markImgIndex == len) {
        this.setData(
          {
            showPage: true,
          },
          function() {
            wx.hideLoading()
          }
        )
      }
    },
    closeDialog: function() {
      this.setData({
        showDialog: false,
        scollTop: 0,
      })
    },
    openDialog: function() {
      this.setData({
        showDialog: true,
      })
    },
    stopPageScroll: function() {
      return
    },
  })
)
