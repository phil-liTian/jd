<template>
  <div>
    <!-- 当前商户 -->
    <div class="config-steps-shopinfo" v-if="configData && configData.shopConfigDetail">
      <img class="logo" :src="configData.shopConfigDetail.shopLogo" />
      <div class="content">
        <div class="name">{{ configData.shopConfigDetail.shopName }}</div>
        <div class="floor">{{ configData.shopConfigDetail.shopAddress }}</div>
      </div>
      <div class="status" v-if="configData.shopConfigDetail.billCheckStatus === 1">
        待配置
      </div>
      <div class="status status--success" v-else-if="configData.shopConfigDetail.billCheckStatus === 2">
        配置成功
      </div>
      <div class="status status--error" v-else-if="configData.shopConfigDetail.billCheckStatus === 3">
        配置异常
      </div>
    </div>

    <!-- tab切换  -->
    <div v-if="configData && configData.shopConfigDetail && configData.shopConfigDetail.openAIIdentify" class="workbench-tabs">
      <div class="workbench-tabs-item" :class="{ active: activeTab === 1 }" @click="handleSwitchTab(1)">
        票样特征
        <span v-if="ticketsCount > 0" class="workbench-tabs-item-count">待配置{{ ticketsCount }}</span>
      </div>
      <div class="workbench-tabs-item" :class="{ active: activeTab === 2 }" @click="handleSwitchTab(2)">
        本商户高级配置
      </div>
    </div>

    <!-- tab切换内容 -->
    <div class="cell-group" v-if="configData && configData.shopConfigDetail">
      <template v-if="activeTab === 1">
        <!-- 校验本商场票据 -->
        <div class="cell-item--2" v-if="configData.shopConfigDetail.openAIIdentify">
          <div class="title">是否校验本商场票据</div>
          <div class="select-global-tip">
            为避免系统将其他商场同名商户误认为本商户，建议为该商场票据建立一套特征配置。
          </div>
          <div class="btn-radio-group">
            <div
              class="radio-item"
              :class="{
                active: configData.shopConfigDetail.currentMallCheckOperateType === 1,
              }"
              @click="handleChangeOperateType(1, 3)"
            >
              跟随后台配置
            </div>
            <div
              class="radio-item"
              :class="{
                active: configData.shopConfigDetail.currentMallCheckOperateType === 2,
              }"
              @click="handleChangeOperateType(2, 3)"
            >
              独立配置
            </div>
          </div>
          <template v-if="configData.shopConfigDetail.currentMallCheckOperateType === 1">
            <div class="switch-box">
              <div class="switch-label">本商场校验状态</div>
              <div class="switch-value">
                <div class="normal-text">
                  {{ configData.shopConfigDetail.currentMallCheck ? "已开启" : "已关闭" }}
                </div>
              </div>
            </div>
            <div class="switch-box" v-if="configData.shopConfigDetail.currentMallCheck">
              <div class="switch-label">后台配置商场特征</div>
              <div class="switch-value">
                <div class="normal-text">
                  {{ configData.shopConfigDetail.mallFeature || "未标注" }}
                </div>
              </div>
            </div>
          </template>

          <template v-if="configData.shopConfigDetail.currentMallCheckOperateType === 2">
            <div class="switch-box">
              <div class="switch-label">独立配置</div>
              <div class="switch-value">
                <custom-switch
                  v-model="configData.shopConfigDetail.currentMallCheck"
                  data-type="3"
                  :before-change="switchBeforeChange"
                  :loading="loading3"
                ></custom-switch>
              </div>
            </div>
          </template>
        </div>

        <!-- 票样列表 -->
        <div class="ticket-config">
          <div class="ticket-config-header">
            <div class="ticket-config-header__title">票样列表</div>
            <div
              v-if="!configData.shopConfigDetail.multipleTicketConfigList || configData.shopConfigDetail.multipleTicketConfigList.length < 5"
              @click="handleAddTicket"
              class="ticket-config-header__create-btn"
            >
              新增票样
            </div>
          </div>
          <div class="ticket-config-body">
            <div class="ticket-config-list">
              <div
                class="ticket-config-item"
                v-for="(item, index) in configData.shopConfigDetail.multipleTicketConfigList"
                :key="index"
                :class="{
                  'ticket-config-item--warn': item.shopMatchResult !== 1 || (configData.shopConfigDetail.currentMallCheck ? item.mallMatchResult !== 1 : false),
                }"
              >
                <div class="ticket-config-item-header">
                  <div class="ticket-config-item-header__title">
                    <div
                      class="iconfont"
                      :class="{
                        'icon-correct': item.shopMatchResult === 1 && (configData.shopConfigDetail.currentMallCheck ? item.mallMatchResult === 1 : true),
                        'icon-warning': item.shopMatchResult !== 1 || (configData.shopConfigDetail.currentMallCheck ? item.mallMatchResult !== 1 : false),
                      }"
                    ></div>
                    票样编号{{ index + 1 }}
                  </div>
                  <div
                    class="ticket-config-item-header__status"
                    :class="{
                      'ticket-config-item-header--success':
                        item.shopMatchResult === 1 && (configData.shopConfigDetail.currentMallCheck ? item.mallMatchResult === 1 : true),
                      'ticket-config-item-header__status--fail':
                        item.shopMatchResult !== 1 || (configData.shopConfigDetail.currentMallCheck ? item.mallMatchResult !== 1 : false),
                    }"
                  >
                    {{ item.shopMatchResult === 1 && (configData.shopConfigDetail.currentMallCheck ? item.mallMatchResult === 1 : true) ? "已通过" : "待配置" }}
                  </div>
                </div>
                <div class="ticket-config-item-body">
                  <div class="ticket-config-sublist">
                    <div class="ticket-config-subitem">
                      <div class="ticket-config-subitem-header">
                        <div class="ticket-config-subitem-header__title">
                          商户特征匹配
                        </div>
                        <div @click="gotoShopSetting(item)" class="ticket-config-subitem-header__link">
                          去配置
                          <div class="arrow-r"></div>
                        </div>
                      </div>
                      <div class="ticket-config-subitem-body">
                        <div class="ticket-config-subitem-cell-list">
                          <div class="ticket-config-subitem-cell">
                            <div class="ticket-config-subitem-cell__label">
                              匹配结果
                            </div>
                            <div
                              class="ticket-config-subitem-cell__value"
                              :class="{
                                'ticket-config-subitem-cell__value--success': item.shopMatchResult === 1,
                                'ticket-config-subitem-cell__value--fail': item.shopMatchResult === 0,
                              }"
                            >
                              {{ item.shopMatchResult === 1 ? "匹配成功" : "匹配失败" }}
                            </div>
                          </div>
                          <div class="ticket-config-subitem-cell">
                            <div class="ticket-config-subitem-cell__label">
                              已配置商户特征
                            </div>
                            <div class="ticket-config-subitem-cell__value">
                              {{ item.shopFeature || "尚未配置" }}
                            </div>
                          </div>
                        </div>
                      </div>
                    </div>
                    <div
                      v-if="configData.shopConfigDetail && configData.shopConfigDetail.openAIIdentify && configData.shopConfigDetail.currentMallCheck"
                      class="ticket-config-subitem"
                    >
                      <div class="ticket-config-subitem-header">
                        <div class="ticket-config-subitem-header__title">
                          商场特征匹配
                        </div>
                        <div
                          @click="gotoMallSetting(item)"
                          class="ticket-config-subitem-header__link"
                          v-if="configData.shopConfigDetail.currentMallCheckOperateType === 2"
                        >
                          去配置
                          <div class="arrow-r"></div>
                        </div>
                      </div>
                      <div class="ticket-config-subitem-body">
                        <div class="ticket-config-subitem-cell-list">
                          <div class="ticket-config-subitem-cell">
                            <div class="ticket-config-subitem-cell__label">
                              匹配结果
                            </div>
                            <div
                              class="ticket-config-subitem-cell__value"
                              :class="{
                                'ticket-config-subitem-cell__value--success': item.mallMatchResult === 1,
                                'ticket-config-subitem-cell__value--fail': item.mallMatchResult === 0,
                              }"
                            >
                              {{ item.mallMatchResult === 1 ? "匹配成功" : "匹配失败" }}
                            </div>
                          </div>
                          <div class="ticket-config-subitem-cell">
                            <div class="ticket-config-subitem-cell__label">
                              商场特征来源
                            </div>
                            <div v-if="configData.shopConfigDetail.currentMallCheckOperateType === 1" class="ticket-config-subitem-cell__value">
                              {{ configData.shopConfigDetail.mallFeature || "尚未配置" }}
                            </div>
                            <div v-else class="ticket-config-subitem-cell__value">
                              {{ item.mallFeature || "尚未配置" }}
                            </div>
                          </div>
                        </div>
                        <div
                          v-if="item.mallMatchResult === 0 && configData.shopConfigDetail.currentMallCheckOperateType === 1"
                          class="ticket-config-subitem-errortip"
                        >
                          <div>
                            建议:未命中后台配置商场特征，导致商场特征匹配失败
                          </div>
                          <div>处理方式(任选一项):</div>
                          <div>1)商场后台"全局配置"处补充商场特征文本</div>
                          <div>
                            2)本商户商场特征校验切换为"独立配置"，并选择校验开启或关闭
                          </div>
                        </div>
                      </div>
                    </div>
                  </div>
                </div>
                <div class="ticket-config-item-footer">
                  <div class="config-normal-btn" @click="handleDeleteTicket(item)">
                    删除
                  </div>
                  <div class="config-normal-btn" @click="handleViewTicketSample(item, index)">
                    查看票样
                  </div>
                </div>
              </div>
            </div>
          </div>
        </div>
      </template>

      <template v-if="activeTab === 2">
        <div class="cell-item--2">
          <div class="title">票据真伪识别</div>
          <div class="btn-radio-group">
            <div
              class="radio-item"
              :class="{
                active: configData.shopConfigDetail.billTruthCheckOperateType === 1,
              }"
              @click="handleChangeOperateType(1, 2)"
            >
              跟随后台配置
            </div>
            <div
              class="radio-item"
              :class="{
                active: configData.shopConfigDetail.billTruthCheckOperateType === 2,
              }"
              @click="handleChangeOperateType(2, 2)"
            >
              独立配置
            </div>
          </div>
          <div v-if="configData.shopConfigDetail.billTruthCheckOperateType === 1" class="select-global-tip">
            <span class="iconfont icon-tips"></span>
            已选择"跟随后台配置"，此处由后台策略统一控制。
          </div>
          <div class="switch-box" v-if="configData.shopConfigDetail.billTruthCheckOperateType === 1">
            <div class="switch-label">本商场校验状态</div>
            <div class="switch-value">
              <div class="normal-text">
                {{ configData.shopConfigDetail.billTruthCheck ? "已开启" : "已关闭" }}
              </div>
            </div>
          </div>
          <div class="switch-box" v-if="configData.shopConfigDetail.billTruthCheckOperateType === 2">
            <div class="switch-label">独立配置</div>
            <div class="switch-value">
              <custom-switch
                v-model="configData.shopConfigDetail.billTruthCheck"
                data-type="2"
                :before-change="switchBeforeChange"
                :loading="loading2"
              ></custom-switch>
            </div>
          </div>
          <div class="config-box" v-if="configData.shopConfigDetail.billTruthCheck">
            <div class="config-box-hd" v-if="configData.shopConfigDetail.billTruthCheckOperateType === 2">
              <div class="config-box-hd__name">票据真伪配置</div>
              <div class="config-box-hd__value">
                <div class="setting-btn" @click="handleBillTruthSetting">
                  去配置
                  <div class="arrow-r"></div>
                </div>
              </div>
            </div>
            <div class="config-box-ul">
              <div class="config-box-li">
                <div class="config-box-li__label">电子篡改</div>
                <div class="config-box-li__value">
                  {{ getConfigTruthValue("billTruthModeForTP", configData.shopConfigDetail.billTruthModeForTP) }}
                </div>
              </div>
              <div class="config-box-li">
                <div class="config-box-li__label">手写篡改</div>
                <div class="config-box-li__value">
                  {{ getConfigTruthValue("billTruthModeForHW", configData.shopConfigDetail.billTruthModeForHW) }}
                </div>
              </div>
              <div class="config-box-li">
                <div class="config-box-li__label">翻拍屏幕</div>
                <div class="config-box-li__value">
                  {{ getConfigTruthValue("billTruthModeForSC", configData.shopConfigDetail.billTruthModeForSC) }}
                </div>
              </div>
              <div class="config-box-li">
                <div class="config-box-li__label">票据遮挡</div>
                <div class="config-box-li__value">
                  {{ getConfigTruthValue("billTruthModeForOB", configData.shopConfigDetail.billTruthModeForOB) }}
                </div>
              </div>
              <div class="config-box-li" v-if="permissions.receiptStyleMode">
                <div class="config-box-li__label">票据伪造</div>
                <div class="config-box-li__value">
                  {{ getConfigTruthValue("receiptStyleMode", configData.shopConfigDetail.receiptStyleMode) }}
                </div>
              </div>
            </div>
          </div>
        </div>

        <div class="cell-item--2">
          <div class="title">票据类型识别</div>
          <div class="btn-radio-group">
            <div
              class="radio-item"
              :class="{
                active: configData.shopConfigDetail.billTypeCheckOperateType === 1,
              }"
              @click="handleChangeOperateType(1, 1)"
            >
              跟随后台配置
            </div>
            <div
              class="radio-item"
              :class="{
                active: configData.shopConfigDetail.billTypeCheckOperateType === 2,
              }"
              @click="handleChangeOperateType(2, 1)"
            >
              独立配置
            </div>
          </div>
          <div v-if="configData.shopConfigDetail.billTypeCheckOperateType === 1" class="select-global-tip">
            <span class="iconfont icon-tips"></span>
            已选择"跟随后台配置"，此处由后台策略统一控制。
          </div>
          <div class="switch-box" v-if="configData.shopConfigDetail.billTypeCheckOperateType === 1">
            <div class="switch-label">本商场校验状态</div>
            <div class="switch-value">
              <div class="normal-text">
                {{ configData.shopConfigDetail.billTypeCheck ? "已开启" : "已关闭" }}
              </div>
            </div>
          </div>
          <div class="switch-box" v-if="configData.shopConfigDetail.billTypeCheckOperateType === 2">
            <div class="switch-label">独立配置</div>
            <div class="switch-value">
              <custom-switch
                v-model="configData.shopConfigDetail.billTypeCheck"
                data-type="1"
                :before-change="switchBeforeChange"
                :loading="loading1"
              ></custom-switch>
            </div>
          </div>
          <div class="config-box" v-if="configData.shopConfigDetail.billTypeCheck">
            <div class="config-box-hd">
              <div class="config-box-hd__name">票据类型</div>
              <div class="config-box-hd__value" v-if="configData.shopConfigDetail.billTypeCheckOperateType === 1">
                <div class="normal-text">
                  {{ getWhiteBillTypeNames(configData.shopConfigDetail.whiteBillTypeList) }}
                </div>
              </div>
              <div class="config-box-hd__value" v-if="configData.shopConfigDetail.billTypeCheckOperateType === 2" @click="handleSettingBillType">
                <template v-if="configData.shopConfigDetail.whiteBillTypeList && configData.shopConfigDetail.whiteBillTypeList.length > 0">
                  <div class="normal-text ellipsis">
                    {{ getWhiteBillTypeNames(configData.shopConfigDetail.whiteBillTypeList) }}
                  </div>
                  <div class="arrow-r"></div>
                </template>
                <div v-else class="setting-btn">
                  去配置
                  <div class="arrow-r"></div>
                </div>
              </div>
            </div>
          </div>
        </div>

        <div class="cell-item--2">
          <div class="title">金额识别取值</div>
          <div class="btn-radio-group">
            <div
              class="radio-item"
              :class="{
                active: configData.shopConfigDetail.aiPayAmountOperateType === 1,
              }"
              @click="handleChangeOperateType(1, 9)"
            >
              跟随后台配置
            </div>
            <div
              class="radio-item"
              :class="{
                active: configData.shopConfigDetail.aiPayAmountOperateType === 2,
              }"
              @click="handleChangeOperateType(2, 9)"
            >
              独立配置
            </div>
          </div>
          <div v-if="configData.shopConfigDetail.aiPayAmountOperateType === 1" class="select-global-tip">
            <span class="iconfont icon-tips"></span>
            已选择"跟随后台配置"，此处由后台策略统一控制。
          </div>
          <div class="config-box">
            <div class="config-box-hd" v-if="configData.shopConfigDetail.aiPayAmountOperateType === 1">
              <div class="config-box-hd__name">金额类型</div>
              <div class="config-box-hd__value">
                <div class="normal-text">
                  {{ getAiPayAmountTypeName(configData.shopConfigDetail.aiPayAmountType) }}
                </div>
              </div>
            </div>

            <div class="config-box-hd" v-if="configData.shopConfigDetail.aiPayAmountOperateType === 2">
              <div class="config-box-hd__name">票据类型</div>
              <div class="config-box-hd__value" @click="handleSelectAiPayAmountType">
                <div class="normal-text">
                  {{ getAiPayAmountTypeName(configData.shopConfigDetail.aiPayAmountType) }}
                </div>
                <div class="arrow-r"></div>
              </div>
            </div>
          </div>
        </div>

        <div class="cell-item--2">
          <div class="switch-box-2">
            <div class="switch-label">圈店备注</div>
            <div class="switch-value" @click="handleRemark">
              <div class="setting-btn">
                {{ configData.shopConfigDetail.remark ? "已录入" : "未录入" }}
                <div class="arrow-r"></div>
              </div>
            </div>
          </div>
        </div>
      </template>
    </div>

    <!-- 删除提示弹窗 -->
    <custom-modal ref="cModal"></custom-modal>

    <!-- 预览图 -->
    <custom-preview ref="previewRef"></custom-preview>

    <!-- 圈店备注 -->
    <remark-modal ref="remarkModalRef"></remark-modal>

    <!-- 配置可识别票类弹窗 -->
    <bill-type-modal ref="billTypeModalRef"></bill-type-modal>

    <!-- 查看票样弹窗 -->
    <ticket-sample-modal ref="ticketSampleModalRef"></ticket-sample-modal>

    <!-- 票据真伪配置弹框 -->
    <bill-truth-modal ref="billTruthModalRef"></bill-truth-modal>

    <!-- 金额类型配置弹窗 -->
    <amount-type-modal ref="amountTypeModalRef"></amount-type-modal>
  </div>
</template>
<script>
import CustomSwitch from "../components/custom-switch"
import CustomModal from "../components/custom-modal"
import CustomPreview from "../components/custom-preview"
import RemarkModal from "./components/RemarkModal.vue"
import BillTypeModal from "./components/BillTypeModal.vue"
import BillTruthModal from "./components/BillTruthModal.vue"
import TicketSampleModal from "./components/TicketSampleModal.vue"
import AmountTypeModal from "./components/AmountTypeModal.vue"
import { updateShopConfig, getByShopId, updateMultipleTicketConfig } from "@/api/bill"
import { CheckSitePermission } from "@/api/auth"

export default {
  components: {
    "custom-switch": CustomSwitch,
    "custom-modal": CustomModal,
    "custom-preview": CustomPreview,
    "remark-modal": RemarkModal,
    "bill-type-modal": BillTypeModal,
    "bill-truth-modal": BillTruthModal,
    "ticket-sample-modal": TicketSampleModal,
    "amount-type-modal": AmountTypeModal,
  },
  data() {
    return {
      type: -1,
      configData: null,
      queryData: {},
      loading1: false,
      loading2: false,
      loading3: false,
      loading11: false,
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
          name: "非小票",
        },
      ],
      activeTab: 1,
      permissions: {
        receiptStyleMode: false,
      },
    }
  },
  async created() {
    const { id, mallId, shopId } = this.$route.query

    this.queryData = {
      id,
      shopId,
      mallId,
    }

    // 如果是从商户配置页返回且选择了新商户,会退页面后则替换当前页面地址
    if (this.$common.getLocalData("billReplaceDetailPageUrl")) {
      const redirectUrl = this.$common.getLocalData("billReplaceDetailPageUrl")
      this.$common.removeLocalData("billReplaceDetailPageUrl")
      this.$common.goRoutePage({
        url: redirectUrl,
        routeType: "replace",
      })
      return
    }

    if (this.queryData.shopId != 0) {
      this.$toast.loading({
        message: "配置查询中",
        forbidClick: true,
      })
      try {
        await this.getConfigData()
        this.$toast.clear()
      } catch (e) {
        this.$toast.clear()
      }
    }
  },
  computed: {
    ticketsCount() {
      return (
        this.configData?.shopConfigDetail?.currentMallTicketConfig?.filter(
          item => item.shopMatchResult !== 1 || (this.configData?.shopConfigDetail?.currentMallCheck ? item.mallMatchResult !== 1 : false),
        )?.length || 0
      )
    },
    // 票据金额类型枚举列表
    aiPayAmountTypeEnumList() {
      return (
        this.configData?.aiPayAmountTypeEnumList?.map(item => ({
          label: item.desc,
          value: item.code,
        })) || []
      )
    },
    // 票类型枚举列表
    billTypeEnumList() {
      return (
        this.configData?.billTypeEnumList?.map(item => ({
          label: item.desc,
          value: item.code,
        })) || []
      )
    },
  },
  methods: {
    gotoGuide() {
      this.$common.goRoutePage({
        url: "/m/bill/guide/index",
        query: { showError: true },
      })
    },
    gotoShopSetting(query) {
      const { id, mallId, shopId } = this.queryData
      const { shopReceiptImgUrl } = query
      this.$common.goRoutePage({
        url: "/m/bill/shopConfig/index",
        query: {
          id,
          mallId,
          shopId,
          shopReceiptImgUrl: encodeURIComponent(shopReceiptImgUrl),
        },
      })
    },
    gotoMallSetting(query) {
      const { id, mallId, shopId } = this.queryData
      const { shopReceiptImgUrl } = query
      this.$common.goRoutePage({
        url: "/m/bill/mallConfig/index",
        query: {
          id,
          mallId,
          shopId,
          shopReceiptImgUrl: encodeURIComponent(shopReceiptImgUrl),
        },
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

            // 如果跟随全局，以下值取mallConfig商场后台配置数据

            // 是否校验本商场票据
            if (result.shopConfigDetail.currentMallCheckOperateType === 1) {
              result.shopConfigDetail.currentMallCheck = result.mallConfig.currentMallCheck
              result.shopConfigDetail.mallFeature = result.mallConfig.mallFeatureList?.length ? "后台：" + result.mallConfig.mallFeatureList.join("、") : ""
            }

            // 票据真伪识别
            if (result.shopConfigDetail.billTruthCheckOperateType === 1) {
              result.shopConfigDetail.billTruthCheck = result.mallConfig.billTruthCheck
              result.shopConfigDetail.billTruthModeForHW = result.mallConfig.billTruthModeForHW
              result.shopConfigDetail.billTruthModeForOB = result.mallConfig.billTruthModeForOB
              result.shopConfigDetail.billTruthModeForSC = result.mallConfig.billTruthModeForSC
              result.shopConfigDetail.billTruthModeForTP = result.mallConfig.billTruthModeForTP
              result.shopConfigDetail.receiptStyleMode = result.mallConfig.receiptStyleMode
              result.shopConfigDetail.betaTicketSimilar = result.mallConfig.betaTicketSimilar
            }

            // 票据类型识别
            if (result.shopConfigDetail.billTypeCheckOperateType === 1) {
              result.shopConfigDetail.billTypeCheck = result.mallConfig.billTypeCheck
              result.shopConfigDetail.whiteBillTypeList = result.mallConfig.whiteBillTypeList
            }

            // 金额识别取值
            if (result.shopConfigDetail.aiPayAmountOperateType === 1) {
              result.shopConfigDetail.aiPayAmountType = result.mallConfig.aiPayAmountType
            }
            if (!result.shopConfigDetail.aiPayAmountType) {
              result.shopConfigDetail.aiPayAmountType = 2
            }

            if (result.shopConfigDetail.betaTicketSimilar) {
              this.permissions.receiptStyleMode = true
            } else {
              this.permissions.receiptStyleMode = false
            }

            this.configData = result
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

      // 真伪识别校验、票类识别校验：选择独立配置后，默认关闭对应校验，若开启则默认全选已有枚举并进行判断，配置新枚举后实时显示对应结果判断；
      if ([1, 2].includes(+type)) {
        const { billTypeCheckOperateType, billTruthCheckOperateType, billTypeCheck, billTruthCheck } = this.configData.shopConfigDetail

        if (+type === 1 && billTypeCheckOperateType === 2 && !billTypeCheck) {
          // 票类识别校验, 默认全选已有枚举
          const defaultSelectBillTypes = this.billTypeEnumList.map(item => item.value)
          await this.updateConfig(10, {
            whiteBillTypeList: [...defaultSelectBillTypes],
            billTypeCheck: true,
          })
        } else if (+type === 2 && billTruthCheckOperateType === 2 && !billTruthCheck) {
          // 票类识别校验, 默认都勾选宽松模式
          await this.updateConfigData(2, {
            billTruthModeForTP: 2,
            billTruthModeForHW: 2,
            billTruthModeForSC: 2,
            billTruthModeForOB: 2,
            receiptStyleMode: 3, // 默认关闭
          })
        }
      }

      await this.updateConfig(+type)
    },
    updateConfig(updateType, queryData = {}) {
      let { id, mallId, shopId, billTypeCheck, billTruthCheck, currentMallCheck } = this.configData.shopConfigDetail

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
        params = {
          currentMallCheck: !currentMallCheck,
        }
        this.loading3 = true
      } else if ([7, 9, 10].includes(updateType)) {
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
          } else if ([7, 9, 10].includes(updateType)) {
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
          } else if ([7, 9, 10].includes(updateType)) {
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
        } else {
          if (res.d && res.d.msg) {
            this.$common.showToast({
              title: res.d.msg,
            })
          }
        }
      } catch (e) {}
    },
    handleCamera() {
      const { id, mallId, shopId } = this.configData.shopConfigDetail
      this.$common.goRoutePage({
        url: "/m/bill/camera/index",
        query: { id, mallId, shopId, fromUrl: encodeURIComponent(window.location.href) },
        routeType: "replace",
      })
    },
    handleRemark() {
      this.$refs.remarkModalRef.init({
        remark: this.configData.shopConfigDetail.remark || "",
        confirm: ({ remark }) => {
          return new Promise(async resolve => {
            // 更新商户-使用须知
            await this.updateConfig(7, {
              remark,
            })
            resolve()
          })
        },
      })
    },
    handleSettingBillType() {
      this.$refs.billTypeModalRef.init({
        data: this.configData.shopConfigDetail.whiteBillTypeList,
        pickerItems: this.billTypeEnumList,
        confirm: ({ data }) => {
          return new Promise(async resolve => {
            // 更新商户-允许通过票据类型
            await this.updateConfig(10, {
              whiteBillTypeList: data,
              billTypeCheck: true,
            })
            resolve()
          })
        },
      })
    },
    handleViewTicketSample(item, index) {
      this.$refs.ticketSampleModalRef.init({
        title: `查看票样（编号${index + 1}）`,
        imgUrl: item.shopReceiptImgUrl,
      })
    },
    handleSelectAiPayAmountType: function() {
      this.$refs.amountTypeModalRef.init({
        data: this.configData.shopConfigDetail.aiPayAmountType,
        pickerItems: this.aiPayAmountTypeEnumList,
        confirm: ({ data }) => {
          return new Promise(async resolve => {
            // 更新商户-AI识别金额类型
            await this.updateConfig(9, {
              aiPayAmountType: data,
            })
            resolve()
          })
        },
      })
    },
    async handleChangeOperateType(value, updateType) {
      let { id, mallId, shopId } = this.configData.shopConfigDetail
      let params = {}
      if (updateType === 1) {
        params = {
          billTypeCheckOperateType: value,
          billTypeCheck: value === 1,
        }
      } else if (updateType === 2) {
        params = {
          billTruthCheckOperateType: value,
          billTruthCheck: value === 1,
        }
      } else if (updateType === 3) {
        params = {
          currentMallCheckOperateType: value,
          currentMallCheck: value === 1,
        }
      } else if (updateType === 9) {
        params = {
          aiPayAmountOperateType: value,
        }
        if (value === 2) {
          params.aiPayAmountType = 2
        }
      }
      this.$common.showLoading({
        title: "提交中...",
      })
      try {
        await updateShopConfig({
          id,
          mallId,
          shopId,
          updateType,
          ...params,
        })
        await this.getConfigData()
      } finally {
        this.$common.hideLoading()
      }
    },
    updateConfigData(updateType, params) {
      return new Promise(async (resolve, reject) => {
        let { id, mallId, shopId } = this.configData.shopConfigDetail
        this.$common.showLoading({
          title: "提交中...",
        })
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
              resolve()
            } catch (e) {
              reject()
            }
          } else {
            if (res.d && res.d.msg) {
              setTimeout(() => {
                this.$common.showToast({
                  title: res.d.msg,
                })
              }, 200)
            }
            reject()
          }
        } catch (e) {
          reject()
        } finally {
          this.$common.hideLoading()
        }
      })
    },
    handleBillTruthSetting() {
      const { billTruthModeForHW, billTruthModeForOB, billTruthModeForSC, billTruthModeForTP, receiptStyleMode } = this.configData.shopConfigDetail
      this.$refs.billTruthModalRef.init({
        data: {
          billTruthModeForHW,
          billTruthModeForOB,
          billTruthModeForSC,
          billTruthModeForTP,
          receiptStyleMode,
        },
        permissions: this.permissions,
        confirm: ({ data }) => {
          return new Promise(async resolve => {
            try {
              await this.updateConfigData(2, data)
              resolve()
            } catch (e) {}
          })
        },
      })
    },
    handleSwitchTab(activeTab) {
      this.activeTab = activeTab
    },
    getConfigTruthValue(type, value) {
      let truthValueObj = {}
      if (type === "receiptStyleMode") {
        truthValueObj = {
          1: "判伪可转人工",
          2: "判伪直接拦截",
          3: "关闭校验",
        }
      } else {
        truthValueObj = {
          1: "宽松校验",
          2: "严格校验(建议)",
          3: "关闭校验",
        }
      }
      return truthValueObj[value] || ""
    },
    handleAddTicket() {
      if (this.configData?.shopConfigDetail?.currentMallTicketConfig?.length >= 5) {
        return
      }
      this.handleCamera()
    },
    // 删除小票
    async updateMultipleConfig(item) {
      let { id, mallId, shopId } = this.configData.shopConfigDetail

      try {
        const res = await updateMultipleTicketConfig({
          operateType: 3,
          id,
          mallId,
          shopId,
          config: {
            shopReceiptImgUrl: item.shopReceiptImgUrl,
          },
        })

        if (res.m === 1 && res.d && res.d.bizCode === 1) {
          await this.getConfigData()
        }
      } catch (e) {}
    },
    handleDeleteTicket(item) {
      this.$refs.cModal.showModal({
        title: "提示",
        content: "是否确认删除？",
        confirmText: "确定",
        cancelText: "取消",
        success: async res => {
          if (res.confirm) {
            // 删除
            this.updateMultipleConfig(item)
          }
        },
      })
    },
    getAiPayAmountTypeName(value) {
      return this.aiPayAmountTypeEnumList.find(item => item.value === value)?.label || ""
    },
    getWhiteBillTypeNames(list) {
      const result = list.map(item => {
        const targetItem = this.billType.find(item2 => item2.id === item)
        return targetItem?.name || ""
      })
      return result.join("、")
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

.workbench-tabs {
  display: flex;
  .workbench-tabs-item {
    flex: 1;
    display: flex;
    justify-content: center;
    position: relative;
    font-size: 16px;
    color: #333;
    margin-top: 16px;
    margin-bottom: 15px;
    &-count {
      position: absolute;
      top: 50%;
      transform: translateY(-50%);
      left: calc(50% + 35px);
      border: 1px solid #f56c6c;
      border-radius: 7px 7px 7px 0;
      min-width: 44px;
      height: 14px;
      font-size: 10px;
      color: #f56c6c;
      display: flex;
      align-items: center;
      justify-content: center;
    }
    &.active {
      font-weight: 500;
      &::after {
        content: "";
        position: absolute;
        bottom: -4px;
        left: 50%;
        transform: translateX(-50%);
        width: 28px;
        height: 3px;
        border-radius: 3px;
        background: $theme-color;
      }
    }
  }
}

.config-steps-shopinfo {
  display: flex;
  align-items: center;
  padding: 12px 16px;
  background: #ffffff;
  box-shadow: 0px 0px 10px 0px rgba(0, 0, 0, 0.08);
  border-radius: 8px;
  margin: 0 16px;
  & + .config-steps-item {
    margin-top: 10px;
  }
  .logo {
    width: 52px;
    height: 52px;
    border-radius: 4px;
    margin-right: 8.5px;
  }
  .content {
    flex: 1;
    min-width: 0;
    margin-right: 16px;
    .name {
      font-size: 16px;
      color: #333333;
      font-weight: 500;
      word-break: break-all;
    }
    .floor {
      font-size: 12px;
      color: #999999;
      margin-top: 5px;
      font-weight: 500;
      word-break: break-all;
    }
  }
  .status {
    font-size: 14px;
    font-weight: 500;
    &--success {
      color: #67c23a;
    }
    &--error {
      color: #f56c6c;
    }
  }
}

.ticket-config {
  margin-top: 16px;
  &-header {
    display: flex;
    align-items: center;
    justify-content: space-between;
    margin-bottom: 12px;
    &__title {
      font-size: 16px;
      color: #333;
      font-weight: 500;
    }
    &__create-btn {
      width: 72px;
      height: 28px;
      border: 1px solid rgba(51, 51, 51, 0.2);
      border-radius: 14px;
      font-size: 12px;
      color: #333;
      display: flex;
      align-items: center;
      justify-content: center;
      background: #fff;
    }
  }
  &-body {
    .ticket-config-list {
      display: flex;
      flex-direction: column;
      gap: 10px;
      .ticket-config-item {
        background: #fff;
        box-shadow: 0 2px 32px 0 rgba(0, 0, 0, 0.08);
        border-radius: 12px;
        padding: 0 12px;
        &--warn {
          background: #ffe4e4;
        }
        &-header {
          display: flex;
          align-items: center;
          justify-content: space-between;
          padding: 15px 0 10px;
          &__title {
            display: flex;
            align-items: center;
            gap: 5px;
            font-size: 16px;
            color: #333;
            .iconfont {
              font-size: 20px;
              &.icon-correct {
                color: #67c23a;
              }
              &.icon-warning {
                color: #f56c6c;
              }
            }
          }
          &__status {
            font-size: 14px;
            &--success {
              color: #333;
            }
            &--fail {
              color: #095cff;
            }
          }
        }
        &-body {
          .ticket-config-sublist {
            display: flex;
            flex-direction: column;
            gap: 8px;
            .ticket-config-subitem {
              background: #f7f7f7;
              border-radius: 6px;
              padding: 0 12px;

              .error-body {
                padding: 12px 0;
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
              }
              .cell-desc {
                margin-top: 8px;
                font-size: 12px;
                color: #e6a23c;
                text-align: right;
                font-weight: 500;
                word-break: break-all;
              }

              &-header {
                display: flex;
                align-items: center;
                justify-content: space-between;
                height: 48px;
                border-bottom: 1px solid #e6e6e6;
                &__title {
                  font-size: 15px;
                  color: #333;
                }
                &__link {
                  display: flex;
                  align-items: center;
                  font-size: 14px;
                  color: $theme-color;
                  .arrow-r {
                    @include arrow("right", $theme-color, 8px, 8px);
                  }
                }
              }
              &-body {
                padding: 12px 0 18px;
                .ticket-config-subitem-errortip {
                  font-size: 12px;
                  color: #f56c6c;
                  line-height: 1.4;
                  margin-top: 12px;
                }
                .ticket-config-subitem-cell-list {
                  display: flex;
                  flex-direction: column;
                  gap: 16px;
                  .ticket-config-subitem-cell {
                    display: flex;
                    justify-content: space-between;
                    &__label {
                      font-size: 14px;
                      color: #606267;
                    }
                    &__value {
                      font-size: 14px;
                      margin-left: 10px;
                      word-break: break-all;
                      color: #333;
                      text-align: right;
                      &--success {
                        color: #67c23a;
                      }
                      &--fail {
                        color: #f56c6c;
                      }
                    }
                  }
                }
              }
            }
          }
        }
        &-footer {
          display: flex;
          justify-content: flex-end;
          padding: 10px 0;
          gap: 10px;
          .config-normal-btn {
            display: flex;
            align-items: center;
            justify-content: center;
            width: 72px;
            height: 28px;
            background: #ffffff;
            border: 1px solid rgba(51, 51, 51, 0.2);
            border-radius: 14px;
          }
        }
      }
    }
  }
}

.value-error {
  font-weight: 500;
  color: #f56c6c !important;
  white-space: nowrap;
}

.value-success {
  font-weight: 500;
  color: #67c23a !important;
  white-space: nowrap;
}

.cell-group {
  padding: 0 16px 80px;
  .cell-item--2 {
    padding: 15px 12px;
    background: #ffffff;
    box-shadow: 0 2px 32px 0 rgba(0, 0, 0, 0.08);
    border-radius: 12px;
    & + .cell-item {
      margin-top: 10px;
    }
    & + .cell-item--2 {
      margin-top: 10px;
    }
    .title {
      font-size: 16px;
      color: #333;
      font-weight: 500;
    }
    .btn-radio-group {
      display: flex;
      gap: 8px;
      margin-top: 10px;
      .radio-item {
        display: flex;
        align-items: center;
        justify-content: center;
        font-size: 14px;
        border-radius: 6px;
        flex: 1;
        height: 37px;
        background: #f7f7f7;
        &.active {
          color: $theme-color;
          border: 1px solid $theme-color;
          background: #fff;
        }
      }
    }
    .select-global-tip {
      font-size: 12px;
      line-height: 1.4;
      .iconfont {
        font-size: 12px;
      }
      color: #606267;
      margin-top: 12px;
      word-break: break-all;
    }
    .switch-box {
      margin-top: 15px;
      display: flex;
      align-items: center;
      .switch-label {
        font-size: 14px;
        color: #606267;
        white-space: nowrap;
        margin-right: 10px;
      }
      .switch-value {
        margin-left: auto;
      }
      .normal-text {
        font-size: 14px;
        color: #333;
        text-align: right;
      }
    }
    .switch-box-2 {
      display: flex;
      align-items: center;
      .switch-label {
        font-size: 14px;
        color: #606267;
      }
      .switch-value {
        margin-left: auto;
      }
      .setting-btn {
        display: flex;
        align-items: center;
        justify-content: center;
        font-size: 14px;
        color: #606267;
        .arrow-r {
          @include arrow("right", #333, 8px, 8px);
        }
      }
    }
    .config-box {
      margin-top: 10px;
      background: #f7f7f7;
      border-radius: 6px;
      padding: 19px 12px;
      .config-box-hd {
        display: flex;
        .config-box-hd__name {
          font-size: 14px;
          color: #606267;
        }
        .config-box-hd__value {
          flex: 1;
          min-width: 0;
          display: flex;
          align-items: center;
          justify-content: flex-end;
          text-align: right;
          margin-left: 10px;
          .arrow-r {
            @include arrow("right", #333, 8px, 8px);
            min-width: 8px;
            margin-left: 2px;
            margin-right: 2px;
          }
          .normal-text {
            font-size: 14px;
            color: #333;
          }
          .setting-btn {
            display: flex;
            align-items: center;
            justify-content: center;
            font-size: 14px;
            color: $theme-color;
            font-weight: 500;
            .arrow-r {
              @include arrow("right", $theme-color, 8px, 8px);
            }
          }
        }
        & + .config-box-ul {
          margin-top: 15px;
          padding: 12px 0;
          border-top: 1px solid #e6e6e6;
        }
      }
      .config-box-ul {
        .config-box-li {
          display: flex;
          justify-content: space-between;
          font-size: 14px;
          &__label {
            color: #606267;
          }
          &__value {
            color: #333;
          }
          & + .config-box-li {
            margin-top: 16px;
          }
        }
      }
    }
  }
}
</style>
