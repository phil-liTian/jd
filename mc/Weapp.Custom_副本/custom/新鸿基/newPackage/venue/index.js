// newPackage/user/centerTransfer/index.js
const master = require('../../utils/app/master.js')
const common = require('../../utils/common.js')
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      venueList: [
       
      ],
      hasNextPage:false,
      pageIndex:1,
      pageSize:10,
      orderListUrl: `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/XHJ/appointmentOrder`,
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function() {
      this.getVenueList()
     
    },

     /**
     * 页面上拉触底事件的处理函数
     */
     onReachBottom: function() {
      const {hasNextPage} = this.data;
      if (hasNextPage) {
        this.data.pageIndex++
        this.getVenueList()
      }
     },
    async getVenueList () {
      const params = {
        pageIndex:this.data.pageIndex,
        pageSize:this.data.pageSize,
        MallID:getApp().globalData.mallId
      }
      const {d:{data}} = await common.invokeAPI(`${getApp().globalData.domain}api/customv3/IFC/GetVenueList`,params)
      console.log("场馆列表",data)
      const list = data.data;
      const venueList = [...this.data.venueList,...list];
      for (const item of venueList) {
        item.listImage = common.formatImgUrl(item.listImage,686,320,1,100,'png')
      }
      this.setData({
        venueList
      })
      if (list.length < this.data.pageSize ) {
        this.setData({
          hasNextPage:false
        })
      } else {
        this.setData({
          hasNextPage:true
        })
      }
    },
    async getMallCard() {
      const params = {
        MallId:getApp().globalData.mallId
      }
      const {d} = await common.invokeAPI(`${getApp().globalData.domain}api/user/MallCard/Get`,params)
      const CardTypeID = d?.CardTypeID;
      return new Promise((resolve, reject) => {
        resolve(CardTypeID)
      })
    },
    async goDetail(e) {
      const CardTypeID = await this.getMallCard()
      const {item} = e.currentTarget.dataset;
      if (item.venueStatus != 1) {
        common.showToast('已约满，请选择其他场馆')
        return;
      }
      if (!item.mallCardIDs.includes(CardTypeID)) {
        common.showToast('卡等级不符')
        return;
      }
      
      const id = item.id
      const url = `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/XHJ/venueDetail?id=${id}`

      common.goRoutePage(url)
    },
    
   
  }),
)
