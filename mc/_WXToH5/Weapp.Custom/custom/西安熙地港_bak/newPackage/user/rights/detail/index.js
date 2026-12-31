// views/user/rights/index.js
const master = require('../../../../utils/app/master.js')
const common = require('../../../../utils/common.js')

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      _sid: 0, //内容文件id
      signid: 0, //二级分类id
      categoryID: 0, //一级分类id
      detailData: {}, //每一项对应的详情
      memberRights: [], //会员权益列表项
      currentElemId: '', //滚动到当前元素Id
    },

    getArticleList: function() {
      var _this = this

      var postData = {
        MallID: getApp().globalData.mallId,
        CategoryID: _this.data.categoryID,
        SubID: _this.data.signid,
      }
      common.invokeAPI(_this.domain + 'api/custom/CustomMemberRights/GetCustomMemberRightsBySubID', postData, {
        successCallback: function(res) {
          var count = res.d.length
          if (count > 0) {
            var list = res.d
            var newList = []
            var dData = {}
            for (var j in list) {
              var sidData = list[j]
              var imgstr = sidData.LTitleImage
              if (common.isNullOrEmpty(imgstr)) {
                imgstr = sidData.TitleImage
              }
              if(parseInt(_this.data._sid) == parseInt(sidData.ID)){
                sidData.selected = true
                dData = sidData.Content
              }
              var imgurl = common.formatImgUrl(imgstr, 80, 80, 1, 100, 'png')
              sidData.imgurl = imgurl
              newList.push(sidData)
            }
            _this.setData({
              memberRights: newList,
              detailData: common.formatRichText(dData),
              currentElemId: 'rights_'+_this.data._sid
            })
          }
        },
      })
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function(options) {
      this.setData({
        _sid: this.options.id,
        signid: this.options.scid, //埋点需要
        categoryID: this.options.pid,
      })
      this.getArticleList()
    },

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function() {
      //this.getMallExtentionConfig()
    },
    //选中某项
    selectCurrentItem:function(e) {
      let aid = e.currentTarget.dataset.id
      this.changeSelectedStatus(this.data.memberRights, aid)
    },

    //改变选中状态
    changeSelectedStatus(arr, id) {
      let dData = this.data.detailData
      arr.forEach(item => {
        if (item.ID == id) {
          item.selected = true
          dData = item.Content
        } else {
          item.selected = false
        }
      })
      this.setData({
        memberRights: arr,
        currentElemId: 'rights_' + id,
        detailData: common.formatRichText(dData)
      })
    },
  })
)
