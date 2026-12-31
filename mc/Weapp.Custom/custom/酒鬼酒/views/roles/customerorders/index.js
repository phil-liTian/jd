// views/ddddd/index.js
const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      pageIndex: 1,
      pageSize: 10,
      windowHeight: getApp().globalData.windowHeight - getApp().globalData.statusBarHeight - 64,
      oStatus: [
        { name: '全部', realValue: 0, type: 'chooseTabs' },
        { name: '待付款', realValue: 1, type: 'chooseTabs' },
        { name: '待发货', realValue: 2, type: 'chooseTabs' },
        { name: '已完成', realValue: 4, type: 'chooseTabs' },
        { name: '售后', realValue: 5, type: 'chooseTabs' },
      ],
      tabtarr: [
        { name: '用户订单', cur: true, value: 3, type: 'paneTabs' },
        { name: '自提订单', cur: false, value: 4, type: 'paneTabs' },
      ],
      tabsIndex: 0,
      tabtIndex: 0,
      inputText: '',
      userId: '0',
      encryption: '0',
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad(options) {
      this.pullDownComponent = this.selectComponent('#pulldown')
      this.setData({
        userId: options?.uid || 0,
        encryption: options?.encryption || 0,
      })
      this.handleRefresh()
    },
    handleSearchText(e) {
      this.setData({
        inputText: e.detail,
      })
      this.handleRefresh()
    },
    tabchange(e) {
      if (e.detail.curType === 'chooseTabs') {
        this.setData({
          tabsIndex: e.detail.curIndex,
        })
      } else if (e.detail.curType === 'paneTabs') {
        this.setData({
          tabtIndex: e.detail.curIndex,
        })
      }
      this.handleRefresh()
    },
    handleRefresh() {
      this.setData({
        pageIndex: 1,
        list: [],
      })
      this.getlist()
    },
    handleLoadMore() {
      this.getlist()
    },

    getlist() {
      const postData = {
        orderNbr: this.data.inputText,
        orderStatus: this.data.oStatus[this.data.tabsIndex].realValue,
        orderType: this.data.tabtarr[this.data.tabtIndex].value, // 订单类型：1-订货单 | 2-库存返点单 | 3-分销订单 | 4-自提订单
        pageIndex: this.data.pageIndex,
        pageSize: this.data.pageSize,
        projectId: getApp().globalData.mallId,
        userId: this.data.userId,
      }
      let url = `${getApp().globalData.domain}api/distribution/customer/order/list`
      common.invokeAPI(
        url,
        postData,
        {
          successCallback: res => {
            if (res?.d?.bizCode === 1 && res?.d?.data?.length) {
              const result = res.d.data
              const olist = this.data.list
              result.forEach((item) => {
                item.avatar = common.isNullOrEmpty(item.avatar) ? 'https://i1.mallcoo.cn/sp_mall/7f78g5d3-857e-4a5a-9210-45a2cea2b74f.png' : common.formatImgUrl(item.avatar, '104', '104')
                item.mobile = this.data.tabtIndex === 0 && this.data.encryption === '1' ? common.mobileDimmed(item.mobile, false) : item.mobile
                item.orderTime = common.dateFormat(item.orderTime, 'yyyy.MM.dd')
                let statusColor = ''
                switch (item.cOrderStatus) {
                  case 1:
                    statusColor = 'blue'
                    break
                  case 5:
                    statusColor = 'yellow'
                    break
                  default:
                    break
                }
                item.statusColor = statusColor
                item.orderDetailList?.forEach((items) => {
                  items.photo = common.formatImgUrl(items.photo, '168', '168')
                  items.rsMoney = parseFloat(items.salePrice * items.rsQuantity).toFixed(2)
                  items.subTotalPrice = common.numSeparateFormat(parseFloat(items.subTotalPrice).toFixed(2)).split('.')
                })
                olist.push(item)
              })
              this.setData({
                list: olist,
                pageIndex: this.data.pageIndex++,
              })
              this.pullDownComponent?.loadingStatus(2, result.length === 10)

            } else {
              if (this.data.pageIndex === 1) {
                this.setData({
                  list: [],
                })
              }
              this.pullDownComponent?.loadingStatus(0, this.data.pageIndex === 1)
            }
          },
          errorCallback: err => {
            common.showToast(err?.e || '请求失败')
            this.pullDownComponent?.loadingStatus(-1)
          },
        }
      )

    },
  }))