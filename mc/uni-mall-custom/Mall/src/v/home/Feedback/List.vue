<template>
  <view>
    <mc-head title="意见反馈"></mc-head>
    <view class="feedback_list">
      <scroll-view scroll-y :scroll-into-view="toId" :style="wrapStyle">
        <view class="sug-scro" @click="feedbackBodyClick">
          <view :class="'suggest-list' + (isVisible ? ' feedback-visible' : ' feedback-hidden')">
            <template v-for="(item, index) in messageList">
              <view :key="'st_' + index" class="item suggest-time"> {{ item.Time }} </view>
              <view :key="'sb_' + index" :class="'item suggest-box ' + item.position" :id="'item' + (index + 1)">
                <view class="msg-inner">
                  <text>{{ item.Content }}</text>
                  <template v-if="item.PhotoList && item.PhotoList.length">
                    <template v-for="(imgItem, index2) in item.PhotoList">
                      <image
                        :key="index2"
                        v-if="imgItem.Url && imgItem.Url != 'undefined' && imgItem.Url != ''"
                        :src="imgItem.Url"
                        mode="widthFix"
                        data-type="1"
                        @tap="imgPreview"
                        :data-index="index2"
                        :data-picdata="item.PhotoListBig"
                        @load="addLoadImgCount"
                        @error="addLoadImgCount"
                      ></image>
                    </template>
                  </template>
                  <template v-if="item.RePhotoList && item.RePhotoList.length">
                    <template v-for="(imgItem, index2) in item.RePhotoList">
                      <image
                        :key="index2"
                        v-if="imgItem.Url && imgItem.Url != 'undefined' && imgItem.Url != ''"
                        :src="imgItem.Url"
                        mode="widthFix"
                        data-type="1"
                        @tap="imgPreview"
                        :data-index="index2"
                        :data-picdata="item.RePhotoListBig"
                        @load="addLoadImgCount"
                        @error="addLoadImgCount"
                      ></image>
                    </template>
                  </template>
                </view>
              </view>
            </template>
          </view>
        </view>
      </scroll-view>

      <view class="upload">
        <view class="uploadbox">
          <textarea auto-height fixed placeholder="请描述您的问题..." :enableNative="false" :disable-default-padding="true" :value="textareaVal" @input="bindinput" maxlength="-1" cursor-spacing="10"></textarea>
          <view class="uploadcir" @tap="showPhotos">
            <view class="uiconfont uicon-camera font18"></view>
          </view>
          <view :class="'sub-up ' + (textareaVal.length > 4 ? '' : 'disabled')" @tap="sendup">发送</view>
        </view>
        <view class="photoboxs" v-if="isShowPhotos">
          <view class="item" v-for="(item, idx) in photosList" :key="idx">
            <view class="upimg" @tap="uploadimg" :data-idx="idx" v-if="!item.src"></view>
            <view class="img" v-if="item.src">
              <image :src="item.src" :mode="item.mode" @load="uploadImageLoad($event, idx)"></image>
              <view class="result_del">
                <view class="result_x" :data-idx="idx" @tap="delphoto"></view>
              </view>
            </view>
          </view>
        </view>
      </view>
    </view>
    <canvas class="canvasname" id="canvasId" :style="{ width: canvasWidth + 'px', height: canvasHeight + 'px' }"></canvas>
  </view>
</template>

<script>
  import { mapGetters } from 'vuex'
  export default {
    data() {
      return {
        messageList: [],
        photosList: [
          {
            src: '',
            imgUrl: '',
            mode: '',
          },
          {
            src: '',
            imgUrl: '',
            mode: '',
          },
          {
            src: '',
            imgUrl: '',
            mode: '',
          },
        ],
        isShowPhotos: false,
        textareaVal: '',
        loading: false,
        scrollTop: 0,
        textareaLine: '',
        canvasWidth: 0,
        canvasHeight: 0,
        toId: '',
        isVisible: false,
        loadImgCount: 0,
        imgCount: 0,
        firstLoad: false,
        lastItemHasImg: false,
      }
    },
    computed: {
      ...mapGetters(['mid']),
    },
    onLoad() {
      this.getList()
    },
    methods: {
      feedbackBodyClick() {
        this.isShowPhotos = false
      },
      addLoadImgCount() {
        if (this.firstLoad) {
          if (!this.isVisible) {
            this.loadImgCount++
            if (this.loadImgCount === this.imgCount) {
              this.toId = `item${this.messageList.length}`
              this.isVisible = true
            }
          }
        } else {
          if (this.lastItemHasImg) {
            this.toId = `item${this.messageList.length}`
          }
        }
      },
      async getList(first = true) {
        if (this.loading) return
        this.firstLoad = first
        this.lastItemHasImg = false
        this.loading = true
        this.loadImgCount = 0
        this.imgCount = 0
        const res = await this.$axios({
          url: 'api/home/Feedback/GetList',
          data: {
            MallID: this.mid,
          },
        })
        this.loading = false
        if (res.m === 1) {
          if (res.d?.List?.length) {
            res.d.List.forEach((item, index, arr) => {
              item.position = item.IsReply ? 'left' : 'right'
              if (item.PhotoList?.length) {
                item.PhotoListBig = []
                item.PhotoList.forEach((item2) => {
                  this.imgCount++
                  item.PhotoListBig.push(this.$common.formatImgUrl(item2.Url, 750, 750, 0, 100, '_raw'))
                  item2.Url = this.$common.formatImgUrl(item2.Url, 150, 150, 0, 100, '_raw')
                })
              }
              if (item.RePhotoList?.length) {
                item.RePhotoListBig = []
                item.RePhotoList.forEach((item2) => {
                  this.imgCount++
                  item.RePhotoListBig.push(this.$common.formatImgUrl(item2.Url, 750, 750, 0, 100, '_raw'))
                  item2.Url = this.$common.formatImgUrl(item2.Url, 150, 150, 0, 100, '_raw')
                })
              }
              if (index === arr.length - 1 && (item.PhotoList?.length || item.RePhotoList?.length)) {
                this.lastItemHasImg = true
              }
            })
            this.messageList = res.d.List
          } else {
            this.messageList = []
          }

          this.$nextTick(() => {
            if (this.firstLoad) {
              if (!this.imgCount) {
                this.toId = `item${this.messageList.length}`
                if (!this.isVisible) {
                  this.isVisible = true
                }
              }
            } else {
              if (!this.lastItemHasImg) {
                this.toId = `item${this.messageList.length}`
                if (!this.isVisible) {
                  this.isVisible = true
                }
              }
            }
          })
        } else {
          this.firstLoad = false
          this.$common.showToast(res.e || res.errMsg)
        }
      },

      imgPreview(e) {
        this.$common.imgPreview(e)
      },

      uploadImageLoad(e, idx) {
        if (e.detail.width >= e.detail.height) {
          this.photosList[idx].mode = 'widthFix'
        } else {
          this.photosList[idx].mode = 'aspectFit'
        }
      },

      // 上传图片
      uploadimg(e) {
        const { idx } = e.currentTarget.dataset
        this.$common.chooseImage({
          count: 1,
          sizeType: ['original', 'compressed'],
          sourceType: ['camera', 'album'],
          success: async (res) => {
            uni.showLoading({
              title: '上传图片中',
              mask: true,
            })
            const needCompress = true // 微信环境是否开启压缩
            const tempFilesItem = res.tempFiles[0]
            const imgUploadFilePath = await this.$common.getUploadImgFilePath(tempFilesItem, needCompress)
            try {
              const res2 = await this.$common.getUploadImageData(
                {
                  canvasId: 'canvasId',
                  path: imgUploadFilePath,
                },
                this
              )
              this.photosList[idx].src = tempFilesItem.path
              this.photosList[idx].imgUrl = 'sp_mall/' + res2.filePath
              uni.hideLoading()
            } catch (e) {
              uni.hideLoading()
            }
          },
        })
      },

      // 删除图片
      delphoto(e) {
        const { idx } = e.currentTarget.dataset
        this.photosList[idx].src = ''
        this.photosList[idx].imgUrl = ''
        this.photosList[idx].mode = ''
      },

      showPhotos() {
        this.isShowPhotos = !this.isShowPhotos
      },

      resetData() {
        this.isShowPhotos = false
        this.textareaVal = ''
        this.photosList = [
          {
            src: '',
            imgUrl: '',
            mode: '',
          },
          {
            src: '',
            imgUrl: '',
            mode: '',
          },
          {
            src: '',
            imgUrl: '',
            mode: '',
          },
        ]
      },

      //发送
      async sendup() {
        if (this.$common.isNullOrEmpty(this.textareaVal) || this.textareaVal.length < 5) {
          this.$common.showToast('请填写至少5个字')
          return
        }

        const photo = this.photosList
          .filter((item) => item.imgUrl !== '')
          .map((item) => item.imgUrl)
          .join(',')

        const res = await this.$axios({
          url: 'api/home/Feedback/PostFeedback',
          data: {
            MallID: this.mid,
            Content: this.textareaVal,
            Photo: photo,
          },
        })
        if (res.m === 1) {
          this.resetData()
          this.getList(false)
        } else {
          this.$common.showToast(res.e || res.errMsg)
        }
      },

      // 键盘输入
      bindinput(e) {
        this.textareaVal = e.detail.value
      },
    },
  }
</script>
<style lang="scss" scoped>
  page {
    height: 100vh;
    position: fixed;
  }
  .feedback-visible {
    visibility: visible;
  }
  .feedback-hidden {
    visibility: hidden;
  }
  .feedback_list {
    height: 100vh;
    display: flex;
    flex-direction: column;
    justify-content: space-between;
    scroll-view {
      overflow-y: auto;
      -webkit-overflow-scrolling: touch;
    }
    .sug-scro {
      .suggest-list {
        padding: 32rpx;
        .item {
          margin-bottom: 20rpx;
          &.suggest-time {
            text-align: center;
            text {
              display: inline-block;
              background-color: #ccc;
              color: #fff;
              height: 52rpx;
              line-height: 52rpx;
              border-radius: 52rpx;
              font-size: 24rpx;
              padding: 0 20rpx;
            }
          }
          &.suggest-box {
            overflow: hidden;
            &.left {
              .msg-inner {
                float: left;
                background: #fff;
                border-radius: 0rpx 50rpx 50rpx 50rpx;
                text {
                  color: #444;
                }
              }
            }
            &.right {
              .msg-inner {
                float: right;
                background: linear-gradient(-132deg, #fecd56 0%, #ff9f5a 100%);
                border-radius: 50rpx 0rpx 50rpx 50rpx;
                text {
                  color: #fff;
                }
              }
            }
            .msg-inner {
              max-width: 598rpx;
              padding: 20rpx;
              border: 1px solid #eeeeee;
              text {
                font-size: 28rpx;
                line-height: 40rpx;
                display: block;
                width: 100%;
                word-break: break-all;
              }
              image {
                display: block;
                max-width: 270rpx;
                max-height: 270rpx;
                margin: 20rpx 0;
              }
            }
          }
        }
      }
    }
    .upload {
      border-top: 1px solid $bg-gray-color;
      background-color: #fff;

      .uploadbox {
        min-height: 110rpx;
        padding: 30rpx 20rpx;
        position: relative;
        textarea {
          width: 518rpx;
          min-height: 50rpx;
          line-height: 48rpx;
          margin-left: 60rpx;
          overflow: auto;
          word-break: break-all;
          color: #444;
          font-size: 32rpx;
          padding-bottom: 0rpx;
        }
        .uploadcir {
          position: absolute;
          left: 20rpx;
          top: 39rpx;
          width: 40rpx;
          height: 40rpx;
        }
        .sub-up {
          width: 112rpx;
          height: 60rpx;
          background: rgba(216, 177, 115, 0.12);
          border-radius: 30rpx;
          text-align: center;
          line-height: 60rpx;
          font-size: 28rpx;
          color: $theme-color;
          text-align: center;
          position: absolute;
          right: 20rpx;
          top: 25rpx;
          &.disabled {
            background: #ddd;
            color: #fff;
          }
        }
      }
      .photoboxs {
        padding-left: 80rpx;
        padding-bottom: 50rpx;
        font-size: 0;
        .item {
          display: inline-block;
          vertical-align: top;
          width: 160rpx;
          height: 160rpx;
          border: 1px dashed #eaeaea;
          border-radius: 10rpx;
          overflow: hidden;
          &:not(:last-child) {
            margin-right: 20rpx;
          }
          .upimg {
            position: relative;
            width: 100%;
            height: 100%;
            &::before {
              content: '';
              position: absolute;
              top: 50%;
              left: 50%;
              width: 50rpx;
              height: 6rpx;
              margin: -3rpx 0 0 -25rpx;
              background: #f3f3f3;
            }
            &::after {
              content: '';
              position: absolute;
              top: 50%;
              left: 50%;
              width: 6rpx;
              height: 50rpx;
              margin: -25rpx 0 0 -4rpx;
              background: #f3f3f3;
            }
          }
          .img {
            position: relative;
            display: flex;
            align-items: center;
            justify-content: center;
            width: 100%;
            height: 100%;
            image {
              max-width: 100%;
              max-height: 100%;
            }
            .result_del {
              position: absolute;
              top: 0;
              right: 0;
              z-index: 4;
              overflow: hidden;
              width: 40rpx;
              height: 40rpx;
              &::after {
                content: '';
                position: absolute;
                top: -40rpx;
                right: -40rpx;
                width: 80rpx;
                height: 80rpx;
                border-radius: 40rpx;
                background: #ff6b6b;
              }
              .result_x {
                position: relative;
                z-index: 2;
                width: 40rpx;
                height: 40rpx;
                left: 0;
                &::before {
                  content: '';
                  position: absolute;
                  top: 25%;
                  left: 55%;
                  width: 1rpx;
                  height: 20rpx;
                  background: #fff;
                  margin: -4rpx 0 0 0;
                  transform: rotate(45deg);
                }
                &::after {
                  content: '';
                  position: absolute;
                  top: 45%;
                  left: 35%;
                  width: 20rpx;
                  height: 1rpx;
                  background: #fff;
                  margin: -2rpx 0 0 0;
                  transform: rotate(45deg);
                }
              }
            }
          }
        }
      }
    }
  }
  .canvasname {
    position: fixed;
    top: -1000%;
    left: -1000%;
  }
</style>
