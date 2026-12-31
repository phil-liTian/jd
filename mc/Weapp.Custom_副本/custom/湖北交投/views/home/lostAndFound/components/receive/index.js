const { requestPostLostArticle,requestPostClassifyList } = require('../../../../../extra/http/request')
Component({
  data:{
    isShowSelected: false,
    domHeight:0,
    serviceData:{},
    categoryData:[], // 分类数组
    categoryObj:{
      id:'',
      name:'',
    }, // 选中的数据
    desc:'',
    refresherTriggered:true,
    list:[],
    page:{
      pageIndex:1,
      pageSize:20,
    },
    total:0,
    loading: true,
  },
  methods: {
    searchArea (){
      this.setData({ 
        isShowSelected: true,
      })
    },
    clickArea (e){
      // 选择服务区事件
      this.setData({
        serviceData:e.detail,
        isShowSelected: false,
        list:[],
      })
      
      this.getList()
    },
    // 服务区 blur 事件
    blurArea (){
      this.setData({
        isShowSelected: false,
      })
    },
    _getRectAsync (selector) {
      return new Promise((resolve) => {
        const query = wx.createSelectorQuery().in(this)
        query.select(selector).boundingClientRect((rect) => {
          resolve(rect)
        }).exec()
      })
    },
    async getHeight () {
      const rect = await this._getRectAsync('.selected')
      const rect1 = await this._getRectAsync('.search')
      this.setData({
        domHeight: rect.height + rect1.height, // 20为padding值
      })
    },
    // 分类change事件
    bindPickerChange (e){
      const idx = e.detail.value
      this.setData({
        categoryObj:this.data.categoryData[idx],
        list:[],
      })
      this.getList()
    },
    inputChange (){
      this.setData({
        list:[],
      })
      this.getList()
    },
    // 下拉刷新
    async bindrefresherrefresh (){
      this.setData({
        'page.pageIndex':1,
        list:[],
      })
      await this.getList()
      this.setData({
        refresherTriggered:false,
      })
    },
    async getList (){
      const params = {
        ...this.data.page,
        serviceAreaId:this.data.serviceData?.serviceAreaCode,
        desc:this.data.desc,
        categoryId:this.data.categoryObj?.categoryId,
      }
      const {data,totalCount} = await requestPostLostArticle(params)
      let rawList = this.data.list
      this.setData({
        list:[...rawList,...data],
        total:totalCount,
        loading: false,
      })
    },
    // 滚动到底部  翻页
    async bindscrolltolower (){
      if(this.data.list.length>=this.data.total) return
      let pageIndex = this.data.page.pageIndex
      this.setData({
        'page.pageIndex':++pageIndex,
      })
      await this.getList()
    },
    async getClassList (){
      const data = await requestPostClassifyList()
      this.setData({
        categoryData:[{categoryId:'',categoryName:'全部'},...data.map(i=>({categoryId:i.id,categoryName:i.name}))],
      })
    },
  },
  lifetimes:{
    ready (){
      this.getHeight()
    },
    created (){
      this.getList()
      this.getClassList()
    },
  },
})