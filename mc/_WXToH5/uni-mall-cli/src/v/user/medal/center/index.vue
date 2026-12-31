<template>
  <view>
    <mc-head title="任务中心"></mc-head>
    <view class="black_list_layout" :style="wrapStyle" v-if="type == 1">
      <image class="img" src="https://i1.mallcoo.cn/sp_mall/6cu6df58-59dc-4563-9336-4c56cd94f3db.png"></image>
      <view class="tit">功能即将上线、敬请期待</view>
      <view class="bt" @tap="goback">返回</view>
    </view>
    <scroll-view
      :class="'layout bg_skin' + skinType"
      :style="'margin-top:' + warp + 'px' + ';height:100vh;' + (bgImg ? 'background:url(' + bgImg + ') no-repeat;background-size: 100%' : '')"
      enable-flex
      scroll-y
      @scrolltolower="loadMore"
      v-if="type == 2"
    >
      <view class="userInfo_skin1" v-if="skinType == 1">
        <view class="avatar_layout">
          <image class="avatar" :src="userInfo.Avatar"></image>
        </view>
        <view class="info">
          <view class="name">{{ userInfo.NickName }}</view>
          <view class="cumulative">累计完成：{{ finishCount }}</view>
          <template v-if="medalCount > 0">
            <view class="tip_layout">
              <view class="line"></view>
              <view class="tit">已获得勋章</view>
              <view class="line"></view>
            </view>
            <template v-if="winList.length > 0">
              <view class="medal_layout">
                <template v-for="(item, index) in winList">
                  <image :key="index" class="medal_img" v-if="index < 5" :src="item.photo"></image>
                </template>
                <view v-if="winList.length > 5" class="more_img"></view>
              </view>
            </template>
            <template v-else>
              <view class="no_medal"></view>
              <view class="no_medal_tips">哎呀，还没有获得勋章哦，快去做任务吧~</view>
            </template>
            <view class="check_bt" :style="winList.length == 0 ? 'padding: 26rpx 0;' : 'padding: 15rpx 0;'" @tap="gotoPage" :data-url="medalWallUrl">
              <view class="check_txt">查看勋章墙</view>
              <view class="check_num" v-if="winList.length > 0">累计获得{{ winCount }}枚勋章</view>
            </view>
          </template>
        </view>
      </view>
      <view class="userInfo_skin2" v-if="skinType == 2">
        <view class="avatar_layout">
          <image class="avatar" :src="userInfo.Avatar"></image>
        </view>
        <view class="name">{{ userInfo.NickName }}</view>
        <view class="medals" v-if="medalCount > 0">
          <image class="img" src="https://i1.mallcoo.cn/sp_mall/6fuc8a89-5a27-46c1-8fc0-c3cbd772d814.png"></image>
          <view class="tit" @tap="gotoPage" :data-url="medalWallUrl">已获得勋章：{{ winCount }} ></view>
        </view>
        <view class="total">
          <view class="num">{{ finishCount }}</view>
          <view class="tit">累计完成</view>
        </view>
      </view>
      <view class="userInfo_skin3" v-if="skinType == 3">
        <view class="userInfo_layout">
          <view class="info_layout">
            <view class="name"
              >{{ userInfo.NickName }}<text style="margin-left: 80rpx" v-if="medalCount == 0">累计完成： {{ finishCount }}</text></view
            >
            <view class="info" v-if="medalCount > 0">
              <image class="img" src="https://i1.mallcoo.cn/sp_mall/6fuc8a89-5a27-46c1-8fc0-c3cbd772d814.png"></image>
              <view class="tit" @tap="gotoPage" :data-url="medalWallUrl">已获得勋章：{{ winCount }} ></view>
              <view class="tit margin">累计完成： {{ finishCount }}</view>
            </view>
          </view>
          <view class="avatar_layout">
            <image class="avatar" :src="userInfo.Avatar"></image>
          </view>
        </view>
      </view>
      <!-- 推荐位 -->
      <view class="swiper" v-if="recommendData.length > 0">
        <swiper :indicator-dots="false" autoplay>
          <swiper-item v-for="(item, index) in recommendData" :key="index">
            <image class="swiper-img" :src="item.photo" @tap="gotoPage" :data-url="item.url"></image>
          </swiper-item>
        </swiper>
      </view>
      <view class="task_list">
        <view class="task_layout" v-if="list.length > 0">
          <view class="title">热推任务</view>
          <template v-if="listType == 0">
            <view v-for="(item, index) in list" :key="index" class="task">
              <image class="img" :src="item.photo ? item.photo : 'https://i1.mallcoo.cn/sp_mall/65ua84b2-8cb4-427b-abf1-e16f28d0f5ba.png'"> </image>
              <view class="introduce">
                <view class="tit">{{ item.missionName }}</view>
                <view class="progress_layout" v-if="item.showProgress">
                  <view :class="'progress skin' + skinType" :style="'width: ' + item.progressNum + '%;'"></view>
                </view>
                <view class="progress_num" v-if="item.showProgress">
                  <view class="num">0</view>
                  <view class="num">{{ item.targetCount }}</view>
                </view>
                <view :class="'info ' + (item.isDescOpen ? 'open' : '')" @tap="onDescClick" :data-index="index"> {{ item.missionDesc }}</view>
              </view>
              <view :class="'arrow ' + (item.isDescOpen ? 'open' : '') + (item.showProgress ? 'below' : '')" v-if="item.isDescOverFlow"></view>
              <view :class="'button ' + item.missionStatusCss" @tap="onMissionClick" :data-item="item" :data-index="index"> {{ item.missionStatusStr }}</view>
            </view>
          </template>
          <template v-if="listType == 1">
            <template v-for="(item, index) in list">
              <view :key="item.missionGroupID" class="group" @tap="groupTap" :data-index="index" v-if="item.missionGroupID != -1">
                <view class="left">
                  <image class="img" :src="item.missionGroupIcon" v-if="item.missionGroupIcon"></image>
                  <text class="name">{{ item.missionGroupName }}</text>
                </view>
                <view :class="'iconfont ' + (item.show ? 'iconjiantou-copy-copy-copy' : 'iconjiantou-copy-copy')"></view>
              </view>
              <template v-for="(item2, idx) in item.missionList">
                <view :key="item2.missionGroupID" class="task" v-if="item.show">
                  <image class="img" :src="item2.photo ? item2.photo : 'https://i1.mallcoo.cn/sp_mall/65ua84b2-8cb4-427b-abf1-e16f28d0f5ba.png'"> </image>
                  <view class="introduce">
                    <view class="tit">{{ item2.missionName }}</view>
                    <view class="progress_layout" v-if="item2.showProgress">
                      <view :class="'progress skin' + skinType" :style="'width: ' + item2.progressNum + '%;'"></view>
                    </view>
                    <view class="progress_num" v-if="item2.showProgress">
                      <view class="num">0</view>
                      <view class="num">{{ item2.targetCount }}</view>
                    </view>
                    <view :class="'info ' + (item2.isDescOpen ? 'open' : '')" @tap="onDescClick" :data-index="index" :data-idx="idx"> {{ item2.missionDesc }}</view>
                  </view>
                  <view :class="'arrow ' + (item2.isDescOpen ? 'open' : '') + (item2.showProgress ? 'below' : '')" v-if="item2.isDescOverFlow"></view>
                  <view :class="'button ' + item2.missionStatusCss" @tap="onMissionClick" :data-item="item2" :data-index="index" :data-idx="idx"> {{ item2.missionStatusStr }}</view>
                </view>
              </template>
              <view :key="index" class="line"></view>
            </template>
          </template>
        </view>
      </view>
    </scroll-view>
    <mc-modal ref="showReciveModal"></mc-modal>
  </view>
</template>

<script>
  export default {
    data() {
      return {
        warp: 0,
        type: 0,
        //0,初始化 1,在黑名单 2,不在黑名单
        recommendData: [],
        //推荐位数据
        medalCount: 0,
        //有效勋章个数
        winList: [],
        //已获得的勋章集合
        winCount: 0,
        //累计获得勋章个数
        finishCount: 0,
        //累计完成任务个数
        list: [],
        //任务列表
        listType: 0,
        //0，未分组模式、1，分组模式
        isOver: false,
        skinType: 0, //皮肤风格
        medalWallUrl: '',
        wrapStyle: '',
        userInfo: {
          Avatar: '',
          NickName: '',
        },
        bgImg: false,
        obj: '',
      }
    },

    components: {},
    props: {},

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      // #ifdef MP-WEIXIN
      this.warp = this.$store.getters.systemInfo.statusBarHeight + 44
      // #endif
      this.getIsInBlackList()
      this.Sa = {
        ...this.Sa,
        id: 0,
        tit: '任务中心',
      }
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {
      if (this.type == 2) {
        //返回刷新
        this.list = []
        this.getBasicConfig()
        this.getWinCount()
        this.getWinList()
        this.getFinishCount()
        this.getList()
      }
    },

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
    onReachBottom: function () {}, // /**
    //  * 用户点击右上角分享
    //  */
    // onShareAppMessage: function () {
    // }
    methods: {
      async getIsInBlackList() {
        const self = this
        const res = await this.$axios({
          url: `api/medal/medal/isInBlackList`,
          data: {
            mallId: this.$store.getters.mid,
          },
        })
        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          self.type = res.d ? 1 : 2
          self.medalWallUrl = 'v/user/medal/wall/index'
          if (!res.d) {
            self.getBasicConfig()
            self.getUserAndMallCard()
            self.getMedalList()
            self.getWinCount()
            self.getWinList()
            self.getFinishCount()
            self.getList()
          }
        }
      },

      goback() {
        uni.navigateBack({
          delta: 1,
        })
      },

      async getUserAndMallCard() {
        const self = this
        const res = await this.$axios({
          url: `api/user/user/GetUserAndMallCard`,
          data: {
            mallId: this.$store.getters.mid,
          },
        })
        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          self.userInfo = res.d
          if (self.$common.isNullOrEmpty(self.userInfo.Avatar)) {
            self.userInfo.Avatar = 'https://i1.mallcoo.cn/mc/6fa5ea8e-a46f-4333-a0f2-b8e0f82be95b_800x1_3_0_0.png'
          } else {
            self.userInfo.Avatar = self.$common.formatImgUrl(self.userInfo.Avatar, 105, 105, 1, 100, '_raw')
          }
        }
      },
      //查询基础信息
      async getBasicConfig() {
        const res = await this.$axios({
          url: `api/medal/medal/getBasicConfig`,
          data: {
            mallId: this.$store.getters.mid,
          },
        })
        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          const recommendData = res.d.scrollPhotos

          for (var i in recommendData) {
            recommendData[i].photo = this.$common.formatImgUrl(recommendData[i].photo, 686, 180, 1, 100, '_raw')
          }
          this.skinType = res.d.skinType ? res.d.skinType : 1
          this.recommendData = recommendData
          this.bgImg = res.d.background ? this.$common.formatImgUrl(res.d.background, 750, 750, 1, 100, '_raw') : null
        } else {
          this.skinType = 1
        }
      },
      //获取勋章列表
      async getMedalList() {
        const res = await this.$axios({
          url: `api/medal/medal/getEffectiveMedalCount`,
          data: {
            mallId: this.$store.getters.mid,
          },
        })
        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          this.medalCount = res.d.count
        }
      },
      //获取已获得勋章列表
      async getWinList() {
        const res = await this.$axios({
          url: `api/medal/medal/getWinListByUserID`,
          data: {
            mallId: this.$store.getters.mid,
          },
        })
        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          this.winList = res.d
          for (var i in this.winList) {
            this.winList[i].photo = this.$common.formatImgUrl(this.winList[i].photo, 100, 100, 1, 100, '_raw')
          }
        }
      },
      //获取累积获得勋章个数
      async getWinCount() {
        const res = await this.$axios({
          url: `api/medal/medal/getWinCountByUserID`,
          data: {
            mallId: this.$store.getters.mid,
          },
        })
        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          this.winCount = res.d
        }
      },
      //获得累积完成任务个数
      async getFinishCount() {
        const res = await this.$axios({
          url: `api/medal/mission/getFinishCountByUserID`,
          data: {
            mallId: this.$store.getters.mid,
          },
        })
        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          this.finishCount = res.d
        }
      },
      //获取任務列表
      async getList() {
        if (this.isOver) {
          return
        }

        const self = this
        const res = await this.$axios({
          url: `api/medal/missionGroup/getListByUserID`,
          data: {
            mallId: this.$store.getters.mid,
          },
        })
        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          const data = res.d
          self.listType = data.length == 1 && data[0].missionGroupID == -1 ? 0 : 1
          for (var i in data) {
            data[i].show = data[i].missionGroupID == -1

            if (!self.$common.isNullOrEmpty(data[i].missionGroupIcon)) {
              data[i].missionGroupIcon = self.$common.formatImgUrl(data[i].missionGroupIcon, 50, 50, 1, 100, '_raw')
            }

            data[i].missionList.forEach((element) => {
              const missionDesc = element.missionDesc

              if (self.getStringLength(missionDesc) > 28) {
                element.isDescOpen = false
                element.isDescOverFlow = true
              }

              if (!self.$common.isNullOrEmpty(element.photo)) {
                element.photo = self.$common.formatImgUrl(element.photo, 92, 92, 1, 100, '_raw')
              }
              const targetCount = element.targetCount
              const progressCount = element.progressCount
              element.progressNum = Number((progressCount / targetCount) * 100).toFixed(1)
              const missionStatus = element.missionStatus
              switch (missionStatus) {
                case 1:
                  //未开始
                  element.missionStatusStr = '未开始'
                  element.missionStatusCss = 'grey'
                  break

                case 2:
                  //未完成
                  element.missionStatusStr = '未完成'
                  element.missionStatusCss = 'blue'
                  break

                case 3:
                  //去完成
                  element.missionStatusStr = '去完成>'
                  element.missionStatusCss = 'blue'
                  break

                case 4:
                  //领取奖励
                  element.missionStatusStr = '领取奖励'
                  break

                case 5:
                  //已领取
                  element.missionStatusStr = '已领取'
                  element.missionStatusCss = 'received'
                  break

                case 6:
                  //已结束
                  element.missionStatusStr = '已结束'
                  element.missionStatusCss = 'grey'
                  break

                case 7:
                  //为满足参与条件
                  element.missionStatusStr = '条件未满足'
                  element.missionStatusCss = 'grey'
                  break

                case 8:
                  //已完成
                  element.missionStatusStr = '已完成'
                  element.missionStatusCss = 'blue received'
                  break
              }
            })
          }

          self.list = self.listType == 0 ? data[0].missionList : data
        }
      },
      async receivePrize(id, index, idx) {
        const self = this
        uni.showLoading({
          title: '领取中',
          mask: true,
        })
        const res = await this.$axios({
          url: `api/medal/mission/receivePrize`,
          data: {
            mallId: this.$store.getters.mid,
            missionId: id,
          },
        })
        uni.hideLoading()
        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          const list = self.list

          if (self.listType == 0) {
            list[index].missionStatus = 5
            list[index].missionStatusStr = '已领取'
            list[index].missionStatusCss = 'received'
          } else {
            list[index].missionList[idx].missionStatus = 5
            list[index].missionList[idx].missionStatusStr = '已领取'
            list[index].missionList[idx].missionStatusCss = 'received'
          }
          self.$showModal({
            name: 'showReciveModal',
            title: '恭喜您',
            content: '奖励领取成功，请注意查收',
            confirmText: '确定',
            showCancel: false,
          })
          self.list = list
        } else {
          uni.hideLoading()
          self.$common.showToast(res.e)
        }
      },
      groupTap: function (e) {
        const index = e.currentTarget.dataset.index
        this.list[index].show = !this.list[index].show
      },
      onMissionClick: function (e) {
        const item = e.currentTarget.dataset.item
        const index = e.currentTarget.dataset.index

        if (item.missionStatus == 3 && item.missionUrl) {
          this.$common.goRoutePage({ url: item.missionUrl })
        } else if (item.missionStatus == 4) {
          if (this.listType == 0) {
            this.receivePrize(item.missionID, index)
          } else {
            const idx = e.currentTarget.dataset.idx
            this.receivePrize(item.missionID, index, idx)
          }
        }
      },
      onDescClick: function (e) {
        const index = e.currentTarget.dataset.index
        const list = this.list

        if (this.listType == 0) {
          if (list[index].isDescOverFlow) {
            this.list[index].isDescOpen = !this.list[index].isDescOpen
          }
        } else {
          const idx = e.currentTarget.dataset.idx

          if (list[index].missionList[idx].isDescOverFlow) {
            this.list[index].missionList[idx].isDescOpen = !list[index].missionList[idx].isDescOpen
          }
        }
      },
      getStringLength: function (str) {
        if (str == null) return 0

        if (typeof str != 'string') {
          str += ''
        }

        return str.replace(/[^\x00-\xff]/g, '01').length
      },

      /**
       * 加载更多
       */
      loadMore: function () {},
    },
  }
</script>
<style lang="scss" scoped>
  page {
    background-color: white;
  }

  .bg_skin1 {
    background: url('https://i1.mallcoo.cn/sp_mall/62u6823c-4dea-4182-800e-8b4c924db1b1.png') no-repeat;
    background-size: 100%;
  }

  .bg_skin2 {
    background: url('https://i1.mallcoo.cn/sp_mall/68u98037-6c9f-4e11-9340-d036a759bdb2.png') no-repeat;
    background-size: 100%;
  }

  .bg_skin3 {
    background: url('https://i1.mallcoo.cn/sp_mall/6au78cfb-806d-4248-8c4f-ac10e3f99147.png') no-repeat;
    background-size: 100%;
  }

  .layout {
    overflow-x: hidden;
    overflow-y: scroll;
    width: 100%;
    height: 100vh;
    display: flex;
    flex-direction: column;
    position: relative;
  }
  .layout .userInfo_skin1 {
    width: 100%;
    position: relative;
    margin-top: 75rpx;
    padding: 0 30rpx;
  }
  .layout .userInfo_skin1 .avatar_layout {
    width: 116rpx;
    height: 116rpx;
    border-radius: 50%;
    background-color: white;
    position: absolute;
    top: 0;
    /* #ifdef H5 */
    top: -30px;
    /* #endif */
    left: 50%;
    transform: translateX(-50%);
    z-index: 2;
    display: flex;
    align-items: center;
    justify-content: center;
  }
  .layout .userInfo_skin1 .avatar {
    width: 105rpx;
    height: 105rpx;
    border-radius: 50%;
  }
  .layout .userInfo_skin1 .info {
    background: white;
    box-shadow: 0 0 32rpx 0 rgba(0, 0, 0, 0.08);
    border-radius: 25rpx;
    margin-top: 58rpx;
    /* #ifdef H5 */
    margin-top: 130rpx;
    /* #endif */
    text-align: center;
    padding: 72rpx 0 40rpx;
    z-index: 1;
    width: 100%;
  }
  .layout .userInfo_skin1 .info .name {
    font-size: 28rpx;
    color: #303133;
  }
  .layout .userInfo_skin1 .info .cumulative {
    margin-top: 8rpx;
    font-size: 24rpx;
    color: #909399;
  }
  .layout .userInfo_skin1 .info .tip_layout {
    display: flex;
    margin: 24rpx 0 20rpx;
    justify-content: center;
    align-items: center;
  }
  .layout .userInfo_skin1 .info .tip_layout .line {
    opacity: 0.2;
    width: 150rpx;
    height: 1rpx;
    background-color: #909399;
  }
  .layout .userInfo_skin1 .info .tip_layout .tit {
    font-size: 24rpx;
    color: #909399;
    margin-left: 24rpx;
    margin-right: 24rpx;
  }
  .layout .userInfo_skin1 .info .medal_layout {
    display: flex;
    justify-content: space-around;
    padding: 0 90rpx;
    align-items: center;
  }
  .layout .userInfo_skin1 .info .medal_layout .medal_img {
    width: 100rpx;
    height: 100rpx;
  }
  .layout .userInfo_skin1 .info .medal_layout .more_img {
    width: 56rpx;
    height: 12rpx;
    background: url('https://i1.mallcoo.cn/sp_mall/64u3805f-6e5b-459c-9832-bf206a650448.png') no-repeat;
    background-size: 100%;
  }
  .layout .userInfo_skin1 .info .check_bt {
    background-image: $btn-bg;
    border-radius: 43rpx;
    text-align: center;
    width: 287rpx;
    padding: 15rpx 0;
    margin-top: 40rpx;
    margin-left: 50%;
    transform: translateX(-50%);
  }
  .layout .userInfo_skin1 .info .check_bt .check_txt {
    font-size: 28rpx;
    color: white;
  }
  .layout .userInfo_skin1 .info .check_bt .check_num {
    opacity: 0.8;
    font-size: 18rpx;
    color: white;
    margin-top: 4rpx;
  }
  .layout .userInfo_skin1 .info .no_medal {
    width: 210rpx;
    height: 210rpx;
    background: url('https://i1.mallcoo.cn/sp_mall/65u18ff5-db77-4f21-8b99-cc9851e045de.png') no-repeat;
    background-size: 100%;
    margin-left: 50%;
    transform: translateX(-50%);
  }
  .layout .userInfo_skin1 .info .no_medal_tips {
    font-size: 24rpx;
    color: #909399;
    margin-top: 20rpx;
  }
  .layout .userInfo_skin2 {
    width: 100%;
    text-align: center;
    margin-top: 50rpx;
  }
  .layout .userInfo_skin2 .avatar_layout {
    width: 116rpx;
    height: 116rpx;
    border-radius: 50%;
    background-color: white;
    margin-top: 30rpx;
    margin-left: 50%;
    transform: translateX(-50%);
    position: relative;
    display: flex;
    align-items: center;
    justify-content: center;
  }
  .layout .userInfo_skin2 .avatar_layout .avatar {
    width: 105rpx;
    height: 105rpx;
    border-radius: 50%;
  }
  .layout .userInfo_skin2 .name {
    font-size: 28rpx;
    color: white;
    margin-top: 25rpx;
  }
  .layout .userInfo_skin2 .medals {
    display: flex;
    margin-top: 15rpx;
    justify-content: center;
  }
  .layout .userInfo_skin2 .medals .img {
    width: 25rpx;
    height: 25rpx;
    margin-top: 2rpx;
  }
  .layout .userInfo_skin2 .medals .tit {
    font-size: 24rpx;
    color: white;
    margin-left: 5rpx;
  }
  .layout .userInfo_skin2 .total {
    background: #00000059;
    border-radius: 23rpx 0 0 23rpx;
    padding: 15rpx 30rpx;
    position: absolute;
    right: 0;
    top: 40rpx;
    text-align: center;
  }
  .layout .userInfo_skin2 .total .num {
    font-size: 30rpx;
    color: white;
    font-weight: bold;
  }
  .layout .userInfo_skin2 .total .tit {
    font-size: 18rpx;
    color: white;
    margin-top: 4rpx;
  }
  .layout .userInfo_skin3 {
    padding: 0 30rpx;
    width: 100%;
  }
  .layout .userInfo_skin3 .userInfo_layout {
    position: relative;
    margin-top: 60rpx;
    width: 100%;
  }
  .layout .userInfo_skin3 .userInfo_layout .info_layout {
    width: 95%;
    position: absolute;
    right: 0;
    top: 50%;
    transform: translateY(-50%);
    background-color: #00000059;
    border-radius: 23rpx;
    padding: 25rpx 40rpx 25rpx 110rpx;
  }
  .layout .userInfo_skin3 .userInfo_layout .info_layout .name {
    font-size: 28rpx;
    color: white;
  }
  .layout .userInfo_skin3 .userInfo_layout .info_layout .info {
    display: flex;
    margin-top: 5rpx;
  }
  .layout .userInfo_skin3 .userInfo_layout .info_layout .info .img {
    width: 25rpx;
    height: 25rpx;
    margin-top: 5rpx;
  }
  .layout .userInfo_skin3 .userInfo_layout .info_layout .info .tit {
    font-size: 24rpx;
    color: white;
  }
  .layout .userInfo_skin3 .userInfo_layout .info_layout .info .tit.margin {
    margin-left: 45rpx;
  }
  .layout .userInfo_skin3 .userInfo_layout .avatar_layout {
    width: 116rpx;
    height: 116rpx;
    border-radius: 50%;
    background-color: white;
    position: relative;
    display: flex;
    align-items: center;
    justify-content: center;
  }
  .layout .userInfo_skin3 .userInfo_layout .avatar_layout .avatar {
    width: 105rpx;
    height: 105rpx;
    border-radius: 50%;
  }
  .layout .swiper {
    padding: 0 30rpx;
    width: 100%;
    margin-top: 25rpx;
    text-align: center;
    height: 180rpx;
  }
  .layout .swiper .swiper-img {
    width: 686rpx;
    height: 180rpx;
    border-radius: 25rpx;
  }
  .layout .task_list {
    padding: 0 30rpx;
    width: 100%;
  }
  .layout .task_list .task_layout {
    background: white;
    box-shadow: 0 0 32rpx 0 rgba(0, 0, 0, 0.08);
    border-radius: 25rpx;
    width: 100%;
    padding: 30rpx 24rpx;
    position: relative;
    margin: 25rpx 0;
  }
  .layout .task_list .task_layout .title {
    font-size: 36rpx;
    color: #303133;
    font-weight: bold;
  }
  .layout .task_list .task_layout .group {
    display: flex;
    margin-top: 40rpx;
    justify-content: space-between;
    align-items: center;
  }
  .layout .task_list .task_layout .group .left {
    display: flex;
    align-items: center;
  }
  .iconjiantou-copy-copy-copy {
    @include kxtriangle(top, 8rpx, #999, 2rpx);
    width: 20rpx;
    height: 20rpx;
    margin-right: 10rpx;
  }
  .iconjiantou-copy-copy {
    @include kxtriangle(bottom, 8rpx, #999, 2rpx);
    width: 20rpx;
    height: 20rpx;
    margin-bottom: 10rpx;
    margin: 0 10rpx 10rpx 0;
  }
  .layout .task_list .task_layout .group .img {
    width: 50rpx;
    height: 50rpx;
  }
  .layout .task_list .task_layout .group .name {
    font-size: 28rpx;
    color: #444444;
    font-weight: bold;
    margin-left: 10rpx;
  }
  .layout .task_list .task_layout .task {
    display: flex;
    margin-top: 32rpx;
    position: relative;
  }
  .layout .task_list .task_layout .task .img {
    width: 92rpx;
    height: 92rpx;
  }
  .layout .task_list .task_layout .task .introduce {
    width: 54%;
    margin-left: 30rpx;
    padding-top: 10rpx;
    position: relative;
  }
  .layout .task_list .task_layout .task .introduce .tit {
    font-size: 28rpx;
    color: #303133;
    font-weight: bold;
    word-break: keep-all;
    white-space: nowrap;
    overflow: hidden;
    text-overflow: ellipsis;
  }
  .layout .task_list .task_layout .task .introduce .progress_layout {
    background: rgba(0, 0, 0, 0.1);
    border-radius: 40rpx;
    width: 80%;
    height: 20rpx;
    margin-top: 20rpx;
  }
  .layout .task_list .task_layout .task .introduce .progress_layout .progress {
    border-radius: 40rpx;
    height: 20rpx;
    max-width: 100%;
  }
  .layout .task_list .task_layout .task .introduce .progress_layout .progress.skin1 {
    background-image: linear-gradient(135deg, #8662fe 0%, #fe348b 100%);
  }
  .layout .task_list .task_layout .task .introduce .progress_layout .progress.skin2 {
    background-image: linear-gradient(135deg, #f5a623 0%, #ff722b 100%);
  }
  .layout .task_list .task_layout .task .introduce .progress_layout .progress.skin3 {
    background-image: linear-gradient(139deg, #f1d5a2 0%, #e3b466 100%);
  }
  .layout .task_list .task_layout .task .introduce .progress_num {
    display: flex;
    justify-content: space-between;
    width: 80%;
    margin-top: 10rpx;
  }
  .layout .task_list .task_layout .task .introduce .progress_num .num {
    font-size: 26rpx;
    color: #909399;
  }
  .layout .task_list .task_layout .task .introduce .info {
    margin-top: 4rpx;
    font-size: 24rpx;
    color: #909399;
    word-break: keep-all;
    white-space: nowrap;
    overflow: hidden;
  }
  .layout .task_list .task_layout .task .introduce .info.open {
    word-break: normal;
    white-space: normal;
    overflow: auto;
  }
  .layout .task_list .task_layout .task .arrow {
    display: block;
    width: 6px;
    height: 12rpx;
    border: 1rpx #909399 solid;
    border-width: 0 0 1rpx 1rpx;
    margin-top: 50rpx;
    margin-left: 10rpx;
    transform: rotate(-45deg);
  }
  .layout .task_list .task_layout .task .arrow.open {
    transform: rotate(135deg);
    margin-top: 55rpx;
  }
  .layout .task_list .task_layout .task .arrow.below {
    margin-top: 130rpx;
  }
  .layout .task_list .task_layout .task .button {
    border: 1px solid #f4a700;
    border-radius: 22rpx;
    min-width: 115rpx;
    text-align: center;
    font-size: 20rpx;
    color: #f4a700;
    padding: 10rpx 0;
    position: absolute;
    right: 0;
    top: 15rpx;
  }
  .layout .task_list .task_layout .task .button.received {
    opacity: 0.4;
  }
  .layout .task_list .task_layout .task .button.blue {
    border: 1px solid #38adff;
    color: #38adff;
  }
  .layout .task_list .task_layout .task .button.grey {
    opacity: 0.4;
    border: 1px solid #909399;
    color: #909399;
  }
  .layout .task_list .task_layout .line {
    margin-top: 30rpx;
    height: 1rpx;
    border: 1rpx solid #eeeeee;
  }

  .black_list_layout {
    width: 100%;
    text-align: center;
    height: 100vh;
    background-color: #f9f9f9;
  }
  .black_list_layout .img {
    width: 185rpx;
    height: 167rpx;
    margin-top: 150rpx;
  }
  .black_list_layout .tit {
    font-size: 27rpx;
    color: #999999;
    margin-top: 25rpx;
  }
  .black_list_layout .bt {
    width: 240rpx;
    background: #f9f9f9;
    border: 2rpx solid rgba(5, 5, 5, 0.1);
    border-radius: 40rpx;
    font-size: 32rpx;
    color: #444444;
    padding: 23rpx 0;
    margin-top: 90rpx;
    margin-left: 50%;
    transform: translateX(-50%);
  }
</style>
