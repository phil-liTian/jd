<template>
  <div>
    <!-- 查看小票按钮 -->
    <div v-if="shopReceiptImgUrl" class="preview-tickets" @click="handlePreviewImg">
      <span class="iconfont icon-tickets"></span>
      查看小票
    </div>
    <div class="cell-group">
      <!-- 识别出商户 -->
      <template v-if="type === 1 && configData">
        <div v-if="configData.shopConfigDetail.billCheckStatus === 3" class="cell-error">
          <div class="dis_flex">
            <span class="iconfont icon-warning"></span>
            <span style="font-size: 20px;">配置异常</span>
          </div>
          <div class="error-text" v-if="errorStr">该商户配置检查异常，请修改原先配置后重新检查或重新拍照重置配置。异常原因为：{{ errorStr }}</div>
        </div>
        <div
          class="cell-item"
          v-if="(configData.shopConfigDetail.billCheckStatus === 1 || configData.shopConfigDetail.billCheckStatus === 3) && errorList.length"
        >
          <div class="cell-header">
            <div class="cell-header-inner">
              <div class="title">票据信息识别</div>
            </div>
          </div>
          <div class="cell-body">
            <template v-for="(item, index) in errorList">
              <div class="cell-p" :key="index">
                <div class="label value-error" style="font-size: 16px">
                  {{ item.label }}
                </div>
                <div class="value">
                  {{ item.desc }}
                </div>
              </div>
              <div v-if="item.errMsg" class="cell-desc" :key="index">
                {{ item.errMsg }}
              </div>
            </template>
            <div class="cell-desc text-right">
              <div class="guide-link" @click="gotoGuide">查看使用须知<span class="arrow-r"></span></div>
            </div>
          </div>
        </div>
        <div class="cell-item">
          <div class="cell-header">
            <div class="cell-header-inner">
              <div class="title">商户识别</div>
              <div class="setting" v-if="configData.shopConfigDetail.billCheckStatus === 1">
                <div class="setting-tip"><span class="iconfont icon-tips"></span>建议配置</div>
              </div>
              <div class="setting" v-if="configData.shopConfigDetail.billCheckStatus === 3">
                <div class="guide-link" @click="gotoGuide">查看使用须知<span class="arrow-r"></span></div>
              </div>
            </div>
          </div>
          <div class="cell-body">
            <div class="cell-p">
              <div class="label flex-1">
                <img class="shop-logo" mode="widthFix" :src="configData.shopConfigDetail.shopLogo" />
                <div class="shop-name">{{ configData.shopConfigDetail.shopName }}</div>
              </div>
              <div v-if="configData.shopConfigDetail.billCheckStatus === 1" class="value value-normal" style="font-size: 20px">
                待配置
              </div>
              <div v-if="configData.shopConfigDetail.billCheckStatus === 2" class="value value-success" style="font-size: 20px">
                配置成功
              </div>
            </div>
            <div class="cell-p">
              <div class="label">识别模式</div>
              <div class="value" v-if="configData.shopConfigDetail.shopReceiptMode === 1">
                AI识别
              </div>
              <div class="value" v-else-if="configData.shopConfigDetail.shopReceiptMode === 2">
                票面文字识别
              </div>
              <div v-else class="value">未识别</div>
            </div>
            <div class="cell-p">
              <div class="label">已标注商户特征</div>
              <div class="value">
                {{ configData.shopConfigDetail.shopFeature || "未标注" }}
              </div>
            </div>
            <div v-if="configData.shopConfigDetail.billCheckStatus === 1 && !hasCheckError" class="cell-sub-btns">
              <div class="cell-sub-btn cell-sub-btn--primary" @click="gotoShopSetting">
                去配置
              </div>
            </div>
            <div v-if="configData.shopConfigDetail.billCheckStatus === 2 || configData.shopConfigDetail.billCheckStatus === 3" class="cell-sub-btns">
              <div class="cell-sub-btn cell-sub-btn--default" @click="handleReset">
                去重置
              </div>
              <div class="cell-sub-btn cell-sub-btn--primary" @click="gotoShopSetting">
                修改配置
              </div>
            </div>
          </div>
        </div>

        <!-- 已配置或者配置异常才显示配置信息 -->
        <template v-if="configData.shopConfigDetail.billCheckStatus === 2 || configData.shopConfigDetail.billCheckStatus === 3">
          <div class="cell-item-title">本商户高级配置</div>

          <div class="cell-item">
            <div class="cell-header">
              <div class="cell-header-inner">
                <div class="title">本商场唯一特征标注</div>
                <div class="setting">
                  <div v-if="configData.shopConfigDetail.currentMallCheck" class="setting-btn" style="margin-right: 9px" @click="gotoMallSetting">
                    去配置>
                  </div>
                  <custom-switch
                    v-model="configData.shopConfigDetail.currentMallCheck"
                    :loading="loading3"
                    data-type="3"
                    :before-change="switchBeforeChange"
                  ></custom-switch>
                </div>
              </div>
              <template v-if="configData.shopConfigDetail.currentMallCheckResult !== 1">
                <div v-if="configData.shopConfigDetail.currentMallCheck" class="cell-desc">
                  如果您确认您拍摄为本商场商户票据,建议在本商户进行详细配置或关闭此开关，避免系统错误识别产生客诉
                </div>
                <div v-else class="cell-desc1">
                  为避免系统将其他商场同名商户积分到本商场，建议为连锁品牌商户标注商场唯一特征，非连锁商户选择性标注
                </div>
              </template>
            </div>
            <div v-if="configData.shopConfigDetail.currentMallCheck" class="cell-body">
              <div class="cell-p">
                <div class="label">识别结果</div>
                <div v-if="configData.shopConfigDetail.currentMallCheckResult === 1" class="value value-success" style="font-size: 16px">
                  是本商场商户的票据
                </div>
                <div v-else class="value value-error" style="font-size: 16px">
                  非本商场商户的票据
                </div>
              </div>
              <div class="cell-p">
                <div class="label">识别模式</div>
                <div class="value" v-if="configData.currentMallCheck && !configData.shopConfigDetail.mallFeature"></div>
                <template v-else>
                  <div v-if="configData.shopConfigDetail.mallReceiptMode === 1" class="value">
                    AI识别
                  </div>
                  <div v-else-if="configData.shopConfigDetail.mallReceiptMode === 2" class="value">
                    票面文字识别
                  </div>
                  <div v-else class="value">未识别</div>
                </template>
              </div>
              <div class="cell-p">
                <div class="label">已标注商场特征</div>
                <div class="value">
                  {{ configData.currentMallCheck && !configData.shopConfigDetail.mallFeature ? "" : configData.shopConfigDetail.mallFeature || "未标注" }}
                </div>
              </div>
            </div>
          </div>

          <div class="cell-item">
            <div class="cell-header">
              <div class="cell-header-inner">
                <div class="title">真伪识别校验</div>
                <div class="setting">
                  <custom-switch
                    v-model="configData.shopConfigDetail.billTruthCheck"
                    :loading="loading2"
                    data-type="2"
                    :before-change="switchBeforeChange"
                  ></custom-switch>
                </div>
              </div>
              <div v-if="!configData.shopConfigDetail.billTruthCheck" class="cell-desc1">
                关闭真伪识别后，识别到该商户时，将不对P图、翻拍屏幕等小票异常情况进行校验判断
              </div>
            </div>
            <div v-if="configData.shopConfigDetail.billTruthCheck" class="cell-body">
              <div class="cell-p">
                <div class="label">识别结果</div>
                <div v-if="configData.shopConfigDetail.billTruthCheckResult === 1" class="value value-success" style="font-size: 16px">
                  <span class="iconfont icon-correct" style="margin-right: 4px"></span>真实
                </div>
                <div v-else class="value value-error" style="font-size: 16px"><span class="iconfont icon-clear" style="margin-right: 4px"></span>伪票</div>
              </div>
              <div class="cell-desc">
                如果您确认该小票为真实小票，建议在本商户关闭真伪识别，避免系统错误识别产生客诉
              </div>
            </div>
          </div>

          <div class="cell-item">
            <div class="cell-header">
              <div class="cell-header-inner">
                <div class="title">票类识别校验</div>
                <div class="setting">
                  <custom-switch
                    v-model="configData.shopConfigDetail.billTypeCheck"
                    :loading="loading1"
                    data-type="1"
                    :before-change="switchBeforeChange"
                  ></custom-switch>
                </div>
              </div>
              <div v-if="!configData.shopConfigDetail.billTypeCheck" class="cell-desc1">
                关闭票类识别后，该商户所有票据类型均可参与AI积分，但无法保证识别准确率，如签购单、外卖单。
              </div>
            </div>
            <div v-if="configData.shopConfigDetail.billTypeCheck" class="cell-body">
              <div class="cell-p">
                <div class="label">识别结果</div>
                <div v-if="isMatchBillTypeCheck" class="value value-success" style="font-size: 16px">
                  <span class="iconfont icon-correct" style="margin-right: 4px"></span>{{ configData.shopConfigDetail.billTypeName }}
                </div>
                <div v-else class="value value-error" style="font-size: 16px">
                  <span class="iconfont icon-clear" style="margin-right: 4px"></span>{{ configData.shopConfigDetail.billTypeName }}
                </div>
              </div>
              <div v-if="!isMatchBillTypeCheck" class="cell-desc">
                如果您确认该票据类型正确，建议本商户关闭票据类型识别，避免系统错误识别产生客诉
              </div>
            </div>
          </div>

          <div class="cell-item" @click="handleRemark">
            <div class="cell-header">
              <div class="cell-header-inner">
                <div class="title">圈店备注</div>
                <div class="setting">
                  <span class="f_color999">{{ configData.shopConfigDetail.remark ? "已录入" : "未录入" }}</span
                  ><span class="arrow-r"></span>
                </div>
              </div>
            </div>
          </div>
        </template>
      </template>

      <!-- 未识别出商户 -->
      <template v-if="type === 0">
        <!-- 展示错误信息 -->
        <div class="cell-item" v-if="errorList.length">
          <div class="cell-header">
            <div class="cell-header-inner">
              <div class="title">票据信息识别</div>
            </div>
          </div>
          <div class="cell-body">
            <template v-for="(item, index) in errorList">
              <div class="cell-p" :key="index">
                <div class="label value-error" style="font-size: 16px">
                  {{ item.label }}
                </div>
                <div class="value">
                  {{ item.desc }}
                </div>
              </div>
              <div v-if="item.errMsg" class="cell-desc" :key="index">
                {{ item.errMsg }}
              </div>
            </template>
            <div class="cell-desc text-right">
              <div class="guide-link" @click="gotoGuide">查看使用须知<span class="arrow-r"></span></div>
            </div>
          </div>
        </div>

        <div class="cell-item">
          <div class="cell-header">
            <div class="cell-header-inner">
              <div class="title">商户识别</div>
              <div class="setting">
                <div class="setting-tip"><span class="iconfont icon-tips"></span>建议配置</div>
              </div>
            </div>
          </div>
          <div class="cell-body">
            <div class="cell-p">
              <div class="label">
                <span class="nodata-icon">?</span>
                <span v-if="fromSelect === '2'" class="value value-error" style="font-size: 16px">商户识别未匹配</span>
                <span v-else class="value value-error" style="font-size: 16px">未识别出商户</span>
              </div>
              <div class="value value-normal" style="font-size: 20px">
                待配置
              </div>
            </div>
            <div class="cell-desc text-right">
              <div class="guide-link" @click="gotoGuide">查看使用须知<span class="arrow-r"></span></div>
            </div>
            <div class="cell-sub-btns" v-if="!hasCheckError">
              <div class="cell-sub-btn cell-sub-btn--primary" @click="gotoShopSetting">
                去配置
              </div>
            </div>
            <div v-if="fromSelect === '0'" class="cell-desc">注：初始化识别未识别出商户，可检查票据完善配置提高识别准确度</div>
            <div v-if="fromSelect === '2'" class="cell-desc">注：初始化识别未关联匹配当前所选商户，可检查票据完善配置提高识别准确度</div>
          </div>
        </div>
      </template>
    </div>

    <custom-modal ref="cModal">
      <div
        style="
          padding: 16px 18px 23px;
          font-size: 16px;
          color: #666;
          text-align: center;
        "
      >
        当商户票据样式更改时，可进行重置商户配置。您需要重新拍摄一张本商户最新的消费票据。请注意，此操作将清除所有现有配置，务必谨慎操作
      </div>
    </custom-modal>

    <!-- 预览图 -->
    <custom-preview ref="previewRef"></custom-preview>

    <!-- 圈店备注 -->
    <div v-if="showRemarkDialog" class="mask"></div>
    <div v-if="showRemarkDialog" class="remark-modal">
      <div class="remark-modal-title">圈店备注</div>
      <div class="remark-modal-body">
        <textarea
          v-model="remark"
          type="text"
          class="remark-textarea"
          placeholder="备注内容（最多录入150字）"
          placeholder-class="input-placeholder"
          maxlength="150"
          cursor-spacing="150"
          fixed
        ></textarea>
      </div>
      <div class="remark-modal-footer">
        <div class="bill-bottom-btns">
          <div class="bill-bottom-btn bill-bottom-btn--default" @click="cancelRemark">
            取消
          </div>
          <div class="bill-bottom-btn marl7" @click="confirmRemark">保存</div>
        </div>
      </div>
    </div>
  </div>
</template>
<script>
import CustomSwitch from "../components/custom-switch"
import CustomModal from "../components/custom-modal"
import CustomPreview from "../components/custom-preview"
import { updateShopConfig, getByShopId, resetMgShopConfig, getMallConfig } from "@/api/bill"

export default {
  components: {
    "custom-switch": CustomSwitch,
    "custom-modal": CustomModal,
    "custom-preview": CustomPreview,
  },
  data() {
    return {
      type: -1,
      configData: null,
      queryData: {},
      shopReceiptImgUrl: "",
      rotateAngle: 0,
      manualRotateAngle: 0,
      errorList: [],
      errorStr: "",
      amount: "",
      dueAmount: "",
      tradeTime: "",
      haveSetConfig: false,
      fromSelect: "",
      loading1: false,
      loading2: false,
      loading3: false,
      showRemarkDialog: false,
      remark: "",
      billType: [
        {
          id: 1,
          name: "支付渠道账单",
        },
        {
          id: 2,
          name: "点菜单",
        },
        {
          id: 3,
          name: "发票",
        },
        {
          id: 4,
          name: "非票据",
        },
        {
          id: 5,
          name: "结账单",
        },
        {
          id: 6,
          name: "客用单",
        },
        {
          id: 7,
          name: "签购单",
        },
        {
          id: 8,
          name: "消费清单",
        },
        {
          id: 9,
          name: "预结单",
        },
        {
          id: 10,
          name: "手写收据",
        },
        {
          id: 11,
          name: "外卖单",
        },
        {
          id: 98,
          name: "未开启识别",
        },
        {
          id: 99,
          name: "非票",
        },
      ],
      whiteBillTypeList: [], // 支持的小票类型
    }
  },
  async created() {
    const { id, mallId, shopId, receiptImgUrl, rotateAngle, manualRotateAngle, amount, dueAmount, tradeTime, haveSetConfig, fromSelect } = this.$route.query

    if (amount) {
      this.amount = decodeURIComponent(amount)
    }

    if (dueAmount) {
      this.dueAmount = decodeURIComponent(dueAmount)
    }

    if (tradeTime) {
      this.tradeTime = decodeURIComponent(tradeTime)
    }

    this.haveSetConfig = haveSetConfig == "true"
    this.fromSelect = fromSelect || ""

    this.queryData = {
      id,
      shopId,
      needQueryIdentifyResult: true,
      mallId,
      receiptImgUrl: decodeURIComponent(receiptImgUrl || ""),
      rotateAngle: +rotateAngle || 0,
      manualRotateAngle: +manualRotateAngle || 0,
    }

    // 获取支持的小票类型
    this.getWhiteBillTypeList()

    // 如果是从商户配置页返回且选择了新商户,会退页面后则替换当前页面地址
    if (this.$common.getLocalData("billReplaceDetailPageUrl")) {
      const redirectUrl = this.$common.getLocalData("billReplaceDetailPageUrl")
      this.$common.goRoutePage({
        url: redirectUrl,
        routeType: "replace",
      })
      this.$common.removeLocalData("billReplaceDetailPageUrl")
      return
    }

    if (this.queryData.shopId != 0) {
      this.$toast.loading({
        message: "配置查询中",
        forbidClick: true,
      })
      try {
        await this.getConfigData()

        // 自动关闭本商场商户识别
        if (this.$common.getLocalData("billAutoCloseCurrentMallCheck")) {
          // 清除标记
          this.$common.removeLocalData("billAutoCloseCurrentMallCheck")
          if (this.configData.shopConfigDetail.currentMallCheck) {
            this.handleChangeSwitch(false, 3)
          }
        }

        // 如果从商场配置标记过商场特征,会退后默认开启开关
        if (this.$common.getLocalData("billToMallConfig")) {
          this.$common.removeLocalData("billToMallConfig")
          if (!this.configData.shopConfigDetail.currentMallCheck && this.configData.shopConfigDetail.mallFeature) {
            this.handleChangeSwitch(true, 3)
          }
        }

        this.$toast.clear()
      } catch (e) {
        this.$toast.clear()
        this.$toast("配置查询异常")
      }
    } else {
      this.type = 0
      this.errorList = this.getErrorList({
        amount: this.amount,
        dueAmount: this.dueAmount,
        tradeTime: this.tradeTime,
      })
      this.shopReceiptImgUrl = this.queryData.receiptImgUrl
      this.rotateAngle = this.queryData.rotateAngle
      this.manualRotateAngle = this.queryData.manualRotateAngle
    }
  },
  computed: {
    hasCheckError() {
      return this.errorList.some(item => [2, 3, 4].includes(item.type))
    },
    isMatchBillTypeCheck() {
      return this.configData.shopConfigDetail.billTypeCheckResult && this.whiteBillTypeList.includes(this.configData.shopConfigDetail.billTypeCheckResult)
    },
  },
  methods: {
    gotoGuide() {
      this.$common.goRoutePage({
        url: "/m/bill/guide/index",
        query: { showError: true },
      })
    },
    gotoShopSetting() {
      let obj = {}
      if (this.fromSelect !== "") {
        obj.fromSelect = this.fromSelect
      }
      if (this.queryData.shopId != 0) {
        const { id, mallId, shopId } = this.queryData
        this.$common.goRoutePage({
          url: "/m/bill/shopConfig/index",
          query: {
            id,
            mallId,
            shopId,
            receiptImgUrl: encodeURIComponent(this.shopReceiptImgUrl),
            rotateAngle: this.rotateAngle,
            manualRotateAngle: this.manualRotateAngle,
            ...obj,
          },
        })
      } else {
        const { id, mallId, shopId } = this.queryData
        this.$common.goRoutePage({
          url: "/m/bill/shopConfig/index",
          query: {
            id,
            mallId,
            shopId,
            receiptImgUrl: encodeURIComponent(this.shopReceiptImgUrl),
            rotateAngle: this.rotateAngle,
            manualRotateAngle: this.manualRotateAngle,
            haveSetConfig: this.haveSetConfig,
            ...obj,
          },
        })
      }
    },
    gotoMallSetting() {
      const { id, mallId, shopId } = this.configData.shopConfigDetail
      this.$common.goRoutePage({
        url: "/m/bill/mallConfig/index",
        query: { id, mallId, shopId, receiptImgUrl: encodeURIComponent(this.shopReceiptImgUrl) },
      })
    },
    getConfigData() {
      return new Promise(async (resolve, reject) => {
        try {
          const res = await getByShopId({
            ...this.queryData,
          })
          if (res.m === 1 && res.d && res.d.bizCode === 1) {
            let result = res.d.data
            result.shopConfigDetail.shopLogo = this.$common.getShopLogoImage(result.shopConfigDetail.shopLogo, 100, 100, 1, 100)

            // 小票类型名称
            const billTypeItem = this.billType.find(item => item.id === result.shopConfigDetail.billTypeCheckResult)
            if (billTypeItem) {
              result.shopConfigDetail.billTypeName = billTypeItem.name
            } else {
              result.shopConfigDetail.billTypeName = "非小票"
            }

            if (!result.shopConfigDetail.shopReceiptMode) {
              result.shopConfigDetail.shopReceiptMode = 1
            }

            this.shopReceiptImgUrl = result.shopConfigDetail.shopReceiptImgUrl

            this.rotateAngle = result.shopConfigDetail.rotateAngle

            this.manualRotateAngle = result.shopConfigDetail.manualRotateAngle

            if (!result.shopConfigDetail.shopReceiptMode) {
              result.shopConfigDetail.shopReceiptMode = 1
            }

            this.configData = result

            this.errorList = this.getErrorList({
              amount: this.configData.amount,
              dueAmount: this.configData.dueAmount,
              tradeTime: this.configData.tradeTime,
            })

            const {
              currentMallCheck,
              currentMallCheckResult,
              billTruthCheck,
              billTruthCheckResult,
              billTypeCheck,
              billTypeCheckResult,
              billCheckStatus,
            } = this.configData.shopConfigDetail

            this.errorStr = this.getErrorStr({
              currentMallCheck,
              currentMallCheckResult,
              billTruthCheck,
              billTruthCheckResult,
              billTypeCheck,
              billTypeCheckResult,
            })

            // 是否来自于商户列表选择进入
            if (this.fromSelect === "0" && this.fromSelect === "2" && billCheckStatus === 1) {
              this.type = 0
            } else {
              this.type = 1
            }

            resolve()
          } else {
            reject()
          }
        } catch (e) {
          reject()
        }
      })
    },
    async switchBeforeChange(e) {
      const { type } = e.currentTarget.dataset
      await this.updateData(+type)
    },
    updateData(updateType, queryData = {}) {
      let { id, mallId, shopId, mallFeature, billTypeCheck, billTruthCheck, currentMallCheck } = this.configData.shopConfigDetail

      let params = {}

      if (updateType === 1) {
        if (!shopId && billTypeCheck === false) return false
        params = {
          billTypeCheck: !billTypeCheck,
        }
        this.loading1 = true
      } else if (updateType === 2) {
        if (!shopId && billTruthCheck === false) return false
        params = {
          billTruthCheck: !billTruthCheck,
        }
        this.loading2 = true
      } else if (updateType === 3) {
        if ((mallFeature === "" || mallFeature === null) && currentMallCheck === false) {
          // 如果未配置商场特征，首次开启开关后立即跳转至商场配置页面
          this.$common.goRoutePage({
            url: "/m/bill/mallConfig/index",
            query: { id, mallId, shopId, receiptImgUrl: encodeURIComponent(this.shopReceiptImgUrl) },
          })
          this.$common.setLocalData("billToMallConfig", "true")
          return false
        }
        params = {
          currentMallCheck: !currentMallCheck,
        }
        this.loading3 = true
      } else if (updateType === 7) {
        params = queryData
        this.$common.showLoading({
          title: "提交中...",
        })
      }

      // 返回 promise
      return new Promise(async (resolve, reject) => {
        try {
          const res = await updateShopConfig({
            id,
            mallId,
            shopId,
            updateType,
            ...params,
          })
          if (updateType === 1) {
            this.loading1 = false
          } else if (updateType === 2) {
            this.loading2 = false
          } else if (updateType === 3) {
            this.loading3 = false
          } else if (updateType === 7) {
            this.$common.hideLoading()
          }
          if (res.m === 1 && res.d && res.d.bizCode === 1) {
            try {
              await this.getConfigData()
            } catch (e) {}
            return resolve(true)
          } else {
            return reject(new Error("Error"))
          }
        } catch (e) {
          if (updateType === 1) {
            this.loading1 = false
          } else if (updateType === 2) {
            this.loading2 = false
          } else if (updateType === 3) {
            this.loading3 = false
          } else if (updateType === 7) {
            this.$common.hideLoading()
          }
          return reject(new Error("Error"))
        }
      })
    },
    async handleChangeSwitch(e, updateType) {
      let { id, mallId, shopId } = this.configData.shopConfigDetail
      let params = {}
      if (updateType === 1) {
        params = {
          billTypeCheck: e,
        }
      } else if (updateType === 2) {
        params = {
          billTruthCheck: e,
        }
      } else if (updateType === 3) {
        params = {
          currentMallCheck: e,
        }
      }
      try {
        const res = await updateShopConfig({
          id,
          mallId,
          shopId,
          updateType,
          ...params,
        })
        if (res.m === 1 && res.d && res.d.bizCode === 1) {
          try {
            await this.getConfigData()
          } catch (e) {}
        }
      } catch (e) {}
    },
    handleReset() {
      this.$refs.cModal.showModal({
        title: "重置商户配置",
        confirmText: "取消",
        cancelText: "确定重置",
        countDown: 3,
        countDownButton: "cancel",
        success: async res => {
          if (res.cancel) {
            this.$toast.loading({
              message: "数据重置中",
              forbidClick: true,
            })
            const { id, mallId, shopId } = this.configData.shopConfigDetail
            try {
              const res1 = await resetMgShopConfig({
                id,
                mallId: this.queryData.mallId,
                shopId,
              })
              if (res1?.m === 1 && res1.d && res1.d.bizCode === 1) {
                this.$toast.clear()
                this.handleCamera()
                return
              }
            } catch (e) {}
            this.$toast.clear()
            this.$toast("数据重置失败，请重试")
          }
        },
      })
    },
    handleCamera() {
      const { id, mallId, shopId } = this.configData.shopConfigDetail
      this.$common.goRoutePage({
        url: "/m/bill/camera/index",
        query: { id, mallId, shopId },
        routeType: "replace",
      })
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
    isValidAmount(amountString) {
      const regex = /^(\$?)(?!0+(\d))\d{1,}(\.\d{1,2})?$/
      return regex.test(amountString)
    },
    getErrorStr(d) {
      let str = []

      const { currentMallCheck, currentMallCheckResult, billTruthCheck, billTruthCheckResult, billTypeCheck, billTypeCheckResult } = d

      if (currentMallCheck && currentMallCheckResult != 1 && currentMallCheckResult != 98) {
        str.push("非本商场商户的票据")
      }

      if (billTruthCheck && billTruthCheckResult != 1 && billTruthCheckResult != 3) {
        str.push("伪造票据")
      }

      if (billTypeCheck && billTypeCheckResult != 5 && billTypeCheckResult != 8 && billTypeCheckResult != 98) {
        str.push("非小票")
      }

      return str.join("、")
    },
    getErrorList(d) {
      const { amount, dueAmount, tradeTime } = d
      let arr = []

      if (this.isValidAmount(amount)) {
        // if (dueAmount !== "" && dueAmount !== undefined && dueAmount !== null && this.isValidAmount(dueAmount) && +dueAmount < +amount) {
        //   // 如果应付金额小于实付金额，也提示错误
        //   arr.push({
        //     type: 2,
        //     label: "识别金额格式有误",
        //     desc: `¥${amount}`,
        //     errMsg: "",
        //   })
        // } else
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

      //小票日期格式异常： 1.时间为空 2.时间格式错误 3.小票票面时间晚于小票提交识别时间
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
    handlePreviewImg() {
      this.$refs.previewRef.show({
        url: this.shopReceiptImgUrl,
        rotateAngle: this.rotateAngle,
        manualRotateAngle: this.manualRotateAngle,
      })
    },
    handleRemark() {
      this.remark = this.configData.shopConfigDetail.remark || ""
      this.showRemarkDialog = true
    },
    cancelRemark() {
      this.showRemarkDialog = false
    },
    async confirmRemark() {
      await this.updateData(7, {
        remark: this.remark,
      })
      this.showRemarkDialog = false
    },
    async getWhiteBillTypeList() {
      const res = await getMallConfig({
        mallId: this.queryData.mallId,
      })
      if (res.m === 1 && res.d.bizCode === 1 && res.d.data) {
        this.whiteBillTypeList = res.d.data.whiteBillTypeList || ""
      }
    },
  },
}
</script>

<style lang="scss" scoped>
body {
  background: #fff;
}

.marl7 {
  margin-left: 7px;
}

.preview-tickets {
  position: fixed;
  right: 16px;
  bottom: 18px;
  background: #ffffff;
  box-shadow: 0px 1px 16px 0px rgba(0, 0, 0, 0.08);
  border-radius: 14px;
  z-index: 2;
  min-width: 80px;
  height: 30px;
  font-size: 12px;
  color: #333333;
  display: flex;
  align-items: center;
  justify-content: center;
}

.value-error {
  font-weight: 500;
  color: #f56c6c !important;
  white-space: nowrap;
}

.value-normal {
  font-weight: 500;
  color: #38adff !important;
  white-space: nowrap;
}

.value-success {
  font-weight: 500;
  color: #67c23a !important;
  white-space: nowrap;
}

.guide-link {
  font-size: 12px;
  color: #38adff;
  font-weight: 600;
  display: inline-flex;
  align-items: center;
  .arrow-r {
    display: inline-block;
    @include arrow("right", #38adff, 8px, 8px);
  }
}

.cell-group {
  padding: 10px 16px 80px;
  .cell-error {
    background: #fff;
    box-shadow: 0px 2px 32px 0px rgba(0, 0, 0, 0.08);
    border-radius: 12px;
    padding: 15px 13px;
    color: #f56c6c;
    font-weight: 500;
    line-height: 1.3;
    .iconfont {
      font-size: 14px;
      margin-right: 5px;
      line-height: 1.3;
    }
    .error-text {
      font-size: 14px;
      word-break: break-all;
    }
    & + .cell-item {
      margin-top: 10px;
    }
  }
  .cell-item-title {
    margin-top: 16px;
    font-size: 16px;
    color: #333;
    font-weight: 500;
    & + .cell-item {
      margin-top: 10px;
    }
  }
  .cell-item {
    background: #fff;
    box-shadow: 0px 2px 32px 0px rgba(0, 0, 0, 0.08);
    border-radius: 12px;
    & + .cell-item {
      margin-top: 10px;
    }
    .cell-header {
      margin: 0 12px;
      padding: 13px 0;
      .cell-header-inner {
        display: flex;
        align-items: center;
        position: relative;
        .title {
          font-size: 16px;
          color: #333;
        }
        .setting {
          display: flex;
          align-items: center;
          margin-left: auto;
          .iconfont {
            margin-right: 3px;
          }
          .setting-tip {
            display: flex;
            align-items: center;
            font-size: 12px;
            color: #e6a23c;
            margin-right: 9px;
          }
          .iconfont {
            font-size: 12px;
          }
          .setting-btn {
            width: 56px;
            height: 20px;
            display: flex;
            align-items: center;
            justify-content: center;
            font-size: 12px;
            color: #ffffff;
            line-height: 16px;
            font-weight: 600;
            background: $bg_blue;
            border-radius: 20px;
          }
          .arrow-r {
            @include arrow("right", #999, 8px, 8px);
            margin-left: 5px;
          }
        }
      }
    }
    .cell-body {
      margin: 0 12px;
      padding: 12px 0 20px;
      border-top: 1px solid #f4f4f4;
      .cell-p {
        display: flex;
        align-items: center;
        .label {
          display: flex;
          align-items: center;
          min-width: 0;
          font-size: 14px;
          color: #606267;
          .nodata-icon {
            display: flex;
            align-items: center;
            justify-content: center;
            width: 30px;
            height: 30px;
            background: #dbdfe3;
            border-radius: 4px;
            margin-right: 11px;
            font-size: 16px;
            font-weight: 500;
            color: rgba(#333, 0.48);
          }
          .shop-logo {
            width: 30px;
            height: 30px;
            margin-right: 11px;
          }
          .shop-name {
            flex: 1;
            min-width: 0;
            font-weight: 500;
            font-size: 16px;
            color: #333333;
            word-break: break-all;
          }
        }
        .value {
          font-size: 14px;
          color: #333333;
          margin-left: auto;
          min-width: 0;
          font-weight: 500;
        }
        & + .cell-p {
          margin-top: 16px;
        }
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
    .cell-desc1 {
      font-size: 12px;
      color: #606267;
      line-height: 14px;
      font-weight: 500;
      line-height: 1.4;
      margin-top: 9px;
      word-break: break-all;
    }
    .cell-sub-btns {
      display: flex;
      margin-top: 12px;
      .cell-sub-btn {
        display: flex;
        align-items: center;
        justify-content: center;
        height: 40px;
        border-radius: 20px;
        font-size: 14px;
        & + .cell-sub-btn {
          margin-left: 11px;
        }
        &--default {
          width: 74px;
          color: #000;
          background: rgba(#e0e0e0, 0.42);
        }
        &--primary {
          flex: 1;
          color: #fff;
          background-image: $bg_blue;
        }
      }
    }
  }
}

.remark-modal {
  position: fixed;
  left: 0;
  width: 100%;
  bottom: 0;
  background: #fff;
  border-radius: 11px 11px 0 0;
  z-index: 101;
  .remark-modal-title {
    padding: 16px 0;
    font-size: 16px;
    color: #444;
    letter-spacing: 0;
    text-align: center;
    font-weight: 500;
  }
  .remark-modal-body {
    margin: 5px 24px;
    background: #f4f4f4;
    border-radius: 8px;
    height: 235px;
    .remark-textarea {
      width: 100%;
      height: 100%;
      padding: 10px;
      font-size: 14px;
      color: #444;
      border-color: #ddd;
      border-radius: 3px;
    }
  }
}
</style>
