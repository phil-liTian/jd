<template>
  <view>
    <!-- views/user/info/index.wxml -->
    <mc-head title="消息中心"></mc-head>
    <view :style="wrapStyle + ';' + 'min-height:' + windowHeight + 'px;'" class="mespg">
      <mescroll-uni ref="mescrollRef" @init="mescrollInit" :up="upOption" @up="upCallback" @down="downCallback" @onscroll="onscroll">
        <view class="meslist" v-for="(item, index) in msgList" :data-index="index" :data-id="item.messageId" :key="index">
          <view class="navhd" v-if="item.showDate">
            <text>{{ item.month }}</text>
          </view>
          <view wx:else style="padding-top: 24rpx"></view>
          <view class="">
            <view @tap="msgTap" :data-index="index" :data-id="item.messageId" :style="{ height: item.isshow ? item.height : item.isoverheight ? '440rpx' : item.height }" class="msg_item" :class="item.isshow ? 'msg_item_show' : ''">
              <movable-area class="msg_move" style="height: 100%; width: 698rpx">
                <movable-view
                  style="height: 100%; width: 866rpx"
                  :data-index="index"
                  :disabled="item.isshow"
                  damping="200"
                  :out-of-bounds="true"
                  direction="horizontal"
                  :x="item.x"
                  :animation="true"
                  @touchend="handleTouchend"
                  @touchstart="handleTouchstart"
                  class="msg_move_view"
                >
                  <view class="delebtn" :class="item.isshow ? '' : 'item--vhidden'" :data-index="index" :data-id="item.messageId" @tap.stop="handleDeleteMsg"> 删除 </view>
                  <view class="msg_item_inner" :id="'msg_item_' + index" :data-top="item.top">
                    <view class="msg_head">
                      <text class="_h" :class="item.isUnRead ? '_unread' : ''">{{ item.title }}</text>
                      <text class="_t">{{ item.time }}</text>
                    </view>
                    <view class="msg_content">
                      <view class="_img" v-if="(item.messageType == 1 || item.messageType == 3) && item.coverImg">
                        <image class="_image" :src="item.coverImg" mode="widthFix" style="width: 100%" />
                      </view>
                      <view class="_p" v-if="item.messageType == 1">
                        {{ item.summary }}
                      </view>
                      <view class="_p" v-if="item.messageType == 2">
                        {{ item.content }}
                      </view>
                    </view>
                    <view class="msg_bot" v-if="item.messageType === 1" :data-id="item.messageId" :data-url="item.url" :data-messagetype="item.messageType" @tap.stop="goMessage">
                      <text class="_h">阅读原文</text>
                      <view class="uiconfont uicon-arrow right"></view>
                    </view>
                    <view class="msg_bot" v-if="(item.messageType === 2 || item.messageType === 3) && item.url" :data-id="item.messageId" :data-url="item.url" :data-messagetype="item.messageType" @tap.stop="goMessage">
                      <text class="_h">点击前往</text>
                      <view class="uiconfont uicon-arrow right"></view>
                    </view>
                    <view class="msg_frame" v-if="!item.isshow && item.isoverheight">
                      <view class="uiconfont uicon-arrow down"></view>
                      <text class="_h">点击查看全部</text>
                    </view>
                  </view>
                </movable-view>
              </movable-area>
            </view>
          </view>
        </view>
      </mescroll-uni>
    </view>
  </view>
</template>

<script>
  import { mapGetters } from 'vuex'
  import MescrollMixin from '@/components/mc-pull-refresh/mescroll-uni/mescroll-mixins.js'
  import MescrollUni from '@/components/mc-pull-refresh/mescroll-uni/mescroll-uni.vue'
  let timer = null
  let timer_scroll = null
  export default {
    mixins: [MescrollMixin],
    data() {
      return {
        navigationBarHeight: this.$store.getters.systemInfo.statusBarHeight + 44,
        MAX_DIS: 20,
        loading: false,
        over: false,
        lastItemID: '',
        lastItemTime: null,
        pageSize: 15,
        noData: false,
        isShowComfirm: false,
        curBCIndex: 0,
        isOpen: false,
        refreshLoading: false,
        windowHeight: this.$store.getters.systemInfo.windowHeight - this.$store.getters.systemInfo.statusBarHeight - 44,
        msgList: [],
        currentTouche: {
          x: 0,
          y: 0,
        },
        timing: true,
        readList: [],
        upOption: {
          page: {
            size: 15,
          },
          onScroll: false,
          auto: false,
        },
        topNum: 0,
      }
    },
    components: { MescrollUni },
    props: {},
    computed: {
      ...mapGetters(['mid']),
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      this.topNum = this.navigationBarHeight * 2
      //#ifdef H5
      if (!this.$store.getters.isInsideWallet) {
        this.windowHeight = this.$store.getters.systemInfo.windowHeight
      }
      //#endif
    },
    onReachBottom: function () {
      if (!this.loading) {
        this.getList()
      }
    },
    methods: {
      downCallback() {
        this.lastItemID = ''
        this.mescroll.resetUpScroll()
      },
      upCallback(page) {
        this.getList(page)
      },
      onscroll(e) {
        const { detail } = e
        this.setReadMsg(detail)
      },
      async getList(page) {
        //first:是否初次加载
        const self = this
        const msgList = this.msgList
        if (this.over) {
          return
        }

        const postData = {
          mallId: this.mid,
          lastId: this.lastItemID,
          pageSize: this.pageSize,
        }

        uni.showLoading({
          mask: true,
          title: '加载中...',
        })
        // 加载中
        this.loading = true
        const res = await this.$axios({
          url: 'api/msg2/notifyMessage/getMessageList',
          data: postData,
        })
        const result = res.d
        uni.hideLoading()
        if (res.m === 1 && res.d) {
          this.mescroll.endSuccess(res?.d?.length || 0, res?.d?.length === 15)
          if (result.length > 0) {
            const arr = result
            arr.forEach((item) => {
              item.height = ''
              item.isshow = false
              item.istrig = true
              item.showDate = false
              item.x = 0 // x轴方向的偏移
              item.currentX = 0 // 当前x的值
              item.top = 0
              item.isoverheight = false
              item._isUnRead = item.isUnRead
            })
            for (var i = 0; i < arr.length; i++) {
              let pageTime = arr[i].sendTime
              pageTime = pageTime.replace(/-/g, ':').replace(' ', ':')
              pageTime = pageTime.split(':')
              const date = new Date(pageTime[0], pageTime[1] - 1, pageTime[2])

              if (arr[i].sendTime.indexOf('.') != -1) {
                arr[i].sendTime = arr[i].sendTime.substring(0, arr[i].sendTime.indexOf('.'))
              }
              const d = new Date(arr[i].sendTime.replace(/-/g, '/'))
              const t = d.getFullYear() + '/' + (d.getMonth() + 1) + '/' + d.getDate() + ' ' + d.getHours() + ':' + d.getMinutes() + ':' + d.getSeconds()

              if (self.isToday(date)) {
                arr[i].month = '今天'
                arr[i].time = this.$common.dateFormat(t, 'HH:mm')
              } else if (self.isYestday(date)) {
                arr[i].month = '昨天'
                arr[i].time = this.$common.dateFormat(t, 'HH:mm')
              } else {
                const month = date.getMonth() + 1
                arr[i].month = month + '月'
                arr[i].time = this.$common.dateFormat(t, 'MM-dd HH:mm')
              }
              if (!this.$common.isNullOrEmpty(arr[i].Redirect)) {
                const reg = new RegExp('a/user/' + this.mid + '/notice/detail')
                if (reg.test(arr[i].Redirect)) {
                  arr[i].showRedirectBt = false
                } else {
                  arr[i].showRedirectBt = true
                }
              } else {
                arr[i].showRedirectBt = false
              }
            }
            for (let i = 0; i < arr.length; i++) {
              if (i === 0) {
                arr[i].showDate = true
              } else {
                if (arr[i].month !== arr[i - 1].month) {
                  arr[i].showDate = true
                }
              }
            }
            if (this.lastItemID) {
              this.msgList = msgList.concat(arr)
            } else {
              this.msgList = arr
            }
            this.setItemTop()
          } else {
            if (!this.msgList.length || this.lastItemID == '') {
              this.noData = true
            }
          }
          // 当前页条数小于单页条数，说明加载完毕
          if (result.length < this.pageSize) {
            this.over = true
          }
          this.lastItemID = result[result.length - 1].messageId
          // 加载结束
          this.loading = false
        } else {
          this.mescroll.endErr()
        }
      },

      isToday: function (date) {
        return new Date().getTime() - date.getTime() < 86400000
      },
      isYestday: function (date) {
        var now = new Date() //当前时间
        var today = new Date(now.getFullYear(), now.getMonth(), now.getDate()).getTime() //今天凌晨
        var yestday = new Date(today - 24 * 3600 * 1000).getTime()
        return date.getTime() < today && yestday <= date.getTime()
      },
      goMessage(e) {
        const msgId = e.currentTarget.dataset.id
        const url = decodeURIComponent(e.currentTarget.dataset.url)
        const msgType = e.currentTarget.dataset.messagetype
        if (msgType == 1) {
          this.$common.goRoutePage({ url: `v/user/message/detail/index?id=${msgId}` })
        } else {
          this.$common.goRoutePage({ url })
        }
      },
      //删除消息
      removeMsg: async function (msgId, index) {
        const res = await this.$axios({
          url: 'api/msg2/notifyMessage/removeMessage',
          data: {
            mallId: this.mid,
            messageId: msgId,
          },
        })
        if (res.m === 1) {
          var msgList = this.msgList
          msgList.splice(index, 1)
          for (var i = 0; i < msgList.length; i++) {
            if (i == 0) {
              msgList[i].showDate = true
            } else {
              if (msgList[i].month != msgList[i - 1].month) {
                msgList[i].showDate = true
              }
            }
          }
          this.msgList = msgList
        }
      },

      handleMovableChange(e) {
        const i = e.currentTarget.dataset.index
        if (this.msgList.length > 0) {
          this.msgList[i].currentX = e.detail.x
        }
      },
      handleTouchend(e) {
        const { clientX } = e.changedTouches[0]
        const { index } = e.currentTarget.dataset
        if (clientX >= this.currentTouche.x) {
          // 右滑
          this.msgList[index].x = 0
        } else {
          //左滑
          if (this.currentTouche.x - clientX >= this.MAX_DIS) {
            this.msgList[index].x = '-168rpx'
          } else {
            this.msgList[index].x = 0
          }
        }
      },
      handleTouchstart: function (e) {
        const { clientX, clientY } = e.changedTouches[0]
        const { index } = e.currentTarget.dataset
        const msgList = this.msgList.map((m, i) => {
          if (index !== i) {
            m.x = 0
            m.currentX = 0
          }
          return m
        })
        this.msgList = msgList
        this.currentTouche = {
          x: clientX,
          y: clientY,
        }
      },
      handleDeleteMsg: function (e) {
        const index = e.currentTarget.dataset.index
        const msgId = e.currentTarget.dataset.id
        this.removeMsg(msgId, index)
      },
      msgTap(e) {
        const self = this
        clearTimeout(timer)
        const index = e.currentTarget.dataset.index
        const isshow = this.msgList[index].isoverheight ? !this.msgList[index].isshow : false
        this.msgList[index].isshow = isshow
        if (this.msgList[index].height) {
          return
        }
        let query = uni.createSelectorQuery()
        // #ifndef MP-ALIPAY
        query = query.in(this)
        // #endif
        query
          .select('#msg_item_' + index)
          .boundingClientRect((rect) => {
            self.msgList[index].height = rect.height + 'px'
          })
          .exec()
      },
      setItemTop() {
        const self = this
        const bot_h = this.$store.getters.systemInfo.windowHeight - 64
        setTimeout(() => {
          self.msgList.forEach((f, i) => {
            let query = uni.createSelectorQuery()
            // #ifndef MP-ALIPAY
            query = query.in(this)
            // #endif
            query
              .select('#msg_item_' + i)
              .boundingClientRect((rect) => {
                self.msgList[i].height = rect.height + 'px'
                self.msgList[i].isoverheight = rect.height > 220
              })
              .exec()
          })
        }, 500)
        setTimeout(() => {
          self.msgList.forEach((f, i) => {
            let query = uni.createSelectorQuery()
            // #ifndef MP-ALIPAY
            query = query.in(this)
            // #endif
            query
              .select('#msg_item_' + i)
              .boundingClientRect((rect) => {
                self.msgList[i].top = rect.top
                self.msgList[i]._isUnRead = !f.isUnRead ? false : rect.top > bot_h
              })
              .exec()
          })
          self.readMsgs()
        }, 1000)
      },
      setReadMsg(scrollTop) {
        clearTimeout(timer_scroll)
        timer_scroll = setTimeout(() => {
          const bot_h = this.$store.getters.systemInfo.windowHeight - 64
          const self = this
          self.msgList.forEach((f, i) => {
            let query = uni.createSelectorQuery()
            // #ifndef MP-ALIPAY
            query = query.in(this)
            // #endif
            query
              .select('#msg_item_' + i)
              .boundingClientRect((rect) => {
                self.msgList[i]._isUnRead = !f.isUnRead ? false : rect.top > bot_h
              })
              .exec()
          })
          self.readMsgs()
        }, 300)
      },
      readMsgs() {
        const self = this
        clearTimeout(timer)
        timer = setTimeout(() => {
          const messageIdList = self.msgList.filter((f) => !f._isUnRead && f.isUnRead).map((m) => m.messageId)
          if (messageIdList.length === self.readList.length) {
            clearTimeout(timer)
            return
          }
          const list = messageIdList.filter((f) => !self.readList.includes(f))
          self.readList = messageIdList
          if (!list.length) return
          this.$axios({
            url: 'api/msg2/notifyMessage/readMessages',
            data: {
              mallId: this.mid,
              messageIdList: list,
            },
          })
        }, 1000)
      },
    },
  }
</script>
<style lang="scss" scoped>
  .mespg {
    .navhd {
      display: flex;
      justify-content: space-between;
      align-items: center;
      color: #999;
      line-height: 74rpx;
      .closebtn {
        font-size: 36rpx;
        width: 100rpx;
        line-height: 74rpx;
        margin-right: -26rpx;
        text-align: center;
        vertical-align: middle;
      }
    }
    .meslist {
      padding: 0 26rpx;
      .main {
        display: flex;
        flex-direction: column;
        align-items: center;
        .main_item {
          position: relative;
          display: flex;
          flex-direction: row;
          &.main_item_close {
            height: 172rpx !important;
          }
          &:not(:last-child) {
            margin-bottom: 24rpx;
          }
          movable-area {
            position: absolute;
            left: 0;
            top: 0;
            width: 522rpx;
            //width: 100%;
            height: 100%;
            movable-view {
              width: 698rpx;
              //width: 100%;
              transition: transform ease 0.5s;
              height: 100%;
            }
          }
        }
      }
      .munread {
        width: 6rpx;
        height: 100%;
        overflow: hidden;
        position: relative;
        top: 0;
        left: 0;
        z-index: 1;
        &:before {
          content: '';
          position: absolute;
          top: 0;
          left: 0;
          display: block;
          width: 750rpx;
          height: 100%;
          border-radius: 16rpx;
          background: $theme-color;
        }
      }
      .item {
        padding: 30rpx 32rpx;
        background: #fff;
        border-radius: 16rpx;
        width: 686rpx;
        overflow: hidden;
        &.item--vhidden {
          visibility: hidden;
        }

        .name {
          display: inline-block;
          max-width: 75%;
          text-align: justify;
        }
        .time {
          color: #999;
        }
        .con {
          color: #999;
          font-size: 28rpx;
          line-height: 36rpx;
          margin-top: 13rpx;
          .inner {
            max-height: 72rpx;
            min-height: 72rpx;
            overflow: hidden;
            display: -webkit-box;
            -webkit-box-orient: vertical;
            -webkit-line-clamp: 2;
            transition: max-height ease 1s;
            word-break: break-all;
            &.showword {
              display: block;
              max-height: 500rpx;
              // overflow: auto;
            }
          }
          .viewbtn {
            color: #fff;
            font-size: 32rpx;
            text-align: center;
            width: 250rpx;
            line-height: 80rpx;
            background-image: $btn-bg;
            border-radius: 40rpx;
            margin: 32rpx auto 0;
          }
        }
        .conheight {
          transition: max-height ease 0.5s;
          //max-height: 72rpx;
        }
      }
      .main_item_close .tit {
        height: 36rpx;
      }
      .delebtn {
        // display:none;
        display: flex;
        align-items: center;
        justify-content: center;
        background: #ff6054;
        color: #fff;
        font-size: 32rpx;
        // height:177rpx;
        width: 164rpx;
        text-align: center;
        border-radius: 0 18rpx 18rpx 0;
        position: absolute;
        right: 0;
        top: 0;
        bottom: 0;
        height: 100%;
      }
    }
    .msg_item {
      flex: 1;
      width: 100%;
      position: relative;
      overflow: hidden;
      border-radius: 32rpx;
      .msg_move {
        width: 698rpx;
        overflow: hidden;
        border-radius: 32rpx;
      }
      .msg_move_view {
        width: 698rpx;
      }
      .msg_item_inner {
        width: 698rpx;
        padding: 32rpx 32rpx 0;
        background: #fff;
        position: relative;
        // box-shadow: 0 2px 32px 0 rgba(0,0,0,0.08);
        border-radius: 32rpx;
        .msg_frame {
          position: absolute;
          z-index: 1;
          left: 0;
          top: 346rpx;
          width: 100%;
          height: 96rpx;
          opacity: 0.8;
          background-image: linear-gradient(180deg, rgba(0, 0, 0, 0.02) 0%, rgba(0, 0, 0, 0.3) 100%);
          color: #fff;
          display: flex;
          align-items: center;
          justify-content: center;
          .uiconfont {
            color: #fff;
          }
          .down {
            transform: rotate(270deg);
          }
          ._h {
            font-size: 28rpx;
          }
        }
        .msg_head {
          line-height: 48rpx;
          display: flex;
          justify-content: space-between;
          align-items: center;
          margin-bottom: 8rpx;
          ._h {
            font-size: 32rpx;
            color: #444444;
            font-weight: 500;
            &._unread {
              &::before {
                content: '';
                display: inline-block;
                width: 16rpx;
                height: 16rpx;
                border-radius: 50%;
                background: #fe6161;
                margin-right: 12rpx;
              }
            }
          }
          ._t {
            font-size: 24rpx;
            color: #999;
          }
        }
        .msg_content {
          padding-bottom: 32rpx;
          ._img {
            border-radius: 16rpx;
            overflow: hidden;
            .image {
              width: 100%;
              height: 420rpx;
            }
          }
          ._p {
            font-size: 28rpx;
            color: #999999;
            margin-top: 16rpx;
          }
        }
        .msg_bot {
          width: 100%;
          border-top: 1px solid #f4f4f4;
          height: 80rpx;
          display: flex;
          justify-content: space-between;
          align-items: center;
          ._h {
            font-size: 30rpx;
            color: #444444;
          }
          .uiconfont {
            color: #ddd;
          }
          .right {
            transform: rotate(180deg);
          }
        }
      }
    }
  }
  .havereaded {
    position: fixed;
    right: 36rpx;
    bottom: 36rpx;
    background: #fff;
    border-radius: 100%;
    width: 90rpx;
    height: 90rpx;
    text-align: center;
    vertical-align: middle;
    box-shadow: 0 0 20px 4rpx #f4f4f4;
    .uiconfont {
      margin-top: 30rpx;
      color: #999;
    }
  }

  .nodatanew {
    background: #fff;
    position: fixed;
    top: 0;
    bottom: 0;
    left: 0;
    right: 0;
    width: 100%;
    padding-top: 200rpx;
    .pic {
      display: block;
      width: 250rpx;
      height: 250rpx;
      margin: 185rpx auto 45rpx;
    }
    .text {
      color: #999;
      font-size: 28rpx;
      text-align: center;
    }
  }
</style>
