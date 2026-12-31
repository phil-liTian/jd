const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const api = require('../../../utils/config/api.js')

const app = getApp()

Page(
  master.build({
    data: {
      setpgUrl: `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/XHJT/payset`,
      payUrl: `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/XHJT/remit`,
      consumeUrl: `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/XHJT/consumelist`,
      chargeUrl: `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/XHJT/mainCard`,
      bindUrl: `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/XHJT/cardbind`,
      mybagUrl: `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/XHJT/mycardbag`,
      orderUrl: `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/XHJT/myorderlist`,
      cuserdata: null, // 购物卡信息
      isshowpop: false, // 电子协议弹框
      isagree: false, // 是否同意
      showtip: false,
      isShowS: false,
      isShowD: false,
      isShowPhoneModal: false,
      filterdata:[
      {
        eventName:'sorttap',
        name:'面值',
        showarw:false,
      },
      {
        eventName:'sorttap',
        name:'综合排序',
        showarw:true,
      }],
      fcur:0,
      cardType:0,//卡类别：0-全部 , 1-COCO提货款 , 2-品类提货款
      rsort:2, //综合排序 1-升序,2-降序,0-清除
      msort:0, //面值排序 1-升序,2-降序,0-清除
      isShowX: false,
      showTypePicker: true,
      checkTypeItem:{
        val:0,
        name:'全部',
      },
      cuponTypeList: [
        {
          name:'全部',
          val: 0
        }, {
          name: '通用卡',
          val: 1
        },{
          name: '品类卡',
          val: 2
        }
      ],
      currentTypeItem:{
        name: '类别',
        val: 0
      },
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
    },

    // 查询我的购物卡信息
    GetMyStoredCard () {
      let postData = {
        MallID: getApp().globalData.mallId,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/customv3/XingHe/GetMyStoredCard`, postData, {
        successCallback: res => {
          if (res.d.bizCode == 1) {
            let result = res.d.data
            if (!common.isNullOrEmpty(result)) {
              result.avatar = common.formatImgUrl(result.avatar, 62, 62, 1, 100, '_raw')
              if (!common.isNullOrEmpty(result.rechargeAdImageList)) {
                result.rechargeitem = common.formatImgUrl(result.rechargeAdImageList[0].image, 690, 133, 1, 100, '_raw')
                result.rechargeUrl = result.rechargeAdImageList[0].url
              }
              if (!common.isNullOrEmpty(result.openCardTopImage)) {
                result.openCardTopImage.image = common.formatImgUrl(result.openCardTopImage.image)
              }
              if (!common.isNullOrEmpty(result.openCardImageList)) {
                result.openCardImageList.map(item => {
                  item.image = common.formatImgUrl(item.image, 336, 144, 1, 100, '_raw')
                })
              }
              if (!result.activate) {
                common.showToast('请开通储值卡')
              }
              this.setData({
                cuserdata: result,
              })
            }
          }
        },
      })
    },

    //跳去详情页
    godetail(e){
      let url = e.currentTarget.dataset.url
      if (!this.data.cuserdata.activate) {
        common.showToast('请开通储值卡')
        return
      }
      common.goRoutePage(url)
    },

    // 查询列表
    GetStoredCardListV2 () {
      let postData = {
        MallID: getApp().globalData.mallId,
        cardType:this.data.checkTypeItem.val,
        pageIndex:1,
        pageSize:100,
        rankSort:this.data.rsort,  //综合排序
        amountSort:this.data.msort, //面值排序
      }
      common.invokeAPI(`${getApp().globalData.domain}api/customv3/XingHe/GetStoredCardListV2`, postData, {
        successCallback: res => {
          if (res.d.bizCode == 1) {
            let result = res.d.data
            if (!common.isNullOrEmpty(result)) {
              result.map((item)=>{
                item.cardImage = common.formatImgUrl(item.cardDetailImage, 187, 104, 1, 100, '_raw')
                item.cardDetailImage = common.formatImgUrl(item.cardDetailImage, 670, 375, 1, 90, '_raw')
                item.linkUrl = `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/XHJT/ecardDetail?cardActivityID=${item.id}&cardNo=${item.cardActivityNo}&cardimg=${item.cardDetailImage}`
              })
              this.setData({
                cardlist:result
              })
            }
          }
        },
      })
    },

    /**
   * 选择券类型
   */
  selecttap(){
    this.changetype(true);
  },
  changetype(isShow) {
    const that = this;
    if (isShow) {
      that.setData({
        showTypePicker: false,
        isShowX: isShow,
        pageIndex:1,
        isShowD: false
      });
      setTimeout(function () {
        that.setData({
          isShowS: isShow,
        })
      }, 100);
    } else {
      that.setData({
        isShowX: isShow,
        isShowD : true
      });
      setTimeout(function () {
        that.setData({
          showTypePicker: true,
          isShowD: false,
          isShowS: isShow,
        })
      }, 250);
    }
  },

  /**
   * 滑动获取当前券
   */
  bindChange(e) {
    const val = e.detail.value;
    this.setData({
      checkTypeItem: this.data.cuponTypeList[val[0]]
    })
  },

  /**
   * 取消
   */
  cancelfuc() {
    this.changetype(false);
  },

  /**
   * 确定
   */
  submitfuc() {
    if (this.data.isScroll) {
      return;
    }
    let filterdata = this.data.filterdata
    if(this.data.currentTypeItem.name!=='类别'){
      //说明之前选过类别，再重新选择时则清空之前另外两个筛选结果
      filterdata.forEach((item)=>{
        item.showarw=false
      })
      this.setData({
        filterdata,
        msort:0,
        rsort:0,
      })
    }
    
    this.setData({
      showTypePicker: !this.data.showTypePicker,
      currentTypeItem: this.data.checkTypeItem,
    })
    this.GetStoredCardListV2();
  },

    // 跳转
    gotourl (e) {
      let url = e.currentTarget.dataset.url
      if (url) {
        common.goRoutePage(url)
      } else {
        common.showToast('请开通储值卡')
      }
    },

    //排序
    sorttap(e){
      let idx = e.currentTarget.dataset.index
      let filterdata = this.data.filterdata
      let rsort = this.data.rsort
      let msort = this.data.msort
      if(idx==1){
        //综合排序
        if(rsort!=0){
          rsort = rsort==1?2:1
          msort=0
          filterdata[idx].ccur = rsort==2?2:1
          filterdata[0].showarw = false
        }else{
          rsort =1
          filterdata.forEach((item)=>{
            item.showarw=false
          })
          filterdata[idx].ccur = 1
        }
      }else{
        //面值
        if(msort!=0){
          msort = msort==1?2:1
          rsort=0
          filterdata[idx].ccur = msort==2?1:0
          filterdata[0].showarw = false
        }else{
          msort =1
          filterdata.forEach((item)=>{
            item.showarw=false
          })
          filterdata[idx].ccur = 0
        }
      }
      filterdata[idx].showarw = true
      this.setData({
        filterdata,
        rsort,
        msort,
      })
      this.GetStoredCardListV2();
    },

    // 跳转我的卡包
    gomybag () {
      if (this.data.cuserdata.activate) {
        common.goRoutePage(this.data.mybagUrl)
      } else {
        common.showToast('请开通储值卡')
      }
    },

    // 跳转绑卡
    gobindcard () {
      if (this.data.cuserdata.activate) {
        common.goRoutePage(this.data.bindUrl)
      } else {
        common.showToast('请开通储值卡')
      }
    },

    // 跳转订单列表
    goorder () {
      if (this.data.cuserdata.activate) {
        common.goRoutePage(this.data.orderUrl)
      } else {
        common.showToast('请开通储值卡')
      }
    },

    // 点击立即开通出协议弹框
    opentap () {
      this.setData({
        isshowpop: true,
      })
    },

    // 关闭协议弹框
    closepop () {
      this.setData({
        isshowpop: false,
      })
    },

    // 同意勾选协议
    agreexchange () {
      let isagree = this.data.isagree
      let showtip = this.data.showtip
      isagree = !isagree
      showtip = isagree ? false : true
      this.setData({
        isagree,
        showtip,
      })
    },

    // 确认开通
    agreeclick () {
      if (!this.data.isagree) {
        this.setData({
          showtip: true,
        })
      } else {
        this.setData({
          showtip: false,
        })
        // 同意勾选协议
        let postData = {
          MallID: getApp().globalData.mallId,
        }
        common.invokeAPI(`${getApp().globalData.domain}api/customv3/XingHe/ActivateStoredValueCard`, postData, {
          successCallback: res => {
            if (res.d.bizCode == 1) {
              common.showToast('开通成功！')
              this.setData({
                cuserdata: null,
                isshowpop: false,
              })
              // 刷新当前页面
              this.GetMyStoredCard()
            } else {
              common.showToast(res.d.msg)
            }
          },
        })
      }
    },

    // 价格加密
    showcount () {
      let cuserdata = this.data.cuserdata
      cuserdata.showBalance = !cuserdata.showBalance
      this.setData({
        cuserdata,
      })
    },

    // 关闭支付弹框
    closepal: function () {
      this.setData({
        isShow: false,
      })
    },

    // 点击支付码
    showpaypop () {
      this.setData({
        isShow: true,
      })
    },

    // 获取电话
    getphone () {
      let postData = {
        MallID: getApp().globalData.mallId,
        type: 6,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/customv3/XingHe/ShoppingCardConfig`, postData, {
        successCallback: res => {
          if (res.d.bizCode == 1) {
            let result = res.d.data
            this.setData({
              phone: result,
            })
          }
        },
      })
    },

    // 打开电话弹窗
    openPhoneModal: function () {
      this.setData({
        isShowPhoneModal: true,
      })
    },
    // 关闭电话弹窗
    closePhoneModal: function () {
      this.setData({
        isShowPhoneModal: false,
      })
    },

    // 查询顶部轮播文案和待领取卡
    GetTopCarouselAndReceiveList () {
      let postData = {
        MallID: getApp().globalData.mallId,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/customv3/XingHe/GetTopCarouselAndReceiveList`, postData, {
        successCallback: res => {
          if (res.d.bizCode == 1) {
            let result = res.d.data
            if (!common.isNullOrEmpty(result.topCarouselConfig)) {
              let data1 = result.topCarouselConfig.concat(result.topCarouselConfig)
              this.setData({
                topCarouselConfig: data1,
              })
            }

            //接受转赠的数据
            if (!common.isNullOrEmpty(result.infoList)) {
              result.infoList.map((item) => {
                let t1 = new Date(item.createTime).getTime()
                let t2 = result.transferValidity * 60 * 60 * 1000
                // 转赠时间+时效
                let t3 = t1 + t2
                let t4 = new Date(t3)
                let t5 = common.judgeDate(common.dateFormat(t4, "yyyy/MM/dd HH:mm:ss"))
                let t6 = common.formatTime(t4).substr(11, 5)
                let t7 = `${t5} ${t6} 前领取有效`
                item.lasttime = t7
              })
              //只显示最早的那条
              let showinfo = result.infoList[result.infoList.length - 1]
              this.setData({
                infoList: result.infoList,
                showinfo,
              })
            }
          }
        },
      })
    },

    //去领取
    gorecept (e) {
      let sendno = e.currentTarget.dataset.sendno
      let url = `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/XHJT/acceptgift?cardNo=${this.data.showinfo.cardNo}&sendno=${sendno}`
      common.goRoutePage(url)
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () { },

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {
      this.setData({
          isLogin: common.isLogin()
      })
      if (!common.isLogin()) {
        let pageUrl = this.pageUrl
        common.goAuthPage(pageUrl, '', '', "redirectTo")
        return
      } else {
        this.getphone()
        this.GetMyStoredCard()
        this.GetStoredCardListV2()
        this.GetTopCarouselAndReceiveList()
      }
    },

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function () { },

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function () { },

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function () { },

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function () { },
    /**
   * 用户点击右上角分享
   */
    onShareAppMessage: function () {
      let shareUrl = this.shareUrl;
      return {
        path: shareUrl
      }
    },
    onShareTimeline: function () {
      return {
        title: '提货卡',
      }
    },
  })
)
