import common from '../../../utils/common.js'
Component({
  /**
   * 组件的属性列表
   */
  properties: {
    isShow:{
      type:Boolean,
      value:false
    },
    actId:{
      type:String,
      value:''
    }
  },

  /**
   * 组件的初始数据
   */
  data: {
    shareNumInfo:{},
    pageIndex:1,
    pageSize:10,
    hasNextPage:false,
    shareRecord:[]
  },
  ready() {
    this._getRecord()
    this._getShareNum()
  },
  /**
   * 组件的方法列表
   */
  methods: {
    _getRecord () {
      const params = {
        MallID: getApp().globalData.mallId,
        ActivityId:this.data.actId,
        pageIndex:this.data.pageIndex,
        pageSize:this.data.pageSize
      }
      common.invokeAPI(`${getApp().globalData.domain}api/customv3/XTD/StyleInviteNew/GetShareRecord`,params,{
        successCallback:res => {
          console.log('分享记录',res)
          const list = res.d?.data?.data || []
          const shareRecord = [...this.data.shareRecord,...list]
          for (const item of shareRecord) {
            item.ReceiverAvatar = common.formatImgUrl(item.ReceiverAvatar,86, 86,1, 100, '_raw')
            item.ReceiveTime = common.dateFormat(item.ReceiveTime,'yyyy/MM/dd HH:mm')
          }
          const totalCount = res.d.data.totalCount
          this.setData({
            shareRecord
          })
          if (this.data.shareRecord.length >= totalCount) {
            this.setData({
              hasNextPage:false
            })
          } else {
            this.setData({
              hasNextPage:true
            })
          }
        }
      })
    },
    _getShareNum () {
      const params = {
        MallID: getApp().globalData.mallId,
        ActivityId:this.data.actId
      }
      common.invokeAPI(`${getApp().globalData.domain}api/customv3/XTD/StyleInviteNew/GetShareRecordCount`,params,{
        successCallback:res => {
          console.log('分享人数',res)
          const shareNumInfo = res.d?.data || {}
          this.setData({
            shareNumInfo
          })
        }
      })
    },
    closeClick () {
      this.triggerEvent('closeCallback')
    }
  },
})
