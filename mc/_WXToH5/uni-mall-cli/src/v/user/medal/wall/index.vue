<template>
  <view>
    <mc-head backdelta="1" homeurl="123123" title="勋章墙"></mc-head>
    <view class="black_list_layout" :style="wrapStyle" v-if="type == 1">
      <image class="img" src="https://i1.mallcoo.cn/sp_mall/6cu6df58-59dc-4563-9336-4c56cd94f3db.png"></image>
      <view class="tit">功能即将上线、敬请期待</view>
      <view class="bt" @tap="goback">返回</view>
    </view>
    <view :class="'layout bg_skin' + skinType" :style="'margin-top: ' + warp + 'px;' + (bgImg ? 'background:url(' + bgImg + ') no-repeat;background-size: 100%' : '')" v-if="type == 2">
      <view class="userInfo">
        <view class="avatar_layout">
          <image class="avatar" :src="userInfo.Avatar"></image>
        </view>
        <view class="name">{{ userInfo.NickName }}</view>
        <view class="medals" v-if="showHistoryUserMedal">
          <image class="img" src="https://i1.mallcoo.cn/sp_mall/6fuc8a89-5a27-46c1-8fc0-c3cbd772d814.png"></image>
          <view class="tit">历史获得勋章数：{{ winCount }}</view>
        </view>
        <view class="medals">
          <image class="img" src="https://i1.mallcoo.cn/sp_mall/6fuc8a89-5a27-46c1-8fc0-c3cbd772d814.png"></image>
          <view class="tit">当前页获得勋章数：{{ currentCount }}</view>
        </view>
      </view>
      <view class="medals_layout" v-if="listType == 0 && list.length > 0">
        <view v-for="(item, index) in list" :key="index" class="item" @tap="gotoDetail" :data-id="item.medalId">
          <view class="img_layout">
            <image class="img" :style="'-webkit-filter: grayscale(' + item.greyPer + '%)'" :src="item.showPhoto"></image>
            <view class="lv" v-if="item.type == 1 && item.level">
              <text class="txt">LV</text>
              <text class="txt b">{{ item.level }}</text>
            </view>
          </view>
          <view class="tit">{{ item.name }}</view>
          <view class="people" v-if="item.showPeople && item.obtainedCount">已有{{ item.obtainedCount }}人获得</view>
          <view class="time" v-if="item.acquireTime">{{ item.acquireTime }}获得</view>
          <view class="time" v-if="item.showTime && item.expireTime && !item.acquireTime">{{ item.expireTime }}到期</view>
          <view class="progress_layout" v-if="item.showProgress">
            <view :class="'progress skin' + skinType" :style="'width: ' + item.progressNum + '%'"></view>
          </view>
        </view>
      </view>
      <template v-if="listType == 1 && list.length > 0">
        <view v-for="(item, index) in list" :key="index" class="medals_group_layout" :style="item.backgroundColor ? item.backgroundColor : ''">
          <view class="group_tit">
            <image class="bg" :src="item.background"></image>
            <image class="img" :src="item.logo"></image>
            <view class="tit">{{ item.name }}</view>
          </view>
          <view class="big">
            <view class="left">
              <view class="img_layout">
                <image
                  class="img"
                  :src="item.medalList[0].showPhoto"
                  @tap="gotoDetail"
                  data-idx="0"
                  :data-classifyid="item.medalList[0].classifyID"
                  :data-id="item.medalList[0].medalId"
                  :style="'-webkit-filter: grayscale(' + item.medalList[0].greyPer + '%)'"
                ></image>
                <view class="lv" v-if="item.medalList[0].type == 1 && item.medalList[0].level">
                  <text class="txt">LV</text>
                  <text class="txt b">{{ item.medalList[0].level }}</text>
                </view>
              </view>
              <text class="name">{{ item.medalList[0].name }}</text>
            </view>
            <view class="num">{{ item.userWinCount }}/{{ item.totalCount }}</view>
          </view>
          <view class="small">
            <template v-for="(item2, index2) in item.medalList">
              <view :key="index2" class="item" @tap="gotoDetail" :data-idx="index2" :data-id="item2.medalId" :data-classifyid="item2.classifyID" v-if="item.medalList.length > 1 && index2 != 0">
                <view class="img_layout">
                  <image class="img" :style="'-webkit-filter: grayscale(' + item2.greyPer + '%)'" :src="item2.showPhoto"></image>
                  <view class="lv" v-if="item2.type == 1 && item2.level">
                    <text class="txt">LV</text>
                    <text class="txt b">{{ item2.level }}</text>
                  </view>
                </view>
                <view class="tit">{{ item2.name }}</view>
                <view class="people" v-if="item2.showPeople && item2.obtainedCount">已有{{ item2.obtainedCount }}人获得</view>
                <view class="time" v-if="item2.acquireTime">{{ item2.acquireTime }}获得</view>
                <view class="time" v-if="item2.showTime && item2.expireTime && !item2.acquireTime">{{ item2.expireTime }}到期</view>
                <view class="progress_layout" v-if="item2.showProgress">
                  <view :class="'progress skin' + skinType" :style="'width: ' + item2.progressNum + '%'"></view>
                </view>
              </view>
            </template>
          </view>
        </view>
      </template>
    </view>
  </view>
</template>

<script>
  export default {
    data() {
      return {
        warp: 0,
        type: 0,
        //0,初始化 1,在黑名单 2,不在黑名单
        winCount: 0,
        //已获得的勋章个数
        list: [],
        //勋章列表
        listType: 0,
        //0，未分组模式、1，分组模式
        skinType: 0, //皮肤风格
        wrapStyle: '',
        userInfo: {
          Avatar: '',
          NickName: '',
        },
        bgImg: false,
        showHistoryUserMedal: false, //是否展示历史获得勋章数
        currentCount: 0, //当前获取勋章数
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
        tit: '勋章墙',
      }
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {},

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
      goback() {
        uni.navigateBack({
          delta: 1,
        })
      },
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
          if (!res.d) {
            self.getBasicConfig()
            self.getUserAndMallCard()
            self.getWinCount()
            self.getList()
          }
        }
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
          this.skinType = res.d.skinType ? res.d.skinType : 1
          this.bgImg = res.d.background ? this.$common.formatImgUrl(res.d.background, 750, 750, 1, 100, '_raw') : null
          this.showHistoryUserMedal = res.d.showHistoryUserMedal
        } else {
          this.skinType = 1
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
      //获取勋章列表
      async getList() {
        const self = this
        const res = await this.$axios({
          url: `api/medal/medalClassify/getListByUserID`,
          data: {
            mallId: this.$store.getters.mid,
          },
        })
        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          const data = res.d
          let currentCount = 0
          self.listType = data.length == 1 && data[0].medalClassifyId == -1 ? 0 : 1

          for (var i in data) {
            currentCount += data[i].userWinCount
            if (!self.$common.isNullOrEmpty(data[i].logo)) {
              data[i].logo = self.$common.formatImgUrl(data[i].logo, 40, 40, 1, 100, '_raw')
            } else {
              data[i].logo = 'https://i1.mallcoo.cn/sp_mall/7106q84b-f0bf-4226-bbbe-3a222f488a43.png'
            }

            if (!self.$common.isNullOrEmpty(data[i].background)) {
              data[i].background = self.$common.formatImgUrl(data[i].background, 386, 61, 1, 100, '_raw')
            } else {
              data[i].background = 'https://i1.mallcoo.cn/sp_mall/7b01rd0c-7e9d-47ff-ab89-cf7e9bb203a8.png'
            }

            if (!self.$common.isNullOrEmpty(data[i].backgroundColor)) {
              data[i].backgroundColor = 'background:' + data[i].backgroundColor
            }

            if (data[i].medalClassifyId == -1) {
              data[i].name = '其他'
            }

            data[i].medalList.forEach((element, index) => {
              const expireTime = element.expireTime
              const showEndTime = element.showEndTime
              const nowTime = new Date().getTime()
              let isExpireTimeUp = false
              let isShowEndTimeUp = false
              element.acquireTime = self.$common.isNullOrEmpty(element.acquireTime) ? element.acquireTime : (element.acquireTime = self.$common.dateFormat(element.acquireTime, 'yyyy.MM.dd'))
              if (!self.$common.isNullOrEmpty(expireTime)) {
                const time = new Date(expireTime.replace(/\-/g, '/')).getTime()

                if (time <= nowTime) {
                  isExpireTimeUp = true
                }

                element.expireTime = self.$common.dateFormat(expireTime, 'yyyy.MM.dd')
              }

              if (!self.$common.isNullOrEmpty(showEndTime)) {
                const time = new Date(showEndTime.replace(/\-/g, '/')).getTime()

                if (time <= nowTime) {
                  isShowEndTimeUp = true
                }
              }

              const targetCount = element.targetCount
              const progressCount = element.progressCount
              element.progressNum = 0

              if (element.showProgress) {
                element.progressNum = Number((progressCount / targetCount) * 100).toFixed(1)
              }

              if (element.showAcquireNum && element.obtainedCount) {
                let obtainedCount = element.obtainedCount

                if (obtainedCount >= 1000 && obtainedCount < 10000) {
                  if (obtainedCount > 9900) {
                    obtainedCount = 9.9
                  } else {
                    obtainedCount = Number(obtainedCount / 1000) + 0.1
                    obtainedCount = obtainedCount.toString().substring(0, 3)

                    if (obtainedCount.includes('0')) {
                      obtainedCount = obtainedCount.substring(0, 1)
                    }
                  }

                  obtainedCount += 'k'
                } else if (obtainedCount >= 10000) {
                  obtainedCount = Number(obtainedCount / 10000) + 0.1
                  obtainedCount = obtainedCount.toString().substring(0, obtainedCount.toString().indexOf('.') + 2)

                  if (obtainedCount.charAt(obtainedCount.length - 1) == '0') {
                    obtainedCount = obtainedCount.substring(0, obtainedCount.length - 2)
                  }

                  obtainedCount += 'w'
                }
              }
              element.greyPer = 100
              if (element.hasObtained) {
                element.greyPer = 0
                element.showPeople = false

                if (self.$common.isNullOrEmpty(expireTime)) {
                  element.showTime = false

                  if (element.showAcquireNum) {
                    element.showPeople = true
                  }
                } else {
                  element.showTime = true

                  if (isExpireTimeUp && !isShowEndTimeUp) {
                    element.medalGray = true
                    element.greyPer = 100
                    if (element.showAcquireNum) {
                      element.showPeople = true
                    }
                  }
                }
              } else {
                if (element.showAcquireNum) {
                  element.showPeople = true
                }

                element.showTime = false
              }
              element.greyPer = element.photoType == 0 ? element.greyPer : 0
              const size = index == 0 ? 200 : 160
              const showPhoto = element.photoType == 0 ? element.photo : element.medalGray || !element.hasObtained ? element.greyPhoto : element.photo
              element.showPhoto = self.$common.formatImgUrl(showPhoto, size, size, 1, 100, showPhoto.match(/[^.]+$/)[0])
            })
          }
          self.list = self.listType == 0 ? data[0].medalList : data
          self.currentCount = currentCount
        } else {
          self.$common.showToast(res.e)
        }
      },
      gotoDetail: function (e) {
        const id = e.currentTarget.dataset.id
        const classifyid = e.currentTarget.dataset.classifyid
        const idx = e.currentTarget.dataset.idx
        let url = `v/user/medal/detail/index?id=${id}`
        if (classifyid) {
          url += `&cid=${classifyid}`
        }
        if (idx) {
          url += `&idx=${idx}`
        }
        this.$common.goRoutePage({ url: url })
      },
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
    padding: 0 30rpx;
    overflow-x: hidden;
    overflow-y: scroll;
    width: 100%;
    height: 100vh;
    display: flex;
    flex-direction: column;
    position: relative;
  }
  .layout .userInfo {
    width: 100%;
    text-align: center;
    margin-top: 100rpx;
  }
  .layout .userInfo .avatar_layout {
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
  .layout .userInfo .avatar_layout .avatar {
    width: 105rpx;
    height: 105rpx;
    border-radius: 50%;
  }
  .layout .userInfo .name {
    font-size: 28rpx;
    color: white;
    margin-top: 25rpx;
  }
  .layout .userInfo .medals {
    display: flex;
    margin-top: 15rpx;
    justify-content: center;
  }
  .layout .userInfo .medals .img {
    width: 25rpx;
    height: 25rpx;
    margin-top: 2rpx;
  }
  .layout .userInfo .medals .tit {
    font-size: 24rpx;
    color: white;
    margin-left: 5rpx;
  }
  .layout .medals_group_layout {
    background: #fffaeb;
    box-shadow: 0px 0px 32px 0px rgba(0, 0, 0, 0.08);
    border-radius: 25rpx;
    width: 100%;
    margin-top: 70rpx;
    padding-bottom: 40rpx;
  }
  .layout .medals_group_layout .group_tit {
    width: 386rpx;
    height: 61rpx;
    justify-content: center;
    align-items: center;
    margin-top: -30rpx;
    display: flex;
    margin-left: 50%;
    transform: translateX(-50%);
  }
  .layout .medals_group_layout .group_tit .bg {
    width: 386rpx;
    height: 61rpx;
    position: absolute;
    z-index: -1;
  }
  .layout .medals_group_layout .group_tit .img {
    width: 40rpx;
    height: 40rpx;
  }
  .layout .medals_group_layout .group_tit .tit {
    font-size: 26rpx;
    color: #875c2a;
    font-weight: bold;
    margin-left: 6rpx;
  }
  .layout .medals_group_layout .big {
    display: flex;
    width: 100%;
    padding: 50rpx 54rpx;
    align-items: center;
    justify-content: space-between;
  }
  .layout .medals_group_layout .big .left {
    display: flex;
    align-items: center;
  }
  .layout .medals_group_layout .big .img_layout {
    position: relative;
    width: 200rpx;
    height: 200rpx;
  }
  .layout .medals_group_layout .big .img {
    width: 200rpx;
    height: 200rpx;
  }
  .layout .medals_group_layout .big .lv {
    position: absolute;
    padding: 2rpx 8rpx;
    top: 0;
    right: 0;
    background-image: linear-gradient(135deg, #f5a623 0%, #ff722b 100%);
    border-radius: 135rpx;
  }
  .layout .medals_group_layout .big .lv .txt {
    color: white;
    font-size: 15rpx;
  }
  .layout .medals_group_layout .big .lv .txt.b {
    font-size: 25rpx;
  }
  .layout .medals_group_layout .big .name {
    font-size: 36rpx;
    color: #875c2a;
    font-weight: bold;
    margin-left: 40rpx;
  }
  .layout .medals_group_layout .big .num {
    font-size: 32rpx;
    color: #875c2a;
    font-weight: bold;
  }
  .layout .medals_group_layout .small {
    display: flex;
    flex-wrap: wrap;
  }
  .layout .medals_layout {
    background: white;
    box-shadow: 0 0 32px 0 rgba(0, 0, 0, 0.08);
    border-radius: 25rpx;
    padding: 0 40rpx 40rpx;
    display: flex;
    width: 100%;
    margin-top: 35rpx;
    flex-wrap: wrap;
  }
  .layout .item {
    width: 33%;
    text-align: center;
    margin-top: 40rpx;
  }
  .layout .item .img_layout {
    position: relative;
    width: 160rpx;
    height: 160rpx;
    margin-left: 50%;
    transform: translateX(-50%);
  }
  .layout .item .img {
    width: 160rpx;
    height: 160rpx;
  }
  .layout .item .img.s {
    width: 100rpx;
    height: 100rpx;
  }
  .layout .item .lv {
    position: absolute;
    padding: 2rpx 8rpx;
    top: 0;
    right: 0;
    background-image: linear-gradient(135deg, #f5a623 0%, #ff722b 100%);
    border-radius: 135rpx;
  }
  .layout .item .lv .txt {
    color: white;
    font-size: 15rpx;
  }
  .layout .item .lv .txt.b {
    font-size: 25rpx;
  }
  .layout .item .tit {
    font-size: 28rpx;
    color: #606266;
    margin-top: 15rpx;
  }
  .layout .item .people {
    font-size: 20rpx;
    color: #999999;
    text-align: center;
    margin-top: 5rpx;
  }
  .layout .item .time {
    font-size: 20rpx;
    color: $theme-color;
    text-align: center;
    margin-top: 5rpx;
  }
  .layout .item .progress_layout {
    background: rgba(0, 0, 0, 0.1);
    border-radius: 23rpx;
    width: 100rpx;
    height: 10rpx;
    margin-top: 5rpx;
    margin-left: 50%;
    transform: translateX(-50%);
  }
  .layout .item .progress_layout .progress {
    border-radius: 23rpx;
    height: 10rpx;
    max-width: 100%;
  }
  .layout .item .progress_layout .progress.skin1 {
    background-image: linear-gradient(135deg, #8662fe 0%, #fe348b 100%);
  }
  .layout .item .progress_layout .progress.skin2 {
    background-image: linear-gradient(135deg, #f5a623 0%, #ff722b 100%);
  }
  .layout .item .progress_layout .progress.skin3 {
    background-image: linear-gradient(139deg, #f1d5a2 0%, #e3b466 100%);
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
