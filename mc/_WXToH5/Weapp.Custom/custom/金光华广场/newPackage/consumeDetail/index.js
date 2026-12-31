const common = require('../../utils/common.js')
const master = require('../../utils/app/master.js')

Page(
  master.build({
    data:{
      detail:{},
      pageIndex:1,
      pageSize:3,
      consumeList:[],
      storecardInfo:{}
      
    },
    onLoad () {
      const detail = JSON.parse(this.options?.detail) || {}
      this.setData({
        detail
      })
      this._getcardBalance()
      this._getConsumeDetail()
    },
    _getcardBalance () {
      const {detail} = this.data;
      const params = {
        MallID: getApp().globalData.mallId,
        tradeNo:detail.cardorderno,
        storeCardNo:detail.storecardno,
        userId:common.getUid(),
      }
      common.invokeAPI(`${getApp().globalData.domain}api/customv3/JGH/GetStoreCardInfo`,params,{
        successCallback: res => {
          const storecardInfo = res.d.data;
          if (storecardInfo) {
           
            this.setData({
              storecardInfo
            })
          }
        }
      })
    },
    _getConsumeDetail () {
      const params = {
        pageIndex:this.data.pageIndex,
        pageSize:this.data.pageSize,
        MallID:getApp().globalData.mallId,
        storeCardNo:this.data.detail.storecardno,
        tradeNo:this.data.detail.cardorderno,
        userId: common.getUid()
      }
      common.invokeAPI(`${getApp().globalData.domain}api/customv3/JGH/GetStoreConsumes`,params,{
        successCallback:res => {
          console.log('消费明细',res)
          const list = res.d?.data?.items || [];

          const consumeList = [...this.data.consumeList,...list];
          if (consumeList && consumeList.length > 0) {
            for (const item of consumeList) {
              item.tradeamount = (Number(item.tradeamount)).toFixed(2)
            }
          }
          this.setData({
            consumeList
          })

        }
      })
    }
  })
)