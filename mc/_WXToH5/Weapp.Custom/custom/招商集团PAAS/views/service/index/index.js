const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const {getCustomConfig} = require('../../../extra/apis/common')
const youhaoList = {
  '公众友好':'https://i1.mallcoo.cn/sp_mall/8dad9125-7f2d-4e8e-bcfd-a4eb0121c950.png',
  '轮椅友好':'https://i1.mallcoo.cn/sp_mall/8bab9fbc-2a18-43ca-8a9f-fbf7e0c12df9.png',
  '游客友好':'https://i1.mallcoo.cn/sp_mall/83a0964d-a857-4cfd-804a-364915f0897b.png',
  '儿童友好':'https://i1.mallcoo.cn/sp_mall/87a59129-831b-4bd5-ae3b-1b78870cee56.png',
  '育婴友好':'https://i1.mallcoo.cn/sp_mall/83a3je52-5452-4770-af5e-720eafc8435f.png',
  '宠物友好':'https://i1.mallcoo.cn/sp_mall/81a290c2-94f5-4360-80d1-c3bdc4448d26.png',
  '女士友好':'https://i1.mallcoo.cn/sp_mall/86a39625-be26-4c5f-8a51-92ee0b314306.png',
  '绅士友好':'https://i1.mallcoo.cn/sp_mall/85a09437-97bd-40a7-b2b1-036992d1969b.png',
  '商务友好':'https://i1.mallcoo.cn/sp_mall/86a59c5e-b59c-4253-acb4-275bb7d3bb15.png',
  '乐龄友好':'https://i1.mallcoo.cn/sp_mall/8ba99607-68a2-4ac9-9ed1-8b669eecc601.png',
  '粉丝友好':'https://i1.mallcoo.cn/sp_mall/80a394e6-8434-4a25-b9ed-b66ae0a663b6.png',
  '运动友好':'https://i1.mallcoo.cn/sp_mall/80a69fe1-8f75-4c1c-aeb5-ef1771b4e120.png',
  '拥军友好':'https://i1.mallcoo.cn/sp_mall/8aa29075-a76b-4b03-aa78-b7192b0c5ba4.png',
}
// 友好设施 serviceName → 埋点标识码映射
const youhaoCodeMap = {
  '公众友好':'3526ed',
  '轮椅友好':'e4e4f7',
  '游客友好':'909189',
  '儿童友好':'9153b5',
  '育婴友好':'85ed1e',
  '宠物友好':'753fdb',
  '女士友好':'a86bb2',
  '绅士友好':'0106af',
  '商务友好':'083271',
  '乐龄友好':'a89ffd',
  '粉丝友好':'017e20',
  '运动友好':'6a95dc',
  '拥军友好':'adf885',
}
const customDataKey = {
  //电话配置项的key
  customerPhone: 'phone',
  customerTime:'time',
  customerTitle:'title',
  orderPhone:'phone',
  orderTitle:'title',
}
const removeImgSize =  (url)=> {
  if (!url || typeof url !== 'string') return url
  return url.replace(/(\|\d+)+$/, '')
}
Page(master.build({
  data:{
    gongLve:`${getApp().globalData.domain}a/content/${getApp().globalData.mallId}/service/index`,
    zuLin:`${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/Lease/Index`,
    showHotlinePopup: false,
    btnList:[{
      icon:'https://i1.mallcoo.cn/sp_mall/8b94x96a-b224-43c6-8cdb-229b11b4df67.png',
      name:'首页',
      url:`${getApp().globalData.domain}a/home/${getApp().globalData.mallId}`,
    },
    {
      icon:'https://i1.mallcoo.cn/sp_mall/879ex4d6-2922-4e7d-b2f5-7c5010615510.png',
      name:'品牌',
      url:`${getApp().globalData.domain}a/home/${getApp().globalData.mallId}/shop/list`,
    },
    {
      icon:'https://i1.mallcoo.cn/sp_mall/8c95xd16-a93b-4184-a3e0-2b73e9dd1e73.png',
      name:'',
      url:`${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/Right/Privilege`,
    },
    {
      icon:'https://i1.mallcoo.cn/sp_mall/849dx31f-8381-4416-ad98-2be0de1bf4ac.png',
      name:'服务',
      url:'',
    },
    {
      icon:'https://i1.mallcoo.cn/sp_mall/889axced-d62d-4138-bfd5-dc380354ab90.png',
      name:'我的',
      url:`${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/center`,
    }],
    // 弹框背景图，请替换为实际 CDN 地址
    hotlineBgImg: 'https://i1.mallcoo.cn/sp_mall/8d9au31d-5edc-41a1-99f6-aee4bfb684b4.png',
    hotlineList: [
      {
        name: '客服台-C区',
        time: '(10:00~22:00)',
        phone: '400-902-9988',
        icon: 'https://i1-bms.cmsk1979.com/sp_mall/8ec37bdc-a6cd-47ef-a6e5-5226697936d5.png',
      },
      {
        name: '客服台-D区',
        time: '(10:00~22:00)',
        phone: '400-902-8888',
        icon: 'https://i1-bms.cmsk1979.com/sp_mall/8ec37bdc-a6cd-47ef-a6e5-5226697936d5.png',
      },
      // {
      //   name: '客服台-B1',
      //   time: '(10:00~22:00)',
      //   phone: '400-902-6666',
      //   icon: 'https://i1-bms.cmsk1979.com/sp_mall/8ec37bdc-a6cd-47ef-a6e5-5226697936d5.png',
      // },
      // {
      //   name: '24小时系统电话',
      //   time: '',
      //   phone: '400-812-1111',
      //   icon: 'https://i1-bms.cmsk1979.com/sp_mall/8ec37bdc-a6cd-47ef-a6e5-5226697936d5.png',
      // },
      // {
      //   name: '招商蛇口全国客户投诉监督热线',
      //   time: '',
      //   phone: '400-861-1978',
      //   icon: 'https://i1-bms.cmsk1979.com/sp_mall/8ec37bdc-a6cd-47ef-a6e5-5226697936d5.png',
      // },
      // {
      //   name: '属地交警支队服务客服热线',
      //   time: '',
      //   phone: '400-902-3333',
      //   icon: 'https://i1-bms.cmsk1979.com/sp_mall/8ec37bdc-a6cd-47ef-a6e5-5226697936d5.png',
      // },
      // {
      //   name: '属地出所报警电话',
      //   time: '',
      //   phone: '400-902-5555',
      //   icon: 'https://i1-bms.cmsk1979.com/sp_mall/8ec37bdc-a6cd-47ef-a6e5-5226697936d5.png',
      // },
    ],
    btns:[
      {
        name:'服务热线',
        icon:'https://i1-bms.cmsk1979.com/sp_mall/8ec37bdc-a6cd-47ef-a6e5-5226697936d5.png',
        url:'',
        isHotline: true,
      },
      {
        name:'礼品包装',
        icon:'https://i1-bms.cmsk1979.com/sp_mall/8bc8725b-1a68-4eca-b5ed-74e594201ccc.png',
        url:'',
      },
      {
        name:'意见反馈',
        icon:'https://i1-bms.cmsk1979.com/sp_mall/81c070f1-cf42-4ba3-9c3e-1007c86374cd.png',
        url:`${getApp().globalData.domain}a/home/${getApp().globalData.mallId}/Feedback/List`,
      },
      {
        name:'有奖问卷',
        icon:'https://i1-bms.cmsk1979.com/sp_mall/85c87594-46a2-4ab4-960e-30302b1cfb07.png',
        url:'',
      },
    ],
  },
  onShow () {
    this.getyouhaoData()
  },
  onLoad (options){
    console.log(options, 'options')
    this.getHomeData()
    this.setData({
      showHotlinePopup:!!options.showHotlinePopup,
    })
  },
  // 获取首页主题数据
  async getHomeThemeData (type){
    const {d:{bizCode,data:{configValuesJson}}} = await getCustomConfig({key: 'zsThemeMap',MallID:12080})
    if(bizCode == 1){
      const res = JSON.parse(configValuesJson || '{}')
      const currentTheme = {}
      for(const k in  res){
        if(k.endsWith(`_${type}`)){
          const key = k.replace(`_${type}`,'')
          currentTheme[key] = res[k]
        }
      }
      currentTheme.bottomBarThreeIcon = common.formatImgUrl(removeImgSize(currentTheme.bottomBarThreeIcon), 111, 153, 4, 100, '_raw')
      currentTheme.bottomBarForeIcon = common.formatImgUrl(removeImgSize(currentTheme.bottomBarForeIcon), 111, 153, 4, 100, '_raw')
      return {...currentTheme}
    }
    return {}
  },
  //获取首页配置数据
  async getHomeData (){
    const {d:{bizCode,data:{configValuesJson}}} = await getCustomConfig({key: 'zsHomeConfig'})
    if(bizCode == 1){
      const config = JSON.parse(configValuesJson || '{}')
      const currentHomeConfig = await this.getHomeThemeData(config.skinType)
      const btnList = this.data.btnList
      btnList[2].icon = currentHomeConfig.bottomBarThreeIcon
      btnList[3].icon = currentHomeConfig.bottomBarForeIcon
      const btns = this.data.btns
      btns[1].url = config.serviceGift?.Url
      btns[3].url = config.serviceReward?.Url
      //收集 客服电话  和 其他电话信息 
      const obj1 = {}
      const obj2 = {}
      for(let k in config){
        const str = k.charAt(k.length - 1)
        const key = k.slice(0, -1) // 做映射用 统一数据的key值

        if(k.startsWith('customer')){
          //customDataKey
          (obj1[str] ??= {})[customDataKey[key]] = config[k]
        }
        if(k.startsWith('order')){
          (obj2[str] ??= {})[customDataKey[key]] = config[k]
        }
      }
      const customers = Object.values(obj1).map(i=>{
        return {
          ...i,
          isCall:true,
          icon:'https://i1.mallcoo.cn/sp_mall/8fadc931-9487-4097-a99a-4b5fe22598ce.png',
        }
      }).filter(i=>i.phone)
      const order = Object.values(obj2).map(i=>({...i,icon:'https://i1.mallcoo.cn/sp_mall/82aac80d-8e6e-470b-b436-ae8eb82129c4.png'})).filter(i=>i.phone)
      const arr = [...customers,...order] // 过滤掉没有电话的数据
      this.setData({
        btnList,
        btns,
        phonesList: arr,
      })
    }
  },
  async getyouhaoData (){
    let {d:{bizCode,data}} = await common.invokeAPI(`${getApp().globalData.domain}api/paas-custom/ServiceConfig/GetServiceConfigByMallId`,{
      mallId:getApp().globalData.mallId,
    })
    if(bizCode === 1){
      data = data.map(i=>{
        const bg = youhaoList[i.serviceName]
        const code = youhaoCodeMap[i.serviceName] || i.serviceName
        return {...i,bg,code}
      })
      this.setData({youhao:data})
    }
  },
  handleBtnClick (e) {
    const isHotline = e.currentTarget.dataset.isHotline
    if (isHotline) {
      this.setData({ showHotlinePopup: true })
    } else {
      this.tapProxy(e)
    }
  },
  openHotlinePopup () {
    this.setData({ showHotlinePopup: true })
  },
  stopPropagation () { return false },
  closeHotlinePopup () {
    this.setData({ showHotlinePopup: false })
  },
  callPhone (e) {
    const {phone,iscall} = e.currentTarget.dataset
    if(!phone) return 
    if(iscall){
      wx.makePhoneCall({ phoneNumber: phone })
    }else{
      this.copyContent(phone)
    }
  },
  copyContent (content) {
    if (!content && content !== 0) {
      wx.showToast({ title: '复制内容不能为空', icon: 'none' })
      return
    }
    wx.setClipboardData({
      data: String(content),
      success () {
        wx.showToast({ title: '复制成功', icon: 'success' })
      },
      fail () {
        wx.showToast({ title: '复制失败，请重试', icon: 'none' })
      },
    })
  },
}))