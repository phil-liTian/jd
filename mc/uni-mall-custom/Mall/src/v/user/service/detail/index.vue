<template>
  <view>
    <mc-head title="服务详情"></mc-head>
    <view class="serviceDetail" :style="wrapStyle">
      <image v-if="pagedata.DetailImage != ''" :src="pagedata.DetailImage" class="pic" mode="widthFix"></image>
      <view class="con">
        <view class="phd">
          <view class="hd">
            <view v-if="pagedata.Title" class="tit">{{ pagedata.Title }}</view>
            <text v-if="pagedata.DetailDesc" class="sectit">{{ pagedata.DetailDesc }}</text>
          </view>
          <view class="infor">
            <template v-for="(item, index) in pagedata.LocationList">
              <view :key="index" class="bar" v-if="pagedata.LocationList && pagedata.LocationList.length > 0">
                <view class="uiconfont uicon-location"></view><text class="field box_flex">{{ item.FrontTitle }}</text
                ><view :data-url="item" class="btn" @tap="goMap">到这去</view>
              </view>
            </template>
            <view class="bar" v-if="pagedata.ServiceLineList && pagedata.ServiceLineList.length > 0">
              <view class="uiconfont uicon-tel"></view><text class="field box_flex">{{ pagedata.telPhoneNumberstrCopy }}</text>
              <view class="btn" @tap="openPhoneModal">拨打</view>
              <mc-phonemodal :isShow="isShowPhoneModal" :phone="pagedata.telPhoneNumberstr" @close="closePhoneModal"></mc-phonemodal>
            </view>
          </view>
        </view>
        <view class="oservice" v-if="pagedata.RelatedServiceType && pagedata.RelatedServiceContent">
          <view class="tit">相关服务</view>
          <view v-if="pagedata.RelatedServiceType == 2">
            <image :src="pagedata.RelatedServiceContent" class="pic" mode="widthFix"></image>
          </view>
          <view class="con" v-else>
            <template v-if="pagedata.RelatedServiceType == 1">
              <text>{{ pagedata.RelatedServiceContent }}</text>
            </template>
            <template v-else>
              <mc-richtext class="xheditorReset" :text="pagedata.RelatedServiceContent"></mc-richtext>
            </template>
          </view>
        </view>
      </view>
    </view>
  </view>
</template>

<script>
  export default {
    data() {
      return {
        id: '',
        pagedata: {
          DetailImage: '',
          Title: '',
          DetailDesc: '',
          LocationList: [],
          telPhoneNumberstrCopy: '',
          telPhoneNumberstr: '',
          ServiceLineList: false,
          RelatedServiceContent: '',
          RelatedServiceType: 0,
        },
        isShowPhoneModal: false,
      }
    },

    components: {},
    props: {},

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad(options) {
      this.id = options.id
      this.getdata()
    },

    methods: {
      async getdata() {
        const res = await this.$axios({
          url: 'api/content/ServiceModule/GetDetail',
          data: {
            id: this.id,
          },
        })
        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          var data = res.d
          // 关联埋点
          this.Sa = {
            ...this.Sa,
            sid: this.id,
            id: this.id,
            tit: data.Title,
          }
          if (this.$common.isNullOrEmpty(data.DetailImage)) {
            data.DetailImage = ''
          } else {
            data.DetailImage = this.$common.formatImgUrl(data.DetailImage, 640, 300, 1)
          }

          if (data.RelatedServiceType === 2) {
            if (!this.$common.isNullOrEmpty(data.RelatedServiceContent)) {
              data.RelatedServiceContent = this.$common.formatImgUrl(data.RelatedServiceContent, 640, 300, 1)
            }
          }

          if (!this.$common.isNullOrEmpty(data.ServiceLineList)) {
            const telArr = []

            for (const telItem of data.ServiceLineList) {
              if (!this.$common.isNullOrEmpty(telItem.CallNum)) {
                telArr.push(telItem.CallNum)
              }
            }

            data.telPhoneNumberstr = telArr.join()
            data.telPhoneNumberstrCopy = telArr.join('，')
          } else {
            data.telPhoneNumberstr = ''
            data.telPhoneNumberstrCopy
          }

          this.pagedata = data
        } else {
          if (res.Code === 320) {
            this.$common.goAuthPage({ url: this.pageUrl })
            return false
          }

          this.$common.showToast(res.e)
        }
      },
      //跳转到地图页面
      goMap(e) {
        let url = e.currentTarget.dataset.url
        const floor = url.FloorID
        const searchVal = url.Facility
        const frontTitle = url.FrontTitle
        let searchType = 3

        if (isNaN(searchVal)) {
          searchType = 0
        }

        url = this.$store.getters.domain + 'a/map/' + this.$store.getters.mid + '/Shop/p0#p=p1' + '&mode=shop&fid=' + floor + '&searchType=' + searchType + '&searchVal=' + searchVal + '&serviceArea=' + frontTitle // }

        this.$common.goRoutePage({ url })
      },
      // 打开电话弹窗
      openPhoneModal() {
        this.isShowPhoneModal = true
      },
      // 关闭电话弹窗
      closePhoneModal() {
        this.isShowPhoneModal = false
      },
    },
  }
</script>
<style lang="scss" scoped>
  .serviceDetail {
    .pic {
      height: 340rpx;
      width: 100%;
    }

    .con {
      .phd {
        background-color: $block-bg-white;
      }

      .hd {
        padding: 32rpx 0 37rpx 32rpx;
        border-bottom: 1rpx #f8f8f8 solid;

        .tit {
          font-size: 38rpx;
          color: $level1-font-color;
        }

        .sectit {
          display: block;
          color: $level2-font-color;
          font-size: $h4-font-size;
          margin-top: 14rpx;
        }
      }

      .infor {
        padding-left: 32rpx;

        .bar {
          display: flex;
          align-items: center;
          justify-content: center;
          padding-right: 32rpx;
          height: 100rpx;
          border-bottom: 1rpx #eee solid;
          font-size: $h4-font-size;
          color: $level1-font-color;

          .btn {
            background: rgba(214, 176, 114, 0.12);
            border-radius: 24rpx;
            color: $theme-color;
            padding: 14rpx 20rpx;
            font-size: $h5-font-size;
            font-weight: bold;
            width: 112rpx;
            text-align: center;
          }
          .uiconfont:before {
            display: inline-block;
            margin-right: 16rpx;
            line-height: inherit;
            vertical-align: top;
            color: #8d8d8d;
            font-size: $h2-font-size;
          }
        }
      }

      .oservice {
        padding: 36rpx 32rpx;
        margin-top: 16rpx;
        background-color: $block-bg-white;

        .tit {
          font-size: 32rpx;
          color: $level1-font-color;
          margin-bottom: 20rpx;
        }
        .con {
          padding: 37rpx 0;
        }
      }
    }
  }
</style>
