// views/shopping/product/commentadd/index.js
const master = require('../../../../utils/app/master.js')
const common = require('../../../../utils/common.js')
const api = require('../../../../utils/config/api.js')

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      goodsList: [],
      isSubmitting: false,
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function(options) {
      this.setData({
        orderId: common.isNullOrEmpty(options.orderId) ? '' : options.orderId,
      })
      this.getdata()
    },

    textareaToggleFocus: function(e) {
      var i = e.currentTarget.dataset.index
      this.setData({
        ['goodsList[' + i + '].textareaFocus']: !this.data.goodsList[i].textareaFocus,
      })
    },

    getdata: function() {
      let self = this
      wx.showLoading({
        title: '加载中',
        mask: false,
        success: function(res) {},
        fail: function(res) {},
        complete: function(res) {},
      })
      var url = api.ApiRootUrl_Shopping + 'Order/GetDetail?_mid=' + getApp().globalData.mallId + '&orderId=' + self.data.orderId
      common.invokeAPI(
        url,
        {},
        {
          successCallback: function(res) {
            wx.hideLoading()
            if (res.m == 1 && res.d != null) {
              let list = res.d[0].OrderDetailSModelList
              let goodsList = []
              for (var i in list) {
                if (!list[i].IsReturned) {
                  let urlold = 'i1.mallcoo.cn/'
                  let url = list[i].ProductPhoto
                  if (url.indexOf(urlold) != -1) {
                    url = url.substring(url.indexOf(urlold) + urlold.length)
                  }
                  let photo = common.formatImgUrl(url, 80, 80, 0, 80, 'png')
                  let item = {}
                  item.Photo = photo
                  item.starText = '非常好'
                  item.star = 10
                  item.content = ''
                  item.photoList = []
                  item.mallID = list[i].MallID
                  item.shopID = list[i].ShopID
                  item.orderID = list[i].OrderID
                  item.orderDetailID = list[i].ID
                  item.orderNo = list[i].OrderNo
                  item.refID = list[i].ProductID
                  item.refName = list[i].ProductName
                  item.textareaFocus = false
                  goodsList.push(item)
                }
              }
              self.setData({
                goodsList: goodsList,
              })
            } else {
              common.showToast(res.e)
            }
          },
          errorCallback: function(err) {
            wx.hideLoading()
            common.showToast(err.e)
          },
        }
      )
    },

    sendData: function() {
      if (this.data.isSubmitting) {
        return
      }
      this.setData({
        isSubmitting: true,
      })
      wx.showLoading({
        mask: true,
      })
      let promiseArray = []
      let self = this
      for (var i in this.data.goodsList) {
        if (!common.isNullOrEmpty(this.data.goodsList[i].content)) {
          promiseArray.push(this.msgSecChack(this.data.goodsList[i].content))
        }
      }

      Promise.all(promiseArray).then(
        res => {
          self.addComment()
        },
        err => {
          common.showToast('内容存在敏感词，请检查后再试')
          self.setData({
            isSubmitting: false,
          })
        }
      )
    },

    msgSecChack: function(content) {
      let item = new Promise((resolve, reject) => {
        let self = this
        var postData = {
          MallID: getApp().globalData.mallId,
          MsgContent: content,
        }
        common.invokeAPI(api.ApiRootUrl_LiteApp + 'SecCheck/MsgSecCheck', postData, {
          successCallback: function(res) {
            if (res != null && res.m == 1) {
              resolve()
            }
          },
          errorCallback: function(res) {
            reject()
          },
        })
      })
      return item
    },

    addComment: function() {
      let self = this
      let postdata = []
      let list = this.data.goodsList
      //console.log(JSON.stringify(list))
      for (var i in list) {
        //评价内容
        let content = list[i].content
        //评分
        let score = list[i].star
        //商场Id
        let mallID = list[i].mallID
        //商户Id
        let shopID = list[i].shopID
        //内部订单Id
        let orderID = list[i].orderID
        //内部订单详细Id
        let orderDetailID = list[i].orderDetailID
        //内部订单编号
        let orderNo = list[i].orderNo
        //关联商品Id
        let refID = list[i].refID
        //关联商品名称
        let refName = list[i].refName
        //图片集合
        let photoList = []
        for (var n in list[i].photoList) {
          let data = {}
          data.Url = list[i].photoList[n]
          photoList.push(data)
        }
        postdata[i] = {
          Score: score,
          Content: content,
          MallID: mallID,
          ShopID: shopID,
          OrderID: orderID,
          OrderDetailID: orderDetailID,
          OrderNo: orderNo,
          RefID: refID,
          RefName: refName,
          CommitType: 1,
          PhotoList: photoList,
        }
      }
      var url = api.ApiRootUrl_Shopping + 'Comment/AddProductComment?_mid=' + getApp().globalData.mallId
      //console.log(JSON.stringify(postdata))
      var data = {
        CommentList: postdata,
      }
      common.invokeAPI(url, data, {
        successCallback: function(res) {
          if (res.m == 1) {
            console.log(JSON.stringify(res))
            common.showToast('评价成功')
            setTimeout(function() {
              wx.navigateBack({
                delta: 1,
              })
            }, 2000)
          } else {
            common.showToast(res.e)
          }
          wx.hideLoading()
          self.setData({
            isSubmitting: false,
          })
        },
        errorCallback: function(err) {
          common.showToast(err.e)
          self.setData({
            isSubmitting: false,
          })
          wx.hideLoading()
        },
      })
    },

    //留言状态
    uploadStatus: function(e) {
      let index = e.currentTarget.dataset.index
      if (e.detail.hasOwnProperty('value')) {
        this.setData({
          ['goodsList[' + index + '].content']: e.detail.value,
        })
      }
      if (e.detail.hasOwnProperty('folderFilePaths')) {
        let goodsList = this.data.goodsList
        goodsList[index].photoList = e.detail.folderFilePaths
        this.setData({
          goodsList,
        })
      }
    },
    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function() {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function() {},

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function() {},

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function() {},

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function() {},

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function() {},

    getStarText: function(num) {
      var star = ''
      if (num <= 2) {
        star = '非常差'
      } else if (num <= 4) {
        star = '较差'
      } else if (num <= 6) {
        star = '一般'
      } else if (num <= 8) {
        star = '不错'
      } else if (num <= 10) {
        star = '非常好'
      }
      return star
    },

    getCurrentStar: function(e) {
      var star = e.detail.star,
        i = e.currentTarget.dataset.index
      this.setData({
        ['goodsList[' + i + '].starText']: this.getStarText(star),
        ['goodsList[' + i + '].star']: star,
      })
      //console.log(JSON.stringify(this.data.goodsList))
    },
  })
)
