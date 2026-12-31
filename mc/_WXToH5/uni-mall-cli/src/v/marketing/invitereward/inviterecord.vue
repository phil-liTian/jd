<template>
  <view>
    <mc-head backdelta="1" homeurl="123123" title="邀请记录"></mc-head>
    <view class="rewardlist" :style="wrapStyle" v-if="list && list.length > 0">
      <view v-for="(item, index) in list" :key="index" class="item" :data-idx="index">
        <image src="https://i1.mallcoo.cn/sp_mall/78udr1a1-b4c4-4f6e-a553-1996a89a4373.png" class="pic"></image>
        <view class="box_flex">
          <view class="tit">{{ item.Name || '' }}</view>
          <view class="sectit">{{ item.Mobile }}</view>
          <view class="date"><image src="http://i1.mallcoo.cn/sp_mall//62gby893-ddca-432b-99a2-05bed0e511b7.png"></image>{{ item.DateTime }}</view>
        </view>
      </view>
      <view v-if="hasLoadingText" class="loadnew">{{ loadText }}</view>
    </view>
    <view v-if="hasNoDataText" class="nodatanew">
      <image src="https://i1.mallcoo.cn/sp_mall/79u7ld73-1b2d-4fda-907c-fbce0a34d41c.png" class="pic" mode="widthFix"></image>
      <view class="text">空空如也哦...</view>
      <view class="s_btn_lg" @click="sharepop" v-if="btnType == 2">立即邀请好友得好礼</view>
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
        pageIndex: 1,
        pageSize: 10,
        over: false,
        hasLoadingText: false,
        hasNoDataText: false,
        loading: false,
        loadText: '',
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
        btnType: 0,
        isShowpop: false,
        inviteData: '',
        posterdata: {}, //海报分享数据
        shareData: {},
        beginShare: false,
      }
    },
    computed: {
      ...mapGetters(['mid', 'domain', 'appId']),
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      this.getInvitedHistory()
      this.getInvitingActivity()
      this.options = this.$Route.query
      this.btnType = this.options.btntype
    },

    /**
     * 用户点击右上角分享
     */
    onShareAppMessage(res) {
      const inviteData = this.inviteData
      if (!this.isShow) {
        return
      }

      if (this.beginShare) {
        this.beginShare = false
      }

      return {
        title: inviteData.UserShareContent.Title,
        path: this.$common.getShareUrl(this.domain + 'a/custom/' + this.mid + '/invite/poster?id=' + inviteData.ID + '&uid=' + this.$common.getUid()),
        imageUrl: this.$common.formatImgUrl(inviteData.UserShareContent.Poster, 500, 400, 3, 100, 'jpg'),
      }
    },
    methods: {
      async AuthApply() {
        const res = await this.$axios({
          url: 'api/invite/invite/AuthApply',
          data: {
            ActivityID: this.inviteData.ID,
            AuthApplyId: '', // await this.$common.requestSubscribeMessage({ subscribeMessageConfig: this.subscribeMessageConfig, msgkey: 900 }),
            MallID: this.mid,
          },
        })
        if (res.m === 1) {
          console.log('订阅兑换通知成功')
        } else {
          console.log('订阅兑换通知失败')
        }
      },

      /**
       * 获取数据
       */
      async getInvitedHistory() {
        if (this.over || this.loading) {
          return
        }
        this.loading = true

        let over = false
        let hasNoDataText = false
        let hasLoadingText = false
        let loadText = ''
        const res = await this.$axios({
          url: 'api/invite/Invite/GetInvitedHistory',
          data: {
            MallID: this.mid,
            UID: this.$common.getUid(),
            pageIndex: this.pageIndex,
            pageSize: this.pageSize,
          },
        })
        if (res.m === 1) {
          const data = res.d
          const str = '' // 最后一页

          if (data.List != null) {
            let _count = data.InviteCount
            let _normalIndex = 0
            const _rewardCount = 0 //是否有奖励

            if (data.List.length > data.InviteCount) {
              //处理头部数据
              for (let _i = 0; _i < data.List.length; _i++) {
                if (data.List[_i].RewardStatus != 1) {
                  _normalIndex = _i
                  let isfull = false

                  if (data.RewardCount >= data.LimitCount) {
                    isfull = true
                  }

                  for (let _j = _i; _j >= 0; _j--) {
                    if (isfull) {
                      data.List[_j].InviteIndex = 0
                    } else {
                      data.List[_j].InviteIndex = data.InviteCount - 1 - _j
                    }
                  }

                  break
                }
              }

              for (let _i = _normalIndex; _i < data.List.length; _i++) {
                data.List[_i].InviteIndex = _count
                _count--

                if (_count === 0) {
                  _count = data.InviteCount
                }
              }
            } else {
              for (var _i = 0; _i < data.List.length; _i++) {
                data.List[_i].InviteIndex = data.List.length - _i
              }
            }

            if (data.List.length < this.pageSize) {
              over = true

              if (this.pageIndex == 1 && data.List.length == 0) {
                hasNoDataText = true
              } else {
                hasLoadingText = true
                loadText = '以上为全部'
              }
            } else {
              hasLoadingText = true
              loadText = '正在加载中...'
            }
          } else {
            hasNoDataText = true
            over = true
            data.List = []
          }

          var list = this.list.concat(data.List)

          this.list = list
          this.hasLoadingText = hasLoadingText
          this.hasNoDataText = hasNoDataText
          this.loadText = loadText
          this.over = over
          this.pageIndex = ++this.pageIndex
          setTimeout(() => {
            this.loading = false
          }, 50)
        } else {
          this.loading = false
          uni.showToast({
            icon: 'none',
            duration: 2000,
            title: res.e ? res.e : res.errMsg,
          })
        }
      },

      /**
       * 下拉加载更多
       */
      loadMore() {
        this.getInvitedHistory()
      },
      onReachBottom() {
        this.loadMore()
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
            var data = res.d

            this.inviteData = data
            this.isShow = true

            const miniurl1 = `/${this.mid}/ivt/pst?uid=${this.$common.getUid()}&id=${data.ID}`
            const miniurl2 = `/${this.mid}/ivt/pst?uid=${this.$common.getUid()}&ItSelf=${data.ItSelf}&type=${data.ActivityType}&id=${data.ID}`
            const sharePath =
              this.domain + 'a/custom/' + this.mid + '/invite/poster?id=' + data.ID + '&uid=' + this.$common.getUid() + '&ItSelf=' + data.ItSelf + '&type=' + data.ActivityType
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
              path: this.$common.getShareUrl(sharePath),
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

      onShareTimeline() {
        return {
          title: this.inviteData.UserShareContent.Title,
        }
      },
    },
  }
</script>
<style>
  page {
    background: #fff;
  }
</style>
<style lang="scss" scoped>
  .nodatanew {
    overflow: hidden;
    height: 100vh;
  }
  .rewardlist {
    padding: 24rpx;
    .item {
      margin-bottom: 24rpx;
      background: $white;
      border-radius: 32rpx;
      padding: 32rpx 40rpx;
      height: 184rpx;
      box-shadow: 0 0 32rpx 0 rgba(0, 0, 0, 0.06);
      display: flex;
      .pic {
        width: 96rpx;
        height: 96rpx;
        margin-right: 24rpx;
      }
      .tit {
        font-size: 32rpx;
        margin-bottom: 8rpx;
        @extend %ellipsis;
      }
      .sectit {
        color: $level2-font-color;
        margin-bottom: 16rpx;
      }
      .date {
        color: $level2-font-color;
        image {
          width: 24rpx;
          height: 24rpx;
          vertical-align: middle;
          margin-right: 10rpx;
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
      font-weight: bold;
    }
  }
</style>
