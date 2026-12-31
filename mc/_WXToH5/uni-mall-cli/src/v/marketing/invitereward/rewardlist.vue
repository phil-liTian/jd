<template>
  <view>
    <mc-head backdelta="1" homeurl="123123" title="邀请奖励"></mc-head>
    <view class="rewardlist" :style="wrapStyle">
      <view class="rewardtab">
        <!--一级tab-->
        <view class="retabbox">
          <text v-for="(item, index) in retabs" :key="index" :class="index == curidx ? 'cur' : ''" @click="selectclickFun" :data-index="index" :data-curidx="curidx">{{ item }}</text>
        </view>

        <!--二级tab-->
        <view class="secmenu">
          <view class="prokind">
            <view class="ptab" :class="pindex == 11 && isfirtab ? 'cur' : ''" data-index="11" @click="clickFun" data-type="全部">全部</view>
            <view class="ptab" :class="sindex == curnum && !isfirtab ? 'cur' : ''" @click="clickShowHoverFun" data-index="22">{{ typeName }}<view class="solidarw"></view></view>
          </view>
          <view :class="'hover ' + (isShowHover ? 'showhover' : '')">
            <view class="hover-content">
              <text v-for="(item, index) in archtypes" :key="index" :class="item.index == curnum ? 'cur' : ''" @click="clickFun" :data-index="item.index" :data-curnum="curnum" :data-type="item.name">{{ item.name }}</text>
            </view>
          </view>
        </view>
      </view>
      <view :class="'mask ' + (isShowHover ? 'showmask' : '')" @click="clickShowHoverFun" data-index="0"></view>
      <!--list-->
      <view class="list">
        <view v-for="(item, index) in list" :key="index" class="item" @click="gotoDetail" :data-type="item.Type" :data-itemid="item.ItemID" :data-url="item.Url">
          <view class="picbox">
            <image :src="item.imgURl" class="pic"></image>
          </view>
          <view class="con">
            <view class="tit">{{ item.Name }}</view>
            <view class="sectit">
              <image src="http://i1.mallcoo.cn/sp_mall//6ahc02ab-364c-4079-ba72-53752d32b624.png"></image><text>{{ item.RewardTime }}</text>
            </view>
            <view class="date" v-if="item.usefulLife">使用期限：{{ item.usefulLife }}</view>
          </view>
        </view>

        <view v-if="hasLoadingText" class="loadnew">{{ loadText }}</view>
        <view v-if="hasNoDataText" class="nodatanew">
          <image src="https://i1.mallcoo.cn/sp_mall/79u7ld73-1b2d-4fda-907c-fbce0a34d41c.png" class="pic" mode="widthFix"> </image>
          <view class="text">空空如也哦...</view>
          <view class="s_btn_lg" @click="sharepop" v-if="btnType == 2 && !inviteData.IsOver">立即邀请好友得好礼</view>
        </view>
      </view>
    </view>
    <!--分享-->
    <mc-share :isShow="beginShare" @closeCB="closepal" btntype="2" :shareDataGlobal="posterdata" v-if="beginShare"><view></view></mc-share>
  </view>
</template>

<script>
  import { mapGetters } from 'vuex'
  export default {
    data() {
      return {
        jifen: this.$store.getters.ext.jifen,
        index: 0,
        sindex: 1,
        pindex: 11,
        curidx: 0,
        curnum: '',
        isfirtab: true,
        // typeIndex: '',
        retabs: ['邀请奖励', '受邀奖励'],
        archtypes: [
          { index: 1, name: this.$store.getters.ext.jifen },
          { index: 2, name: '券' },
          { index: 3, name: '抽奖机会' },
          { index: 4, name: '团购机会' },
          { index: 5, name: '满赠机会' },
        ],
        pageIndex: 1,
        pageSize: 10,
        over: false,
        hasLoadingText: false,
        hasNoDataText: false,
        loadText: '',
        isOver: false,
        inviteData: null,
        list: [],
        miniQrcode: '',
        isShow: false,
        subscribeMessageConfig: [
          {
            msgkey: 900,
            // key值根据msg.js中的来
            template: null,
          },
        ],
        isShowHover: false,
        typeName: '按奖励类型',
        btnType: 0,
        posterdata: {}, //海报分享数据
        shareData: {},
        beginShare: false,
      }
    },
    props: {},
    computed: {
      ...mapGetters(['mid', 'domain', 'appId']),
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad(options) {
      this.options = this.$Route.query
      this.btnType = this.options.btntype
      this.getRewardRecord(true)
      this.getInvitingActivity()
    },

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom() {
      this.loadMore()
    },

    /**
     * 用户点击右上角分享
     */
    onShareAppMessage(res) {
      if (!this.isShow) {
        return
      }

      if (this.beginShare) {
        this.beginShare = false
      }

      const inviteData = this.inviteData
      const uid = this.$common.getUid()
      //转发落地页地址（与原生 onShareAppMessage 一致：ActivityType==2 用不含 ItSelf/type 的地址，否则用含的）
      const surl1 = `/v/marketing/invitereward/poster?id=${inviteData.ID}&uid=${uid}&ItSelf=${inviteData.ItSelf}&type=${inviteData.ActivityType}&from=singlemessage`
      const surl2 = `/v/marketing/invitereward/poster?id=${inviteData.ID}&uid=${uid}&from=singlemessage`
      const shareUrl = `/v/index/index?mid=${this.mid}&url=${encodeURIComponent(inviteData.ActivityType == 2 ? surl2 : surl1)}`
      return {
        title: inviteData.UserShareContent.Title,
        path: shareUrl,
        imageUrl: this.$common.formatImgUrl(inviteData.UserShareContent.Poster, 500, 400, 3, 100, 'jpg'),
      }
    },

    onShareTimeline() {
      return {
        title: this.inviteData.UserShareContent.Title,
      }
    },
    methods: {
      //一级tab切换
      selectclickFun(e) {
        const index = e.currentTarget.dataset.index
        const curidx = e.currentTarget.dataset.curidx

        if (index != curidx) {
          this.isShowHover = false
          this.curidx = index
          //只要切换一级菜单则二级菜单重置
          this.isfirtab = true
          this.curnum = ''
          this.typeName = '按奖励类型'
        } else {
          return false
        }
        if (index == '1') {
          //受邀奖励
          this.getBeInviteRewardRecord(true)
        } else {
          //邀请奖励
          this.getRewardRecord(true)
        }
      },

      //二级菜单筛选
      clickFun(e) {
        const index = e.currentTarget.dataset.index
        const curnum = e.currentTarget.dataset.curnum
        const type = e.currentTarget.dataset.type
        if (type != '全部') {
          this.isfirtab = false
          if (index != curnum) {
            this.curnum = index
            this.sindex = index
            this.typeName = type
            this.isShowHover = false
          } else {
            return false
          }
        } else {
          this.isfirtab = true
          this.curnum = ''
          this.isShowHover = false
          this.typeName = '按奖励类型'
        }

        //接口选择与一级tab保持一致（与原生逻辑对齐）
        if (this.curidx == '1') {
          this.getBeInviteRewardRecord(true)
        } else {
          this.getRewardRecord(true)
        }
      },
      clickShowHoverFun(e) {
        this.isShowHover = !this.isShowHover
      },

      gotoDetail(e) {
        const type = e.currentTarget.dataset.type
        const itemID = e.currentTarget.dataset.itemid

        if (type == 1) {
          //积分
          const url = this.domain + 'a/user/' + this.mid + '/point/list'
          this.$common.goRoutePage({ url })
        } else if (type == 2) {
          //抽奖机会
          const url = e.currentTarget.dataset.url
          const surl = `${this.domain}a/lottery/${this.mid}/?biid=${itemID}&_needLogin=1`
          //url接口返回为空时跳转拼接的地址
          const gotourl = !this.$common.isNullOrEmpty(url) ? url : surl
          this.$common.goRoutePage({ url: gotourl })
        } else if (type == 3) {
          //券
          const url = this.domain + 'a/coupon/' + this.mid
          this.$common.goRoutePage({ url })
        } else if (type == 4) {
          //团购
          const url = this.domain + 'a/tuan/' + this.mid + '/tuan/index'
          this.$common.goRoutePage({ url })
        } else if (type == 5) {
          //满赠
          const url = this.domain + 'a/incentive/' + this.mid + '/IncentiveInfo/detail?ibrID=' + itemID
          this.$common.goRoutePage({ url })
        }
      },
      //被邀请奖励
      async getBeInviteRewardRecord(first) {
        if (first) {
          this.pageIndex = 1
          this.list = []
          this.isOver = false
        }

        if (this.isOver) {
          return
        }

        uni.showLoading({
          mask: true,
          title: '加载中...',
        })
        let over = false
        let tips = ''

        const res = await this.$axios({
          url: 'api/invite/Invite/GetBeInviteRewardRecord',
          data: {
            MallID: this.mid,
            UID: this.$common.getUid(),
            pageIndex: this.pageIndex,
            pageSize: this.pageSize,
            Type: this.curnum,
          },
        })
        if (res.m === 1) {
          const result = res.d

          if (result != null && result.length > 0) {
            if (result.length < this.pageSize) {
              over = true
              tips = '以上为全部'
            } else {
              tips = '正在加载中...'
            }

            for (let i = 0; i < result.length; i++) {
              result[i].RewardTime = this.$common.isNullOrEmpty(result[i].RewardTime) ? '' : this.$common.dateFormat(result[i].RewardTime, 'yyyy.MM.dd HH:mm')
              result[i].usefulLife =
                this.$common.isNullOrEmpty(result[i].EnableTime) || this.$common.isNullOrEmpty(result[i].ExpiredTime)
                  ? ''
                  : this.$common.dateFormat(result[i].EnableTime, 'yyyy.MM.dd') + '-' + this.$common.dateFormat(result[i].ExpiredTime, 'yyyy.MM.dd')

              if (result[i].Type == 1) {
                result[i].Name = '获得' + result[i].RewardBonus + this.jifen
                result[i].imgURl = 'http://i1.mallcoo.cn/sp_mall//62h80acb-9619-40c4-88f8-27c9ee2bcf20.png'
              } else if (result[i].Type == 2) {
                result[i].imgURl = 'http://i1.mallcoo.cn/sp_mall//61he0e75-bf69-4788-89bd-bcb22e7bad16.png'
              } else if (result[i].Type == 3) {
                result[i].imgURl = 'http://i1.mallcoo.cn/sp_mall//67h1028d-0307-442b-8a3d-c0e42f2e5935.png'
              } else if (result[i].Type == 4) {
                result[i].imgURl = 'https://i1.mallcoo.cn/sp_mall/7bo7ob40-0958-4ac1-9931-5a3f6f1c17ba.png'
              } else if (result[i].Type == 5) {
                result[i].imgURl = 'https://i1.mallcoo.cn/sp_mall/7bo6o4bc-787f-4f26-a9d4-45f1b20ea747.png'
              }
            }

            const list = this.list.concat(result)

            const pageIndex = ++this.pageIndex

            this.list = list
            this.pageIndex = pageIndex
            this.isOver = over
            this.hasLoadingText = true
            this.loadText = tips
            this.hasNoDataText = false
          } else {
            this.isOver = true
            this.hasLoadingText = this.pageIndex == 1 ? false : true
            this.loadText = '以上为全部'
            this.hasNoDataText = this.pageIndex == 1 ? true : false
          }

          uni.hideLoading()
        } else {
          uni.hideLoading()
          uni.showToast({
            icon: 'none',
            image: 'https://i1.mallcoo.cn/sp_mall/6dgdyf6c-fc18-4ec2-a2af-4dfdfc463cac.png',
            title: '加载超时',
          })
        }
      },
      //邀请奖励
      async getRewardRecord(first) {
        if (first) {
          this.pageIndex = 1
          this.list = []
          this.isOver = false
        }

        if (this.isOver) {
          return
        }

        uni.showLoading({
          mask: true,
          title: '加载中...',
        })
        let over = false
        let tips = ''
        const res = await this.$axios({
          url: 'api/invite/Invite/GetRewardRecord',
          data: {
            MallID: this.mid,
            UID: this.$common.getUid(),
            pageIndex: this.pageIndex,
            pageSize: this.pageSize,
            Type: this.curnum,
          },
        })
        if (res.m === 1) {
          const result = res.d

          if (result != null && result.length > 0) {
            if (result.length < this.pageSize) {
              over = true
              tips = '以上为全部'
            } else {
              tips = '正在加载中...'
            }

            for (let i = 0; i < result.length; i++) {
              result[i].RewardTime = this.$common.isNullOrEmpty(result[i].RewardTime) ? '' : this.$common.dateFormat(result[i].RewardTime, 'yyyy.MM.dd HH:mm')
              result[i].usefulLife =
                this.$common.isNullOrEmpty(result[i].EnableTime) || this.$common.isNullOrEmpty(result[i].ExpiredTime)
                  ? ''
                  : this.$common.dateFormat(result[i].EnableTime, 'yyyy.MM.dd') + '-' + this.$common.dateFormat(result[i].ExpiredTime, 'yyyy.MM.dd')

              if (result[i].Type == 1) {
                result[i].Name = '获得' + result[i].RewardBonus + this.jifen
                result[i].imgURl = 'http://i1.mallcoo.cn/sp_mall//62h80acb-9619-40c4-88f8-27c9ee2bcf20.png'
              } else if (result[i].Type == 2) {
                result[i].imgURl = 'http://i1.mallcoo.cn/sp_mall//61he0e75-bf69-4788-89bd-bcb22e7bad16.png'
              } else if (result[i].Type == 3) {
                result[i].imgURl = 'http://i1.mallcoo.cn/sp_mall//67h1028d-0307-442b-8a3d-c0e42f2e5935.png'
              } else if (result[i].Type == 4) {
                result[i].imgURl = 'https://i1.mallcoo.cn/sp_mall/7bo7ob40-0958-4ac1-9931-5a3f6f1c17ba.png'
              } else if (result[i].Type == 5) {
                result[i].imgURl = 'https://i1.mallcoo.cn/sp_mall/7bo6o4bc-787f-4f26-a9d4-45f1b20ea747.png'
              }
            }

            const list = this.list.concat(result)

            const pageIndex = ++this.pageIndex

            this.list = list
            this.pageIndex = pageIndex
            this.isOver = over
            this.hasLoadingText = true
            this.loadText = tips
            this.hasNoDataText = false
          } else {
            this.isOver = true
            this.hasLoadingText = this.pageIndex == 1 ? false : true
            this.loadText = '以上为全部'
            this.hasNoDataText = this.pageIndex == 1 ? true : false
          }

          uni.hideLoading()
        } else {
          uni.hideLoading()
          uni.showToast({
            icon: 'none',
            image: 'https://i1.mallcoo.cn/sp_mall/6dgdyf6c-fc18-4ec2-a2af-4dfdfc463cac.png',
            title: '加载超时',
          })
          console.log('errorCallback = ' + JSON.stringify(res))
        }
      },

      loadMore() {
        //接口选择与一级tab保持一致（与原生逻辑对齐）
        if (this.curidx == '1') {
          this.getBeInviteRewardRecord(false)
        } else {
          this.getRewardRecord(false)
        }
      },

      getInvitingActivity() {
        return new Promise(async (resolve, reject) => {
          const res = await this.$axios({
            url: 'api/invite/Invite/GetInvitingActivity',
            data: {
              MallID: this.mid,
            },
          })
          if (res.m === 1) {
            const data = res.d
            const uid = this.$common.getUid()
            //小程序码路径：ActivityType==2 用不含 ItSelf/type 的地址，否则用含 ItSelf/type 的地址（与原生一致）
            const miniurl1 = `/${this.mid}/ivt/pst?uid=${uid}&id=${data.ID}`
            const miniurl2 = `/${this.mid}/ivt/pst?uid=${uid}&ItSelf=${data.ItSelf}&type=${data.ActivityType}&id=${data.ID}`
            //H5分享落地页地址
            const surl1 = `/v/marketing/invitereward/poster?id=${data.ID}&uid=${uid}&ItSelf=${data.ItSelf}&type=${data.ActivityType}&from=singlemessage`
            const surl2 = `/v/marketing/invitereward/poster?id=${data.ID}&uid=${uid}&from=singlemessage`
            const shareUrl = `/v/index/index?mid=${this.mid}&url=${encodeURIComponent(data.ActivityType == 2 ? surl2 : surl1)}`

            this.inviteData = data
            this.isShow = true
            this.posterdata = {
              titType: data.ActivityType == 2 ? 10 : 8,
              Name: data.ShareContent.Title,
              goodsImg: this.$common.formatImgUrl(data.ShareContent.Poster, 710, 340, 1, 80, 'jpg'),
              miniQrcode:
                `${process.env.VUE_APP_API_LITEAPP}/WxMiniAppCode/GetWxaShortCodeV2?appId=` +
                this.appId +
                '&path=' +
                encodeURIComponent(data.ActivityType == 2 ? miniurl2 : miniurl1) +
                '&mallId=' +
                this.mid, //分享链接地址
              title: data.ShareContent.Title,
              path: shareUrl,
              imageUrl: this.$common.formatImgUrl(data.ShareContent.Poster, 300, 300, 3, 80, 'jpg'),
              bImg: 'https://i1.mallcoo.cn/sp_mall/7c10zceb-8f0c-483c-a669-251a251f7294.png', //爆款图标
            }
            // 动态设置分享数据
            this.shareData = Object.assign({}, this.shareData, this.posterdata)
            resolve()
          } else {
            reject()
          }
        })
      },

      async AuthApply() {
        const AuthApplyId = await this.$common.requestSubscribeMessage({ subscribeMessageConfig: this.subscribeMessageConfig, msgkey: 900 })
        const ActivityID = this.inviteData.ID
        const res = await this.$axios({
          url: 'api/invite/invite/AuthApply',
          data: {
            ActivityID,
            AuthApplyId,
            MallID: this.mid,
          },
        })
        if (res.m === 1) {
          console.log('订阅兑换通知成功')
        } else {
          console.log('订阅兑换通知失败')
        }
      },

      //分享
      sharepop() {
        this.AuthApply()

        if (this.inviteData) {
          this.beginShare = true
        } else {
          Promise.all([this.getInvitingActivity()])
            .then((result) => {
              this.beginShare = true
            })
            .catch((error) => {
              uni.showToast({
                icon: 'none',
                duration: 2000,
                title: '邀请失败',
              })
            })
        }
      },

      closepal() {
        this.beginShare = false
      },
    },
  }
</script>
<style>
  page {
    background: #fff;
    height: 100vh;
  }
</style>
<style lang="scss" scoped>
  .rewardtab {
    position: relative;
    z-index: 10;
  }

  .retabbox {
    display: flex;
    padding: 30rpx 150rpx;
    background: #fff;

    text {
      text-align: center;
      color: $level2-font-color;
      font-size: $h4-font-size;
      flex: 1;
      position: relative;

      &.cur {
        font-weight: $font-weight-bold;
        color: $level1-font-color;

        &:after {
          content: '';
          position: absolute;
          bottom: -30rpx;
          left: 50%;
          transform: translate(-50%, 0);
          width: 40rpx;
          height: 6rpx;
          border-radius: 8rpx;
          background: $theme-color;
        }
      }
    }
  }

  .secmenu {
    position: relative;
    .prokind {
      display: flex;
      padding: 20rpx 32rpx;
      background: #fff;
      border-top: 1rpx $border-gray-color solid;

      .ptab {
        font-size: 28rpx;
        padding: 0 14rpx;
        height: 56rpx;
        line-height: 56rpx;
        display: block;
        flex: 1;
        white-space: nowrap;
        background: $bg-gray-color;
        border-radius: 28rpx;
        text-align: center;
        margin-right: 30rpx;
        .solidarw {
          display: inline-block;
          border: transparent solid;
          border-top-color: #aaa;
          border-width: 12rpx 8rpx 12rpx 8rpx;
          margin: 8rpx 0 0 10rpx;
          vertical-align: middle;
        }
        &.cur {
          background: rgba(254, 242, 223, 0.8);
          color: $theme-color;
          .solidarw {
            border-top-color: $theme-color;
          }
        }
      }
    }

    .hover {
      position: absolute;
      width: 100%;
      background-color: #fff;
      top: 95rpx;
      display: none;
      padding: 15rpx 32rpx;
      border-radius: 0 0 16rpx 16rpx;
      .hover-content {
        display: flex;
        flex-wrap: wrap;
        width: 100%;

        text {
          font-size: 28rpx;
          padding: 0 14rpx;
          height: 56rpx;
          line-height: 56rpx;
          width: 208rpx;
          margin: 20rpx 0rpx;
          margin-right: 30rpx;
          white-space: nowrap;
          background: $bg-gray-color;
          border-radius: 28rpx;
          text-align: center;

          &.cur {
            background: rgba(254, 242, 223, 0.8);
            color: $theme-color;
          }
        }

        text:nth-child(3) {
          margin-right: 0;
        }
      }
    }
  }

  .mask {
    width: 100%;
    height: 100%;
    height: 100vh;
    position: fixed;
    top: 0;
    bottom: 0;
    left: 0;
    right: 0;
    background-color: rgba(0, 0, 0, 0.4);
    z-index: 1;
  }
  .showmask,
  .showhover {
    display: block !important;
  }
  .rewardlist .list {
    padding: 24rpx;

    .item {
      margin-bottom: 24rpx;
      background: #fff;
      border-radius: 32rpx;
      padding: 32rpx 40rpx 32rpx 20rpx;
      display: flex;
      align-items: center;
      height: 184rpx;
      box-shadow: 0 0 32px 0 rgba(0, 0, 0, 0.06);

      .picbox {
        margin-right: 24rpx;
        width: 120rpx;
      }

      .pic {
        display: block;
        width: 80rpx;
        height: 80rpx;
        margin: 0 auto;
      }

      .con {
        width: 76%;

        .tit {
          font-size: 34rpx;
          font-weight: bold;
          margin-bottom: 8rpx;
          @extend %ellipsis;
        }

        .sectit {
          color: $level2-font-color;

          image {
            width: 24rpx;
            height: 24rpx;
            vertical-align: middle;
            margin-right: 10rpx;
          }
        }

        .date {
          font-size: 26rpx;
          color: $level2-font-color;
          margin-top: 16rpx;
        }
      }
    }
  }

  /*没数据*/
  .nodatanew {
    .pic {
      display: block;
      width: 250rpx;
      height: 250rpx;
      margin: 185rpx auto 45rpx;
    }

    .text {
      color: $level2-font-color;
      font-size: $h4-font-size;
      text-align: center;
    }

    .s_btn_lg {
      width: 65%;
      margin-top: 72rpx;
      font-weight: $font-weight-bold;
    }
  }
</style>
