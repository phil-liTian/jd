// custom/equiltyDetail/index.js
const common = require('../../utils/common.js')
const master = require('../../utils/app/master.js')
const app = getApp()

Page(
  master.build({

    /**
     * 页面的初始数据
     */
    data: {
      shopdata:{},
      itemDetail:{},
      curindex: null,
      curidx: 0,
      curridx: 0,
      stit:'',
      telNum:'',
      TelPhoto:'',
      isShowPhoneModal: false,
      lantypes: [
        {
          index: 0,
          type: 'En',
        },
        {
          index: 1,
          type: '中',
        },
      ],
      isshow:false,
      iscanvas:false,//显示canvas
      iscat:false, //显示联系弹框
      curindexOld: -1,
      indexaOld: -1,
      isClassifyRights: false,
    },
    //获取用户信息
    getUserAndMallCardForcustom: function() {
      var self = this
      var login = common.isLogin()
      if (!login) {
        return
      }
      let postData = {
        MallID: app.globalData.mallId,
      }
      common.invokeAPI(app.globalData.domain + 'api/custom/Common/GetUserAndMallCard', postData, {
        isShowLoading: true,
        successCallback(res) {
          if (res.d) {
            self.setData({
              stit: res.d.CardTitle?res.d.CardTitle:'',
            })
          }
        },
        errorCallback(err) {},
      })
    },
    //获取数据
    getdata:function(){
      var self = this;
      var postData = {
        MallId: getApp().globalData.mallId,
      }
      common.invokeAPI(getApp().globalData.domain + "api/custom/BFC/GetTagRightsByUserID",postData,{
        isShowLoading: true,
        successCallback: function(res){
          if (res !=null && res.d!= null){
              //如果没有返回分类数据，则仍读取老数据
              if ( res.d.ClassifyRights==null){
                // var stit = res.d.TagTitle
                var result = res.d.TagRightsList
                var telNum = res.d.TelNum
                var TelPhoto = common.formatImgUrl(res.d.TelPhoto, 480, 654);
                if (result.length > 0) {
                  for (var i = 0; i < result.length; i++) {
                    var data = result[i];
                    data.picurl = common.formatImgUrl(data.Icon, 120, 120, 1, 80, '_raw');
                    data.name = data.Title;
                    data.tit = data.Title;
                    data.cardDes1 = data.Content;
                    data.cardDes2 = data.Content_EN;
                  }
                }

                self.setData({
                  shopdata: result,
                  // stit: stit,
                  telNum: telNum,
                  TelPhoto: TelPhoto
                })
              }else{
                //如果有返回分类数据，则读取分类数据
                // var stit = res.d.TagTitle
                var result = res.d.ClassifyRights
                var telNum = res.d.TelNum
                var TelPhoto = common.formatImgUrl(res.d.TelPhoto, 480, 654);
                if (result.length > 0) {
                  for (var i = 0; i < result.length; i++) {
                    
                    for(var j = 0; j < result[i].TagRightsList.length; j++){
                      result[i].TagRightsList[j].indexshow = -1
                      result[i].TagRightsList[j].picurl = common.formatImgUrl(result[i].TagRightsList[j].Icon, 120, 120, 1, 80, '_raw');
                      result[i].TagRightsList[j].cardDes1 = result[i].TagRightsList[j].Content;
                      result[i].TagRightsList[j].cardDes2 = result[i].TagRightsList[j].Content_EN;
                    }
                  }
                }
                self.setData({
                  isClassifyRights:true,
                  shopdata:result,
                  // stit: stit,
                  telNum: telNum,
                  TelPhoto: TelPhoto
                })
              }
          }
        }
      })
    },
    //展示详情
    infotog(e) {
      var _this=this
      
      var curindex = e.currentTarget.dataset.index   //当前第几大块
      var indexa = e.currentTarget.dataset.indexa    //点击当前索引
      var curridx = e.currentTarget.dataset.indexa 
      var indexshow = Math.floor(indexa / 4) * 4 + 3 //当前点击项所在行的最后一个索引
      var indexshowT = indexshow >= _this.data.shopdata[curindex].TagRightsList.length ? _this.data.shopdata[curindex].TagRightsList.length - 1: indexshow

      if (_this.data.curindexOld != -1){
        _this.setData({
          [`shopdata[${_this.data.curindexOld}].TagRightsList[${_this.data.indexaOld}].indexshow`]: -1,
          curindex: curindex,
          curridx: curridx,
          [`shopdata[${curindex}].TagRightsList[${indexshowT}].indexshow`]: indexshow,
          itemDetail:_this.data.shopdata[curindex].TagRightsList[indexa],
          isshow:true
        }, function () {
          _this.data.curindexOld = curindex
          _this.data.indexaOld = indexshowT
        })
      } else {
        _this.setData({
          curindex: curindex,
          curridx: curridx,
          [`shopdata[${curindex}].TagRightsList[${indexshowT}].indexshow`]: indexshow,
          itemDetail:_this.data.shopdata[curindex].TagRightsList[indexa],
          isshow:true
        }, function () {
          _this.data.curindexOld = curindex
          _this.data.indexaOld = indexshowT
        })
      }
    },

    infotogOld(e) {
      var _this=this
      var curindex = e.currentTarget.dataset.index
      var indexshow = Math.floor(curindex / 4) * 4 + 3 //当前点击项所在行的最后一个索引
      
      _this.setData({
        curindex: curindex,
        indexshow: indexshow,
        itemDetail:this.data.shopdata[curindex],
        isshow:true
      })
    },

    //切换中英文
    tabswitch(e) {
      var curidx = e.currentTarget.dataset.index
      this.setData({
        curidx: !curidx,
      })
    },
    //打开联系弹框
    contactus(){
      this.setData({
        iscat:true,
      })
    },
    //关闭联系弹框
    closec(){
      this.setData({
        iscat:false,
      })
    },
    //打电话
    freeTell: function(e){
      wx.makePhoneCall({
        phoneNumber: e.currentTarget.dataset.tel
      })
    },
    canvasT() {
      var that = this
      //判断用户是否授权"保存到相册"
      wx.getSetting({
        success(res) {
          //没有权限，发起授权
          if (!res.authSetting['scope.writePhotosAlbum']) {
            wx.authorize({
              scope: 'scope.writePhotosAlbum',
              success() {
                //用户允许授权，保存图片到相册
                that.saveFile()
              },
              fail() {
                //用户点击拒绝授权，跳转到设置页，引导用户授权
                common.showToast("图片保存失败，请开启图片保存权限")
                wx.openSetting({
                  success() {
                    wx.authorize({
                      scope: 'scope.writePhotosAlbum',
                      success() {
                        that.saveFile()
                      },
                    })
                  },
                })
              },
            })
          } else {
            //用户已授权，保存到相册
            that.saveFile()
          }
        },
      })
      //that.saveFile()
    }, 
  
    //保存文件
    saveFile() {
      var that = this
      // console.log(that.data.imgUrl);
      wx.getImageInfo({
        src: that.data.TelPhoto,
        fail(err) {
          console.log(err)
        },
        success(res) {
          console.log(res)
          wx.saveImageToPhotosAlbum({
            filePath: res.path,
            success: function (data) {
              wx.showToast({
                title: '保存成功',
                icon: 'success',
                duration: 2000,
              })
            },
            fail: function (err) {
              console.log(err)
              if (err.errMsg === 'saveImageToPhotosAlbum:fail auth deny') {
                console.log('当初用户拒绝，再次发起授权')
                common.showToast("图片保存失败，请开启图片保存权限")

                wx.openSetting({
                  success(settingdata) {
                    console.log(settingdata)
                    if (settingdata.authSetting['scope.writePhotosAlbum']) {
                      console.log(
                        '获取权限成功，给出再次点击图片保存到相册的提示。'
                      )
                    } else {
                      console.log(
                        '获取权限失败，给出不给权限就无法正常使用的提示'
                      )
                    }
                  },
                })
              }
            },
            complete(res) {
              console.log(res)
            },
          })
        },
      })
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      this.getUserAndMallCardForcustom();
      this.getdata();
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () {

    },

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {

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

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function () {

    },

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function () {

    },

    /**
     * 用户点击右上角分享
     */
    // onShareAppMessage: function () {

    // }
  })
)