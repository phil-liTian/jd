<template>
  <view class="page">
    <mc-head title="支付结果" :showBack="false"></mc-head>
    <view class="pgresult" :style="wrapStyle">
      <view class="inner">
        <image :src="resultData.img" v-if="!resultData.scoreDeducting" mode="widthFix"></image>
        <view :class="(resultData.Payed ? 'cor-green' : 'cor-red') + ' name'" v-if="!resultData.scoreDeducting">{{ resultData.title }}</view>
        <view class="icon icon-verify" v-if="resultData.scoreDeducting"></view>
        <view class="name" v-if="resultData.scoreDeducting">金额已支付</view>
        <view class="waittxt fc_default" v-if="resultData.scoreDeducting">{{ jifen }}扣减中, 请稍后…</view>
      </view>
      <view class="inner dis_none">
        <image src="https://i1.mallcoo.cn/sp_mall/7fs7jc28-12e8-4481-9cd6-805f08c861f4.png" mode="widthFix"></image>
        <view class="cor-green name" v-if="resultData.TuanType != 2 || resultData.GroupId == 0">支付成功</view>
        <view class="cor-green name" v-if="resultData.TuanType == 2 && resultData.GroupId > 0">{{ groupDetail.OfferedNumber < groupDetail.GroupPeopleNumber ? '支付成功' : '拼单成功' }}</view>
      </view>

      <!--拼团-->
      <view class="fighting" v-if="resultData.TuanType == 2 && resultData.GroupId > 0 && !resultData.scoreDeducting && resultData.Payed">
        <view class="item">
          <view class="lattend dis_flex" v-if="!waiting">
            <view class="flord">
              <view class="tag">拼主</view>
              <image :src="groupDetail.LeaderAvatar"></image>
            </view>
            <view class="faudience">
              <view class="imgs">
                <template v-for="(item, index) in groupDetail.GroupMemberInfos">
                  <image :key="index" :data-idx="index" v-if="index < 4" :src="item.Avatar"></image>
                </template>
                <image v-if="groupDetail.OfferedNumber < groupDetail.GroupPeopleNumber && groupDetail.OfferedNumber < 4" src="https://i1.mallcoo.cn/sp_mall/6ed71bc7-ada1-44cc-8222-e830fb1a634f.png"></image>
              </view>
            </view>
          </view>
          <!--等待结果-->
          <view class="waitres taC" v-if="waiting">
            <image src="https://i1.mallcoo.cn/sp_mall/6edbo307-066c-4328-a66a-8306f7ccc253.png"></image>
            <text>请耐心等待拼单结果</text>
          </view>
          <view class="invitpin" v-if="groupDetail.OfferedNumber < groupDetail.GroupPeopleNumber && !waiting">
            <view class="lmar">
              <view class="ltit"
                >还差<text class="fc_default">{{ groupDetail.GroupPeopleNumber - groupDetail.OfferedNumber }}人</text> 赶快邀请好友来拼单</view
              >
              <view class="lastnum">仅剩{{ groupDetail.GroupPeopleNumber - groupDetail.OfferedNumber }}个名额， {{ groupDetail.lastTime }}</view>
              <view class="tip">扫描右方二维码参与拼团</view>
            </view>
            <image :src="tuanDetail.qrShare" class="code"></image>
          </view>
          <view class="fgitem dis_flex">
            <image :src="tuanDetail.BigImage" class="pic"></image>
            <view class="fcon">
              <view class="ftit">{{ tuanDetail.Name }}</view>
              <view class="price fc_default" v-if="tuanDetail.showPriceOnly">￥{{ tuanDetail.GroupPrice }}</view>
              <view class="price fc_default" v-if="!tuanDetail.showPriceOnly">{{ tuanDetail.payment }}</view>
            </view>
            <image src="https://i1.mallcoo.cn/sp_mall/61g1y0b6-b54d-40de-8c16-754fe3402901.png" v-if="groupDetail.OfferedNumber >= groupDetail.GroupPeopleNumber && !waiting" class="pinstate"></image>
          </view>
        </view>
      </view>

      <view class="btns dis_flex">
        <button @tap="payAgain" :data-url="resultData.h_href">继续购买</button>
        <button
          class="check"
          @tap="checkOrder"
          v-if="
            resultData.TuanType != 2 ||
            (resultData.TuanType == 2 && groupDetail.OfferedNumber >= groupDetail.GroupPeopleNumber) ||
            (resultData.TuanType == 2 && resultData.GroupId == 0) ||
            (resultData.TuanType == 2 && !resultData.Payed) ||
            (resultData.TuanType == 2 && resultData.scoreDeducting)
          "
          :data-url="resultData.p_href"
          >查看订单</button
        >
        <button class="sharebtn" v-if="resultData.TuanType == 2 && groupDetail.OfferedNumber < groupDetail.GroupPeopleNumber && resultData.Payed && !resultData.scoreDeducting">
          <mc-share :shareDataGlobal="shareData">
            <text class="share">分享好友</text>
          </mc-share>
        </button>
      </view>
    </view>

    <!-- 推荐位 -->
    <mc-featured :linkUrl="recommendData.ResUrl" :customStyle="'padding: 72rpx 32rpx 0;'" :imgUrl="recommendData.Photo"></mc-featured>

    <!-- 企微码组件 -->
    <view class="qrcode-display-box" v-if="qrCodeConfig.businessConfigId">
      <mc-qycode ref="mcQyCode" />
    </view>
  </view>
</template>

<script>
  import { mapGetters } from 'vuex'
  export default {
    data() {
      return {
        oid: '',
        //订单id
        resultData: {
          scoreDeducting: false,
          img: '',
          title: '',
          TuanType: 0,
          GroupId: 0,
          Payed: false,
          h_href: '',
          p_href: '',
        },
        //支付结果数据
        recommendData: {
          Photo: '',
          ResUrl: '',
        },
        commentData: {},
        motto: 'Hello World',
        imgUrl: '',
        qrImg: '',
        goodsImg: '',
        logoImg: '',
        rightImg: '',
        posterdata: {}, //海报分享数据
        groupDetail: {
          OfferedNumber: 0,
          GroupPeopleNumber: 0,
          LeaderAvatar: '',
          GroupMemberInfos: [],
          lastTime: '',
        },
        //拼单详情
        serverTime: '',
        //系统时间
        setTimeInterval: '',
        beginShare: false,
        timeDiff: 0,
        timer: 0,
        isShow: false,
        isHiddenFriends: false,
        waiting: false,
        posterCanShare: false,
        isCanGotoDetail: true,
        jifen: '',
        tuanDetail: {
          qrShare: '',
          BigImage: '',
          Name: '',
          GroupPrice: '',
          showPriceOnly: false,
          payment: '',
          bigImageShare: '',
        },
        canInvite: false,
        getData: true, //遍历获取信息
        qrCodeConfig: {},
      }
    },
    computed: {
      ...mapGetters(['platform', 'isInsideWechat']),
    },

    components: {},
    props: {},

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      this.options = this.$Route.query
      this.oid = this.options.oid || ''
      this.Sa = {
        ...this.Sa,
        id: this.oid,
      }
      this.jifen = this.$store.getters.ext.jifen
      this.getdata()
      this.getRecommend()
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {
      if (this.groupDetail != null) {
        this.serverTime = Date.now() - this.timeDiff
        this.timeInterval()
      }
    },

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function () {
      this.timer = 0
      this.getData = false
      clearInterval(this.setTimeInterval)
    },

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function () {
      this.timer = 0
      this.getData = false
      clearInterval(this.setTimeInterval)
    },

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
      this.closepal()
      return this.shareData
    },
    methods: {
      async getdata() {
        if (!this.getData) {
          return
        }
        const self = this
        var postData = {
          MallID: this.$store.getters.mid,
          OrderId: self.oid,
        }
        const res = await this.$axios({ url: `api/tuan/Order/GetPayResult`, data: postData })
        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          var data = res.d

          const p_href = `v/marketing/tuan/order/detail?oid=${self.oid}` //查看订单链接
          const h_href = `v/marketing/tuan/index` //团购列表

          data.p_href = p_href
          data.h_href = h_href
          data.img = res.d.Payed ? self.$store.state.base.envConfig.img + 'sp_mall/69x0pdd9-f3d1-496e-82da-68bb14e071e8.png' : self.$store.state.base.envConfig.img + 'sp_mall/6fx0pc4c-1ab5-45d5-a04e-be7ffb93babc.png'
          data.title = data.Payed ? '支付成功' : '交易失败'
          self.getShareData(data.TuanId)

          if (data.TuanType == 2 && data.GroupId > 0) {
            self.getGroupDetail(data.GroupId, data.TuanId)
            self.getTuanDetail(data.GroupId, data.TuanId)
          }
          self.getTuanQrCodeConfig(data.TuanId)

          data.scoreDeducting = false

          if (data.IsUsedScore) {
            if (data.ScoreStatus == 70) {
              data.scoreDeducting = true
              self.resultData = data
              self.getdata()
              return
            } else if (data.ScoreStatus == 90) {
              data.Payed = false
              data.img = self.$store.state.base.envConfig.img + 'sp_mall/6fx0pc4c-1ab5-45d5-a04e-be7ffb93babc.png'
              data.title = '交易失败'
            }
          }
          self.resultData = data
        }
      },
      getUid: function () {
        return this.$store.getters.uid || ''
      },
      async getGroupDetail(groupId, tuanId) {
        if (!this.getData) {
          return
        }
        const self = this
        var postData = {
          MallID: this.$store.getters.mid,
          TuanId: tuanId,
          GroupId: groupId,
          UserId: this.getUid(),
        }
        const res = await this.$axios({ url: `api/tuan/Tuan/GetGroupDetail`, data: postData })
        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          const groupDetail = res.d.GroupInfo

          if (groupDetail) {
            self.serverTime = res.d.ServerTime * 1000
            self.timeDiff = Date.now() - self.serverTime
            clearInterval(self.setTimeInterval)
            self.timer = 0

            if (self.$common.isNullOrEmpty(groupDetail.LeaderAvatar)) {
              groupDetail.LeaderAvatar = 'https://i1.mallcoo.cn/mc/56465fb0-7d5f-4940-bb9e-a09cb3002f0b_158x159_0_0_80.jpg'
            } else {
              if (groupDetail.LeaderAvatar.indexOf('http') == -1) {
                groupDetail.LeaderAvatar = self.$common.formatImgUrl(groupDetail.LeaderAvatar, 48, 48, 1, 80)
              }
            }

            if (!self.$common.isNullOrEmpty(groupDetail.ExpireTime)) {
              groupDetail.ExpireTime = groupDetail.ExpireTime * 1000
            }

            const groupMemberInfos = groupDetail.GroupMemberInfos

            if (groupMemberInfos && groupMemberInfos.length > 0) {
              for (var n in groupMemberInfos) {
                if (self.$common.isNullOrEmpty(groupMemberInfos[n].Avatar)) {
                  groupMemberInfos[n].Avatar = 'https://i1.mallcoo.cn/mc/56465fb0-7d5f-4940-bb9e-a09cb3002f0b_158x159_0_0_80.jpg'
                } else {
                  if (groupMemberInfos[n].Avatar.indexOf('http') == -1) {
                    groupMemberInfos[n].Avatar = self.$common.formatImgUrl(groupMemberInfos[n].Avatar, 48, 48, 1, 80)
                  }
                }
              }
            }

            if (self.resultData.Payed) {
              if (groupDetail.GroupStatus == 20) {
                self.waiting = false

                if (groupDetail.OfferedNumber == groupDetail.GroupPeopleNumber) {
                  self.waiting = true
                }
                self.canInvite = true
              } else if (groupDetail.GroupStatus == 40) {
                self.resultData.title = '拼单成功'
                self.waiting = false
              }
            }

            if (groupDetail.ExpireTime > 0) {
              if (groupDetail.ExpireTime > self.serverTime) {
                self.timeInterval()
              }
            } else {
              self.getGroupDetail(groupId, tuanId)
            }
            self.groupDetail = groupDetail

            // 动态设置分享地址 跳转到团购详情
            let url = `v/marketing/tuan/detail?tid=${self.resultData.TuanId}` //跳转链接;
            const canInvite = self.canInvite
            if (canInvite) {
              url += '&gid=' + self.resultData.GroupId
            }
            const shareUrl = `/v/index/index?mid=${self.$store.getters.mid}&url=${encodeURIComponent(url)}`
            self.shareData = Object.assign({}, self.shareData, {
              title: self.groupDetail.TuanName,
              path: shareUrl,
            })
          }
        } else {
          self.$common.showToast(res.e)
        }
      },
      //获取分享数据
      async getShareData(tuanId) {
        const self = this
        var postData = {
          MallId: this.$store.getters.mid,
          TuanId: tuanId,
        }

        const res = await this.$axios({ url: `api/tuan/Tuan/Share`, data: postData })
        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          var data = res.d
          self.shareData = Object.assign({}, self.shareData, {
            title: data.Title,
            imageUrl: self.$common.formatImgUrl(data.Picture, 300, 240, 1, 100, '_raw'),
          })
          // #ifdef MP-WEIXIN
          data.AllowShare ? uni.showShareMenu({}) : uni.hideShareMenu({})
          // #endif
        }
      },
      async getTuanDetail(groupId, tuanId) {
        const self = this
        var postData = {
          MallID: this.$store.getters.mid,
          TuanId: tuanId,
          DataSource: this.$store.getters.tuanDataSource,
        }
        const res = await this.$axios({ url: `api/tuan/Tuan/Detail`, data: postData })
        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          var dataResult = res.d.Tuan
          let postdataBouns = 0
          let postdataPrice = dataResult.GroupPrice
          const postdataImg = dataResult.BigImage //生成海报需要

          dataResult.bigImageShare = self.$common.formatImgUrl(dataResult.BigImage, 680, 380, 1)
          dataResult.BigImage = self.$common.formatImgUrl(dataResult.BigImage, 738, 410, 1)
          let postBiImage = 'https://i1.mallcoo.cn/sp_mall/63scw028-2ddb-4f6a-a7bc-fc0f3e4a0483.png'
          dataResult.GroupPrice = dataResult.GroupPrice.toFixed(2)
          dataResult.showPriceOnly = true

          if (dataResult.IsCompatFullScore) {
            if (dataResult.IsAllowScoreDeduct) {
              dataResult.showPriceOnly = false

              if (dataResult.Type == 2) {
                dataResult.payScore = dataResult.GroupPayScore
                dataResult.payAmount = dataResult.GroupPayAmount
                postdataBouns = dataResult.GroupPayScore
                postdataPrice = dataResult.GroupPayAmount
              }

              if (dataResult.payAmount > 0) {
                dataResult.payment = '￥' + dataResult.payAmount

                if (dataResult.payScore > 0) {
                  dataResult.payment += ' +' + dataResult.payScore + self.jifen
                }
              } else {
                if (dataResult.payScore > 0) {
                  dataResult.payment = dataResult.payScore + self.jifen
                }
              }
            }
          }

          if (dataResult.Type == 2) {
            postBiImage = 'https://i1.mallcoo.cn/sp_mall/66s7wbce-6d18-41da-b0ad-1f311feebbeb.png'
          } else if (dataResult.Type == 3) {
            postBiImage = 'https://i1.mallcoo.cn/sp_mall/65s1wfe4-8488-452d-841d-8b815e7c2a14.png'
          }
          const detailUrl = `${self.$store.getters.domain}/v/marketing/tuan/detail?tid=${tuanId}&gid=${groupId}`
          dataResult.qrShare = `${self.$store.getters.domain}a/liteapp/api/WxMiniAppCode/GetWxaShortCode?appId=${self.$store.getters.appId}&path=${encodeURIComponent(detailUrl)}&mallId=${self.$store.getters.mid}`
          self.tuanDetail = dataResult
          self.posterdata = {
            titType: dataResult.Type,
            //团购 秒杀 拼团
            Bonus: postdataBouns,
            SkuPrice: postdataPrice,
            MarketPrice: dataResult.Price,
            shareTitle: dataResult.Name,
            //商品名称
            goodsImg: self.$common.formatImgUrl(postdataImg, 750, 750, 4, 80, 'jpg'),
            //商品图片
            miniQrcode: `${self.$store.getters.domain}${process.env.VUE_APP_API_LITEAPP}/WxMiniAppCode/GetWxaShortCode?appId=${self.$store.getters.appId}&path=${encodeURIComponent(detailUrl)}&mallId=${self.$store.getters.mid}`, //分享链接地址
            unionQrcode: encodeURIComponent(`${self.$store.getters.domain}/v/index/index?mid=${this.$store.getters.mid}&url=${encodeURIComponent(detailUrl)}`), //非微信环境二维码地址
            //分享链接地址
            bImg: postBiImage, //爆款图标
          }
          self.shareData = Object.assign({}, self.shareData, self.posterdata)
        }
      },
      timeInterval: function () {
        var self = this
        self.setTimeInterval = setInterval(function () {
          self.countDown()
        }, 100)
      },
      countDown: function () {
        //let groupDetail = this.groupDetail

        if (this.groupDetail == null) {
          return
        }

        //let timer = this.timer
        const serverTime = this.serverTime
        const expire = this.groupDetail.ExpireTime

        if (!this.$common.isNullOrEmpty(expire)) {
          const timeDifference = expire - serverTime - this.timer //时间差的毫秒数
          //console.log("timeDifference = " + timeDifference)

          if (timeDifference > 0) {
            var ms = Math.floor((timeDifference % 1000) / 100)
            var sec = Math.floor((timeDifference / 1000) % 60)
            var min = Math.floor((timeDifference / 1000 / 60) % 60)
            var hour = Math.floor((timeDifference / 1000 / 60 / 60) % 24)
            var days = Math.floor(timeDifference / 1000 / 60 / 60 / 24)

            if (sec < 10) {
              sec = '0' + sec
            }

            if (min < 10) {
              min = '0' + min
            }

            if (hour < 10) {
              hour = '0' + hour
            }

            var day = ''

            if (days > 0) {
              day = days + '天'
            }

            this.groupDetail.lastTime = day + hour + ':' + min + ':' + sec + '.' + ms + '后结束'
          } else {
            clearInterval(this.setTimeInterval)
            const isCanGotoDetail = this.isCanGotoDetail
            if (isCanGotoDetail) {
              const routeUrl = `v/marketing/tuan/order/detail?oid=${this.oid}` //查看订单链接
              this.$common.goRoutePage({ url: routeUrl, routeType: 'replace' })
              this.isCanGotoDetail = false
            }
          }
        }
        this.timer += 100
        this.$forceUpdate()
      },
      //暂时不处理
      async getRecommend() {
        const self = this
        var postData = {
          MallID: this.$store.getters.mid,
          ModuleID: 3,
          SubModuleID: 32,
        }
        const res = await this.$axios({ url: `api/content/Recommend/GetRecommend`, data: postData })
        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d) && res.d.Photo != null) {
          res.d.Photo = self.$common.formatImgUrl(res.d.Photo, 750, 240, 1)

          if (self.$common.isNullOrEmpty(res.d.ResUrl)) {
            res.d.ResUrl = ''
          }
          self.recommendData = res.d
        }
      },
      onShareTimeline: function () {
        return {
          title: this.shareData.title,
          query: 'oid=' + this.oid + '&changeMid=' + this.$store.getters.mid,
        }
      },
      payAgain: function (e) {
        const url = e.currentTarget.dataset.url
        this.$common.goRoutePage({ url, routeType: 'replaceAll' })
      },
      checkOrder: function (e) {
        const url = e.currentTarget.dataset.url
        this.$common.goRoutePage({ url, routeType: 'replaceAll' })
      },
      async getTuanQrCodeConfig(tuanId) {
        let dataSource = 0
        if (this.platform === 'mp-weixin') {
          dataSource = 10
        } else if (this.isInsideWechat) {
          dataSource = 5
        } else {
          return
        }
        const res = await this.$axios({
          url: 'api/tuan/Enterprise/QueryEnterpriseConfig',
          data: {
            MallId: this.mid,
            TuanId: tuanId,
            Channel: 1,
            DataSource: dataSource,
            PageLocation: 2, // 1：支付结果页
          },
        })
        if (res.m === 1 && res.d) {
          if (res.d.BusinessConfigId) {
            this.qrCodeConfig = {
              businessConfigId: res.d.BusinessConfigId,
              extend: {
                codeType: 2,
                codeTitle: res.d.Extend.MainTitle,
                codeDesc: res.d.Extend.SubTitle,
              },
            }
            this.$nextTick(() => {
              this.$refs.mcQyCode.init(this.qrCodeConfig)
            })
          }
        }
      },
    },
  }
</script>
<style lang="scss" scoped>
  .page {
    background-color: $white;
    height: 100vh;
  }

  /*订单结果*/
  .pgresult {
    background-color: $white;
    .inner {
      text-align: center;
      padding: 92rpx 0;
      image {
        width: 128rpx;
        height: 128rpx;
      }
      .name {
        margin-top: 32rpx;
        font-size: $h3-font-size;
      }
    }
    .btns {
      padding: 0 $padlr_normal;
      button {
        flex: 1;
        margin: 0 16rpx;
        text-align: center;
        font-size: $h2-font-size;
        border-radius: 48px;
        height: 95rpx;
        &:first-child {
          background-color: #f9f9f9;
          border: 1rpx solid rgba(5, 5, 5, 0.1);
          color: $gray-500;
          line-height: 92rpx;
        }
        &:last-child {
          flex: 1;
          margin: 0 16rpx;
          text-align: center;
          font-size: $h2-font-size;
          border-radius: 48px;
          background-image: $btn-bg;
          color: $white;
          border: 1rpx solid rgba(5, 5, 5, 0.1);
        }
        /deep/ .btns {
          padding: 20rpx;
          .sharebar1 {
            display: contents;
          }
        }
      }
      .check {
        line-height: 92rpx;
      }
      .sharebtn {
        line-height: initial;
      }
      .share {
        color: $white;
        font-size: $h2-font-size;
      }
    }
    .fighting .item .faudience .imgs {
      margin-top: 25rpx;
    }
  }
  /*拼团*/
  .fighting {
    background: $white;
    margin-top: 16rpx;
    font-size: 28rpx;
    padding-bottom: 16rpx;
    .tit {
      padding: 32rpx;
      color: $gray-500;
      .arrow-r {
        display: inline-block;
      }
    }
    .con {
      padding: 0 32rpx;
    }
    .item {
      overflow: auto;
      background: $white;
      box-shadow: 0 0 32rpx 0 rgba(0, 0, 0, 0.06);
      border-radius: 16rpx;
      margin-bottom: 20rpx;
      .flord {
        padding: 28rpx 40rpx 28rpx 0;
        display: inline-block;
        image {
          border-radius: 100%;
          width: 48rpx;
          height: 48rpx;
          margin-top: 15rpx;
        }
        .tag {
          width: 48rpx;
          line-height: 28rpx;
          background-image: $btn-bg;
          font-size: 20rpx;
          color: $white;
          border-radius: 4rpx;
          text-align: center;
          position: relative;
          &:after {
            display: block;
            content: '';
            position: absolute;
            bottom: -10rpx;
            left: 10rpx;
            border: 6rpx solid;
            border-color: #febf5a transparent transparent transparent;
          }
        }
      }
      .lattend {
        justify-content: space-between;
        padding-left: 40rpx;
      }
      .faudience {
        position: relative;
        display: inline-block;
        top: 16rpx;
        .tag {
          color: $theme-color;
          border: 1rpx $theme-color solid;
          border-radius: 8rpx;
          text-align: center;
          font-size: 20rpx;
          width: 80rpx;
          padding: 2rpx 0;
          position: absolute;
        }
        .imgs {
          margin-left: 10rpx;
          margin-top: 45rpx;
          white-space: nowrap;
        }
        image {
          width: 48rpx;
          height: 48rpx;
          border-radius: 100%;
          margin-left: -10rpx;
        }
      }
      .lastscore {
        margin-left: 40rpx;
        margin-right: 34rpx;
        white-space: nowrap;
        .lasttime {
          display: inline-block;
          // width:100rpx;
          color: $gray-300;
          font-size: 20rpx;
          margin-top: 12rpx;
          white-space: nowrap;
          text-align: left;
        }
      }
      .invitebtn {
        background: #efa600;
        border-radius: 24rpx;
        color: $white;
        text-align: center;
        font-size: 20rpx;
        line-height: 46rpx;
        white-space: nowrap;
        margin-right: 32rpx;
        margin-top: 50rpx;
        width: 100rpx;
        padding: 0;
        font-weight: bold;
      }
      .gofightbtn {
        background: #faf6ee;
        border-radius: 24rpx;
        font-weight: bold;
        color: $theme-color;
        text-align: center;
        font-size: 24rpx;
        line-height: 46rpx;
        white-space: nowrap;
        margin-right: 32rpx;
        width: 100rpx;
        padding: 0;
      }
    }
  }
  .cor-green {
    color: $common-color !important;
  }
  .cor-red {
    color: $redtip-color !important;
  }

  .fighting {
    padding-bottom: 38rpx;
    margin: 0 32rpx;
    .waitres {
      padding-top: 52rpx;
      padding-bottom: 10rpx;
      image {
        display: block;
        width: 120rpx;
        height: 120rpx;
        margin: 0 auto 20rpx;
      }
    }
    .item {
      .lattend {
        justify-content: center;
        padding-top: 12rpx;
        padding-left: 0;
      }
      .flord image,
      .faudience image {
        width: 80rpx;
        height: 80rpx;
      }
      .flord .tag {
        width: 80rpx;
        height: 42rpx;
        line-height: 42rpx;
        font-size: 28rpx;
        border-radius: 7rpx;
        &:after {
          bottom: -14rpx;
          border-width: 8rpx;
        }
      }
    }
    .fgitem {
      border-top: 1rpx #eee solid;
      margin: 20rpx 32rpx 0;
      padding: 42rpx 0 52rpx;
      position: relative;
      overflow: hidden;
      .pic {
        width: 120rpx;
        height: 120rpx;
        border-radius: 10rpx;
      }
      .fcon {
        flex: 1;
        margin-left: 24rpx;
        .ftit {
          color: $gray-500;
          font-size: 28rpx;
        }
        .price {
          font-size: 36rpx;
          margin-top: 10rpx;
        }
      }
      .pinstate {
        position: absolute;
        right: -30rpx;
        bottom: -30rpx;
        width: 130rpx;
        height: 130rpx;
      }
    }
    .invitpin {
      margin: 30rpx 0 30rpx;
      padding: 0 32rpx;
      display: flex;
      justify-content: space-between;
      align-items: center;
      .lmar {
        .ltit {
          color: $gray-500;
          font-size: 32rpx;
          font-weight: bold;
          margin-bottom: 20rpx;
        }
        .tip {
          color: $gray-500;
          margin-top: 36rpx;
        }
        .lastnum {
          color: $gray-300;
          font-size: 20rpx;
        }
      }
      .code {
        width: 148rpx;
        height: 148rpx;
      }
    }
  }

  @keyframes rotation_animate {
    from {
      transform: rotate(0deg);
    }
    to {
      transform: rotate(360deg);
    }
  }
  .icon.icon-verify {
    background-image: url('https://i1.mallcoo.cn/sp_mall/78u6r62b-6a34-42a0-881c-1dcbcffa2abb.png');
    margin: 0 auto;
    width: 110rpx;
    height: 120rpx;
    background-size: 110rpx;
    transform: rotate(360deg);
    animation: rotation_animate 1.2s linear infinite;
  }
  .waittxt {
    font-weight: bold;
    margin-top: 10rpx;
    margin-bottom: 80rpx;
  }
  .qrcode-display-box {
    display: flex;
    justify-content: center;
    margin-top: 48rpx;
    padding-bottom: 40rpx;
  }
</style>
