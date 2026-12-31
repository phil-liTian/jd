<template>
  <view>
    <mc-head backdelta="1" homeurl="123123" title="勋章详情"></mc-head>
    <view class="black_list_layout" :style="wrapStyle" v-if="type == 1">
      <image class="img" src="https://i1.mallcoo.cn/sp_mall/6cu6df58-59dc-4563-9336-4c56cd94f3db.png"></image>
      <view class="tit">功能即将上线、敬请期待</view>
      <view class="bt" @tap="goback">返回</view>
    </view>
    <view :class="'layout bg_skin' + skinType" :style="'margin-top: ' + warp + 'px;padding:' + (cid == 0 ? '0 30rpx' : '0') + ';' + (bgImg ? 'background:url(' + bgImg + ') no-repeat;background-size: 100%' : '')" v-if="type == 2">
      <view class="medals_layout" v-if="cid == 0">
        <scroll-view scroll-y style="height: 70vh">
          <view class="medal_top" v-if="detail.type == 1">
            <template v-for="(item, index) in detail.meadalLevels">
              <view class="medal_img_layout" :class="item && item.isCurrent ? '' : 's'" @tap="medalTap" :data-index="index" :key="index">
                <image class="medal_img" :class="item && item.isCurrent ? '' : 's'" :style="'-webkit-filter: grayscale( ' + (item ? item.greyPer : 100) + '%)'" :src="item ? item.showPhoto : ''"></image>
                <view class="medal_lv" v-if="item && item.level">
                  <text class="txt">LV</text>
                  <text class="txt big">{{ item.level }}</text>
                </view>
                <view class="medal_name s" v-if="item && !item.isCurrent">{{ item.name }}</view>
                <view class="medal_people s" v-if="item && item.showAcquireNum">已有{{ item.obtainedCount }}人获得</view>
              </view>
              <image :key="'img' + index" class="medal_arr" v-if="index == 0 || index == 1" :src="item && detail.meadalLevels[index + 1] ? 'https://i1.mallcoo.cn/sp_mall/7b32a2c6-053e-4b59-bc2e-ab1060f80d1f.png' : ''"></image>
            </template>
          </view>
          <image class="medal_img" v-if="detail.type == 0" :src="detail.showPhoto"></image>
          <view class="medal_name">{{ detail.name }}</view>
          <view class="medal_people" v-if="detail.showPeople && detail.obtainedCount">已有{{ detail.obtainedCount }}人获得</view>
          <view class="medal_time" v-if="detail.acquireTime">{{ detail.acquireTime }}获得</view>
          <view class="medal_time grey" v-if="detail.showTime && detail.expireTime">{{ detail.expireTime }}到期</view>
          <view class="medal_info" v-if="detail.desc">
            <mc-richtext :text="detail.desc"></mc-richtext>
          </view>
          <template v-if="detail.missionList.length > 0">
            <view v-for="(item, index) in detail.missionList" :key="index" class="task">
              <image class="img" :src="item.photo"></image>
              <view class="box" style="padding-left: 20rpx">
                <view class="rt_layout">
                  <view class="box">
                    <view class="name">{{ item.missionName }}</view>
                    <view class="progress_layout" v-if="item.showProgress">
                      <view :class="'progress skin' + skinType" :style="'width: ' + item.progressNum + '%;'"></view>
                    </view>
                    <view class="progress_num" v-if="item.showProgress">
                      <view class="num">0</view>
                      <view class="num">{{ item.targetCount }}</view>
                    </view>
                  </view>
                  <view :class="'button ' + item.missionStatusCss" :data-index="index" @tap="onMissionClick">{{ item.missionStatusStr }}</view>
                </view>
                <text class="introduce">{{ item.missionDesc }}</text>
              </view>
            </view>
          </template>
          <image class="medal_desimg" v-if="detail.medalDescImg" mode="widthFix" :src="detail.medalDescImg"></image>
        </scroll-view>
      </view>
      <template v-if="cid != 0">
        <swiper class="swiper" @change="swiperChage" previous-margin="50rpx" next-margin="50rpx" :current="swiperIndexCurrent">
          <template v-for="(item, index) in list">
            <swiper-item :key="index">
              <view class="medals_layout swiper-item">
                <scroll-view scroll-y style="height: 70vh">
                  <view class="medal_top" v-if="item.type == 1">
                    <template v-for="(item2, idx) in item.meadalLevels">
                      <view :key="'m1' + idx" class="medal_img_layout" :class="item2 && item2.isCurrent ? '' : 's'" @tap="listMedalTap" :data-index="index" :data-idx="idx">
                        <image class="medal_img" :class="item2 && item2.isCurrent ? '' : 's'" :style="'-webkit-filter: grayscale(' + (item2 ? item2.greyPer : 100) + '%)'" :src="item2 ? item2.showPhoto : ''"></image>
                        <view class="medal_lv" v-if="item2 && item2.level">
                          <text class="txt">LV</text>
                          <text class="txt big">{{ item2.level }}</text>
                        </view>
                        <view class="medal_name s" v-if="item2 && !item2.isCurrent">{{ item2.name }}</view>
                        <view class="medal_people s" v-if="item2 && item2.showAcquireNum">已有{{ item2.obtainedCount }}人获得</view>
                      </view>
                      <image :key="'m2' + idx" class="medal_arr" v-if="idx == 0 || idx == 1" :src="item2 && item.meadalLevels[idx + 1] ? 'https://i1.mallcoo.cn/sp_mall/7b32a2c6-053e-4b59-bc2e-ab1060f80d1f.png' : ''"></image>
                    </template>
                  </view>
                  <image class="medal_img" v-if="item.type == 0" :src="item.showPhoto"></image>
                  <view class="medal_name">{{ item.name }}</view>
                  <view class="medal_people" v-if="item.showPeople && item.obtainedCount">已有{{ item.obtainedCount }}人获得</view>
                  <view class="medal_time" v-if="item.acquireTime">{{ item.acquireTime }}获得</view>
                  <view class="medal_time" v-if="item.showTime && item.expireTime">{{ item.expireTime }}到期</view>
                  <view class="medal_info" v-if="item.desc">
                    <mc-richtext :text="item.desc"></mc-richtext>
                  </view>
                  <template v-if="item.missionList.length > 0">
                    <view v-for="(item2, idx) in item.missionList" :key="idx" class="task">
                      <image class="img" :src="item2.photo"></image>
                      <view class="box" style="padding-left: 20rpx">
                        <view class="rt_layout">
                          <view class="box">
                            <view class="name">{{ item2.missionName }}</view>
                            <view class="progress_layout" v-if="item2.showProgress">
                              <view :class="'progress skin' + skinType" :style="'width: ' + item2.progressNum + '%;'"></view>
                            </view>
                            <view class="progress_num" v-if="item2.showProgress">
                              <view class="num">0</view>
                              <view class="num">{{ item2.targetCount }}</view>
                            </view>
                          </view>
                          <view :class="'button ' + item2.missionStatusCss" :data-index="index" :data-idx="idx" @tap="onMissionClick">{{ item2.missionStatusStr }}</view>
                        </view>
                        <text class="introduce">{{ item2.missionDesc }}</text>
                      </view>
                    </view>
                  </template>
                  <image class="medal_desimg" v-if="item.medalDescImg" mode="widthFix" :src="item.medalDescImg"></image>
                </scroll-view>
              </view>
            </swiper-item>
          </template>
        </swiper>
        <view class="indicator">
          <template v-for="(item, index) in list">
            <view :key="index" :class="'item ' + (index == swiperIndex ? 'act' : '') + '' + item.size" v-if="item.show"></view>
          </template>
        </view>
      </template>
    </view>
    <mc-share :shareDataGlobal="posterdata" v-if="shareBt">
      <view class="share" @tap="share">
        <image class="img" src="https://i1.mallcoo.cn/sp_mall/720eta33-12c5-450e-90d9-ad189e39f624.png"></image>
        <text class="txt">晒一晒</text>
      </view>
    </mc-share>
    <mc-modal ref="showReciveModal"></mc-modal>
  </view>
</template>

<script>
  export default {
    data() {
      return {
        warp: 0,
        type: 0, //0,初始化 1,在黑名单 2,不在黑名单
        skinType: 0, //皮肤风格
        id: 0, //勋章id
        cid: 0, //勋章分类id
        detail: {
          photo: '',
          name: '',
          obtainedCount: '',
          showPeople: false,
          expireTime: '',
          showTime: false,
          desc: '',
          missionList: [],
          medalDescImg: '',
        },
        //勋章详情
        list: [],
        swiperIndex: 0,
        swiperIndexCurrent: 0,
        shareBt: false,
        beginShare: false,
        level: false, //是否是分类勋章点级别跳转而来
        posterdata: {
          titType: 7,
          //团购 秒杀 拼团 储值卡 活动 优惠 勋章
          Bonus: 0,
          SkuPrice: 0,
          MarketPrice: 0,
          Name: '',
          title: '',
          MedalName: '',
          //勋章名称
          goodsImg: '',
          //勋章分享图片
          miniQrcode: '',
          //分享链接地址
          bImg: 'https://i1.mallcoo.cn/sp_mall/7505ud2b-9d6f-47db-aab8-9cabf91d4e50.png', //爆款图标
        }, //海报分享数据
        wrapStyle: '',
        bgImg: false,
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
      this.options = this.$Route.query
      this.id = this.options.id
      this.cid = this.options.cid ? this.options.cid : 0
      this.swiperIndex = this.options.idx ? this.options.idx : 0
      this.level = options.level ? options.level : false
      this.Sa = {
        ...this.Sa,
        id: this.id,
        tit: '勋章详情',
      }
      this.getIsInBlackList()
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
    onShareAppMessage: function () {
      this.closepal()
      return this.posterdata
    },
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
            self.level ? self.getDetail() : self.cid == 0 ? self.getDetail() : self.getDetailList()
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
        } else {
          this.skinType = 1
        }
      },
      //勋章详情
      async getDetail() {
        const self = this
        const res = await this.$axios({
          url: `api/medal/medal/getMedalDetail`,
          data: {
            mallId: this.$store.getters.mid,
            medalId: this.id,
          },
        })
        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          if (self.level) {
            self.detail = res.d
            self.getDetailList()
            return
          }
          //res.d.photo = self.$common.formatImgUrl(res.d.photo, 160, 160, 1, 100, '_raw')

          if (res.d.medalDescImg) {
            res.d.medalDescImg = self.$common.formatImgUrl(res.d.medalDescImg, 544, 100, 3, 100, '_raw')
          }

          res.d.shareBanner = self.$common.formatImgUrl(res.d.shareBanner, 686, 382, 1, 100, '_raw')
          res.d = self.initTimeAndPeople(res.d)

          if (res.d.missionList.length > 0) {
            res.d.missionList = self.initMissionList(res.d.missionList)
          }
          self.detail = res.d
          self.shareBt = res.d.isShare
        } else {
          self.$common.showToast(res.e)
        }
      },
      //勋章详情列表
      async getDetailList() {
        const self = this
        const res = await this.$axios({
          url: `api/medal/medalClassify/getListByClassifyId`,
          data: {
            mallId: this.$store.getters.mid,
            classifyId: this.cid,
          },
        })
        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          const list = res.d
          for (var i in list) {
            if (self.level && i == self.swiperIndex) {
              list[i] = self.detail
            }
            list[i].show = !(list.length > 5)
            list[i].size = ''
            //list[i].photo = self.$common.formatImgUrl(list[i].photo, 160, 160, 1, 100, '_raw')

            if (list[i].medalDescImg) {
              list[i].medalDescImg = self.$common.formatImgUrl(list[i].medalDescImg, 544, 100, 3, 100, '_raw')
            }

            list[i].shareBanner = self.$common.formatImgUrl(list[i].shareBanner, 686, 382, 1, 100, '_raw')
            list[i] = self.initTimeAndPeople(list[i])

            if (list[i].missionList && list[i].missionList.length > 0) {
              list[i].missionList = self.initMissionList(list[i].missionList)
            }
          }
          self.list = list
          self.setIndicator(self.swiperIndex)
        } else {
          self.$common.showToast(res.e)
        }
        this.swiperIndexCurrent = this.swiperIndex
        this.$forceUpdate()
      },
      initMissionList: function (missionList) {
        missionList.forEach((element) => {
          element.photo = this.$common.formatImgUrl(element.photo, 92, 92, 1, 100, '_raw')
          const targetCount = element.targetCount
          const progressCount = element.progressCount
          element.progressNum = Number((progressCount / targetCount) * 100).toFixed(1)

          switch (element.missionStatus) {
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
        return missionList
      },
      initMedalLevels: function (data) {
        data.meadalLevels = []
        if (data.previousMedal) {
          data.previousMedal = this.initMedal(data.previousMedal)
        }
        data.meadalLevels.push(data.previousMedal)
        data.meadalLevels.push({
          acquireTime: data.acquireTime,
          desc: data.desc,
          expireTime: data.expireTime,
          hasObtained: data.hasObtained,
          isExpireTimeUp: data.isExpireTimeUp,
          id: data.id,
          level: data.level,
          name: data.name,
          showPhoto: data.showPhoto,
          greyPer: data.greyPer,
          isCurrent: true,
        })
        if (data.nextMedal) {
          data.nextMedal = this.initMedal(data.nextMedal)
        }
        data.meadalLevels.push(data.nextMedal)
        console.log(data.meadalLevels)
      },
      initMedal: function (data) {
        const expireTime = data.expireTime
        const nowTime = new Date().getTime()
        data.isExpireTimeUp = false
        if (!this.$common.isNullOrEmpty(expireTime)) {
          const time = new Date(expireTime.replace(/\-/g, '/')).getTime()
          data.isExpireTimeUp = time <= nowTime
        }
        data.greyPer = data.photoType == 0 ? (data.hasObtained && !data.isExpireTimeUp ? 0 : 100) : 0
        const showPhoto = data.photoType == 0 ? data.photo : data.hasObtained && !data.isExpireTimeUp ? data.photo : data.greyPhoto
        data.showPhoto = this.$common.formatImgUrl(showPhoto, 92, 92, 1, 100, showPhoto.match(/[^.]+$/)[0])
        data.isCurrent = false
        return data
      },
      initTimeAndPeople: function (data) {
        const expireTime = data.expireTime
        const showEndTime = data.showEndTime
        const nowTime = new Date().getTime()
        let isExpireTimeUp = false
        let isShowEndTimeUp = false
        const acquireTime = data.acquireTime
        data.acquireTime = this.$common.isNullOrEmpty(acquireTime) ? data.acquireTime : this.$common.dateFormat(data.acquireTime, 'yyyy.MM.dd')
        //this.initMedalLevels(data)
        if (!this.$common.isNullOrEmpty(expireTime)) {
          const time = new Date(expireTime.replace(/\-/g, '/')).getTime()
          isExpireTimeUp = time <= nowTime

          data.expireTime = this.$common.dateFormat(expireTime, 'yyyy.MM.dd')
        }
        data.isExpireTimeUp = isExpireTimeUp
        if (!this.$common.isNullOrEmpty(showEndTime)) {
          const time = new Date(showEndTime.replace(/\-/g, '/')).getTime()
          isShowEndTimeUp = time <= nowTime
        }

        if (data.showAcquireNum && data.obtainedCount) {
          let obtainedCount = data.obtainedCount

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

        if (data.hasObtained) {
          data.showPeople = false

          if (this.$common.isNullOrEmpty(expireTime)) {
            data.showTime = false

            if (data.showAcquireNum) {
              data.showPeople = true
            }
          } else {
            data.showTime = true

            if (isExpireTimeUp && !isShowEndTimeUp) {
              data.medalGray = true

              if (data.showAcquireNum) {
                data.showPeople = true
              }
            }
          }
        } else {
          if (data.showAcquireNum) {
            data.showPeople = true
          }

          data.showTime = false
        }
        const showPhoto = data.photoType == 0 ? data.photo : data.medalGray || !data.hasObtained ? data.greyPhoto : data.photo
        data.showPhoto = this.$common.formatImgUrl(showPhoto, 160, 160, 1, 100, showPhoto.match(/[^.]+$/)[0])
        data.greyPer = data.photoType == 0 ? (data.hasObtained && !data.isExpireTimeUp ? 0 : 100) : 0
        this.initMedalLevels(data)
        return data
      },
      onMissionClick: function (e) {
        const index = e.currentTarget.dataset.index

        if (this.cid == 0) {
          if (this.detail.missionList[index].missionStatus == 3 && this.detail.missionList[index].missionUrl) {
            this.$common.goRoutePage({ url: this.detail.missionList[index].missionUrl })
          } else if (this.detail.missionList[index].missionStatus == 4) {
            this.receivePrize(index)
          }
        } else {
          const idx = e.currentTarget.dataset.idx

          if (this.list[index].missionList[idx].missionStatus == 3 && this.list[index].missionList[idx].missionUrl) {
            this.$common.goRoutePage({ url: this.list[index].missionList[idx].missionUrl })
          } else if (this.list[index].missionList[idx].missionStatus == 4) {
            this.receivePrize(index, idx)
          }
        }
      },
      async receivePrize(index, idx) {
        const self = this
        uni.showLoading({
          title: '领取中',
          mask: true,
        })
        const res = await this.$axios({
          url: `api/medal/mission/receivePrize`,
          data: {
            mallId: this.$store.getters.mid,
            missionId: this.cid == 0 ? this.detail.missionList[index].missionID : this.list[index].missionList[idx].missionID,
          },
        })
        uni.hideLoading()
        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          if (res.d) {
            self.$showModal({
              name: 'showReciveModal',
              title: '恭喜您',
              content: '奖励领取成功，请注意查收',
              confirmText: '确定',
              showCancel: false,
            })
            self.cid == 0 ? self.getDetail() : self.getDetailList()
          } else {
            self.$showModal({
              name: 'showReciveModal',
              title: '很抱歉',
              content: '您来晚了，奖励已发放完',
              confirmText: '确定',
              showCancel: false,
            })
          }
        } else {
          self.$common.showToast(res.e)
        }
      },
      swiperChage: function (e) {
        const idx = e.detail.current
        this.swiperIndex = idx
        this.swiperIndexCurrent = idx
        this.setIndicator(idx)
      },
      medalTap: function (e) {
        const index = e.currentTarget.dataset.index
        const detail = this.detail
        const id = detail.meadalLevels[index].id
        const isCurrent = detail.meadalLevels[index].isCurrent
        if (isCurrent) {
          return
        }
        const url = `v/user/medal/detail/index?id=${id}`
        this.$common.goRoutePage({ url: url, routeType: 'replace' })
      },

      listMedalTap: function (e) {
        const idx = e.currentTarget.dataset.idx
        const index = e.currentTarget.dataset.index
        const list = this.list
        const id = list[index].meadalLevels[idx].id
        const isCurrent = list[index].meadalLevels[idx].isCurrent
        if (isCurrent) {
          return
        }
        let url = `v/user/medal/detail/index?id=${id}&idx=${index}&level=true`
        url += this.cid > 0 ? `&cid=${this.cid}` : ''
        this.$common.goRoutePage({ url: url, routeType: 'replace' })
      },

      setIndicator: function (idx) {
        const list = this.list
        this.shareBt = list[idx].isShare

        if (list.length > 5) {
          list.forEach((element, index) => {
            if (idx >= 3) {
              if (idx >= list.length - 3) {
                element.show = true
                element.size = ''

                if (index < list.length - 1 - 4) {
                  element.show = false
                }

                if (index == list.length - 1 - 4) {
                  element.size = 's'
                }
              } else {
                element.show = true
                element.size = ''

                if (idx - index > 2 || index - idx > 2) {
                  element.show = false
                }

                if (idx - index == 2 || index - idx == 2) {
                  element.size = 's'
                }
              }
            } else {
              element.show = true
              element.size = ''

              if (index > 4) {
                element.show = false
              }

              if (index == 4) {
                element.size = 's'
              }
            }
          })
        }
      },
      share: function () {
        const posterdata = this.posterdata
        let detail = {}
        let miniurl = ''

        if (this.cid == 0) {
          detail = this.detail
          miniurl = this.pageUrl
        } else {
          const swiperIndex = this.swiperIndex
          detail = this.list[swiperIndex]
          miniurl = encodeURIComponent(`v/user/medal/detail/index?id=${this.id}&cid=${this.cid}&idx=${swiperIndex}`)
        }

        if (detail) {
          posterdata.MedalName = detail.name
          posterdata.goodsImg = detail.shareBanner
          posterdata.title = detail.name
          posterdata.miniQrcode = `${this.$store.getters.domain}${process.env.VUE_APP_API_LITEAPP}/WxMiniAppCode/GetWxaShortCode?appId=${this.$store.getters.appId}&path=${miniurl}&mallId=${this.$store.getters.mid}` //分享链接地址
          posterdata.unionQrcode = encodeURIComponent(`${this.$store.getters.domain}v/index/index?mid=${this.$store.getters.mid}&url=${miniurl}`) //非微信环境二维码地址
        }
        posterdata.path = this.$common.getShareUrl({ url: decodeURIComponent(this.pageUrl) })
        this.beginShare = true
      },
      closepal: function () {
        this.beginShare = false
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
    overflow-x: hidden;
    width: 100%;
    height: 100vh;
    display: flex;
    flex-direction: column;
    position: relative;
  }
  .layout .medals_layout {
    background: white;
    box-shadow: 0 0 32px 0 rgba(0, 0, 0, 0.08);
    border-radius: 25rpx;
    padding: 40rpx 25rpx;
    width: 100%;
    text-align: center;
    margin-top: 100rpx;
  }
  .layout .medals_layout .medal_top {
    width: 100%;
    display: flex;
    align-items: center;
    justify-content: space-around;
  }
  .layout .medals_layout .medal_swiper {
    width: 100%;
    height: 200rpx;
  }
  .layout .medals_layout .medal_swiper_item {
    width: 200rpx;
    height: 200rpx;
    display: flex;
    align-items: center;
  }
  .layout .medals_layout .medal_arr {
    width: 25rpx;
    height: 22rpx;
  }
  .layout .medals_layout .medal_img_layout {
    position: relative;
    width: 162rpx;
    height: 162rpx;
  }
  .layout .medals_layout .medal_img_layout.s {
    width: 110rpx;
    height: 110rpx;
  }
  .layout .medals_layout .medal_img {
    width: 162rpx;
    height: 162rpx;
  }
  .layout .medals_layout .medal_img.s {
    width: 110rpx;
    height: 110rpx;
  }
  .layout .medals_layout .medal_lv {
    position: absolute;
    padding: 2rpx 8rpx;
    top: 0;
    right: 0;
    background-image: $btn-bg;
    border-radius: 135rpx;
  }
  .layout .medals_layout .medal_lv .txt {
    color: white;
    font-size: 15rpx;
  }
  .layout .medals_layout .medal_lv .txt.big {
    font-size: 25rpx;
  }
  .layout .medals_layout .medal_name {
    font-size: 32rpx;
    color: #303133;
    font-weight: bold;
    margin-top: 20rpx;
  }
  .layout .medals_layout .medal_name.s {
    font-size: 18rpx;
    color: #999999;
    font-weight: normal;
    white-space: nowrap;
    overflow: hidden;
    text-overflow: ellipsis;
  }
  .layout .medals_layout .medal_people {
    font-size: 20rpx;
    color: #999999;
    text-align: center;
    margin-top: 10rpx;
  }
  .layout .medals_layout .medal_time {
    font-size: 20rpx;
    color: $theme-color;
    text-align: center;
    margin-top: 10rpx;
  }
  .layout .medals_layout .medal_time.grey {
    color: #999999;
  }
  .layout .medals_layout .medal_info {
    margin-top: 10rpx;
  }
  .layout .medals_layout .medal_desimg {
    width: 100%;
    height: 100%;
    margin-top: 20rpx;
  }
  .layout .medals_layout .progress_layout {
    background: rgba(0, 0, 0, 0.1);
    border-radius: 40rpx;
    width: 80%;
    height: 20rpx;
    margin-top: 20rpx;
  }
  .layout .medals_layout .progress_layout .progress {
    border-radius: 40rpx;
    height: 20rpx;
    max-width: 100%;
  }
  .layout .medals_layout .progress_layout .progress.skin1 {
    background-image: linear-gradient(135deg, #8662fe 0%, #fe348b 100%);
  }
  .layout .medals_layout .progress_layout .progress.skin2 {
    background-image: linear-gradient(135deg, #f5a623 0%, #ff722b 100%);
  }
  .layout .medals_layout .progress_layout .progress.skin3 {
    background-image: linear-gradient(139deg, #f1d5a2 0%, #e3b466 100%);
  }
  .layout .medals_layout .progress_num {
    display: flex;
    justify-content: space-between;
    width: 80%;
    margin-top: 10rpx;
  }
  .layout .medals_layout .progress_num .num {
    font-size: 26rpx;
    color: #909399;
  }
  .layout .medals_layout .box {
    width: 100%;
    text-align: left;
  }
  .layout .medals_layout .task {
    display: flex;
    margin-top: 45rpx;
  }
  .layout .medals_layout .task .img {
    width: 92rpx;
    height: 92rpx;
  }
  .layout .medals_layout .task .rt_layout {
    display: flex;
    justify-content: space-between;
    align-items: center;
  }
  .layout .medals_layout .task .rt_layout .name {
    font-size: 28rpx;
    color: #303133;
    font-weight: bold;
    width: 200rpx;
    display: inline-block;
    white-space: nowrap;
    overflow: hidden;
    text-overflow: ellipsis;
  }
  .layout .medals_layout .task .introduce {
    margin-top: 30rpx;
    font-size: 24rpx;
    color: #909399;
    word-break: break-word;
  }
  .layout .medals_layout .task .button {
    border: 1px solid #f4a700;
    border-radius: 22rpx;
    font-size: 20rpx;
    min-width: 115rpx;
    text-align: center;
    color: #f4a700;
    padding: 10rpx 0;
  }
  .layout .medals_layout .task .button.received {
    opacity: 0.4;
  }
  .layout .medals_layout .task .button.blue {
    border: 1px solid #38adff;
    color: #38adff;
  }
  .layout .medals_layout .task .button.grey {
    opacity: 0.4;
    border: 1px solid #909399;
    color: #909399;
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

  .swiper {
    width: 100%;
    margin-top: 100rpx;
    height: 76vh;
  }

  .swiper-item {
    width: 95% !important;
    margin-left: 50%;
    height: 74vh;
    transform: translateX(-50%);
    margin-top: 0 !important;
  }

  .indicator {
    margin-top: 20rpx;
    height: 12rpx;
    display: flex;
    align-items: center;
    justify-content: center;
  }
  .indicator .item {
    width: 12rpx;
    height: 12rpx;
    background: #d8d8d8;
    border-radius: 12rpx;
    margin-right: 8rpx;
  }
  .indicator .item.s {
    width: 8rpx;
    height: 8rpx;
  }
  .indicator .item.act {
    background: $theme-color;
  }

  .share {
    width: 90%;
    margin-left: 5%;
    padding: 24rpx;
    background-image: $btn-bg;
    border-radius: 44px;
    display: flex;
    align-items: center;
    justify-content: center;
    position: fixed;
    bottom: 0;
    margin-bottom: calc(10rpx + var(--safe-bottom));
    /deep/ .btns .sharebar1 {
      height: 40rpx !important;
      display: flex;
      align-items: center;
    }
  }
  .share .img {
    width: 29rpx;
    height: 29rpx;
  }
  .share .txt {
    font-size: 32rpx;
    margin-left: 10rpx;
    color: #ffffff;
  }
</style>
