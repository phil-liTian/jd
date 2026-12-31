// views/ddddd/index.js
const master = require('../../../../utils/app/master.js')
const common = require('../../../../utils/common.js')

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      topArr: [
        {
          tit: '累计用户数（人）',
          sub: ['123', '00'],
        },
        {
          tit: '累计交易总额（元）',
          sub: ['123', '00'],
        },
      ],
      topSubArr: [
        {
          tit: '本月新增用户（人）',
          sub: ['123', '00'],
          info: '上月15',
          url: '',
        },
        {
          tit: '本月下单客户（人）',
          sub: ['123', '00'],
          info: '上月15',
          url: '',
        },
      ],
      bdArr: [
        [
          {
            tit: ['123', '00'],
            sub: '本月订单数（笔）',
            url: '',
            barwidth: 'width:50%',
          },
          {
            tit: ['123', '00'],
            sub: '本月交易额（元）',
            url: '',
            barwidth: 'width:50%',
          },
        ],
        [
          {
            tit: ['123', '00'],
            sub: '订单未成功',
            url: '',
          },
          {
            tit: ['123', '00'],
            sub: '订单待收货',
            url: '',
          },
          {
            tit: ['123', '00'],
            sub: '订单已签收',
            url: '',
          },
        ],
      ],
      forderList: [
        {
          img: 'https://i1-t.mallcoo.cn/sp_mall/7691o191-4197-499f-8ca1-2c2db55eec87_130x130_1_0_100.png',
          realName: 'ddd',
          orderCount: 10,
          salAmount: '1,600',
        },
        {
          img: 'https://i1-t.mallcoo.cn/sp_mall/7691o191-4197-499f-8ca1-2c2db55eec87_130x130_1_0_100.png',
          realName: 'ddd',
          orderCount: 10,
          salAmount: '1,600',
        },

      ],

    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad(options) {
      this.getcusList()

      this.getOrderList()
    },
    // 获取订单状态统计
    getOrderStatusData() {
      let url = `${getApp().globalData.domain}api/distribution/customer/order/summary`
      common.invokeAPI(
        url,
        { projectId: getApp().globalData.mallId },
        {
          successCallback: res => {
            if (res?.d?.bizCode === 1 && res?.d?.data) {
              const result = res.d.data
              const drr = [
                {
                  tit: common.numSeparateFormat(result.payingCnt),
                  sub: '订单未成功',
                  url: '',
                  class: 'disnormal',
                },
                {
                  tit: common.numSeparateFormat(result.recevingCnt),
                  sub: '订单待收货',
                  url: '',
                  class: 'normal',
                },
                {
                  tit: common.numSeparateFormat(result.receivedCnt),
                  sub: '订单已签收',
                  url: '',
                  class: 'normal',
                },
              ]
              this.data.bdArr.push(drr)
              this.setData({
                bdArr: this.data.bdArr,
              })
            }
          },
        }
      )
    },
    // 获取订单状态统计
    getOrderList() {
      let url = `${getApp().globalData.domain}api/distribution/customer/top`
      common.invokeAPI(
        url,
        { projectId: getApp().globalData.mallId },
        {
          successCallback: res => {
            if (res?.d?.bizCode === 1 && res?.d?.data) {
              const result = res.d.data
              result.map((item) => {
                item.avatar = !common.isNullOrEmpty(item.avatar) ? common.formatImgUrl(item.avatar, 56, 56, 1, 100, 'png') : 'https://i1.mallcoo.cn/sp_mall/7874qfd5-740e-4696-98ea-854e69c2ddfc.png'
              })
              this.setData({
                forderList: result,
              })
            }
          },
        }
      )
    },
    // 查询用户汇总信息
    getcusList() {
      let url = `${getApp().globalData.domain}api/distribution/customer/summary`
      common.invokeAPI(
        url,
        { projectId: getApp().globalData.mallId },
        {
          successCallback: res => {
            if (res?.d?.bizCode === 1 && res?.d?.data) {
              const result = res.d.data
              this.setData({
                topArr: [{
                  tit: '累计用户数（人）',
                  sub: common.numSeparateFormat(result.customerCnt),
                },
                {
                  tit: '累计交易总额（元）',
                  sub: common.numSeparateFormat(parseFloat(result.orderAmt).toFixed(2)),
                }],
                topSubArr: [
                  {
                    tit: '本月新增用户（人）',
                    sub: common.numSeparateFormat(result.thisMonthNewCustomerCnt),
                    info: `上月${result.lastMonthNewCustomerCnt}`,
                    url: `${getApp().globalData.domain}a/roles/${getApp().globalData.mallId}/customerlist/index?type=1`,
                  },
                  {
                    tit: '本月下单客户（人）',
                    sub: common.numSeparateFormat(result.thisMonthCustomerCnt),
                    info: `上月${result.lastMonthCustomerCnt}`,
                    url: `${getApp().globalData.domain}a/roles/${getApp().globalData.mallId}/customerlist/index`,
                  },
                ],
                bdArr: [
                  [
                    {
                      tit: common.numSeparateFormat(result.thisMonthOrderCnt),
                      sub: '本月订单数（笔）',
                      url: `${getApp().globalData.domain}a/roles/${getApp().globalData.mallId}/customerorders/index`,
                      barwidth: 'width:50%',
                      class: 'num',
                    },
                    {
                      tit: common.numSeparateFormat(parseFloat(result.thisMonthOrderAmt).toFixed(2)),
                      sub: '本月交易额（元）',
                      url: '',
                      class: 'num',
                      barwidth: 'width:50%',
                    },
                  ],
                ],
              })
            }
            this.getOrderStatusData()
          },
          errorCallback: err => {
            this.getOrderStatusData()
          },
        }
      )
    },
    /**
     * 生命周期函数--监听页面显示
     */
    onShow() {

    },




  }))