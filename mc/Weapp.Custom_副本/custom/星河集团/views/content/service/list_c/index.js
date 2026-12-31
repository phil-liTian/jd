const master = require('../../../../utils/app/master.js')
const common = require('../../../../utils/common.js')
const api = require('../../../../utils/config/api.js')

const app = getApp()

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      svitems: [],
      showPopup: false,
      question: '',
      questionList: [],
      popData: {},
      isAsk: false,
      questionIndex: -1,
    },

    getdata: function() {
      let self = this
      common.invokeAPI(
        api.ApiRootUrl_Content + 'ServiceModule/getlist',
        { mallid: getApp().globalData.mallId },
        {
          successCallback: function(res) {
            if (res != null && res.d != null) {
              var list = res.d.List
              for (let i = 0; i < list.length; i++) {
                var arrdata = list[i]
                var img = common.formatImgUrl(arrdata.TitleImage, 106, 106, 1, 100, 'png')
                arrdata.img = img
                arrdata.url =
                  self.domain + 'a/content/' + getApp().globalData.mallId + '/service/detail?id=' + arrdata.ID + '&t=' + encodeURIComponent(arrdata.Title)
                list[i] = arrdata
              }
              self.setData({
                svitems: list,
              })
            }
          },
          errorCallback: function(res) {
            if (res.Code == 320) {
              common.goAuthPage(this.pageUrl)
              return false
            }
            common.showToast(res.e)
          },
        },
      )
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function(options) {},
    change: function() {
      this.getQuestion(false)
    },
    getQuestion: function(isAsk) {
      let self = this
      common.invokeAPI(
        `${getApp().globalData.domain}api/customv3/XingHeAPI/GetUsualProblemList`,
        {
          MallID: getApp().globalData.mallId,
          PageSize: 3,
          Question: this.data.question,
        },
        {
          successCallback: function(res) {
            if (res.d && res.d.bizCode == 1) {
              self.setData({
                questionList: res.d.data.data,
                isAsk,
              })
            }
          },
          errorCallback: function(res) {
            common.showToast(res.e)
          },
        },
      )
    },

    inputSearch: function(e) {
      this.setData({
        question: e.detail.value,
        isAsk: e.detail.value ? this.data.isAsk : false,
      })
    },

    askQuestion: function(e) {
      if (this.data.question) {
        this.getQuestion(true)
      }
    },

    questionTap: function(e) {
      let index = e.currentTarget.dataset.index
      this.setData({
        showPopup: true,
        popData: JSON.parse(JSON.stringify(this.data.questionList[index])),
        questionIndex: index,
      })
    },
    closePopup: function() {
      this.setData({
        showPopup: false,
      })
    },
    evaluateAnswer: function(e) {
      let type = e.currentTarget.dataset.type
      let self = this
      let questionList = this.data.questionList
      let popData = this.data.popData
      popData.CommentType = type
      this.setData({
        popData,
      })
      common.invokeAPI(
        `${getApp().globalData.domain}api/customv3/XingHeAPI/EvaluateAnswer`,
        {
          MallID: getApp().globalData.mallId,
          Id: popData.Id,
          CommentType: type,
        },
        {
          successCallback: function(res) {
            if (res.d && res.d.bizCode == 1) {
              questionList[self.data.questionIndex].CommentType = type
              self.setData({
                questionList,
              })
              self.closePopup()
            }
          },
          errorCallback: function(res) {
            common.showToast(res.e)
          },
        },
      )
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function() {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function() {
      this.getdata()
      this.getQuestion(false)
    },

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
  }),
)
