<template>
  <div>
    <div class="camera-box">
      <div v-if="realSrc" class="camera-img">
        <img class="img" :src="realSrc" :style="imgStyle" mode="widthFix" />
      </div>
      <div v-if="showActionBar" class="camera-footer">
        <div class="camera-tip">请旋转图片确保文字竖向可阅读</div>
        <div class="camera-action">
          <button class="action-btn--cancel" @click="takePhoto">
            重拍
          </button>
          <div class="action-btns--u">
            <div class="action-btn--u" @click="rotateLeft">
              <span class="iconfont icon-turn-left"></span>
              <div class="name">左转</div>
            </div>
            <div class="action-btn--u" @click="rotateRight">
              <span class="iconfont icon-turn-left"></span>
              <div class="name">右转</div>
            </div>
          </div>
          <button class="action-btn--confirm" @click="confirmBtn">确定</button>
        </div>
      </div>
      <div v-else class="camera-footer">
        <div class="camera-action">
          <button class="action-btn--cancel" @click="handleCancel">
            取消
          </button>
        </div>
      </div>
    </div>

    <!-- 拍照配置提示 -->
    <div class="mask" v-if="showErrorDialog" catchMove></div>
    <div class="scan-dialog" v-if="showErrorDialog" catchMove>
      <div class="title">商户识别结果</div>
      <div class="content">
        <div class="scan-result-list">
          <div class="item" v-for="(item, index) in shopList" :key="index">
            <img class="img" :src="item.shopLogo" />
            <span class="name">{{ item.shopName }}</span>
            <span class="status status-1" v-if="item.billCheckStatus === 1 && item.openAIIdentify">尚未配置</span>
            <span class="status status-1" v-if="item.billCheckStatus === 1 && !item.openAIIdentify">未开启</span>
            <template v-if="item.openAIIdentify">
              <div v-if="item.billCheckStatus === 1" class="btn btn--primary" @click="gotoEdit(item)">去配置<span class="arrow-r"></span></div>
              <div v-if="item.billCheckStatus === 2 || item.billCheckStatus === 3" class="btn btn--plain" @click="gotoEdit(item)">
                查看配置<span class="arrow-r"></span>
              </div>
            </template>
          </div>
        </div>
        <div class="scan-result-tip">
          <div>
            当前AI识别并匹配到以上两个商户，请检查票据完善配置，提高识别准确度。否则消费者需在拍摄后手动选择商户。
          </div>
          <div>
            注：商户高度相似情况下可能无法继续通过配置优化，可联系客户经理反馈。
          </div>
        </div>
        <div class="scan-result-btns">
          <button class="scan-result-btn" @click="handleRetry">
            重新拍照配置
          </button>
        </div>
        <div class="scan-link-btns">
          <div class="scan-link-btns-inner" @click="gotoNoIdentifyEdit">以上商户均匹配错误<span class="arrow-r"></span></div>
        </div>
      </div>
    </div>

    <!-- 相机 -->
    <custom-camera ref="cameraRef"></custom-camera>

    <!-- 上传loading -->
    <custom-pop-loading ref="popLoadingRef"></custom-pop-loading>
  </div>
</template>

<script>
import CustomPopLoading from "../components/custom-pop-loading"
import CustomCamera from "../components/custom-camera"
import { photoIdentify, updateShopConfig, getPhotoRotateAngle } from "@/api/bill"

export default {
  components: {
    "custom-pop-loading": CustomPopLoading,
    "custom-camera": CustomCamera,
  },
  data() {
    return {
      realSrc: "",
      haveSetConfig: false,
      showAuthDialog: false,
      showErrorDialog: false,
      isLoading: false,
      rotationAngle: 0,
      queryData: {},
      shopList: [],
      isSubmit: false,
      receiptImgUrl: "",
      amount: "",
      dueAmount: "",
      tradeTime: "",
      rotateAngle: 0, // 模型旋转角度
      manualRotateAngle: 0, // 手动旋转角度
      hasCheckRotate: false,
      imgWidth: 0,
      imgHeight: 0,
      showActionBar: false,
    }
  },
  computed: {
    imgStyle() {
      const windowWidth = window.innerWidth

      let scale = 1
      let width = 0

      if (this.imgWidth > windowWidth) {
        width = `${windowWidth}`
      } else {
        width = `${this.imgWidth}`
      }

      let styleStr = ""
      if (this.rotationAngle === 90 || this.rotationAngle === 270) {
        // 横图
        if (this.imgWidth > this.imgHeight) {
          scale = this.imgWidth / this.imgHeight
          styleStr = `transform: rotate(${this.rotationAngle}deg) scale(${scale});width: ${width}px;`
        } else {
          width = width * (this.imgWidth / this.imgHeight)
          styleStr = `transform: rotate(${this.rotationAngle}deg);width: ${width}px;`
        }
      } else {
        // 竖图
        styleStr = `transform: rotate(${this.rotationAngle}deg);width: ${width}px;`
      }

      return styleStr
    },
  },
  async created() {
    const { id, mallId, shopId } = this.$route.query
    this.queryData = {
      id,
      mallId,
      shopId,
    }
    this.$nextTick(() => {
      this.takePhoto()
    })
  },
  methods: {
    async uploadImageData() {
      this.$refs.popLoadingRef.start({ step: 1 })
      try {
        const result = await this.uploadBase64({
          data: `${this.realSrc}`,
        })
        this.$refs.popLoadingRef.end({ step: 1 })
        this.receiptImgUrl = result.fullPath
        this.manualRotateAngle = 0
        this.getPhotoRotateAngle()
      } catch (e) {
        this.$refs.popLoadingRef.end({ step: 1, close: true })
      }
    },
    async getPhotoRotateAngle() {
      try {
        const res = await getPhotoRotateAngle({
          mallId: this.queryData.mallId,
          shopId: this.queryData.shopId,
          receiptImgUrl: this.receiptImgUrl,
        })
        if (res.m === 1 && res.d) {
          if (res.d.bizCode === 1) {
            this.rotateAngle = res.d.data.rotationAngle || 0
            this.hasCheckRotate = true
            if (this.rotateAngle > 0) {
              // 如果需要纠正角度，纠正图片角度
              this.showActionBar = true
              this.rotationAngle = 360 - this.rotateAngle
              this.$refs.popLoadingRef.end({ step: 1, close: true })
            } else {
              // 如果不需要纠正角度，则自动识别
              this.identifyData()
            }
            return
          }
        }
      } catch (e) {}
      // 接口异常让用户自己识别
      this.rotateAngle = 0
      this.rotationAngle = 0
      this.hasCheckRotate = true
      this.showActionBar = true
      this.$refs.popLoadingRef.end({ step: 1, close: true })
    },
    async confirmBtn() {
      if (!this.realSrc) {
        this.$toast("圈店图片未加载完成，请重新上传")
        return
      }
      if (!this.hasCheckRotate) {
        this.$toast("图片未完成角度检测")
        return
      }
      this.identifyData()
    },
    async identifyData() {
      this.$refs.popLoadingRef.start({ step: 2 })
      try {
        const res = await photoIdentify({
          id: this.queryData.id,
          mallId: this.queryData.mallId,
          shopId: this.queryData.shopId,
          receiptImgUrl: this.receiptImgUrl,
          rotateAngle: this.rotateAngle,
          manualRotateAngle: this.manualRotateAngle,
        })
        this.$refs.popLoadingRef.end({ step: 2 })
        if (res.m === 1 && res.d) {
          if (res.d.bizCode === 1) {
            let { identifyShopInfoList, amount, dueAmount, tradeTime, haveSetConfig } = res.d.data

            this.haveSetConfig = haveSetConfig || false

            // 记录识别金额和时间
            this.amount = amount
            this.dueAmount = dueAmount
            this.tradeTime = tradeTime

            if (identifyShopInfoList) {
              identifyShopInfoList.forEach(item => {
                item.shopLogo = this.$common.getShopLogoImage(item.shopLogo, 100, 100, 1, 100)
              })
            }

            if (!identifyShopInfoList.length) {
              if (this.queryData.shopId == 0) {
                this.gotoNoIdentifyEdit()
              } else {
                // 未识别到商户
                this.updateConfig({
                  id: this.queryData.id,
                  shopId: this.queryData.shopId,
                  updateType: 6,
                  shopReceiptImgUrl: this.receiptImgUrl,
                  fromSelect: 0,
                })
              }
            } else if (identifyShopInfoList.length === 1) {
              const { id, shopId, billCheckStatus, openAIIdentify } = identifyShopInfoList[0]
              if (this.queryData.shopId == 0) {
                if (openAIIdentify) {
                  if (billCheckStatus === 1) {
                    this.updateConfig({
                      id,
                      shopId,
                      shopReceiptImgUrl: this.receiptImgUrl,
                      updateType: 6,
                    })
                  } else if (billCheckStatus === 2 || billCheckStatus === 3) {
                    this.$common.goRoutePage({
                      url: "/m/bill/detail/index",
                      query: { id, shopId, mallId: this.queryData.mallId },
                      routeType: "replace",
                    })
                  }
                } else {
                  this.gotoNoIdentifyEdit()
                }
              } else {
                // shopId相同标记为1:识别到了,否则标记为2:商户识别未匹配
                this.updateConfig({
                  id: this.queryData.id,
                  shopId: this.queryData.shopId,
                  shopReceiptImgUrl: this.receiptImgUrl,
                  updateType: 6,
                  fromSelect: this.queryData.shopId == shopId ? 1 : 2,
                })
              }
            } else {
              if (this.query.shopId == 0) {
                this.shopList = identifyShopInfoList
                this.showErrorDialog = true
              } else {
                // 识别到了两个商户
                this.updateConfig({
                  id: this.queryData.id,
                  shopId: this.queryData.shopId,
                  updateType: 6,
                  shopReceiptImgUrl: this.receiptImgUrl,
                  fromSelect: 2,
                })
              }
            }
          } else {
            this.$toast(res.d.msg || "接口请求异常")
          }
        }
      } catch (e) {
        this.$refs.popLoadingRef.end({ step: 2 })
      }
    },
    // 更新图片地址
    async updateConfig(params) {
      if (this.isSubmit) return
      this.isSubmit = true
      const { fromSelect, ...query } = params
      const res = await updateShopConfig({
        mallId: this.queryData.mallId,
        rotateAngle: this.rotateAngle,
        manualRotateAngle: this.manualRotateAngle,
        ...query,
      })
      if (res.m === 1 && res.d && res.d.bizCode === 1) {
        let obj = {}
        if (fromSelect !== undefined) {
          obj.fromSelect = fromSelect
        }
        if (fromSelect === 0) {
          // 未识别出商户，直接跳转商户详情页面
          this.$common.goRoutePage({
            url: "/m/bill/shopConfig/index",
            query: {
              id: query.id,
              shopId: query.shopId,
              mallId: this.queryData.mallId,
              receiptImgUrl: encodeURIComponent(query.shopReceiptImgUrl),
              rotateAngle: query.rotateAngle,
              manualRotateAngle: query.manualRotateAngle,
              ...obj,
            },
            routeType: "replace",
          })
        } else {
          this.$common.goRoutePage({
            url: "/m/bill/detail/index",
            query: { id: query.id, shopId: query.shopId, mallId: this.queryData.mallId, ...obj },
            routeType: "replace",
          })
        }
      }
      this.isSubmit = false
    },
    gotoNoIdentifyEdit() {
      this.$common.goRoutePage({
        url: "/m/bill/detail/index",
        query: {
          id: 0,
          shopId: 0,
          mallId: this.queryData.mallId,
          receiptImgUrl: encodeURIComponent(this.receiptImgUrl),
          rotateAngle: this.rotateAngle,
          manualRotateAngle: this.manualRotateAngle,
          amount: encodeURIComponent(this.amount),
          dueAmount: encodeURIComponent(this.dueAmount),
          tradeTime: encodeURIComponent(this.tradeTime),
          haveSetConfig: this.haveSetConfig,
        },
        routeType: "replace",
      })
    },
    gotoEdit({ id, shopId, billCheckStatus }) {
      if (billCheckStatus === 1) {
        this.updateConfig({ id, updateType: 6, shopReceiptImgUrl: this.receiptImgUrl, shopId, fromSelect: false })
      } else if (billCheckStatus === 2 || billCheckStatus === 3) {
        this.$common.goRoutePage({
          url: "/m/bill/detail/index",
          query: { id, shopId, mallId: this.queryData.mallId },
          routeType: "replace",
        })
      }
    },
    handleCancel() {
      this.goBack()
    },
    takePhoto() {
      this.$refs.cameraRef.init({
        success: res => {
          this.realSrc = res.url

          // 获取上传图片宽高
          const image = new Image()
          image.onload = () => {
            this.imgWidth = image.width
            this.imgHeight = image.height
          }
          image.src = res.url

          this.uploadImageData()
        },
        fail: () => {
          this.goBack()
        },
      })
    },
    handleRetry() {
      this.showErrorDialog = false
      this.takePhoto()
    },
    rotateLeft() {
      if (!this.realSrc) return
      this.rotationAngle = (this.rotationAngle - 90 + 360) % 360
      this.manualRotateAngle = (this.manualRotateAngle - 90 + 360) % 360
    },
    rotateRight() {
      if (!this.realSrc) return
      this.rotationAngle = (this.rotationAngle + 90 + 360) % 360
      this.manualRotateAngle = (this.manualRotateAngle + 90 + 360) % 360
    },
  },
}
</script>

<style lang="scss" scoped>
.camera-box {
  height: 100vh;
  width: 100%;
  position: relative;
  background: #000;
  .camera-img {
    display: flex;
    align-items: center;
    justify-content: center;
    width: 100%;
    height: 100%;
    overflow: auto;
    -webkit-overflow-scrolling: touch;
    .img {
      max-width: 100%;
      max-height: 100%;
      min-width: 0;
      overflow: auto;
      -webkit-overflow-scrolling: touch;
    }
  }
}

.dialog {
  position: fixed;
  bottom: 0;
  left: 0;
  width: 100%;
  z-index: 100;
  background: #fff;
  border-radius: 12px 12px 0 0;
  overflow: hidden;
  transform: translate3d(0, 100%, 0);
  transition: transform 0.3s ease-out;
  &.in {
    transform: translate3d(0, 0, 0);
    transition: transform 0.3s ease-in-out;
  }
  .title {
    font-size: 16px;
    color: #444444;
    text-align: center;
    padding: 15px 0;
  }
  .content {
    font-size: 14px;
    color: #444;
    padding: 13px 16px;
  }
}

.scan-dialog {
  position: fixed;
  top: 50%;
  left: 50%;
  width: 348px;
  transform: translate(-50%, -50%);
  z-index: 100;
  background: #fff;
  box-shadow: 0px 1px 16px 0px rgba(0, 0, 0, 0.08);
  border-radius: 12px;
  .title {
    font-size: 16px;
    color: #333;
    font-weight: 500;
    text-align: center;
    padding: 11px 0;
  }
  .content {
    padding: 0 12px 19px;
  }
  .scan-result-list {
    display: flex;
    .item {
      position: relative;
      flex: 1;
      background: #f7f7f7;
      border-radius: 8px;
      padding: 14px 0 11px;
      text-align: center;
      &:not(:last-child) {
        margin-right: 11px;
      }
      .img {
        display: inline-block;
        vertical-align: top;
        width: 52px;
        height: 52px;
        border-radius: 4px;
      }
      .name {
        margin-top: 9px;
        font-size: 14px;
        color: #333333;
        text-align: center;
        line-height: 18px;
        font-weight: 500;
        display: -webkit-box;
        -webkit-line-clamp: 2;
        -webkit-box-orient: vertical;
        overflow: hidden;
        text-overflow: ellipsis;
        height: 54px;
        word-break: break-all;
      }
      .status {
        position: absolute;
        right: 0;
        top: 0;
        background: #f56c6c;
        border-radius: 0px 16px 0px 8px;
        font-size: 10px;
        color: #ffffff;
        padding: 2px 4px;
      }
      .btn {
        margin-top: 9px;
        display: inline-flex;
        align-items: center;
        font-size: 12px;
        color: #38adff;
        font-weight: 500;
        .arrow-r {
          display: inline-block;
          @include arrow("right", #38adff, 8px, 8px);
        }
      }
    }
  }
  .scan-result-btns {
    display: flex;
    justify-content: center;
    margin-top: 15px;
    .scan-result-btn {
      display: flex;
      align-items: center;
      justify-content: center;
      width: 150px;
      height: 40px;
      border-radius: 20px;
      background: #f3f3f3;
      font-size: 14px;
      color: #333;
      font-weight: 600;
    }
  }
  .scan-result-tip {
    margin-top: 9px;
    font-size: 12px;
    color: #999;
    line-height: 1.4;
    padding: 0 8px;
  }
  .scan-link-btns {
    display: flex;
    justify-content: center;
    margin-top: 11px;
    .scan-link-btns-inner {
      font-size: 12px;
      color: #38adff;
      font-weight: 500;
      text-align: center;
      padding: 5px 0;
      .arrow-r {
        display: inline-block;
        @include arrow("right", #38adff, 8px, 8px);
      }
    }
  }
}
.camera-footer {
  position: fixed;
  left: 0;
  bottom: 0;
  width: 100%;
  background: #000;
  z-index: 2;
  height: 93px;
  padding-top: 13px;
  .camera-tip {
    text-align: center;
    color: #fff;
    font-size: 17px;
  }
  .camera-action {
    display: flex;
    align-items: center;
    padding: 15px 10px;
  }
  .action-btns--u {
    flex: 1;
    min-width: 0;
    text-align: center;
  }
  .action-btn--u {
    display: inline-flex;
    align-items: center;
    justify-content: center;
    width: 80px;
    height: 33px;
    text-align: center;
    background: $bg_blue;
    font-weight: 500;
    border-radius: 20px;
    .iconfont {
      font-size: 15px;
      font-weight: 600;
      color: #f9f9f9;
    }
    &:nth-child(2) {
      .iconfont {
        transform: rotateY(180deg);
      }
    }
    .name {
      font-size: 14px;
      color: #f9f9f9;
      margin-left: 3px;
    }
    & + .action-btn--u {
      margin-left: 10px;
    }
  }
  .action-btn--cancel {
    display: flex;
    align-items: center;
    justify-content: center;
    width: 60px;
    height: 28px;
    font-size: 14px;
    font-weight: 600;
    color: #ffffff;
    min-width: 0;
    background: none;
  }
  .action-btn--confirm {
    display: flex;
    align-items: center;
    justify-content: center;
    width: 60px;
    height: 28px;
    border-radius: 20px;
    font-size: 14px;
    font-weight: 600;
    color: #080808;
    background: #fff;
  }
}
</style>
