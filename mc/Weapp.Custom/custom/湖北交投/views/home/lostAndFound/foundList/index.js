const master = require('../../../../utils/app/master.js')
const { requestPostMyLostItem,requestPostCancelOrder } = require('../../../../extra/http/request')
Page(
  master.build({
    data: {
      showModal: false,
      modalContent: '确定取消订单吗？',
      refresherTriggered:false,
      bottomHeight:0,
      tabs:[{
        label:'全部',
        value:'',
      },
      {
        label:'已找到',
        value:1,
      },
      {
        label:'未找到',
        value:-1,
      }],
      currentTab:'',
      navigationBarHeight: (getApp().globalData.statusBarHeight + 44),
      list:[],
      rawList:[],
      currentOrderId:{},
    },
    async onLoad (){
      this.safeAreaHandle()
    },
   async onShow(){
      await this.getList()
      const list = this.getClassList(this.data.currentTab)
      this.setData({
        list,
      })
   },
    async safeAreaHandle () {
      let { screenHeight, pixelRatio, safeArea: { bottom } } = await wx.getWindowInfo()
      this.setData({
        bottomHeight: (screenHeight - bottom) * pixelRatio,
      })
    },
    changeTab (e) {
      const item =  e.currentTarget.dataset.item
      const list = this.getClassList(item.value)
      this.setData({
        currentTab:item.value,
        list,
      })
    },
    async getList (){
      const data = await requestPostMyLostItem()
      const orderStatusMap = {
        '1': '正常',
        '2': '关闭',
        '-2':'管理员取消',
        '-1':'已取消',
      }
      const res = data.map(i=>({
        ...i,
        lostArticleStatusName:i.lostArticleStatus ===-1?'未找到':'已找到',
        orderStatusName: orderStatusMap[i.orderStatus],
      }))
      this.setData({
        rawList:res,
      })
      console.log(res)
    },

    // 下拉刷新
    async bindrefresherrefresh (){
      await this.getList()
      const list = this.getClassList(this.data.currentTab)
      this.setData({
        refresherTriggered:false,
        list,
      })
    },
    getClassList (type){
      const list = this.data.rawList
      if(type){
        return list.filter(i=>i.lostArticleStatus === type)
      }
      return list
    },
    cancelOrder (e){
      const {id} =  e.currentTarget.dataset.item
      this.setData({ showModal: true,currentOrderId:id })
    },
    onCancelModal () {
      this.setData({ showModal: false })
    },
    async onConfirmModal () {
      try{
        this.setData({ showModal: false })
        await requestPostCancelOrder({id:this.data.currentOrderId})
        await this.getList()
        const list = this.getClassList(this.data.currentTab)
        this.setData({
          list,
        })
        wx.showToast({
          title:'取消成功',
          icon:'success',
        })
      }catch(e){
        console.log(e)
      }
    },
    toInfo (e){
      const id = e.currentTarget.dataset.id
      wx.navigateTo({
        url:'/views/home/lostAndFound/registrationDetail/index?id='+id,
      })
    },
  })
)
