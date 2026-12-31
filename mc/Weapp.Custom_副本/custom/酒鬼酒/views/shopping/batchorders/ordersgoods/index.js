const master = require('../../../../utils/app/master.js')
const common = require('../../../../utils/common.js')
const api = require('../../../../utils/config/api.js')

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      bachorlistUrl: '',
      listData: {},
      windowHeight: getApp().globalData.windowHeight - (getApp().globalData.statusBarHeight + 198),
      count: 0,
      listCopy: {},
    },
    //加减回掉
    callbackA(e) {
      let index = e.currentTarget.dataset.indexs
      let itemData = this.data.listData.SpecSModelList[index]
      let itemallMoney = itemData.Price * e.detail.count
      this.setData({
        [`listCopy.SpecSModelList[${index}].count`]: parseInt(e.detail.count),
        [`listCopy.SpecSModelList[${index}].allMoney`]: parseFloat(itemallMoney).toFixed(2),
      })
      this.caculateAll()
    },
    caculateAll() {
      let list = this.data.listData.SpecSModelList
      let allCount = 0
      let allMoney = 0
      list.forEach(item => {
        allCount += item.count
        allMoney += parseFloat(item.allMoney)
      })
      this.setData({
        ['listCopy.allCount']: allCount,
        ['listCopy.allMoney']: parseFloat(allMoney).toFixed(2),
        ['listCopy.allMoneyShow']: common.numSeparateFormat(parseFloat(allMoney).toFixed(2)).split('.'),
      })
    },

    handleFloatBtn(e) {
      //展示客服
      this.modal.showModal({
        isShowWxQR: true,
      })
    },
    //提交订单
    handleSubmit() {
      let list = this.data.listCopy.SpecSModelList
      let skuList = []
      list.map(item => {
        if (item.count > 0) {
          skuList.push({ ProductID: this.data.listData.ProductID, PropertyValueIds: item.PropertyValueIds, Quantity: item.count })
        }
      })
      if (skuList.length < 1) {
        common.showToast('请选择要提交的商品')
        return
      }
      if (this.data.listCopy.allMoney < this.data.listCopy.MinAmount) {
        common.showToast('未满足起购金额')
        return
      }
      let url = `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/shopping/batchorders/confirmborders?skulist=${JSON.stringify(skuList)}`
      common.goRoutePage(url)
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad() {
      this.setData({
        bachorlistUrl: getApp().globalData.domain + 'a/custom/' + getApp().globalData.mallId + '/shopping/batchorders/batchlist',
      })
      this.getdata()
    },
    getdata() {
      let url = `${api.ApiRootUrl_Shopping}/BatchCustom/Sku/GetList?_mid=${getApp().globalData.mallId}`
      let postData = {
        MallID: getApp().globalData.mallId,
        CustomActivityId: '',
        OnlyShowValid: true,
      }
      common.invokeAPI(url, postData, {
        successCallback: res => {
          if (res?.m == 1 && res?.d) {
            let result = res.d
            result.MinAmountShow = common.numSeparateFormat(parseFloat(result.MinAmount).toFixed(2))
            result.SpecSModelList.forEach(item => {
              item.count = 0
              item.allMoney = 0
              item.Photo = common.formatImgUrl(item.Photo, 114, 114)
              item.PriceShow = parseFloat(common.numSeparateFormat(item.Price))
                .toFixed(2)
                .split('.')
              item.subProperty = `${item.Property1ValueName}|${item.Property2ValueName}`
            })
            this.setData({
              listData: result,
              listCopy: result,
            })
          } else {
            common.showToast(res?.e || '请求失败，请重试！')
          }
        },
        errorCallback: err => {
          common.showToast(err?.e || '请求失败，请重试！')
        },
      })
    },
    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady() {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow() {
      this.modal = this.selectComponent('#showImage')
    },

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide() {},

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload() {},

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh() {},

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom() {},

    /**
     * 用户点击右上角分享
     */
    onShareAppMessage() {},
  }),
)
