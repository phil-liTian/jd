module.exports = {
  templates: [
    {
      key: '武汉摩尔城-小程序-首页-头部组件',
      value: 'homeHeader',
      convert (data) {
        data.loginUrl=  `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/center`
        return data
      },
    },
    {
      key: '武汉摩尔城-小程序-首页-活礼惠组件',
      value: 'hlhComponent',
      convert (data) {
        data.tabList = [
          {
            id: 'tabactivity',
            img: 'https://i1.mallcoo.cn/sp_mall/64l6dbc8-18b6-4d53-8c30-b44ce359e52f.png',
            lighton: 'https://i1.mallcoo.cn/sp_mall/63l7d1d0-a100-42f5-a25c-fba631fee79c.png',
            cn: '商场活动',
            en: 'WHAT\'S NEW',
          },
          {
            id: 'tabpointexchange',
            img: 'https://i1.mallcoo.cn/sp_mall/68l1dcf5-7120-4a7c-a9d4-d326bf39f9a2.png',
            lighton: 'https://i1.mallcoo.cn/sp_mall/6dldd2cf-55bd-4cd2-b34d-3753ff1da3c8.png',
            cn: '积分兑换',
            en: 'POINTS',
          },
          {
            id: 'tabcoupon',
            img: 'https://i1.mallcoo.cn/sp_mall/62lcdcd0-1b2c-4567-bb1d-361d4fee0a2d.png',
            lighton: 'https://i1.mallcoo.cn/sp_mall/6el8d8d1-bcca-4e6a-97eb-dbc721f00032.png',
            cn: '领优惠券',
            en: 'COUPONS',
          },
        ]
        data.isFixedtabTitle = false
        data.fixedtabTitleTop = ''
        data.tabindex = 0
        data.statusBarHeight = getApp().globalData.statusBarHeight
        return data
      },
    },
  ],
}
