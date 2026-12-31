const master = require('../../utils/app/master.js')
const common = require('../../utils/common.js')
import {getMemberDiscount} from '../../extra/apis/customV3.js'
Page(
  master.build({
    data: {
      topHeight:0,
      conditios:[{
        name:'楼层',
        isShow:false,
        checked:false,
        items: [{
          itemName:'全部',
          itemDesc:null,
          selected:false,
        },{
          itemName:'B2',
          itemDesc:'B2',
          selected:false,
        },{
          itemName:'B1',
          itemDesc:'B1',
          selected:false,
        },{
          itemName:'L1',
          itemDesc:'L1',
          selected:false,
        },{
          itemName:'L2',
          itemDesc:'L2',
          selected:false,
        },{
          itemName:'L3',
          itemDesc:'L3',
          selected:false,
        },{
          itemName:'L4',
          itemDesc:'L4',
          selected:false,
        }],
      },{
        name:'会员级别',
        isShow:false,
        checked:false,
        items:[{
          itemName:'全部',
          itemDesc:null,
          selected:false,
        },{
          itemName:'至尊卡',
          itemDesc:'ZhiZunKaDiscount',
          selected:false,
        },{
          itemName:'璀璨卡',
          itemDesc:'CuiCanKaDiscount',
          selected:false,
        },{
          itemName:'缤纷卡',
          itemDesc:'BinFenDiscount',
          selected:false,
        }],
      },{
        name:'积分支付',
        isShow:false,
        checked:false,
        items:[{
          itemName:'全部',
          itemDesc:null,
          selected:false,
        },{
          itemName:'可积分支付',
          itemDesc:true,
          selected:false,
        },{
          itemName:'不可积分支付',
          itemDesc:false,
          selected:false,
        }],
      }],
      showMask:false,
      shopList:[],
      sendData:{
        floor:null,
        cardName:null,
        pointPay:null,
        searchKey:'',
      },
      hasNextPage:true,
      pageIndex:1,
      pageSize:10,
    },
    onLoad: function () {
      this.getShopList()
    },
    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function () {
      const {hasNextPage} = this.data
      if (hasNextPage) {
        this.data.pageIndex++
        this.getShopList()
      }
    },

    getShopList () {
      const MallID = getApp().globalData.mallId
      wx.showLoading({
        title:'加载中',
        mask:true,
      })
      const {sendData} = this.data || {}
      const params = {
        MallID,
        pageIndex:this.data.pageIndex,
        pageSize:this.data.pageSize,
        queryModel: sendData,
      
      }
      getMemberDiscount(params).then(res => {
   
        wx.hideLoading()
        const list = res.d.data.data
        const totalCount = res.d.data.totalCount

        const shopList= [...this.data.shopList,...list]
        if (shopList.length >= totalCount) {
          this.setData({
            hasNextPage:false,
          })
        } else {
          this.setData({
            hasNextPage:true,
          })
        }
          
        this.setData({
          shopList,
        })
      })
     
    },
    inputConfirm (e) {
      const value = e.detail.value
      this.data.sendData.searchKey = value
      this.data.shopList = []
      this.setData({
        sendData:this.data.sendData,
        pageIndex:1,
      })
      this.getShopList()

    },
    selectCondition (e) {
      const {index,name} = e.currentTarget.dataset

      const {conditios} = this.data
      const isShow = conditios[index].isShow
      console.log('isShow', isShow)
      for (const item of conditios) {
        item.isShow = false
      }
      conditios[index].isShow = !isShow
      this.setData({
        showMask:!isShow,
      })
      this.setData({
        conditios:this.data.conditios,
      })
    },
    searchClick:common.throttle(function (e){
      this.data.shopList = []
      const value = e.detail.value
      let {sendData} = this.data
      sendData.searchKey = value
      this.setData({
        sendData,
        pageIndex:1,
      })
      this.getShopList()
    },50),
   
    selChilditem (e) {
      const {index,idx,item} = e.currentTarget.dataset
      const {conditios} = this.data
      this.data.shopList = []
      for (const ele of conditios[index].items) {
        ele.selected = false
      }
   
      conditios[index].items[idx].selected =true
      conditios[index].checked = true
      conditios[index].name = conditios[index].items[idx].itemName
      // if (conditios[index].name == '全部' && index == 0) {
      //   conditios[index].name = '楼层';
      //   conditios[index].checked = false
      // }

      // if (conditios[index].name == '全部' && index == 1) {
      //   conditios[index].name = '会员级别';
      //   conditios[index].checked = false
      // }

      // if (conditios[index].name == '全部' && index == 2) {
      //   conditios[index].name = '积分支付';
      //   conditios[index].checked = false
      // }
      const {sendData} = this.data

      if(index == 0) {
        sendData.floor = conditios[0].items[idx].itemDesc
      }
      if(index == 1) {
        sendData.cardName = conditios[1].items[idx].itemDesc
      }
      if(index == 2) {
        sendData.pointPay = conditios[2].items[idx].itemDesc
      }
      
      conditios[index].isShow = false
      this.setData({
        sendData,
        conditios,
        showMask:false,
        pageIndex:1,
      })
      this.getShopList()
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () {
     
    },

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {},

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function () {},

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function () {},

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function () {},

   
   
  })
)
