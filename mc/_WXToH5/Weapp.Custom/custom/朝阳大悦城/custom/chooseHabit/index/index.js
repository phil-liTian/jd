// views/integral/index/index.js
const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const app = getApp()
const Cookie_PersonalTag = '_CustomPersonalTag' //定制用户兴趣标签的cookie

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      navigationBarHeight: app.globalData.statusBarHeight + 44,
      scrollHeight: app.globalData.windowHeight - app.globalData.statusBarHeight - 44 + 48,
      habititems: [],
      istaped: true,
      index: 0,
      isdisabled: true,
    },
    onLoad: function() {
      this.getPersonalTag()
    },
    chooseitem: function(e) {
      console.log(e,"选中项")
      var habititems = this.data.habititems
      habititems.forEach(function(item, index) {
        console.log(e.currentTarget.dataset.id ,item.id,"e.currentTarget.dataset.index === index")
        if (e.currentTarget.dataset.id === item.id) {
          item.istaped = !item.istaped
        }
      })
      let isTrue = habititems.some(item => item.istaped)
      //console.log(isTrue, JSON.stringify(habititems, null, 2))
      this.setData({
        isdisabled: !isTrue,
      })
      this.setData({
        habititems: habititems,
      })
    },
    getPersonalTag: function() {
      let that = this
      let postData = {
        MallID: getApp().globalData.mallId,
      }
      var tagList = []
      common.invokeAPI(this.domain + 'api/custom/Home/GetInterestTag', postData, {
        successCallback: function(res) {
          console.log(`获取用户标签成功`,res)
          if (res.d && res.d.TagList) {
            // 插入 新增定制的route config
            res.d.TagList.forEach(item => {
              tagList.push({ id: item.ID, name: item.Name })
            })
            that.setData({
              habititems: tagList,
            })
          }
        },
        errorCallback: function(res) {
          console.log(`获取用户标签失败--${typeof res.e == 'undefined' ? '访问异常,请重试' : res.e}`)
        },
      })
      return tagList
    },
    nextPage:function(){
      var habititems = this.data.habititems
      let isTrue = habititems.some(item => item.istaped)
      if(isTrue){
        var tagList=[]
        habititems.forEach(function(item, index) {
          if (item.istaped) {
            tagList.push({ID:item.id,Name:item.name})
          }
        })
        if(tagList.length>0){
          common.setCookie(Cookie_PersonalTag, JSON.stringify({ tagList: tagList, isSave: false }))
          common.goRoutePage(getApp().globalData.homePageUrl, 'reLaunch')
        }else{
          common.showToast("请选择至少一项兴趣标签")
        }
      }else
      {
        common.showToast("请选择至少一项兴趣标签")
      }
    }
  })
)
