<template>
  <view>
    <!-- views/user/info/index.wxml -->
    <mc-head title="消息中心"></mc-head>
    <view class="mespg" :style="wrapStyle">
      <view>
        <view v-for="(item, index) in mesitems" :key="index" class="meslist" v-if="!noData" :data-index="index" :data-id="item.Id">
          <view class="navhd" v-if="item.showDate">
            <text>{{ item.month }}</text>
            <text class="closebtn" :data-month="item.month" @tap="removeMsgs">×</text>
          </view>
          <view v-else style="padding-top: 24rpx"></view>
          <view class="main">
            <view @tap="mtoggle" :data-id="item.Id" :class="'main_item ' + (item.isshow ? '' : 'main_item_close')">
              <view :class="'item ' + (item.isshow ? '' : 'item--vhidden')">
                <view class="tit">
                  <text :class="'name font16 ' + (item.isshow ? '' : 'ellipsis')">{{ item.Title }}</text>
                  <text class="time fr">{{ item.time }}</text>
                </view>
                <view class="con conheight" :style="item.isshow ? 'max-height:inherit' : ''">
                  <view :class="'inner ' + (item.isshow ? 'showword' : '')">{{ item.Message }}</view>
                  <view class="viewbtn" v-if="item.showRedirectBt" :data-id="item.Id" :data-url="item.Redirect" @tap="readMessage"> 去看看 </view>
                </view>
              </view>
              <view :class="'delebtn ' + (item.isshow ? '' : 'item--vhidden')" :data-productIndex="index" :data-index="index" :data-id="item.Id" @tap.stop="handleDeleteMsg"> 删除 </view>
              <movable-area>
                <movable-view :data-index="index" :disabled="item.isshow" damping="0" :out-of-bounds="true" direction="horizontal" :x="item.x" :animation="false" @change="handleMovableChange" @touchend="handleTouchend">
                  <view :class="'main_item main_item_' + index + ' ' + (item.isshow ? '' : 'main_item_close')" :data-id="item.Id" :data-index="index" :data-classname="'main_item_' + index" @tap.stop="mtoggle">
                    <view class="munread" v-if="item.IsUnRead"></view>
                    <view :class="'item ' + (item.isshow ? '' : 'main_item_close')">
                      <view class="tit">
                        <text :class="'name font16 ' + (item.isshow ? '' : 'ellipsis')">{{ item.Title }}</text>
                        <text class="time fr">{{ item.time }}</text>
                      </view>
                      <view class="con conheight" :style="item.isshow ? 'max-height:inherit' : ''">
                        <view :class="'inner ' + (item.isshow ? 'showword' : '')">{{ item.Message }}</view>
                        <view class="viewbtn" v-if="item.showRedirectBt" :data-id="item.Id" :data-url="item.Redirect" @tap="readMessage"> 去看看 </view>
                      </view>
                    </view>
                  </view>
                </movable-view>
              </movable-area>
            </view>
          </view>
        </view>
        <view class="loadnew" id="loadmsg">{{ loadmsg }}</view>
      </view>
      <view class="nodatanew" v-if="noData">
        <image src="/@sources_res/mobile/css/1.0.0/images/wx-mini/no-data.png" class="pic" mode="widthFix"></image>
        <view class="text">您暂时没有消息查看</view>
      </view>
    </view>
    <view class="havereaded" @tap="readMsgs">
      <view class="uiconfont uicon-yidu"></view>
    </view>
    <!-- mc-modal弹框组件 -->
    <mc-modal ref="mcModalTips"></mc-modal>
  </view>
</template>

<script>
  import { mapGetters } from 'vuex'
  import McModal from '../../../../components/mc-modal/mc-modal.vue'
  export default {
    data() {
      return {
        MAX_DIS: -20,
        mesitems: [],
        over: false,
        lastItemID: '',
        lastItemTime: null,
        pageSize: 15,
        noData: false,
        loadmsg: '',
        curBCIndex: 0,
        isOpen: false,
        loading: false,
        //上拉加载更多的loading
        refreshLoading: false,
        //下拉刷新页面的loading
        customdata: '',
        remove: false,
        msgIds: '',
      }
    },

    components: { McModal },
    props: {},
    computed: {
      ...mapGetters(['mid']),
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      this.getList()
    },

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {},

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function () {
      console.log('loadMore')

      if (!this.loading) {
        this.getList()
      }
    },
    methods: {
      pullDownRefresh: function () {
        this.loading = false
        //加载中
        this.over = false
        this.lastItemID = ''
        this.lastItemTime = null
        this.noData = false
        this.loadmsg = ''
        this.mesitems = []
        console.log('pullDownRefresh')
        this.getList({
          callback: () => {
            uni.stopPullDownRefresh()
            this.refreshLoading = false
          },
        })
      },
      initList: function () {
        this.refreshLoading = true
        this.pullDownRefresh()
      },
      async getList(callback) {
        //first:是否初次加载

        const mesitems = this.mesitems

        if (this.over) {
          return
        }

        var postData = {
          mallid: this.mid,
          LastId: this.lastItemID,
          LastTime: this.lastItemTime,
          pagesize: this.pageSize,
          ispaging: true,
        }
        uni.showLoading({
          mask: true,
          title: '加载中...',
        }) // 加载中
        this.loadmsg = '加载中...'
        this.loading = true
        const res = await this.$axios({
          url: 'api/home/Message/GetList',
          data: postData,
        })
        const result = res.d

        if (callback) {
          callback.callback()
        }

        if (result == null) {
          uni.hideLoading()
          return
        }

        if (result.TotalCount <= 0) {
          this.noData = true
          uni.hideLoading()
          return false
        } // 存储最后一条ID

        if (result.LastMsg != null) {
          this.lastItemID = result.LastMsg.Id
          this.lastItemTime = result.LastMsg.PageTime
        }

        if (res.m == 1) {
          if (result.MsgList.length > 0) {
            let arr = result.MsgList
            arr.forEach((item) => {
              item.height = ''
              item.isshow = false
              item.istrig = false
              item.showDate = false
              item.x = 0 // x轴方向的偏移

              item.currentX = 0 // 当前x的值
            })

            for (var i in arr) {
              let pageTime = arr[i].PageTime
              pageTime = pageTime.replace(/-/g, ':').replace(' ', ':')
              pageTime = pageTime.split(':')
              let date = new Date(pageTime[0], pageTime[1] - 1, pageTime[2]) //let date = new Date(this.$common.dateFormat(arr[i].PageTime, 'MM/dd/yyyy'));

              if (arr[i].PageTime.indexOf('.') != -1) {
                arr[i].PageTime = arr[i].PageTime.substring(0, arr[i].PageTime.indexOf('.')) // console.log(arr[i].PageTime)
              }

              let d = new Date(arr[i].PageTime.replace(/-/g, '/'))
              let t = d.getFullYear() + '/' + (d.getMonth() + 1) + '/' + d.getDate() + ' ' + d.getHours() + ':' + d.getMinutes() + ':' + d.getSeconds()

              if (this.isToday(date)) {
                arr[i].month = '今天' //arr[i].time = arr[i].SendTime;

                arr[i].time = this.$common.dateFormat(t, 'HH:mm')
              } else if (this.isYestday(date)) {
                arr[i].month = '昨天' //arr[i].time = arr[i].SendTime;

                arr[i].time = this.$common.dateFormat(t, 'HH:mm')
              } else {
                let month = date.getMonth() + 1
                arr[i].month = month + '月'
                arr[i].time = this.$common.dateFormat(t, 'MM-dd HH:mm')
              }

              if (!this.$common.isNullOrEmpty(arr[i].Redirect)) {
                let reg = new RegExp('a/user/' + this.mid + '/notice/detail')

                if (reg.test(arr[i].Redirect)) {
                  arr[i].showRedirectBt = false
                } else {
                  arr[i].showRedirectBt = true
                }
              } else {
                arr[i].showRedirectBt = false
              }

              mesitems.push(arr[i])
            } //console.log(JSON.stringify(result.MsgList))

            for (var i in mesitems) {
              if (i == 0) {
                mesitems[i].showDate = true
              } else {
                if (mesitems[i].month != mesitems[i - 1].month) {
                  mesitems[i].showDate = true
                }
              }
            }

            this.mesitems = mesitems
          } else if (this.lastItemID == '') {
            // if (_this.lastItemID != '')
            // 无数据且不存在上次最后一条数据,说明第一页就没数据,提示语为暂无
            this.noData = true
          } // 当前页条数小于单页条数，说明加载完毕

          if (result.MsgList.length < this.pageSize) {
            this.over = true
            // 有数据且加载完毕时

            if (this.noData == false) {
              this.loadmsg = '以上为全部'
            }
          } // 加载结束

          this.loading = false
          uni.hideLoading()
        } else {
          uni.hideLoading()

          if (callback) {
            callback.callback()
          }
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
      // 清除个人中心首页未读状态红点
      async clearUnReadMsg() {
        await this.$axios({
          url: 'api/home/App/ClearUnReadMsg',
          data: {
            mallid: this.mid,
          },
        })
      },
      //标记消息已读
      async readMessage(e) {
        const mesitems = this.mesitems
        let isUnRead = true
        const msgId = e.currentTarget.dataset.id

        for (var i in mesitems) {
          if (msgId == mesitems[i].Id) {
            isUnRead = mesitems[i].IsUnRead
          }
        }

        const url = e.currentTarget.dataset.url

        if (!isUnRead) {
          if (url) {
            this.$common.goRoutePage({ url })
          }

          return
        }
        await this.$axios({
          url: 'api/home/App/ReadMessage',
          data: {
            header: this.$common.getAuthToken(),
            mallid: this.mid,
            messageid: msgId,
          },
        })
        if (url) {
          for (var i in mesitems) {
            if (msgId == mesitems[i].Id) {
              mesitems[i].IsUnRead = false
            }
          }
          this.mesitems = mesitems
          this.$common.goRoutePage({ url })
        }
      },
      //删除消息
      async removeMsg(msgId, index) {
        await this.$axios({
          url: 'api/home/App/RemoveMsg',
          data: {
            header: this.$common.getAuthToken(),
            mallid: this.mid,
            messageid: msgId,
          },
        })
        var mesitems = this.mesitems
        mesitems.splice(index, 1)

        for (var i in mesitems) {
          if (i == 0) {
            mesitems[i].showDate = true
          } else {
            if (mesitems[i].month != mesitems[i - 1].month) {
              mesitems[i].showDate = true
            }
          }
        }
        this.mesitems = mesitems
      },
      showModalTips() {
        const customdata = this.customdata
        this.$showModal({
          title: '确认',
          name: 'mcModalTips',
          content: customdata,
          success: (res) => {
            if (res.confirm) {
              this.confirm()
            } else {
              this.cancel()
            }
          },
        })
      },
      //批量删除消息
      removeMsgs: function (e) {
        let month = e.currentTarget.dataset.month
        let mesitems = this.mesitems
        let msgIds = []

        for (var i in mesitems) {
          if (mesitems[i].month == month) {
            msgIds.push(mesitems[i].Id)
          }
        }
        this.remove = true
        this.msgIds = msgIds
        this.customdata = '确认删除' + month + '的' + msgIds.length + '条消息吗？'
        this.showModalTips()
      },
      readMsgs: function () {
        let mesitems = this.mesitems
        let msgIds = []

        for (var i in mesitems) {
          msgIds.push(mesitems[i].Id)
        }
        this.remove = false
        this.msgIds = msgIds
        this.customdata = '将所有消息置为已读？'
        this.showModalTips()
      },
      async confirm() {
        this.$hideModal({ name: 'mcModalTips' })
        let remove = this.remove
        let msgIds = this.msgIds

        if (remove) {
          const res = await this.$axios({
            url: 'api/home/App/RemoveMsgs',
            data: {
              mallid: this.mid,
              MsgIds: msgIds,
            },
          })
          if (res) {
            this.loading = false
            //加载中
            this.over = false
            this.lastItemID = ''
            this.lastItemTime = null
            this.noData = false
            this.loadmsg = ''
            this.mesitems = []
            this.getList()
          } else {
            this.$common.showToast(res.e + ',请重新再试')
            this.loading = false
            //加载中
            this.over = false
            this.lastItemID = ''
            this.lastItemTime = null
            this.noData = false
            this.loadmsg = ''
            this.mesitems = []
            this.getList()
          }
        } else {
          const res = await this.$axios({
            url: 'api/home/App/ReadMsgs',
            data: {
              mallid: this.mid,
              MsgIds: msgIds,
            },
          })
          if (res) {
            var mesitems = this.mesitems
            for (var i in mesitems) {
              mesitems[i].IsUnRead = false
            }
            this.mesitems = mesitems
          }
        }
      },
      cancel: function () {
        this.$hideModal({ name: 'mcModalTips' })
      },

      handleMovableChange(e) {
        const i = e.currentTarget.dataset.index

        if (this.mesitems.length > 0) {
          this.mesitems[i].currentX = e.detail.x
        }
      },

      initBlockPositionStatus(i) {
        if (this.mesitems.length > 0) {
          this.mesitems[i].istrig = false
          this.mesitems[i].currentX = 0
          this.mesitems[i].x = 0
        }
      },

      resetOtherBlockStatus(i) {
        this.mesitems.forEach((item, index) => {
          if (i != index) {
            if (item.isshow) {
              item.isshow = false
            }

            if (item.istrig) {
              this.initBlockPositionStatus(index)
            }
          }
        })
      },

      handleTouchend(e) {
        let i = e.currentTarget.dataset.index
        this.resetOtherBlockStatus(i)

        if (this.mesitems[i].currentX >= 0) {
          this.initBlockPositionStatus(i)
          return
        }

        if (this.mesitems[i].currentX < this.MAX_DIS) {
          if (this.mesitems.length > 0) {
            this.mesitems[i].istrig = true
            this.mesitems[i].x = '-168rpx'
          }
        } else {
          this.initBlockPositionStatus(i)
        }
      },

      handleDeleteMsg: function (e) {
        const index = e.currentTarget.dataset.index
        const msgId = e.currentTarget.dataset.id
        this.removeMsg(msgId, index)
      },

      /*展开收起*/
      async mtoggle(e) {
        const i = e.currentTarget.dataset.index
        const msgId = e.currentTarget.dataset.id
        const mesitems = this.mesitems
        let isUnRead = true

        for (var n in mesitems) {
          if (msgId == mesitems[n].Id) {
            isUnRead = mesitems[n].IsUnRead
          }
        }

        if (isUnRead) {
          const res = await this.$axios({
            url: 'api/home/App/ReadMessage',
            data: {
              header: this.$common.getAuthToken(),
              mallid: this.mid,
              messageid: msgId,
            },
          })
          if (res) {
            for (const j in mesitems) {
              if (msgId == mesitems[j].Id) {
                mesitems[j].IsUnRead = false
              }
            }
            this.mesitems = mesitems
          }
        }
        if (this.mesitems[i].isshow) {
          this.mesitems[i].isshow = !this.mesitems[i].isshow
          return
        }

        if (this.mesitems[i].istrig) {
          this.initBlockPositionStatus(i)
          return
        }
        const curBCIndex = this.curBCIndex
        this.mesitems[curBCIndex].isshow = false
        setTimeout(() => {
          this.curBCIndex = i
          this.mesitems[i].isshow = true
        }, 200)
      },
    },
  }
</script>
<style lang="scss" scoped>
  .mespg {
    padding: 0 26rpx;
    .navhd {
      display: flex;
      justify-content: space-between;
      align-items: center;
      color: #999;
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
      .main {
        display: flex;
        flex-direction: column;
        align-items: center;
        .main_item {
          position: relative;
          display: flex;
          flex-direction: row;
          &.main_item_close {
            height: 168rpx !important;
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
        height: 164rpx;
        width: 164rpx;
        text-align: center;
        border-radius: 0 18rpx 18rpx 0;
        position: absolute;
        right: 0;
        top: 0;
        bottom: 0;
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
