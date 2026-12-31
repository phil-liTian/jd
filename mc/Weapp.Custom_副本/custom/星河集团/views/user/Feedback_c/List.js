// views/home/Feedback/List.js
const master = require("../../../utils/app/master.js");
const common = require("../../../utils/common.js");
const api = require('../../../utils/config/api.js');
const app = getApp()

Page(master.build({
  /**
   * 页面的初始数据
   */
  data: {
    navigationBarHeight: getApp().globalData.statusBarHeight + 44,
    isIos: getApp().globalData.isIos || false,
    messageList: [],
    photosList: [{ src: '' }, { src: '' }, { src: '' }],
    isShowPhotos: false,
    textareaVal: '', //输入框内容
    loading: false,
    scrollTop: 0,
    textareaLine:'',
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function() {
    this.getList();
  },

  getList: function(){
    let loading = this.data.loading;
    if(loading){return;}
    let self = this;
    let postdata = {
      MallID: getApp().globalData.mallId,
    }
    loading = true;

    common.invokeAPI(api.ApiRootUrl_Home +  "Feedback/GetList", postdata, {
      successCallback: function (res) {
        let list = res.d.List;
        let scrollTop = 0;
        for(var i in list){
          if (list[i].IsReply){
            list[i].position = "left";
            if(i==0){
              list[i].Content = '您好，欢迎登录。您可以留下宝贵意见，我们将在24小时内给予回复。如果需要得到即时反馈，请拨打客服热线：400-8833632。'
            }
          }else{
            list[i].position = "right";
          }
          let photoList = list[i].PhotoList;
          let rePhotoList = list[i].RePhotoList;
          if (photoList && photoList.length>0){
            list[i].PhotoListBig = [];
            for (var n in photoList){
              list[i].PhotoListBig.push(common.formatImgUrl(photoList[n].Url, 750, 750, 0, 100, '_raw'));
              list[i].PhotoList[n].Url = common.formatImgUrl(photoList[n].Url, 150, 150, 0, 100, '_raw');
            }
          }
          if (rePhotoList && rePhotoList.length > 0) {
            list[i].RePhotoListBig = [];
            for (var n in rePhotoList) {
              list[i].RePhotoListBig.push(common.formatImgUrl(rePhotoList[n].Url, 750, 750, 0, 100, '_raw'));
              list[i].RePhotoList[n].Url = common.formatImgUrl(rePhotoList[n].Url, 150, 150, 0, 100, '_raw');          
            }
          }
        }
        console.log(JSON.stringify(list))
        scrollTop = list.length * 1000;
        loading = false;
        self.setData({
          messageList: list,
          scrollTop: scrollTop,
          loading: loading
        })
      },
      errorCallback: function (res) {
        wx.showToast({
          icon: 'none',
          duration: 2000,
          title: res.e ? res.e : res.errMsg
        });
      }
    });
  },

  imgPreview: function (e) {
    common.imgPreview(e);
  },

  // 上传图片
  uploadimg(e) {
    var that = this
    var idx = e.currentTarget.dataset.idx
    var photosList = that.data.photosList
    wx.chooseImage({
      count: 1,
      sizeType: ['original', 'compressed'],
      sourceType: ['album', 'camera'],
      success(res) {
        // tempFilePath可以作为img标签的src属性显示图片
        const tempFilePath = res.tempFilePaths[0];
        wx.getFileSystemManager().readFile({
          filePath: tempFilePath,//选择图片返回的相对路径
          encoding: 'base64', //编码格式
          success: function (res) {
            var base64 = res.data;
            common.uploadBase64(null, 'sp_mall', 'data:image/jpg;base64,' + base64, {
              successCallback: function (res) {
                let imgUrl = 'sp_mall/' + res.filePath;
                photosList[idx].src = tempFilePath;
                photosList[idx].imgUrl = imgUrl;
                that.setData({
                  photosList: photosList
                })
              },
              errorCallback: function (res) {
                console.log(res);
              }
            })
          }
        });
      },
    })
  },
  // 删除图片
  delphoto(e) {
    var that = this
    var idx = e.currentTarget.dataset.idx
    var photosList = that.data.photosList
    photosList[idx].src = '';
    photosList[idx].imgUrl = "";
    that.setData({
      photosList: photosList,
    })
  },
  showPhotos() {
    this.setData({
      isShowPhotos: !this.data.isShowPhotos,
    })
  },
  //发送
  sendup() {
    let that = this;
    let messageList = this.data.messageList
    let textareaVal = this.data.textareaVal
    let photosList = this.data.photosList
    const scrollTop = this.data.scrollTop
    if (common.isNullOrEmpty(textareaVal) || textareaVal.length < 5){
      wx.showToast({
        icon: 'none',
        duration: 2000,
        title: "请填写至少5个字"
      });
      return;
    }
    let photo = "";
    for (var i in photosList){
      if (!common.isNullOrEmpty(photosList[i].imgUrl)){
        photo += photosList[i].imgUrl + ","
      }
    }
    let postdata = {
      MallID: getApp().globalData.mallId,
      Content: textareaVal,
      Photo: photo
    }
    common.invokeAPI(api.ApiRootUrl_Home +  "Feedback/PostFeedback", postdata, {
      successCallback: function (res) {
        that.getList();
        textareaVal = ''
        photosList = [{ src: '', imgUrl: '' }, { src: '', imgUrl: '' }, { src: '', imgUrl:'' }]
        that.setData({
          messageList: messageList,
          textareaVal: textareaVal,
          photosList: photosList,
          isShowPhotos: false,
          scrollTop: scrollTop + 10000,
        })
      },
      errorCallback: function (res) {
        wx.showToast({
          icon: 'none',
          duration: 2000,
          title: res.e ? res.e : res.errMsg
        });
      }
    });
  },
  // 键盘输入
  bindinput(e) {
    const textareaVal = e.detail.value
    this.setData({
      textareaVal: textareaVal,
    })
  },
  lowerThreshold(e) {
    //console.log(e)
    //console.log(this.data.scrollTop)
  },
}))
