// formePackage/components/shopcar/index.js
import {debounce} from '../../utils/utils';
Component({
  /**
   * 组件的属性列表
   */
  properties: {
    shopList: {
      type: Array,
      value: [],
      observer: function (newVal, oldVal) {
        let list = [];
        let buyList = [];
        let price = 0;
        newVal.forEach(item => {
          if (item.isBuy != 1) {
            list.push({
              ...item,
              check: true
            })
            price = (Number(price) + (item.price || 0)).toFixed(0);
          }else{
            buyList.push({
              ...item,
              check: true
            })
          }
          
        })
        let shopLength = list.length;
        this.setData({
          shopLength:shopLength,
          list: list || [],
          price: price || 0,
          buyList:buyList || [],
        })
      }
    },
    shopIsShow: {
      type: Boolean,
      value: false,
    }
  },

  /**
   * 组件的初始数据
   */
  data: {
    buyList:[],
    list: [],
    price: 0,
    shopLength:0,
  },

  /**
   * 组件的方法列表
   */
  methods: {
    cancelCheck({
      currentTarget
    }) {
      let {
        index
      } = currentTarget.dataset;
      let item = this.data.list[index];
      let price = this.data.price || 0;
      let shopLength = this.data.shopLength || 0;
      if (item.check) {
        item.check = false;
        shopLength = shopLength - 1;
        if (item.isBuy != 1) {
          price = (Number(price) - (item.price || 0)).toFixed(0);
        }
      } else {
        item.check = true;
        shopLength = shopLength + 1;
        if (item.isBuy != 1) {
          price = (Number(price) + (item.price || 0)).toFixed(0);
        }
      }
      let _list = `list[${index}]`
      this.setData({
        [_list]: item,
        price: price || 0,
        shopLength:shopLength || 0,
      })

    },
    toClothDetail({
      currentTarget
    }) {
      let {
        index
      } = currentTarget.dataset;
      let item = this.data.list[index];
      if (!item.miniappModelFileUrl) return;
      wx.navigateTo({
        url: '../../pages/j_share/index',
        success: (res)=> {
          // 通过 eventChannel 向被打开页面传送数据
          res.eventChannel.emit('shop', { ...item })
        }
      })
    },
    closeShopCar(){
      this.triggerEvent('closeShopCar')
    },
    submitShopCar:debounce(function(e){
      let orderList = this.data.list.filter(item=>item.check == true);
      if(orderList.length == 0){
        wx.showToast({
          title: '请选择至少一件商品',
          icon:'none',
        })
        return
      };
      this.triggerEvent('submitShopCar',{
        orderList:[...orderList,...this.data.buyList],
        price:this.data.price || 0
      })
    }),
      
  }
})