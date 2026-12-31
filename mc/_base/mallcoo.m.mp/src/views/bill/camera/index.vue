<template>
  <div>
    <div class="camera-box">
      <div v-if="realSrc" class="camera-img">
        <img class="img" :src="realSrc" :style="imgStyle" mode="widthFix" />
      </div>
      <div v-if="showActionBar" class="camera-footer">
        <div class="camera-tip">请旋转图片确保文字竖向可阅读</div>
        <div class="camera-action">
          <button class="action-btn--cancel" @click="takePhoto">重拍</button>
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
          <button class="action-btn--cancel" @click="handleCancel">取消</button>
        </div>
      </div>
    </div>

    <!-- 相机 -->
    <custom-camera ref="cameraRef"></custom-camera>

    <!-- 上传loading -->
    <custom-pop-loading ref="popLoadingRef"></custom-pop-loading>

    <!-- 提示弹窗 -->
    <custom-modal ref="cModal">
      <div v-if="errorList.length > 0">
        <div class="error-body">
          <div v-for="(item, index) in errorList" :key="index">
            <div class="cell-p">
              <div class="label value-error">
                {{ item.label }}
              </div>
              <div class="value">
                {{ item.desc }}
              </div>
            </div>
            <div v-if="item.errMsg" class="cell-desc">
              {{ item.errMsg }}
            </div>
          </div>
        </div>
      </div>
    </custom-modal>
  </div>
</template>

<script>
import CustomPopLoading from "../components/custom-pop-loading"
import CustomCamera from "../components/custom-camera"
import CustomModal from "../components/custom-modal"
import { photoIdentify, getPhotoRotateAngle } from "@/api/bill"

export default {
  components: {
    "custom-pop-loading": CustomPopLoading,
    "custom-camera": CustomCamera,
    "custom-modal": CustomModal,
  },
  data() {
    return {
      realSrc: "",
      showAuthDialog: false,
      isLoading: false,
      rotationAngle: 0,
      queryData: {},
      shopList: [],
      isSubmit: false,
      shopReceiptImgUrl: "",
      amount: "",
      dueAmount: "",
      tradeTime: "",
      rotateAngle: 0, // 模型旋转角度
      manualRotateAngle: 0, // 手动旋转角度
      hasCheckRotate: false,
      imgWidth: 0,
      imgHeight: 0,
      showActionBar: false,
      errorList: [],
      fromUrl: "",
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
    const { id, mallId, shopId, fromUrl } = this.$route.query
    this.queryData = {
      id,
      shopId,
      mallId,
    }
    if (fromUrl) {
      this.fromUrl = decodeURIComponent(fromUrl)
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
        this.shopReceiptImgUrl = result.fullPath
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
          receiptImgUrl: this.shopReceiptImgUrl,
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
    checkError() {
      return new Promise((resolve, reject) => {
        const length = this.errorList.length
        if (!length) return resolve()
        const isAmountError = !!this.errorList.find(item => item.type === 1)

        const goBackAction = () => {
          if (this.fromUrl) {
            this.$common.goRoutePage({
              url: this.fromUrl,
              routeType: "replace",
            })
          } else {
            this.$common.goBack()
          }
          reject()
        }

        if (isAmountError && length === 1) {
          this.$refs.cModal.showModal({
            title: "提示",
            confirmText: "仍要继续",
            cancelText: "去修改",
            success: res => {
              if (res.confirm) {
                resolve()
              } else if (res.cancel) {
                goBackAction()
              }
            },
          })
        } else {
          this.$refs.cModal.showModal({
            title: "提示",
            showCancel: false,
            confirmText: "去修改",
            success: res => {
              if (res.confirm) {
                goBackAction()
              }
            },
          })
        }
      })
    },
    async identifyData() {
      this.$refs.popLoadingRef.start({ step: 2 })
      try {
        const res = await photoIdentify({
          id: this.queryData.id,
          mallId: this.queryData.mallId,
          shopId: this.queryData.shopId,
          rotateAngle: this.rotateAngle,
          manualRotateAngle: this.manualRotateAngle,
          receiptImgUrl: this.shopReceiptImgUrl,
        })
        this.$refs.popLoadingRef.end({ step: 2 })
        if (res.m === 1 && res.d) {
          if (res.d.bizCode === 1) {
            let { identifyShopInfoList, amount, dueAmount, tradeTime } = res.d.data

            // 记录识别金额和时间
            this.amount = amount
            this.dueAmount = dueAmount
            this.tradeTime = tradeTime

            this.errorList = this.getErrorList({
              amount,
              tradeTime,
            })

            try {
              await this.checkError()
            } catch (e) {
              return
            }

            if (identifyShopInfoList) {
              identifyShopInfoList.forEach(item => {
                item.shopLogo = this.$common.getShopLogoImage(item.shopLogo, 100, 100, 1, 100)
              })
            }

            if (!identifyShopInfoList.length) {
              if (this.queryData.shopId == 0) {
                this.gotoShopConfig({ id: 0, shopId: 0, fromSelect: 0 })
              } else {
                this.gotoShopConfig({
                  id: this.queryData.id,
                  shopId: this.queryData.shopId,
                  fromSelect: 0,
                })
              }
            } else if (identifyShopInfoList.length === 1) {
              const { id, shopId, billCheckStatus, openAIIdentify } = identifyShopInfoList[0]
              if (this.queryData.shopId == 0) {
                if (openAIIdentify) {
                  if (billCheckStatus === 1) {
                    this.gotoShopConfig({
                      id,
                      shopId,
                    })
                  } else if (billCheckStatus === 2 || billCheckStatus === 3) {
                    this.$common.goRoutePage({
                      url: "/m/bill/detail/index",
                      query: { id, shopId, mallId: this.queryData.mallId },
                      routeType: "replace",
                    })
                  }
                } else {
                  this.gotoShopConfig({
                    id: 0,
                    shopId: 0,
                  })
                }
              } else {
                this.gotoShopConfig({
                  id: this.queryData.id,
                  shopId: this.queryData.shopId,
                  fromSelect: this.queryData.shopId == shopId ? 1 : 2, // shopId相同 标记为 1:识别到了,否则标记为 2:商户识别未匹配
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
    gotoShopConfig(query = {}) {
      const photoIdentifyData = {
        rotateAngle: this.rotateAngle,
        manualRotateAngle: this.manualRotateAngle,
        shopReceiptImgUrl: this.shopReceiptImgUrl,
      }
      this.$common.goRoutePage({
        url: "/m/bill/shopConfig/index",
        query: {
          id: query.id,
          shopId: query.shopId,
          mallId: this.queryData.mallId,
          photoIdentifyData: encodeURIComponent(JSON.stringify(photoIdentifyData)),
          fromSelect: query.fromSelect !== undefined ? "&fromSelect=" + query.fromSelect : "",
        },
        routeType: "replace",
      })
    },
    handleCancel() {
      this.goBack()
    },
    takePhoto() {
      this.$refs.cameraRef.init({
        compress: true,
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
    isValidAmount(amountString) {
      const regex = /^(\$?)(?!0+(\d))\d{1,}(\.\d{1,2})?$/
      return regex.test(amountString)
    },
    isValidDate(dateString) {
      const regex = /^(\d{4})-(\d{2})-(\d{2})\s(\d{2}):(\d{2}):(\d{2})$/
      const match = dateString.match(regex)

      if (match) {
        const year = match[1]
        const month = match[2]
        const day = match[3]
        const hour = match[4]
        const minute = match[5]
        const second = match[6]

        // 检查日期是否有效
        const date = new Date(year, month - 1, day, hour, minute, second)
        return (
          date.getFullYear() === Number(year) &&
          date.getMonth() === Number(month) - 1 &&
          date.getDate() === Number(day) &&
          date.getHours() === Number(hour) &&
          date.getMinutes() === Number(minute) &&
          date.getSeconds() === Number(second)
        )
      }

      return false
    },
    getErrorList(d) {
      const { amount, tradeTime } = d
      let arr = []
      if (this.isValidAmount(amount)) {
        if (+amount >= 10000) {
          arr.push({
            type: 1,
            label: "识别金额较大",
            desc: `¥${amount}`,
            errMsg: "当前票据识别金额较大，若识别无误可继续配置，若识别有误可重新拍照识别",
          })
        }
      } else {
        arr.push({
          type: 2,
          label: "识别金额格式有误",
          desc: `¥${amount}`,
          errMsg: "",
        })
      }

      //小票日期格式异常： 1.时间为空 2.时间格式错误
      if (tradeTime) {
        if (!this.isValidDate(tradeTime)) {
          arr.push({
            type: 3,
            label: "识别日期格式有误",
            desc: "",
            errMsg: "",
          })
        }
      } else {
        arr.push({
          type: 4,
          label: "未识别到日期",
          desc: "",
          errMsg: "",
        })
      }

      return arr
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
  left: 50%;
  transform: translateX(-50%);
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

@media (min-width: 886px) {
  .camera-footer {
    max-width: 618px;
  }
}

.error-body {
  padding: 16px 18px 23px;
  .cell-p {
    display: flex;
    align-items: center;
    .label {
      display: flex;
      align-items: center;
      min-width: 0;
      font-size: 14px;
      color: #606267;
    }
    .value {
      font-size: 14px;
      color: #333;
      margin-left: auto;
      min-width: 0;
      font-weight: 500;
    }
    & + .cell-p {
      margin-top: 5px;
    }
  }
  .cell-desc {
    margin-top: 8px;
    font-size: 12px;
    color: #e6a23c;
    text-align: right;
    font-weight: 500;
    word-break: break-all;
  }
}
</style>
