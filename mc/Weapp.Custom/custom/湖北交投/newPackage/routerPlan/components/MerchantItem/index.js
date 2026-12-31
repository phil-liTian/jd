const smallDefaultImg = 'https://i1.chudy.cn/sp_mall/8708f5c2-a599-4d8e-a37d-d1dedea4dc9d.png';
const {formatImgUrl} = require('../../utils/imgUtils');
const common = require('../../../../utils/common');
const { frontBaseUrl } = require('../../../../extra/apis/apiConfig');
const typeMap = {
  1: '普通',
  2: '餐饮',
  3: '影院',
  4: 'KTV',
  5: '冰场'
};
Component({
    observers:{
        'item':function(item){
            item.logo = common.formatImgUrl(item.logo);
            this.setData({
              info:item
            })
        }
    },
  properties: {
    item: {
      type: Object,
      value: {}
    }
  },
  data: {
    smallDefaultImg,
    typeMap,
    info:{}
  },
  methods: {
    toDetailPage() {
      const item = this.data.item;
      try {
        const app = getApp()
        const mallId = app.globalData.MallID || app.globalData.mallId
       //跳转店铺详情 globalData.MallID || globalData.mallId
       common.goRoutePage(`${getApp().globalData.domain}${frontBaseUrl}/routerPlanner/merchantDetail?mallId=${mallId}&shopId=${item.id}`)
      } catch (e) {}
    }
  }
});