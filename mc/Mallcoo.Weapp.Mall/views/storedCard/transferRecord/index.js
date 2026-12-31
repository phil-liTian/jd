//const { lastRun } = require('gulp');
const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const api = require('../../../utils/config/api.js');


Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      windowHeight: getApp().globalData.windowHeight - (getApp().globalData.statusBarHeight + 44),
      pageIndex: 1,
      pageSize: 10,
      list: [],
      showView: false,
      isShowcancleTransfer: false,
      cancleGiftId: 0,

    },
    handleRefresh() {
      this.setData({
        list: [],
        pageIndex: 1,
        showView: false
      })
      this.getList()
    },

    handleLoadMore() {
      this.getList()
    },
    onLoad: function (options) {
      this.getList();
    },
    getList: function () { //first:是否初次加载
      const self = this;
      // self?.pullDownComponent?.loadingStatus(1)
      var postData = {
        mallId: getApp().globalData.mallId,
        pageIndex: self.data.pageIndex,
        pageSize: self.data.pageSize,
      };
      wx.showLoading({
        title: '加载中...'
      })
      common.invokeAPI(`${api.ApiRootUrl_storedCard}cardGift/getList`, postData, {
        successCallback: function (res) {
          wx.hideLoading()
          if (res?.d?.data?.cardGiftDTOList) {
            let result = res.d.data.cardGiftDTOList
            self.handel(result);
            self.setData({
              showView: true
            })
            self.data.pageIndex += 1;
            self.selectComponent('#pulldown')?.loadingStatus(2, result.length === self.data.pageSize)
          } else {
            if (self.data.pageIndex === 1) {
              self.setData({
                list: []
              })
            }
            self.setData({
              showView: true
            })
            self.selectComponent('#pulldown')?.loadingStatus(0, self.data.pageIndex === 1)
          }
          self.setData({
            pageIndex: self.data.pageIndex,
          })
        },
        errorCallback: function (err) {
          wx.hideLoading()
          common.showToast(err.e);
          self.setData({
            showView: true
          })
          self.selectComponent('#pulldown')?.loadingStatus(-1)
        }
      })

    },
    handel(resultdata) {
      let arraynew = []
      resultdata.forEach(item => {
        item.createTime = common.dateFormat(item.createTime, "yyyy-MM-dd HH:mm:ss")
        let transferStatusDes = ''
        let transferStatusClass = ''
        switch (item.giftStatus) {
          case 1:
            transferStatusDes = '转赠中'
            transferStatusClass = "ritext_ye"
            break;
          case 2:
            transferStatusDes = '转赠成功'
            transferStatusClass = "ritext_green"
            break;
          case 3:
            transferStatusDes = '转赠失败'
            transferStatusClass = "ritext_gray"
            break;
          case 99:
            transferStatusDes = '取消转赠'
            transferStatusClass = "ritext_gray"
            break;
        }
        arraynew.push([{ Name: "转赠时间", sub: item.createTime, statusCalss: "", id: item.id, giftStatus: item.giftStatus },
        { Name: "被转赠人昵称", sub: common.isNullOrEmpty(item.recUName) ? "--" : item.recUName, statusCalss: "", },
        { Name: "被转赠人手机号", sub: common.isNullOrEmpty(item.recMobile) ? "--" : item.recMobile, statusCalss: "" },
        { Name: "转赠卡号", sub: item.cardNo, statusCalss: "" },
        { Name: "状态", sub: transferStatusDes, statusCalss: transferStatusClass }])
      });
      this.setData({
        list: this.data.list.concat(arraynew)
      })
    },
    confirmCanle() {
      let self = this;
      self.pullDownComponent?.loadingStatus(1)
      var postData = {
        mallId: getApp().globalData.mallId,
        giftId: self.data.cancleGiftId
      };
      wx.showLoading({
        title: '取消中...'
      })
      var url = `${api.ApiRootUrl_storedCard}cardGift/cancel`
      common.invokeAPI(url, postData, {
        successCallback: function (res) {
          wx.hideLoading()
          if (res?.d?.bizCode == 1) {
            common.showToast('取消成功');
          } else {
            common.showToast(res?.d?.msg ? res?.d?.msg : '取消失败请重试');
          }
          self.cancleTransferStatus()
        }, errorCallback: function (err) {
          wx.hideLoading()
          common.showToast(err?.d?.e ? err.d.e : '取消失败请重试');
          self.cancleTransferStatus()
        }
      })
    },
    cancleTransferStatus() {
      let self = this
      setTimeout(() => {
        self.setData({
          pageIndex: 1,
          list: [],
          showView: false
        })
        self.getList()
      }, 1000);
    },
    //取消转赠
    cancleTransfer(e) {
      this.setData({
        isShowcancleTransfer: true,
        cancleGiftId: e.currentTarget.dataset.id
      })
    },

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {
      // this?.pullDownComponent?.pullDownScrollTop()

    },

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function () {

    },

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function () {

    },
  })
)
