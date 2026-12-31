const app = getApp();
const util = require("./util.js");
const md5 = require("./md5.min.js");
module.exports = {
  invoice:{
    pageObject:{
      data:{
        invoiceData:{
          mallids_TJD: [],
          url_TJD:'',
          mallids_1788: [],
          url_1788: '',
        }
      },
      openInvoice(e) {
        console.log(`eeeeeeeeeeeeeeeeeee`, e);
        let that = this;
        if (that.data.invoiceData.mallids_TJD.indexOf(getApp().globalData.mallId) > -1){
          that.tjdInit();
        }
        else {
          let order = that.data.infoItem, invoiceData = that.data.invoiceData;
          if (invoiceData.IsSupportInvioce && invoiceData.InvioceUrl != ''){
            util.newGoToPage(invoiceData.InvioceUrl);
          } else {
            wx.showToast({
              title: '暂不支持开票',
            })
          }
        }
      },
      tjdInit() {
        let that = this, order = that.data.infoItem, invoiceData = that.data.invoiceData;
        //金额大于0 交易成功 线上 or 无感
        if (order.OrderPrice > 0 && order.ParkOrderStatus == 3 && (order.PayChannel == "线上缴费" || order.PayChannel == "无感停车")) {
          //申请发票
          if (order.ThirdParkCode == "100111252"){
            order.ThirdParkCode = 'eb9b6c3dd6984643a9fe97c0be4de4c1';
          } else if (order.ThirdParkCode == "100111251"){
            order.ThirdParkCode = 'ac798f5f2de945949c318ccf95eb1d0b';
          }
          let url = `${invoiceData.url_TJD}&parkCode=${order.ThirdParkCode || ''}&orderId=${order.FeeAttachID || ''}`;
          util.newGoToPage(url);
        }else{
          wx.showToast({
            title: '暂不支持开票',
          })
        }
      },
      squareInit () {
        let that = this, order = that.data.infoItem, invoiceData = that.data.invoiceData;
        //金额大于0 交易成功 线上 or 无感
        if (order.OrderPrice > 0 && order.ParkOrderStatus == 3 && (order.PayChannel == "线上缴费" || order.PayChannel == "无感停车")) {
          //申请发票
          // sn: kpd001
          let data = {"on": order.OrderTradeNo, "ot": order.CreateTime.replace(/-/g, '').replace(/:/g, '').replace(/ /g, ''),"pr": parseFloat(order.OrderPrice).toFixed(2),"sn":"kpd001","sp":"","qt":"","type":"2"}
          let dataStr = JSON.stringify(data)
          let str = md5(`data=${dataStr}&key=83b63ca2bb8f1d851808b9c67ce4d1a0`) 
          let basestr = util.base64_encode(`data=${dataStr}&si=${str}`)
          let url = `${invoiceData.url_1788}${(basestr)}`
          console.log(dataStr, str, basestr, encodeURIComponent(basestr), url)
          util.newGoToPage(url);
        } else {
          wx.showToast({
            title: '暂不支持开票',
          })
        }
      },
    },
    init(page){
      //TODO 香港项目本期不部署，后期需要兼容 2024.03.14 fl
      let that = this, $SiteDomain = app.globalData.domain, mallid = app.globalData.mallId, order = page.data.infoItem;
      if ($SiteDomain.indexOf("m-t") < 0) {
        that.pageObject.data.invoiceData.mallids_TJD = [11124, 11125];
        // that.pageObject.data.invoiceData.url_TJD = `https://open.tingjiandan.com/tcapi_web/invoice/scanDispatch?invoiceChannel=taiguli`;
        that.pageObject.data.invoiceData.url_TJD = `https://yun-cstparking-com.mallcoo.co/tgls/Home/WOA?invoiceChannel=taiguli`;
        that.pageObject.data.invoiceData.mallids_1788 = [11549];
        that.pageObject.data.invoiceData.url_1788 = `https://fpj.datarj.com/einv/kptService/kmgc/`;
      }
      else {
        that.pageObject.data.invoiceData.mallids_TJD = [10070, 10008];
        // that.pageObject.data.invoiceData.url_TJD = `https://prep.tingjiandan.com/tcapi_web/invoice/scanDispatch?invoiceChannel=taiguli`;
        that.pageObject.data.invoiceData.url_TJD = `https://yun-cstparking-com.mallcoo.co/tgls/Home/WOA?invoiceChannel=taiguli`;
        that.pageObject.data.invoiceData.mallids_1788 = [10296];
        that.pageObject.data.invoiceData.url_1788 = `https://fpjtest.datarj.com/einv/kptService/kmgc/`;
      }
      if (order.OrderPrice > 0 && order.ParkOrderStatus == 3 && (order.PayChannel == "线上缴费" || order.PayChannel == "无感停车")) {
        if (that.pageObject.data.invoiceData.mallids_TJD.indexOf(mallid) > -1 || that.pageObject.data.invoiceData.mallids_TAYG.indexOf(mallid) > -1) {
        // || that.pageObject.data.invoiceData.mallids_1788.indexOf(mallid) > -1) {
          //定制发票开启
          page.setData({
            invoiceShow: true
          })
          util.extend_Fn(page, that.pageObject);
        } else {
          let postData = {
            MallID: mallid,
            OrderTradeNo: order.OrderTradeNo
          };
          util.invokeAPI_Util(util.apiPrefix("/Invoice/InvoiceSetDZ"), postData).then(res => {
            console.log('定制发票suc', res)
            if (res != null && res.d != null && res.d.IsSupportInvioce) {
              page.setData({
                invoiceShow: true
              })
              that.pageObject.data.invoiceData.IsSupportInvioce = true
              that.pageObject.data.invoiceData.InvioceUrl = res.d.InvioceUrl
              util.extend_Fn(page, that.pageObject);
            }
          }).catch(err => {
            console.log('定制发票err', err)
          });
        }
      }
    },
    
  },
  discount:{
    pageObject: {
      data: {
        customizedData: {
          mallids: []
        }
      },
      itemtap(e) {
        const curHandle = this;
        let type = e.currentTarget.dataset.showtype, disabled = e.currentTarget.dataset.disabled,
          itemindex = e.currentTarget.dataset.itemindex, curItem = curHandle.data.RightsRuleModelList[itemindex];
        if (disabled) {
          return;
        }

        if (type == 0) {
          if (!curItem.Checked && curHandle.data.needPay == 0 && !curHandle.data.discountClick) {
            curHandle.showDiscount();
            return;
          }
          //此处定制优惠互斥
          //curItem.Checked = !curItem.Checked;
          console.log('curItem', curItem)
          if (!curItem.Checked && (curItem.RightsList[0].OrderRecord == '11' || curItem.RightsList[0].OrderRecord == '12')) {
            let otherOrderRecord = curItem.RightsList[0].OrderRecord == '11' ? '12' : '11'
            curHandle.data.RightsRuleModelList.forEach((item, index) => {
              if (item.ShowType == 0 && item.RightsList[0].OrderRecord == otherOrderRecord) {
                curHandle.setData({
                  [`RightsRuleModelList[${index}].Checked`]: false
                });
              }
            })
          }
          let nowChecked = !curItem.Checked;
          curHandle.setData({
            [`RightsRuleModelList[${itemindex}].Checked`]: nowChecked
            // RightsRuleModelList: curHandle.data.RightsRuleModelList
          });
          curHandle.RefreshPrice();
        } else if (type == 1 || type == 2) {
          if (curHandle.data.needPay == 0 && !curItem.Checked && !curHandle.data.discountClick) {
            curHandle.showDiscount();
            return;
          }

          curItem.isShowMove = true;
          curItem.isShowModal = true;
          curItem.isShowModal_M = true;
          curItem.isShowModal_M_S = true;
          curHandle.setData({
            RightsRuleModelList: curHandle.data.RightsRuleModelList
          });
        }
      }
    },
    init(page) {
      console.log('discountdiscountdiscountdiscountdiscountdiscountdiscount')
      let that = this, $SiteDomain = app.globalData.domain, mallid = app.globalData.mallId;
      if ($SiteDomain.indexOf("m-t") < 0) {
        var xytghMallids = [11131, 11132]
        var wyMallids = [10653, 10654, 10656, 10658, 10673, 10675, 10677, 10679, 10681, 10683, 10685, 10687, 10690, 10692, 10694, 10696, 10698, 10700, 10702, 10704, 10706, 10708, 10710, 10733, 10735, 10737, 10739, 10741, 10752, 10754, 10760, 10797, 10799, 10801, 10803, 10805, 10807, 10809, 10811, 10813, 10815, 10817, 10866, 11106, 11003, 11000, 10997, 10995, 10993, 10991, 10989, 10987, 10985, 10983, 10981, 10979, 10977, 10975, 10973, 10971, 10969, 10967, 10965, 10963, 10961, 10811]
        that.pageObject.data.customizedData.mallids = [].concat(xytghMallids).concat(wyMallids);
      }
      else {
        that.pageObject.data.customizedData.mallids = [10008];
      }
      if (that.pageObject.data.customizedData.mallids.indexOf(mallid) > -1) {
        //定制优惠互斥
        util.extend_Fn(page, that.pageObject);
      }
    }
  }
};