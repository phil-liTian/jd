const master = require("../../../utils/app/master.js");
const common = require("../../../utils/common.js");
const app = getApp();

Page(master.build({
  /**
   * 页面的初始数据
   */
  data: {
    navigationBarHeight: (getApp().globalData.statusBarHeight + 44),
    title: "我的中奖",
    isShowModal: false,
    pageSize: 10,
    pageIndex: 1,
    isAll: false,
    dataList: [],
    sureId: '',//确认收货的id
    showExpInfo: false,
    expObj: {
      ExpCompany: '',
      ExpNo: ''
    },
    serviceConfig: {}, //客服的配置
    jifen: getApp().globalData.jifen,
    options: {},
    selectArr: [
      {
        val: '',
        name: '全部',
        index: 0
      },
      {
        val: 1,
        name: '实物',
        index: 1
      },
      {
        val: 2,
        name: '虚拟',
        index: 2
      },
      {
        val: 3,
        name: '券',
        index: 3
      },
      {
        val: 4,
        name: '积分',
        index: 4
      }
    ],
    selectObj: {
      val: '',
      name: '全部',
      index: 0
    },
    selectStatus: false,
    selectIndex: 0,
    selectType: 1,
    quanUrl: getApp().globalData.domain + 'a/coupon/' + getApp().globalData.mallId + '/mycoupon/index',
    IsTag: false,//是否显示客服的配置,
    isOpenWeComContacts: false,
    weComContactsQrCodeID: ''
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    this.getConfig()
    this.setData({
      options: options
    })
  },
  showGoods (e) {
    if (e.currentTarget.dataset.id) {
      this.data.sureId = e.currentTarget.dataset.id
    }
    this.setData({
      isShowModal: !this.data.isShowModal
    })
  },
  closeSelect () {
    this.setData({
      selectStatus: false
    })
  },
  //展示弹窗
  showSelect () {
    this.setData({
      selectStatus: true
    })
  },
  //改变值
  bindChange (e) {
    this.data.selectIndex = e.detail.value[0]
  },
  //确定选择
  selectSure () {
    this.setData({
      selectObj: this.data.selectArr[this.data.selectIndex],
      selectStatus: false
    })
    this.data.pageIndex = 1;
    this.data.dataList = [];
    this.getList();

  },
  cancelCallBack () { },

  confirmCallBack () { },

  getList () {
    let that = this
    that.data.loading = true
    wx.showLoading({
      title: '加载中',
    })
    let postData = {
      MallId: getApp().globalData.mallId,
      UserID: common.getCookie('_uid'),
      PrizeType: this.data.selectObj.val,
      LotteryType: this.data.options.LotteryType ? this.data.options.LotteryType : '',
      pageIndex: this.data.pageIndex,
      pageSize: this.data.pageSize
    }
    common.invokeAPI(this.domain + 'api/fun/Lottery/V1/Record/GetUserWinRecord', postData, {
      successCallback (res) {
        that.data.loading = false
        let arr = []
        if (res.d.DataList.length < 10) {
          that.setData({
            isAll: true
          })
        }
        if (res.d) {
          that.setData({
            dataList: [...that.data.dataList, ...that.handleData(res.d.DataList)],
            IsTag: res.d.IsTag,
            isOpenWeComContacts: res.d.IsOpenWeComContacts,
            weComContactsQrCodeID: res.d.WeComContactsQrCodeID
          })
        }
        wx.hideLoading()
      },
      errorCallback (res) {
        that.data.loading = false
        wx.hideLoading()
      }
    })
  },
  handleData (data) {
    if (data.length > 0) {
      data = data.map(item => {
        item.Photo = common.formatImgUrl(item.PrizePhoto)
        return item
      })
    }

    return data
  },
  //查看物流
  checkExp (e) {
    let index = e.currentTarget.dataset.index

    let url = `${getApp().globalData.domain}a/lipstickmachine/${getApp().globalData.mallId}/logistics/index?num=${this.data.dataList[index].ExpNo}&company=${this.data.dataList[index].ExpComany}&companyCode=${this.data.dataList[index].CompanyCode}&type=10`
    // console.log(this.data.dataList[index])
    common.goRoutePage(url)
    // wx.showLoading()
    // var that = this
    // let index = e.currentTarget.dataset.index
    // let data = {
    //   WinRecordID: this.data.dataList[index].WinRecordId,
    //   UserID: common.getCookie('_uid')
    // }
    // common.invokeAPI(this.domain + 'api/fun/Lottery/V1/Express/User/GetExp', data, {
    //   successCallback(res) {
    //     wx.hideLoading()
    //     if(res.d) {
    //       that.setData({
    //         expObj: {
    //           ExpCompany: res.d.ExpCompany,
    //           ExpNo: res.d.ExpNo
    //         },
    //         showExpInfo: true
    //       })
    //     }
    //   },
    //   errorCallback() {
    //     wx.hideLoading()
    //   }
    // })
  },
  //确认收货
  sureGoods () {
    var index = this.data.dataList.findIndex(item => {
      return item.WinRecordId == this.data.sureId
    })
    var that = this
    let data = {
      WinRecordID: this.data.sureId,
      UserID: common.getCookie('_uid')
    }
    common.invokeAPI(this.domain + 'api/fun/Lottery/V1/Record/User/Confirm', data, {
      successCallback (res) {
        if (res.m == 1) {
          that.setData({
            [`dataList[${index}].ReceiveStatus`]: 4
          })
        }
      },

    })
  },
  handler () {
    console.log(11)
  },
  // 添加地址界面
  addAdress (index) {
    var that = this
    wx.chooseAddress({
      success (res) {
        that.getPrize(res, index)
      },
      fail (res) {
        wx.getSetting({
          success (res) {
            if (!res.authSetting['scope.address']) {
              that.openConfirm()
            }
          }
        })
      }
    })
  },
  openConfirm: function () {
    wx.showModal({
      content: '检测到您没打开地址权限，是否去设置打开？',
      confirmText: "确认",
      cancelText: "取消",
      success: function (res) {
        if (res.confirm) {
          wx.openSetting({
            success: (res) => { }   //打开设置面板
          })
        } else {
          console.log('用户点击取消')
        }
      }
    });
  },
  getPrize (address, index) {
    wx.showLoading()
    var that = this
    let obj = this.data.dataList[index]
    let data = {
      WinRecordID: obj.WinRecordId,
      UserID: common.getCookie('_uid'),
      Receiver: address.userName,
      Phone: address.telNumber,
      Address: address.provinceName + address.cityName + address.countyName + address.detailInfo,
      AddressRemark: '',
    }

    common.invokeAPI(this.domain + 'api/fun/Lottery/V1/Record/User/Receive', data, {
      successCallback (res) {
        wx.hideLoading()
        if (res.m == 1) {
          wx.showToast({
            icon: 'success',
            title: '兑换成功'
          })
          // that.setData({
          //   [`dataList[${index}].ReceiveStatus`]: 1
          // }) 
        }
      },
      errorCallback (res) {
        wx.hideLoading()
        wx.showToast({
          title: '兑换失败'
        })
      }
    })
  },
  copyInfo () {
    var that = this
    wx.setClipboardData({
      data: this.data.expObj.ExpCompany + ' ' + this.data.expObj.ExpNo,
      success (res) {
        that.setData({
          showExpInfo: false
        })
      }
    })
  },
  closeExp () {
    this.setData({
      showExpInfo: false
    })
  },
  showMark (e) {
    var index = e.currentTarget.dataset.index
    var obj = this.data.dataList[index]
    wx.showToast({
      title: obj.RemarkBack,
      icon: 'none',
      duration: 2000
    })
  },
  //兑换奖品
  goToExchange (e) {
    var index = e.currentTarget.dataset.index
    var obj = this.data.dataList[index]
    if (obj.PrizeType == 2) {
      var str = ''
      Object.keys(obj).forEach(item => {
        str += `${item}=${obj[item]}&`
      })
      str = str.substring(0, str.length - 1)
      let url = this.domain + 'a/lipstickmachine/' + getApp().globalData.mallId + '/winningrecord/index?' + str + '&LotteryType=' + (this.data.options.LotteryType ? this.data.options.LotteryType : '0');
      common.goRoutePage(url)
    } else if (obj.PrizeType == 1) {
      this.addAdress(index)
    }
  },
  //查看虚拟奖品充值状态
  checkStatus (e) {
    var obj = this.data.dataList[e.currentTarget.dataset.index]
    var url = this.domain + 'a/fun/' + getApp().globalData.mallId + '/lottery/rechargeInfo?WinRecordID=' + obj.WinRecordId
    common.goRoutePage(url)
  },
  getConfig () {
    var that = this
    let postData = {
      MallId: getApp().globalData.mallId
    }
    common.invokeAPI(this.domain + 'api/fun/Lottery/V1/Lipstic/GetLSConfig', postData, {
      successCallback (res) {
        if (res.d) {
          that.setData({
            serviceConfig: res.d
          })
        }
      },
      errorCallback (res) {

      }
    })
  },
  findService () {
    if (this.data.isOpenWeComContacts) {
      this.selectComponent('#mcQyCode').init({
        businessConfigId: this.data.weComContactsQrCodeID, // 配置id
        extend: {
          codeType: 3,
        },
      })
      return
    }
    var url = getApp().globalData.domain + 'a/home/' + getApp().globalData.mallId + '/Feedback/List'
    common.goRoutePage(url)
  },
  handleCountDownEnd () {

  },

  /**
   * 生命周期函数--监听页面初次渲染完成
   */
  onReady: function () { },

  /**
   * 生命周期函数--监听页面显示
   */
  onShow: function () {
    this.data.dataList = []
    this.data.pageIndex = 1
    this.getList()
  },

  /**
   * 生命周期函数--监听页面隐藏
   */
  onHide: function () { },

  /**
   * 生命周期函数--监听页面卸载
   */
  onUnload: function () { },

  /**
   * 页面相关事件处理函数--监听用户下拉动作
   */
  onPullDownRefresh: function () {
    this.data.pageIndex = 1
    this.getList()
  },

  /**
   * 页面上拉触底事件的处理函数
   */
  onReachBottom: function () {
    if (!this.loading && !this.isAll) {
      this.data.pageIndex++
      this.getList()
    }
  },

}))
