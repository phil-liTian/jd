<template>
  <view>
    <mc-head :title="pageTitle"></mc-head>
    <view :class="'promotionDetail ' + (btnShow != '' ? 'pro-bottom1 pagebottom190' : 'pro-bottom2')" :style="wrapStyle">
      <view class="actt">
        <view class="toppic">
          <image class="toppic-banner" :src="detailData.Photo"></image>
          <view class="tags" v-if="detailData.ActLabels && detailData.ActLabels.length">
            <view class="item" v-for="(label, idx) in detailData.ActLabels" :key="idx">{{ label }}</view>
          </view>
        </view>
        <view class="actt-desc">
          <view class="inforbox dis_flex">
            <view class="title box_flex">
              <view class="title-h4 font18">{{ detailData.Name }}</view>
              <view class="title-p font14 f_color999">{{ detailData.SubTitle }}</view>
            </view>
            <mc-share v-if="!detailData.NotShowInList && detailData.IsSupportAppletShare" btntype="2" shareType="normal" :shareDataGlobal="shareData">
              <view hover-class="none" class="sharefield">
                <view class="uiconfont uicon-share"></view>
                <text>分享</text>
              </view>
            </mc-share>
          </view>
          <view class="actt-rule-box" v-if="show != ''">
            <view class="actt-desc-rule font14">
              <text class="rule-label">领取条件：</text>
              <text class="rule-span">{{ conditionDesc }}</text>
            </view>
          </view>
        </view>
      </view>
      <view class="prodetail_inner mart8">
        <view class="acttfield">
          <view class="actt-tit font16">优惠详情</view>
          <view class="xheditorReset">
            <mc-richtext :text="detailData.Article"></mc-richtext>
          </view>
        </view>
        <view class="acttfield">
          <view class="actt-tit font16">优惠说明</view>
          <view class="xheditorReset xheditorBreak">{{ detailData.Pact }}</view>
        </view>
        <view class="acttfield" v-if="customQuanData.quanList && customQuanData.quanList.length > 0">
          <view class="actt-tit font16">优惠内容</view>
          <mc-quan ref="mcquan" :customQuanData="customQuanData" @handleQuanExtData="clickReceive"></mc-quan>
        </view>
      </view>
    </view>
    <view class="flm-footer" v-if="btnShow != ''">
      <button :class="'acct-btn font16 ' + allDisabled" :data-id="isAdd" :data-name="isAddName" @tap="clickReceiveAll">
        {{ buttenTitle }}
      </button>
    </view>
    <mc-modal ref="cancleModal"></mc-modal>
    <mc-alert :isShow="isReceivePop">
      <view class="main">
        <view class="right" @tap="closeReceivePop">
          <text class="close">×</text>
        </view>
        <image class="receive-img" :src="receiveImg"></image>
        <view :class="'receive-text ' + (receiveStatus == 1 ? 'suc' : '') + (receiveStatus == 2 ? 'fail' : '')">{{ receiveTxt }}</view>
        <view class="main-content">
          <view class="text1">{{ receiveTips }}</view>
        </view>
        <view class="alert-btn" @tap="confirmCallBack">{{ receiveStatus == 1 ? '查看券包' : '查看领取记录' }}</view>
      </view>
    </mc-alert>
    <mc-floatnavi-global :locateid="3"></mc-floatnavi-global>
  </view>
</template>

<script>
  let $SiteMyCoupon = ''
  let $SiteDomain_MyCoupon_WebSite = ''
  let $Bindmobile = ''
  let $ObcUrl = ''
  let $confirmType = ''

  export default {
    data() {
      return {
        signid: 0,
        sid: 0,
        purarch: [],
        pageTitle: '',
        detailData: {
          Photo: '',
          Name: '',
          SubTitle: '',
          NotShowInList: false,
          Article: '',
          Pact: '',
        },
        conditionDesc: '',
        show: 1,
        btnShow: 1,
        buttenTitle: '',
        processing: false,
        disabled: 'disabled',
        allDisabled: 'disabled',
        isAdd: '',
        isAddName: '',
        isShow: false,
        confirmText: '确定',
        cancelText: '取消',
        //是否分享
        isReceivePop: false,
        receiveImg: '',
        receiveTxt: '',
        receiveTips: '',
        receiveStatus: '',
        numbers: 1,
        bussinessID: '',
        receiveOrderID: '',
        seekEnd: false,
        content: '',
        title: '',
        customQuanData: {},
        shareData: {},
        posterdata: {}, //海报分享数据
      }
    },

    components: {},
    props: {},
    mounted() {},
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      this.options = this.$Route.query
      this.signid = this.options.id || 0
      this.sid = this.options.sid || 0
    },
    onShow: function () {
      $SiteMyCoupon = this.$store.getters.domain + 'a/custom/'
      $SiteDomain_MyCoupon_WebSite = 'v/coupon/mycoupon/index'
      const redirectUrl = encodeURIComponent(`v/marketing/promotion/detail/detail?id=${this.sid ? this.sid : this.signid}`)
      $Bindmobile = `${this.$store.getters.domain}a/user/${this.$store.getters.mid}/bindmobile?redirectUrl=${redirectUrl}`
      $ObcUrl = `v/user/obc/index?redirectUrl=${redirectUrl}`
      const tit = this.pageTitle
      if (!this.$common.isNullOrEmpty(tit)) {
        this.$common.setNavigationBarTitle({
          title: tit,
        })
      }
      this.innitGetDetail()
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () {},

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

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function () {},

    /**
     * 用户点击右上角分享
     */
    onShareAppMessage: function () {
      return this.shareData
    },
    methods: {
      //获取分享数据
      getshareData(data) {
        if (!this.$common.isNullOrEmpty(data.ShareTitle)) {
          this.shareData.title = data.ShareTitle
        } else {
          this.shareData.title = data.Name
        }
        if (!this.$common.isNullOrEmpty(data.SharePhoto)) {
          this.shareData.imageUrl = data.SharePhoto
        } else {
          this.shareData.imageUrl = data.Photo
        }
        // 动态设置分享数据
        this.shareData = Object.assign({}, this.shareData, this.posterdata)
      },
      /**
       * 初始化优惠详情
       */
      async innitGetDetail() {
        const that = this
        const postData = {
          MallID: this.$store.getters.mid,
          PromotionID: this.sid ? decodeURIComponent(this.sid) : this.signid,
          UserToken: this.$common.getCookie(this.$siteCommon.Cookie_TokenName),
        }
        const url = this.sid ? `api/hui/Promotion/GetDetail?_type=3` : `api/hui/Promotion/Get`
        const res = await this.$axios({ url: url, data: postData })
        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          const result = res.d
          this.signid = result.ID ? result.ID : this.signid
          this.Sa = {
            ...this.Sa,
            id: result.ID,
            tit: result.Name,
          }
          let buttenTitle = '领取全部优惠'
          let allDisabled = ''

          if (result.Status == 3) {
            buttenTitle = '优惠过期'
            allDisabled = 'disabled'
          } else if (result.Status == 2) {
            buttenTitle = '优惠未开始'
            allDisabled = 'disabled'
          } //领取条件 start
          //领取条件说明

          let conditionDesc = ''
          let show = 1 //开启了领取条件

          if (res.d.MemberLimit && res.d.MemberLimit.IsGetLimit) {
            //绑定手机号
            if (res.d.IsBindMobile) {
              conditionDesc = '领取时需提供手机号'
            } //付费会员

            if (res.d.IsIncludeVipCard) {
              conditionDesc += '限' + res.d.VipCardName
            } //会员等级

            if (res.d.IsNeedCardType && !that.$common.isNullOrEmpty(res.d.MemberLimit.MallCardTypeName)) {
              if (conditionDesc.length > 0) {
                conditionDesc += ','
              }

              if (res.d.IsIncludeVipCard) {
                if (res.d.IsAllCardType) {
                  conditionDesc += '且为会员可领取'
                } else {
                  conditionDesc += '且类型为:' + res.d.MemberLimit.MallCardTypeName.substring(0, res.d.MemberLimit.MallCardTypeName.length - 1) + '可领取'
                }
              } else {
                if (res.d.IsAllCardType) {
                  conditionDesc += '限会员领取'
                } else {
                  conditionDesc += '限' + res.d.MemberLimit.MallCardTypeName.substring(0, res.d.MemberLimit.MallCardTypeName.length - 1) + '领取'
                }
              }
            }
          } //如果为空，领取条件不展示

          if (conditionDesc == '') {
            show = 0
          }

          result.Photo = that.$common.formatImgUrl(res.d.Photo, 710, 340, 0, 100, 'jpg')

          if (result.SharePhoto != '') {
            result.SharePhoto = that.$common.formatImgUrl(res.d.SharePhoto, 300, 240, 1, 100, '_raw')
          }

          if (result.NotShowInList) {
            uni.hideShareMenu({
              complete: (res) => {},
            })
          } else {
            result.IsSupportAppletShare ? uni.showShareMenu({}) : uni.hideShareMenu({})
          }
          result.shareTitle = result.ShareTitle
          that.detailData = result
          that.conditionDesc = conditionDesc
          that.show = show
          that.buttenTitle = buttenTitle
          if (this.$common.isNullOrEmpty(that.pageTitle)) {
            this.$common.setNavigationBarTitle({
              title: result.Name,
            })
          }
          that.pageTitle = result.Name
          that.allDisabled = allDisabled
          that.posterdata = {
            titType: 6, //团购 秒杀 拼团 储值卡 活动 优惠
            Bonus: 0,
            SkuPrice: 0,
            MarketPrice: 0,
            Name: result.Name, //商品名称
            //商品名称
            goodsImg: result.Photo, //商品图片
            //商品图片
            miniQrcode: `${that.$store.getters.domain}${process.env.VUE_APP_API_LITEAPP}/WxMiniAppCode/GetWxaShortCode?appId=${that.$store.getters.appId}&path=${that.pageUrl}&mallId=${that.$store.getters.mid}`, //分享链接地址
            unionQrcode: encodeURIComponent(`${that.$store.getters.domain}/v/index/index?mid=${that.$store.getters.mid}&url=${that.pageUrl}`), //非微信环境二维码地址
            //分享链接地址
            bImg: 'https://i1.mallcoo.cn/sp_mall/770a1dc3-52df-4e67-ae4d-af47ddbd2c52.png', //爆款图标
          }
          that.getshareData(that.detailData)
          that.innitGetDiscountList()
        } else {
          uni.showModal({
            content: res.e,
            showCancel: false,
            success: function (res) {
              if (res.confirm) {
                //这里是点击了确定以后
                uni.navigateBack({
                  delta: 1,
                })
              }
            },
          })
        }
      },

      /**
       * 初始化优惠券
       */
      async innitGetDiscountList() {
        const that = this
        const postData = {
          MallID: this.$store.getters.mid,
          PromotionID: this.signid,
        }
        let url = 'api/hui/Promotion/GetNoLoginDiscountList'

        if (!this.$common.isNullOrEmpty(this.$common.getCookie(this.$siteCommon.Cookie_TokenName))) {
          url = 'api/hui/Promotion/GetDiscountList'
        }
        const res = await this.$axios({ url: url, data: postData })
        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          that.disabled = ''
          const result = res.d
          let isAdd = ''
          let isAddName = ''
          let isDisabled = true
          result.forEach(function (item) {
            item.showCustomText = true
            if (item.CouponSysType == 2) {
              item.couponTypeName = that.GetCouponTypeName2(item.Type)
            } else {
              item.couponTypeName = that.GetCouponTypeName(item.Type)
            }

            item.title = ''
            item.strText = ''

            if (item.Status == -1 && that.buttenTitle != '优惠过期') {
              item.title = '已过期'
              item.disabled = true
            } else if (item.Status == 0 && that.buttenTitle != '优惠过期') {
              item.title = '已领光'
              item.disabled = true
            } else if (item.Status == 1) {
              //1:已达到每人领取上限
              item.title = '已达上限'
            } else if (item.Status == 2 && that.buttenTitle != '优惠过期') {
              //2:未领取
              item.title = '立即领取'
              item.disabled = false
              isDisabled = false
            } else if (item.Status == 3 && that.buttenTitle != '优惠过期') {
              //3:未领完
              item.strText = '已领' + item.UserReceiveCount + '张'
              item.title = '立即领取'
              item.disabled = false
              isDisabled = false
            } else if (item.Status == 4 && that.buttenTitle != '优惠过期') {
              //4:已达到每日领取上限
              item.title = '今日领完'
              item.disabled = true
            }

            if (that.buttenTitle == '优惠未开始') {
              item.title = ''
              item.strText = ''
              isDisabled = false
            }

            if (that.buttenTitle == '优惠过期') {
              isDisabled = false
            }

            if (item.Status == 2 || item.Status == 3) {
              if (that.$common.isNullOrEmpty(isAdd)) {
                isAdd = item.ID
              } else {
                isAdd = isAdd + ',' + item.ID
              }

              if (that.$common.isNullOrEmpty(isAddName)) {
                isAddName = item.Name
              } else {
                isAddName = isAddName + ',' + item.Name
              }
            }
            if (that.allDisabled != 'disabled') {
              item.quanExtData = {
                text: item.title,
                disabled: item.disabled,
                id: item.ID,
                name: item.Name,
                status: item.Status,
                count: item.UserReceiveCount,
                cviid: item.CID,
              }
            }
          }) //未过期已领完情况下 不展示

          if (isDisabled) {
            that.btnShow = 0
          }
          that.isAdd = isAdd
          that.isAddName = isAddName
          //that.GetRuleByPutIDs(result)
          that.customQuanData = {
            maxDisplay: null, //最大展示条数 null:不限制
            quanList: result,
          }
        } else {
          that.btnShow = 0
        }
      },
      async GetRuleByPutIDs(result) {
        const that = this
        const PICMIDList = result.map((item) => {
          return item.ID
        })
        const postData = {
          MallID: this.$store.getters.mid,
          PICMIDList: PICMIDList,
        }
        const url = `${process.env.VUE_APP_API_COUPON}/CouponRule/GetRuleByPutIDs` //券api
        const res = await this.$axios({ url: url, data: postData })
        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          const data = res.d
          result.forEach(function (item) {
            var dItem = data.find(function (subitem) {
              return subitem.PICMID == item.ID
            })

            if (dItem) {
              item.JoinShopList = dItem.JoinShopList || []
              item.TypeDesc = dItem.TypeDesc
              const w = 72
              const h = w
              const defImg = dItem.Type == 5 ? `${that.$store.state.base.envConfig.img}sp_mall/69xfpafe-5f62-471c-9f9b-f69dccd30d7b.png` : `${that.$store.state.base.envConfig.img}sp_mall/6fxfpf38-b88d-404a-afc4-4d6de9a8af6b.png`
              if (dItem.Type != 5) {
                dItem.LogoList.forEach((m, i) => {
                  dItem.LogoList[i] = {
                    url: that.$common.formatImgUrl(m, w, h, 1, 100, '_raw'),
                    isDefaultPics: false,
                  }
                })
                const length = dItem.JoinShopList.length > 0 ? dItem.JoinShopList.length : 1

                for (let j = dItem.LogoList.length; j < 3 && j < length; j++) {
                  dItem.LogoList[j] = {
                    url: defImg,
                    isDefaultPics: true,
                  }
                }

                item.LogoList = dItem.LogoList
              } else {
                item.LogoList = [
                  {
                    url: defImg,
                    isDefaultPics: true,
                  },
                ]
              }
            }
          })
          that.purarch = result //处理是否展示“商户信息
          that.$forceUpdate()
          setTimeout(function () {
            result.forEach((item, index) => {
              if (item.JoinShopList.length > 1) {
                let firstOne = 0
                uni
                  .createSelectorQuery()
                  .select(`#JoinShopList_${item.ID}_0`)
                  .boundingClientRect((data) => {
                    firstOne = data.top
                  })
                  .exec()
                let lastIndex = 0
                let isFinish = false
                item.JoinShopList.forEach(function (iShop, j) {
                  uni
                    .createSelectorQuery()
                    .select(`#JoinShopList_${item.ID}_${j}`)
                    .boundingClientRect((rect) => {
                      if (rect != null) {
                        if (rect.top == firstOne) {
                          lastIndex = j
                        } else {
                          if (!isFinish) {
                            isFinish = true
                            if (lastIndex == 0) {
                              lastIndex = lastIndex + 1
                            }

                            item.JoinShopList[lastIndex].Name = '···'
                            item.JoinShopList = item.JoinShopList.slice(0, lastIndex + 1)
                            that.purarch = result
                          }
                        }
                      }
                    })
                    .exec()
                })
              }
            })
          }, 100)
        } else {
          that.purarch = result
        }
      },

      /**
       *领取/查看 优惠券
       */
      clickReceive: function (e) {
        const that = this
        const count = e.detail.count
        const cviid = e.detail.cviid
        const id = e.detail.id
        const status = e.detail.status
        const name = e.detail.name

        if (status == 2 || status == 3) {
          //领取
          that.lead(id, name, 1)
        } else if (status == 1) {
          //查看
          const config = that.detailData.CouponSysType

          if (config == 2) {
            const routeUrl = $SiteMyCoupon + this.$store.getters.mid + '/ThirdCoupon/CouponList'
            this.$common.goRoutePage({ url: routeUrl })
          } else {
            if (count > 1) {
              //多张
              this.$common.goRoutePage({ url: $SiteDomain_MyCoupon_WebSite })
              return
            } else {
              //单张
              const routeUrl = 'v/mycoupon/details?couponID=' + cviid
              this.$common.goRoutePage({ url: routeUrl })
              return
            }
          }
        }
      },

      /**
       *全部领取
       */
      clickReceiveAll: function (e) {
        var that = this
        var id = e.currentTarget.dataset['id']
        var name = e.currentTarget.dataset['name']

        switch (that.detailData.Status) {
          case 1:
            that.lead(id, name, 2)
            break

          case 2:
            break

          case 3:
            break

          default:
            uni.showToast({
              title: '领取失败!',
              icon: 'none',
              duration: 2000, //持续的时间
            })
            break
        }
      },
      async lead(id, name, type) {
        //领券 type(1:单券领取;2:多券领取; )
        const that = this

        if (!this.$common.isLogin()) {
          this.$common.goAuthPage({ url: this.pageUrl })
        } else {
          uni.showLoading({
            mask: true,
          })

          if (that.processing) {
            uni.showToast({
              title: '当前正在提交订单，请勿重复操作',
              icon: 'none',
              duration: 2000, //持续的时间
            })
            return false
          }

          const postData = {
            MallID: this.$store.getters.mid,
            PromotionID: this.signid,
            RefIDList: id,
            PromotionName: name,
            GiftPackageID: that.giftPackageID, //H5无此参数
          }
          that.processing = true
          const res = await this.$axios({ url: `api/hui/Promotion/ReceiveCoupon`, data: postData })
          that.processing = false
          uni.hideLoading()
          if (res.m === 1) {
            that.innitGetDiscountList() //刷新列表
            that.numbers = 1
            that.seekEnd = false
            that.bussinessID = res.d.BussinessID
            that.receiveOrderID = res.d.ReceiveOrderID
            that.isReceivePop = true
            that.receiveImg = this.$store.state.base.envConfig.img + 'sp_mall/73b7n701-a672-4ea3-83b1-53a28b34dddb.png'
            that.receiveTxt = '正在提交请求，请稍后...'
            that.receiveTips = '最终领取结果以系统实际发放结果为准'
            that.receiveStatus = ''
            $confirmType = 2
            setTimeout(() => {
              that.getUserReceiveStatus()
            }, 2000)
          } else if (res.m === 329) {
            that.$common.goRoutePage({ url: $Bindmobile })
          } else if (res.m === 403) {
            that.$common.goRoutePage({ url: $ObcUrl })
          } else if (res.m === 507) {
            that.$refs.cancleModal.showModal({
              title: '领取权益限制',
              content: res.e,
              showCancel: false,
              confirmText: '知道了',
            })
          } else {
            that.isReceivePop = true
            that.receiveStatus = 2
            that.receiveTxt = '领取失败'
            that.receiveImg = this.$store.state.base.envConfig.img + 'sp_mall/72scj671-1c54-4c3b-98d9-fac6dc5c5393.png'
            that.receiveTips = res.d && res.d.ErrName ? res.d.ErrName : res.e
            $confirmType = 2
          }
        }
      },
      //轮询领取结果
      async getUserReceiveStatus() {
        const that = this
        if (this.seekEnd) {
          return
        }
        const imgBase = this.$store.state.base.envConfig.img
        const postData = {
          ReceiveOrderID: this.receiveOrderID,
          BussinessID: this.bussinessID,
        }
        try {
          const res = await this.$axios({ url: 'api/hui/Promotion/GetUserReceiveStatus', data: postData })
          if (this.seekEnd) {
            return
          }
          if (res.m === 1) {
            const receiveStatus = res.d.ReceiveStatus
            switch (parseInt(receiveStatus)) {
              case 1:
                that.isReceivePop = true
                that.receiveImg = imgBase + 'sp_mall/7fs7jc28-12e8-4481-9cd6-805f08c861f4.png'
                that.receiveTxt = '领取成功'
                that.receiveTips = ''
                that.receiveStatus = receiveStatus
                break
              case 2:
                that.isReceivePop = true
                that.receiveImg = imgBase + 'sp_mall/72scj671-1c54-4c3b-98d9-fac6dc5c5393.png'
                that.receiveTxt = '领取失败'
                that.receiveTips = '可点击下方按钮查看优惠领取失败原因'
                that.receiveStatus = receiveStatus
                break
              case 3:
                that.isReceivePop = true
                that.receiveImg = imgBase + 'sp_mall/7fs7jc28-12e8-4481-9cd6-805f08c861f4.png'
                that.receiveTxt = '优惠部分领取成功'
                that.receiveTips = '可点击下方按钮查看优惠领取结果'
                that.receiveStatus = receiveStatus
                break
              case 4:
                if (that.numbers == 3) {
                  that.isReceivePop = true
                  that.receiveImg = imgBase + 'sp_mall/7cb3q440-b445-4bd1-9119-9f5f59652d62.png'
                  that.receiveTxt = '抱歉，优惠领取超时'
                  that.receiveTips = '可点击下方按钮查看发放结果'
                  that.receiveStatus = 5
                  return
                }
                that.numbers++
                that.isReceivePop = true
                that.receiveImg = imgBase + 'sp_mall/73b7n701-a672-4ea3-83b1-53a28b34dddb.png'
                that.receiveTxt = '优惠领取中，请稍后...'
                that.receiveTips = '可点击下方按钮查看发放结果'
                that.receiveStatus = receiveStatus
                setTimeout(() => {
                  that.getUserReceiveStatus()
                }, 3000)
                break
            }
          } else {
            that.isReceivePop = true
            that.receiveImg = imgBase + 'sp_mall/72scj671-1c54-4c3b-98d9-fac6dc5c5393.png'
            that.receiveTxt = '领取失败'
            that.receiveTips = '可点击下方按钮查看优惠领取失败原因'
            that.receiveStatus = 2
          }
        } catch (e) {
          if (this.seekEnd) {
            return
          }
          that.isReceivePop = true
          that.receiveImg = imgBase + 'sp_mall/7cb3q440-b445-4bd1-9119-9f5f59652d62.png'
          that.receiveTxt = '抱歉，优惠领取超时'
          that.receiveTips = '可点击下方按钮查看发放结果'
          that.receiveStatus = 5
        }
      },
      //获取券类型简称
      GetCouponTypeName: function (couponType) {
        switch (couponType) {
          case 1:
            return 'ptag-2'
          //代

          case 2:
            return 'ptag-3'
          //折

          case 3:
            return 'ptag-1'
          //兑

          case 4:
            return 'ptag-5'
          //惠

          case 5:
            return 'ptag-6'
          //停

          case 7:
            return 'ptag-4'
          //入
        }
      },
      //获取集团券类型简称
      GetCouponTypeName2: function (couponType) {
        switch (couponType) {
          case 1:
            return 'ptag-2'
          //代

          case 2:
            return 'ptag-3'
          //折

          case 3:
            return ''
          //礼(无)

          case 4:
            return 'ptag-6'
          //停

          case 5:
            return ''
          //通(无)
        }
      },
      goCouponIndex: function () {
        var that = this
        var config = that.detailData.CouponSysType

        if (config == 2) {
          const routeUrl = $SiteMyCoupon + this.$store.getters.mid + '/ThirdCoupon/CouponList'
          this.$common.goRoutePage({ url: routeUrl })
        }

        if (config == 1) {
          const routeUrl = `v/marketing/promotion/couponRecords`
          this.$common.goRoutePage({ url: routeUrl }) //$SiteDomain_MyCoupon_WebSite
        }

        if (config <= 0) {
          uni.showToast({
            title: '读取配置信息出错！',
            icon: 'none',
            duration: 2000, //持续的时间
          })
          return
        }
      },
      closeReceivePop: function () {
        this.isReceivePop = false
        this.seekEnd = true
      },

      //取消回调函数
      cancelCallBack() {
        this.isReceivePop = false
        this.seekEnd = true
      },

      //确定回调函数
      confirmCallBack() {
        const that = this

        if ($confirmType == 2) {
          //查看券包
          that.goCouponIndex()
        }
        this.isReceivePop = false
        this.seekEnd = true
      },

      onShareTimeline: function () {
        let shareTitle = ''

        if (this.detailData.ShareTitle != '') {
          shareTitle = this.detailData.ShareTitle
        } else {
          shareTitle = this.detailData.Name
        }

        return {
          title: shareTitle,
        }
      },
    },
  }
</script>
<style lang="scss" scoped>
  @import 'coupon.scss';

  page {
    background-color: $bg-gray-color;
  }
  /* 优惠详情*/
  .promotionDetail {
    &.pro-bottom1 {
      padding-bottom: 110rpx;
    }
    .actt {
      .toppic {
        position: relative;
        .toppic-banner {
          width: 100%;
          height: 340rpx;
        }
        .tags {
          display: flex;
          position: absolute;
          left: 40rpx;
          bottom: 40rpx;
          .item {
            background-image: linear-gradient(139deg, #ff9397 0%, #ffc397 100%);
            border-radius: 35rpx;
            padding: 8rpx 12rpx;
            font-size: 20rpx;
            color: #fff;
            margin-right: 20rpx;
          }
        }
      }
      .actt-desc {
        background-color: $white;
        .inforbox {
          padding: 32rpx 30rpx 32rpx 0;
          .title {
            padding: 0 32rpx;
            .title-h4 {
              color: $gray-500;
              font-weight: bold;
              line-height: 40rpx;
            }
            .title-p {
              margin-top: 10rpx;
            }
          }
          .sharefield {
            border-left: 1rpx $bg-gray-color solid;
            text-align: center;
            padding-left: 20rpx;
            font-size: $font-size-base;
            padding-right: 0;
            color: $gray-500;
          }
        }
        .actt-rule-box {
          padding: 30rpx 20rpx;
          border-top: 1rpx $bg-gray-color solid;
          .actt-desc-rule {
            line-height: 40rpx;
            .rule-label {
              display: inline-block;
              vertical-align: top;
              color: $gray-500;
            }
            .rule-span {
              display: inline-block;
              width: 80%;
              color: $gray-500;
            }
          }
        }
      }
    }
    .prodetail_inner {
      background: $bg-gray-color;
      .acttfield {
        background-color: $white;
        padding: 0 32rpx 12rpx;
        .promotion-content {
          padding-bottom: 12rpx;
        }
        .actt-tit {
          font-weight: bold;
          word-break: break-word;
          padding: 28rpx 0;
        }
        .xheditorReset {
          padding-bottom: 12rpx;
        }
        .event_wrap {
          .event_bar {
            padding: 26rpx 0;
            display: flex;
            position: relative;
            align-items: center;
            &:not(:nth-child(1)) {
              border-top: 1rpx $bg-gray-color solid;
            }
            .event_icon {
              margin-right: 30rpx;
              width: 56rpx;
              height: 56rpx;
              line-height: 50rpx;
              border: 1rpx $theme-color solid;
              color: $theme-color;
              border-radius: 100%;
              text-align: center;
            }
            .inner {
              padding-right: 20rpx;
              flex: 1;
              .event_title {
                line-height: 38rpx;
              }
              .event_titletip {
                line-height: 38rpx;
                color: $gray-300;
              }
              .event_time {
                line-height: 38rpx;
                color: $gray-300;
              }
            }
            .eventbtntips {
              text-align: center;
              margin-bottom: 10rpx;
              color: $gray-300;
            }
            .eventbtn {
              vertical-align: middle;
              color: $theme-color;
              text-align: center;
              width: 140rpx;
              line-height: 48rpx;
              border-radius: 64rpx;
              background: rgba(214, 176, 114, 0.12);
              &.disabled.eventbtn {
                background: $gray-100;
                color: $white;
              }
            }
          }
        }
      }
    }
  }

  .flm-footer {
    position: fixed;
    bottom: 0;
    width: 100%;
    bottom: 0;
    left: 0;
    padding: 18rpx 32rpx;
    padding-bottom: calc(18rpx + var(--safe-bottom));
    background: $white;
    border-top: 1rpx solid $bg-gray-color;
    .acct-btn {
      height: 80rpx;
      line-height: 80rpx;
      border-radius: 44rpx;
      color: $white;
      font-family: PingFangSC-Regular;
      background: $btn-bg;
    }
  }

  .main {
    padding: 0 31rpx;
    width: 590rpx;
    padding-bottom: 36rpx;
    background: $white;
    border-radius: 15rpx;
    box-sizing: border-box;
    overflow: hidden;
    text-align: center;
    .right {
      width: 100rpx;
      height: 100rpx;
      position: absolute;
      right: 0rpx;
      top: 0rpx;
      .close {
        color: $gray-300;
        text-align: center;
        font-size: 50rpx;
        position: absolute;
        right: 15rpx;
        top: 0rpx;
        font-weight: 100;
      }
    }
    .receive-img {
      width: 128rpx;
      height: 128rpx;
      border-radius: 70rpx;
      font-size: 100rpx;
      margin-top: 80rpx;
    }
    .receive-text {
      color: $gray-500;
      font-family: PingFangSC-Regular;
      font-size: 32rpx;
      letter-spacing: 0;
      text-align: center;
      font-weight: bold;
      line-height: 32rpx;
      margin-top: 40rpx;
      &.suc {
        color: #45bb44;
        font-weight: 500;
      }
      &.fail {
        color: #f76a49;
        font-weight: 500;
      }
    }
    .main-content {
      margin-top: 70rpx;
      .text1 {
        color: $gray-300;
        font-family: PingFangSC-Regular;
        font-size: 34rpx;
        letter-spacing: 0;
        text-align: center;
        line-height: 38rpx;
      }
    }
    .alert-btn {
      background-image: $btn-bg;
      border-radius: 40rpx;
      text-align: center;
      line-height: 80rpx;
      font-family: PingFangSC-Regular;
      font-size: 32rpx;
      color: $white;
      letter-spacing: 0;
      width: 90%;
      text-align: center;
      margin: 0 auto;
      margin-top: 50rpx;
    }
  }

  //无底部按钮时的样式
  .pro-bottom2 {
    padding-bottom: var(--safe-bottom);
  }
</style>
