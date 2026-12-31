const {requestPostClassifyList,requestPostLostProperty,requestPostCheckImage,requestPostCheckContent} = require('../../../../../extra/http/request.js')
const {uploadImage} = require('../../../../../extra/apis/upload.js')
const common = require('../../../../../utils/common')
Component({
  data:{
    isShowForm:true,
    name:'',
    id:0,
    serviceArea:{
      serviceAreaName:'',
      serviceAreaCode:'',
    },// 服务区
    category:{
      categoryId:'',
      categoryName:'',
    },// 类别
    address:'',
    time:'',// 丢失时间
    desc:'',
    categoryData:[],// 分类选项
    imgs:[],// 图片
    photos:[],
  },
  methods:{
    message ({icon='error',title,duration=2000}){
      wx.showToast({
        title:title,
        icon,
        duration,
      })
    },
    bindPickerChange (e){
      const idx = e.detail.value
      this.setData({
        category:this.data.categoryData[idx],
      })
    },
    // 判断时间是否在 三个月内
    isInThreeMonths (dateStr) {
      const now = new Date()
      const target = new Date(dateStr)
      const threeMonthAgo = new Date()
      threeMonthAgo.setMonth(now.getMonth() - 3)
      // 只比较日期部分
      return target >= threeMonthAgo && target <= now
    },
    async onSubmit (){
      if(!this.data.category.categoryId){
        return this.message({title:'物品分类不能为空',icon:'none'})
      }else if(!this.data.serviceArea.serviceAreaCode){
        return this.message({title:'服务区不能为空',icon:'none'})
      }else if(!this.data.desc){
        return this.message({title:'物品描述不能为空',icon:'none'})
      }else if(!this.isInThreeMonths(this.data.time)){
        return this.message({title:'遗失日期必须在三个月内',icon:'none'})
      }
      const params = { 
        id:0,
        serviceAreaId:this.data.serviceArea.serviceAreaCode,
        serviceAreaName:this.data.serviceArea.serviceAreaName,
        customerServiceMobile:this.data.serviceArea.contactNumber,
        time:this.data.time,
        address:this.data.address,
        desc:this.data.desc,
        photos:this.data.photos,
        ...this.data.category,
      }
      //校验文字 是否敏感
      await requestPostCheckContent({content:this.data.desc,openid:common.getCookie('_mnp_openid') || ''},{},getApp().globalData.appId)
      const {id,orderNo} = await requestPostLostProperty(params)
      wx.redirectTo({
        url: `/views/home/lostAndFound/registrationResult/index?orderNo=${orderNo}&id=${id}`,
      })
    },
    // 选择时间
    bindDateChange (e){
      const val = e.detail.value
      this.setData({
        time:val,
      })
    },
    showFuwu (){
      this.setData({
        isShowForm :false,
      })
    },
    // 选择服务区
    clickArea (e){
      // 选择服务区事件
      this.setData({
        serviceArea:e.detail,
        isShowForm: true,
      })
    },
    // 服务区 blur 事件
    blurArea (){
      this.setData({
        isShowForm: false,
      })
    },
    // 转换图片文件
    formatFile(filePath,type){
      return new Promise((resolve,reject)=>{
        const fs = wx.getFileSystemManager()
        fs.readFile({
          filePath,
          encoding:type, // base64 或 'binary'
          success: res => {
            resolve(res.data)
          },
          fail(err){
            reject(err)
          }
        })
      })

    },
    uploadFile (){
      wx.getSetting({
        success: res => {
          // 检查相机权限
          if (!res.authSetting['scope.camera']) {
            wx.authorize({
              scope: 'scope.camera',
              success: () => {
                this.chooseAndUploadImage()
              },
              fail: () => {
                wx.showModal({
                  title: '提示',
                  content: '请在设置中允许使用相机权限，否则无法拍照上传图片',
                  showCancel: false,
                })
              },
            })
          } else {
            this.chooseAndUploadImage()
          }
        },
      })
    },
    chooseAndUploadImage () {
      wx.chooseMedia({
        count: 1,
        mediaType: ['image'],
        sourceType: ['album', 'camera'],
        success: async (res) => {
          try{
            const tempFilePath = res.tempFiles[0].tempFilePath
            const base64 = await this.formatFile(tempFilePath,'base64')
            // 校验图片
            await requestPostCheckImage({file:base64},{},getApp().globalData.appId)
            const {fullPath} = await uploadImage(tempFilePath,{
              folder: 'sp_mall',
            })
            const imgs = this.data.photos
            imgs.push(fullPath)
            this.setData({
              photos:imgs,
            })
          }catch(e){
            const {bizCode,msg} = e
            if(bizCode===87014){
              wx.showToast({
                title: '图片中含有内含有敏感信息，禁止上传',
                icon: 'error',
                duration: 3000
              })
            }else{
              this.message({title:msg,icon:'error'})
            }
          }
        },
      })
    },
    // 删除照片
    delImage (e){
      const item = e.currentTarget.dataset.item
      const list = this.data.photos.filter(i=>i !== item)
      this.setData({
        photos:list,
      })
    },
    getTodayData (){
      const now = new Date()
      const time = now.toISOString().split('T')[0]
      this.setData({
        time,
      })
    },
    async getClassList (){
      const data = await requestPostClassifyList()
      this.setData({
        categoryData:data.map(i=>({categoryId:i.id,categoryName:i.name})),
      })
    },
    // 跳转我的失物
    toList (){
      common.saAddEventArg({
        eventarg: '448b49'
      })
      wx.navigateTo({
        url: '/views/home/lostAndFound/foundList/index',
      })
    },
    // 预览
    previewImage (e) {
      const index = e.currentTarget.dataset.index
      const urls = this.data.photos
      wx.previewImage({
        current: urls[index],
        urls: urls,    
      })
    },
  },
  lifetimes: {
    attached () {
      this.getTodayData()
      this.getClassList()
    },
  },
})