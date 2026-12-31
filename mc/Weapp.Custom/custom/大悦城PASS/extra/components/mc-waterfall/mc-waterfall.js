// components/mc-head/mc-head.js
const app = getApp()
const common = require('../../../utils/common.js')
Component({

  properties: {
    //标题
    title: {
      type: String,
      value: ''
    },
  },

  data: {
    statusBarHeight: app.globalData.statusBarHeight,
    navigationBarHeight: (app.globalData.statusBarHeight + 44),
    leftArr: [],
    rightArr: [],
    hidden: false,
    tableData: [],//源数据
    loading: false,
    pageIndex: 0,
    isAll: false
  },

  methods: {
    //计算高度
    computedHeight() {
      
    },
    //给数组的每一项安排位置
    planArr() {
      
    },
    //数组乱排序
    sortArr(arr) {
      for (var i = arr.length-1; i >=0; i--) {
            var randomIndex = Math.floor(Math.random()*(i+1)); 
            var itemValue = arr[randomIndex]; 
            arr[randomIndex] = arr[i]; 
            arr[i] = itemValue;
      }
      return arr;
    },
    //获取数据
    getList() {
      if(this.data.isAll || this.data.loading){
        return
      }
      let that = this
      let pageIndex = this.data.pageIndex + 1
      let data = {
        MallID: getApp().globalData.mallId,
        PageIndex: pageIndex,
        PageSize: 20
      }
      this.setData({
        loading: true
      })
      common.invokeAPI(getApp().globalData.domain + 'api/paas-custom/LongPicture/GetLongPictureList', data, {
        successCallback(res)   {
          that.data.pageIndex = pageIndex
          let data = res.d.data
          if(data.length == 0){
            that.setData({
              isAll: true,
              loading: false
            })
            return
          }
          if(data){
            data = that.sortArr(data)
            if(data.length) {
              data.map(item => {
                item.Photo = common.formatImgUrl(item.Photo)
                if (!common.isNullOrEmpty(item.ShopLogo)){
                  item.ShopLogo = common.formatImgUrl(item.ShopLogo)
                }
                item.time = item.ShowTimeStart ? item.ShowTimeStart.split(' ')[0].replace(/-/g, ".") + '-' + item.ShowTimeEnd.split(' ')[0].replace(/-/g, ".") : ''
              })
            }
            that.setData({
              tableData: that.data.tableData.concat(data),
              loading: false
            })      
          }
        }
      })
    },
    //图片加载
    imgLoad(e) {
      var allLoad = true
      this.data.tableData[e.currentTarget.dataset.index].width = e.detail.width
      this.data.tableData[e.currentTarget.dataset.index].height = e.detail.height
      //判断是否全部加载完毕
      this.data.tableData.map(item => {
        if(!item.height){
          allLoad = false
        }
      })
      //校验是否加载完毕
      if(allLoad){
        this.setLongImgArr();
      }
    },
    //设置数组的位置
    setLongImgArr() {
      var that = this
      var sourceArr = this.data.tableData
      var leftArr = []
      var rightArr = []
      //处理数据
      sourceArr.map((item, index) => {
        var leftHeight = that.getHeight(leftArr)//获取左边的高度
        var rightHeight = that.getHeight(rightArr)//获取右边的高度
        if(leftHeight > rightHeight){
          rightArr.push(item)
        }else{
          leftArr.push(item)
        }
      })
      this.setData({
        leftArr: leftArr,
        rightArr: rightArr
      })
    },
    getHeight(arr) {
      if(arr.length == 0)return 0;
      //计算各个位置的高度
      var total = 0
      arr.map((item, index) => {
        var imgHeight = item.height/item.width * 331;
        total += imgHeight
      })
      return total
    },
    //跳转链接
    gotoPage(e){
      if(e.currentTarget.dataset.url){
        common.goRoutePage(e.currentTarget.dataset.url)
      }
    },
  },
  lifetimes: {
    ready() {
      this.getList()
    }
  }
})