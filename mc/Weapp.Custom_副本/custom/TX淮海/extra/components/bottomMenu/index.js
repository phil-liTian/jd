//https://i1.mallcoo.cn/sp_mall/8959o945-6ad8-4d5f-aa38-f1b7b6822b82.png
//     {
//       name: "HOME", //名字
//       url: "", //跳转
//       icon: "", //图标
//     },
import commonBehavior from '../commonBehavior.js'
const common = require('../../../utils/common.js')
const routeMap = {
  HOME:'views/home/index/index',
  EVENT:'views/activity/list/index',
  SHOP:'views/gift/index/index',
  ME:'views/user/center/center',
  GROUP:'views/tuan/index/index',
}
Component({
  behaviors: [commonBehavior],
  properties: {
    menu: {
      type: Array,
      value: [],
    },
    activateColor: {
      //激活颜色
      type: String,
      value: '#ffffff',
    },
    backgroundColor: {
      type: String,
      value: 'linear-gradient(180deg, rgba(0, 0, 0, 0) 0%, #000000 73%);',
    },
  },
  data:{
    menuList: [],
    currentPage:'',
  },
  methods:{
    async getMenu (){
      if(getApp().globalData?.$menu?.length > 0){
        this.setData({menuList:getApp().globalData.$menu})
        return
      }
      const data = {
        MallID: getApp().globalData.mallId,
        Platform: 11,
        AppId: getApp().globalData.appId,
      }
      const {d,m} = await common.invokeAPI(`${getApp().globalData.domain}a/liteapp/api/lapp/gethomepage`,data)
      if(m === 1){
        const res = JSON.parse(d)
        const menu = res?.Page?.BottomMenu?.ItemList || []
        const list = []
        menu.forEach((i,idx)=>{
          list[idx] = {
            name:i.Name,
            icon:common.formatImgUrl(i.Photo),
            url:i.Url,
            page:routeMap[i.Name],
          }
        })
        getApp().globalData.$menu = list
        console.log('list===', list)
        
        this.setData({menuList:list})
      }
    },
    getCurrentPage (){
      const page = getCurrentPages()[getCurrentPages().length - 1].route
      this.setData({currentPage:page})
    },
  },
  async created (){
    await this.getMenu()
    this.getCurrentPage()
  },
})
