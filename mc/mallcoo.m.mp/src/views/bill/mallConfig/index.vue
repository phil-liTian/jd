<template>
  <div>
    <!-- 查看小票按钮 -->
    <div v-if="shopReceiptImgUrl" class="preview-tickets" @click="handlePreviewImg">
      <span class="iconfont icon-tickets"></span>
      查看小票
    </div>

    <div class="config-steps">
      <!-- 当前商户 -->
      <div class="config-steps-shopinfo" v-if="configData.shopConfigDetail">
        <img class="logo" :src="configData.shopConfigDetail.shopLogo" />
        <div class="content">
          <div class="name">{{ configData.shopConfigDetail.shopName }}</div>
          <div class="floor">{{ configData.shopConfigDetail.shopAddress }}</div>
        </div>
        <div class="status">票据商户</div>
      </div>

      <!-- 选择正确商户进行标注的第二步 -->
      <div
        class="config-steps-item"
        :class="{
          'config-steps-item--active': activeStep(1),
        }"
        v-if="config.step1 === 1"
      >
        <div class="steps-header">
          <div class="title">第一步</div>
          <div v-if="videoConfig[0].isWatchVideo" class="video-btn" @click="handleOpenVideo(0)">
            <span class="iconfont icon-video"></span>
            步骤介绍
          </div>
        </div>

        <div v-if="videoConfig[0].isWatchVideo" class="steps-content">
          <div class="tip">是否包含<span class="line-through--color">商场</span>唯一特征？</div>
          <div class="mark">
            <div class="type">票面文字识别的商场特征</div>
            <div class="name info-text--color">{{ letterList2Str }}</div>
          </div>
          <div class="ul ul-bg">
            <div class="li has-dot">
              以上识别内容中是否含有商场特征的文本，如:“商场名称”、“商场地址”等
            </div>
            <div class="li has-dot">请勿因为识别出个别错别字而选择无商场特征</div>
          </div>
          <div class="ul ul-ex">
            <div class="li">
              例：“优衣库”小票，AI识别商户名为“优衣厍北外滩店”，此应选“有商场特征”
            </div>
          </div>
          <div class="ul ul-bg">
            <div class="li has-dot">
              若票据上商场特征字体比较小，或不够清晰，或在不够显著的位置，为保证更好的识别效果，请选择“没有商场特征”
            </div>
          </div>
          <div class="step-btns">
            <div class="step-btn" :class="{ 'step-btn--active': config.step2 === 1 }" @click="handleConfirmStep(1, 1)">
              没有商场特征
            </div>
            <div class="step-btn" :class="{ 'step-btn--active': config.step2 === 0 }" @click="handleConfirmStep(1, 0)">
              有商场特征
            </div>
          </div>
        </div>

        <div v-else class="steps-content">
          <div class="tip">是否包含<span class="line-through--color">商场</span>唯一特征？</div>
          <div class="mark">
            <div class="type">{{ 票面文字识别的商场特征 }}</div>
            <div class="name info-text--color">{{ letterList2Str }}</div>
          </div>

          <div class="steps-video">
            <div v-if="!videoConfig[0].isOpenVideo" class="steps-video-mask" @click="handlePlayVideo(0)">
              <span class="iconfont icon-video"></span>
            </div>
            <video
              style="width: 100%; height: 100%"
              v-if="videoConfig[0].isOpenVideo"
              :src="videoConfig[0].videoUrl"
              autoplay="true"
              muted="true"
              show-mute-btn="true"
              x5-playsinline="true"
              playsinline="true"
              webkit-playsinline="true"
              preload="true"
              x5-video-player-type="h5-page"
              controls
              @ended="handleVideoEnd(0)"
            ></video>
          </div>
          <div class="ul ul-normal">
            <div class="li">本账号首次配置需先看完“步骤介绍”</div>
          </div>
        </div>
      </div>

      <!-- 选择没有商户特征的第二步 -->
      <div id="configStep2_0" class="config-steps-item" :class="{ 'config-steps-item--active': activeStep(2) }" v-if="config.step2 === 0">
        <div class="steps-header">
          <div class="title">第二步</div>
          <div v-if="videoConfig[1].isWatchVideo" class="video-btn" @click="handleOpenVideo(1)">
            <span class="iconfont icon-video"></span>
            步骤介绍
          </div>
        </div>

        <template v-if="videoConfig[1].isWatchVideo">
          <div class="steps-content">
            <div class="tip">请在票据识别全文本中点选<span class="line-through--color">商场</span>特征文本</div>
            <div class="ul ul-bg">
              <div class="li has-dot">
                点选能代表商场特征的文本，如:“商场名称”“商场地址”
              </div>
              <div class="li has-dot">
                不要受错别字干扰正常选择，错别字将在下一步纠正
              </div>
              <div class="li has-dot">
                点选的特征文本，要具有唯一性，不能与其他商场重复
              </div>
              <div class="li has-dot">“手机号/电话”不认为是商场的唯一特征</div>
              <div class="li has-dot">请尽量点选全商场特征，如商场地址+商场名称</div>
            </div>
            <div class="ul ul-ex">
              <div class="li">
                例：当是“西贝莜面村”在来福士商场的小票，下方识别内容点选“莱福士店”即可，即使识别稍有错误
              </div>
            </div>
            <div class="ul ul-line">
              <div class="li">
                <span class="info-text--color">西贝莜面村</span>来福士店 交易日:2023-05-28 单号:TBCA082305280002 收银员:吴紫饴 类别:正常销售 产品 数量 金额
                A68RS-001 1 315.00 00 XL A665N-CM9 1 351.00 00 XL ZD010XS 2 0.00 00 MIC …
              </div>
            </div>
            <div class="letter-mark">
              <div class="letter-list">
                <template v-for="(item, index) in letterList2">
                  <div
                    v-if="item && item != ' '"
                    :key="index"
                    @click="handleClickLetter(index, 2)"
                    class="letter-item"
                    :class="{ 'letter-item--active': isActiveLetter(index) }"
                  >
                    {{ item }}
                  </div>
                  <div :key="index" v-else class="letter-item-line"></div>
                </template>
              </div>
              <div v-if="isShowLetterHand2" class="letter-ani-icon"></div>
            </div>
            <div class="step-btns">
              <!-- 此时点击直接报错误提示 -->
              <div
                v-if="!currentMallCheck"
                class="step-btn step-btn--normal"
                :class="{ 'step-btn--active': config.checkLetterType === 0 }"
                @click="handleCancelLetter"
              >
                不含有商场特征
              </div>
              <div
                class="step-btn"
                :class="{
                  'step-btn--default': !letterMark.length,
                  'step-btn--active': config.checkLetterType === 1,
                }"
                @click="handleConfirmLetter(2)"
              >
                确定
              </div>
            </div>
          </div>
          <div id="configStepLetter" class="steps-content" v-if="config.checkLetterType === 1">
            <div class="step-line"></div>
            <div class="tip">更正您所标注<span class="line-through--color">商场</span>特征中的错别字</div>
            <div class="ul ul-bg">
              <div class="li has-dot">
                请勿增加未存在于真实票面的文本内容，如商户特征有个别字遗漏，可补充至与票面内容一致
              </div>
            </div>
            <div class="ul ul-ex">
              <div class="li">
                例：标注出的特征为“来福”，票面真实商场名为“来福士”，则应改为“来福士”
              </div>
            </div>
            <input class="letter-input" v-model.trim="letterStr" @input="handleLetterStrInput" />
            <div class="step-btns">
              <div
                class="step-btn"
                :class="{
                  'step-btn--default': !letterStr.length,
                  'step-btn--active': config.step3 !== -1,
                }"
                @click="handleConfirmStep(2)"
              >
                确定
              </div>
            </div>
          </div>
        </template>

        <div v-else class="steps-content">
          <div class="steps-video">
            <div v-if="!videoConfig[1].isOpenVideo" class="steps-video-mask" @click="handlePlayVideo(1)">
              <span class="iconfont icon-video"></span>
            </div>
            <video
              style="width: 100%; height: 100%"
              v-if="videoConfig[1].isOpenVideo"
              :src="videoConfig[1].videoUrl"
              autoplay="true"
              muted="true"
              show-mute-btn="true"
              x5-playsinline="true"
              playsinline="true"
              webkit-playsinline="true"
              preload="true"
              x5-video-player-type="h5-page"
              controls
              @ended="handleVideoEnd(1)"
            ></video>
          </div>
          <div class="ul ul-normal">
            <div class="li">本账号首次配置需先看完“步骤介绍”</div>
          </div>
        </div>
      </div>

      <!-- 点击进行标注或者有特征商户的第二步 -->
      <div id="configStep2_1" class="config-steps-item" :class="{ 'config-steps-item--active': activeStep(2) }" v-if="config.step2 === 1">
        <div class="steps-header">
          <div class="title">第二步</div>
          <div v-if="videoConfig[1].isWatchVideo" class="video-btn" @click="handleOpenVideo(1)">
            <span class="iconfont icon-video"></span>
            步骤介绍
          </div>
        </div>

        <template v-if="videoConfig[1].isWatchVideo">
          <div class="steps-content">
            <div class="tip">请选中该<span class="line-through--color">商场</span>名或<span class="line-through--color">商场</span>特征</div>
            <div class="ul ul-bg">
              <div class="li has-dot">
                不要受<span class="warn-text--color">错别字</span>干扰正常选择，<span class="warn-text--color">错别字</span>将在下一步纠正
              </div>
              <div class="li has-dot">
                只需点选代表商场特征的文本，不要带有如商户名称等信息
              </div>
            </div>
            <div class="ul ul-ex">
              <div class="li">
                例：AI识别为“优衣库北外滩来福士店”选中“北外滩来福士店”即可
              </div>
            </div>
            <div class="letter-mark">
              <div class="letter-list">
                <template v-for="(item, index) in letterList1">
                  <div
                    v-if="item && item != ' '"
                    :key="index"
                    @click="handleClickLetter(index, 1)"
                    class="letter-item"
                    :class="{ 'letter-item--active': isActiveLetter(index) }"
                  >
                    {{ item }}
                  </div>
                  <div :key="index" v-else class="letter-item-line"></div>
                </template>
              </div>
              <div v-if="isShowLetterHand1" class="letter-ani-icon"></div>
            </div>
            <div class="step-btns">
              <div
                v-if="currentMallCheck"
                class="step-btn step-btn--normal"
                :class="{ 'step-btn--active': config.checkLetterType === 0 }"
                @click="handleCancelLetter"
              >
                不含有商场特征
              </div>
              <div
                class="step-btn"
                :class="{
                  'step-btn--default': !letterMark.length,
                  'step-btn--active': config.checkLetterType === 1,
                }"
                @click="handleConfirmLetter(1)"
              >
                确定
              </div>
            </div>
          </div>
          <div id="configStepLetter" class="steps-content" v-if="config.checkLetterType === 1">
            <div class="step-line"></div>
            <div class="tip">更正您所标注<span class="line-through--color">商场</span>特征中的错别字</div>
            <div class="ul ul-bg">
              <div class="li has-dot">
                请勿增加未存在于真实票面的文本内容，如商户特征有个别字遗漏，可补充至与票面内容一致
              </div>
            </div>
            <div class="ul ul-ex">
              <div class="li">
                例：标注出的特征为“来福”，票面真实商场名为“来福士”，则应改为“来福士”
              </div>
            </div>
            <input class="letter-input" v-model.trim="letterStr" @input="handleLetterStrInput" />
            <div class="step-btns">
              <div
                class="step-btn"
                :class="{
                  'step-btn--default': !letterStr.length,
                  'step-btn--active': config.step3 !== -1,
                }"
                @click="handleConfirmStep(2)"
              >
                确定
              </div>
            </div>
          </div>
        </template>

        <div v-else class="steps-content">
          <div class="steps-video">
            <div v-if="!videoConfig[1].isOpenVideo" class="steps-video-mask" @click="handlePlayVideo(1)">
              <span class="iconfont icon-video"></span>
            </div>
            <video
              style="width: 100%; height: 100%"
              v-if="videoConfig[1].isOpenVideo"
              :src="videoConfig[1].videoUrl"
              autoplay="true"
              muted="true"
              show-mute-btn="true"
              x5-playsinline="true"
              playsinline="true"
              webkit-playsinline="true"
              preload="true"
              x5-video-player-type="h5-page"
              controls
              @ended="handleVideoEnd(1)"
            ></video>
          </div>
          <div class="ul ul-normal">
            <div class="li">本账号首次配置需先看完“步骤介绍”</div>
          </div>
        </div>
      </div>

      <div id="configStep3" v-if="config.step3 === 0 || config.step3 === 1" class="config-steps-item" :class="{ 'config-steps-item--active': activeStep(3) }">
        <!-- 匹配失败 -->
        <div v-if="config.step3 === 0" class="steps-content">
          <div class="tip">基于当前配置检查</div>
          <div class="shop-info">
            <img class="logo" :src="resultData.shopLogo" />
            <div class="content">
              <div class="name">{{ resultData.shopName }}</div>
              <div class="floor">{{ resultData.shopAddress }}</div>
            </div>
            <div class="status warn-text--color">
              <span class="iconfont icon-clear"></span>
              <div>非本商场商户</div>
            </div>
          </div>
          <div class="compare-data">
            <div class="identify-data">
              <template v-if="resultData.mallReceiptMode === 1">
                <div class="title">此票据AI识别的商场特征文本</div>
                <div class="value info-text--color">
                  {{ letterList1Str }}
                </div>
              </template>
              <template v-if="resultData.mallReceiptMode === 2">
                <div class="title">此票据票面文字识别的商场特征文本</div>
                <div class="value info-text--color">
                  {{ letterList2Str }}
                </div>
              </template>
            </div>
            <div class="ul ul-normal">
              <div class="li">
                提示说明：当前商场标注的特征文本不具代表性或标注错误，可选择重新标注商场特征文本。
              </div>
            </div>
            <div class="chang-btn" @click="handleReEdit">
              修改当前商场特征标注
            </div>
          </div>
        </div>
        <!-- 匹配成功 -->
        <div v-if="config.step3 === 1" class="steps-content">
          <div class="tip">基于当前配置检查</div>
          <div class="shop-info">
            <img class="logo" :src="resultData.shopLogo" />
            <div class="content">
              <div class="name">{{ resultData.shopName }}</div>
              <div class="floor">{{ resultData.shopAddress }}</div>
            </div>
            <div class="status success-text--color">
              <span class="iconfont icon-correct"></span>
              <div>本商场商户</div>
            </div>
          </div>
          <div class="step-btns">
            <div class="step-btn" @click="handleApply">应用当前配置</div>
          </div>
        </div>
      </div>
    </div>

    <!-- 全屏视频播放 -->
    <div @touchmove.stop.prevent class="full-page-video" v-if="videoPlay">
      <div class="full-page-video-mask" @click.stop="videoPlay = false"></div>
      <video
        :src="videoUrl"
        autoplay="true"
        muted="true"
        show-mute-btn="true"
        x5-playsinline="true"
        playsinline="true"
        webkit-playsinline="true"
        preload="true"
        x5-video-player-type="h5-page"
        controls
      ></video>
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
        当前票据所识别内容无商场特征文本，请联系客户经理处理或关闭此项配置
      </div>
    </custom-modal>

    <!-- 预览图 -->
    <custom-preview ref="previewRef"></custom-preview>
  </div>
</template>
<script>
import { updateShopConfig, getByShopId, getMallCheckResult, getReceiptIdentifyContent } from "@/api/bill"
import CustomModal from "../components/custom-modal"
import CustomPreview from "../components/custom-preview"

export default {
  components: {
    "custom-modal": CustomModal,
    "custom-preview": CustomPreview,
  },
  data() {
    return {
      letterStr: "",
      letterList1Str: "",
      letterList1: [],
      letterList2Str: "",
      letterList2: [],
      isShowLetterHand1: true,
      isShowLetterHand2: true,
      letterMark: [],
      shopReceiptImgUrl: "",
      rotateAngle: 0,
      manualRotateAngle: 0,
      config: {
        checkLetterType: -1, // 默认-1  0或者-1隐藏输入框  1显示输入框
        step1: -1, //1正确商户
        step2: -1, // 0无特征 1有特征
        step3: -1, // 0匹配失败 1匹配成功
      },
      queryData: {},
      resultData: {},
      isSubmit: false,
      configData: {},
      videoPlay: false,
      videoUrl: "",
      videoConfig: [
        {
          isOpenVideo: false,
          isWatchVideo: true,
          videoUrl: "",
        },
        {
          isOpenVideo: false,
          isWatchVideo: true,
          videoUrl: "",
        },
      ],
      scrollTop: 0,
      currentMallCheck: false,
    }
  },
  async created() {
    const { id, mallId, shopId, receiptImgUrl } = this.$route.query

    // 页面查询数据
    this.queryData = {
      id,
      mallId,
      shopId,
      receiptImgUrl: decodeURIComponent(receiptImgUrl),
    }

    this.$toast.loading({
      message: "配置查询中",
      forbidClick: true,
    })

    Promise.all([this.getIdentifyContent(1), this.getIdentifyContent(2), this.getConfigData()])
      .then(async res => {
        // 商户名或特征
        // AI识别
        this.letterList1Str = res[0]
        this.letterList1 = this.letterList1Str.split("")

        // 票面文字
        this.letterList2Str = res[1]
        this.letterList2 = this.letterList2Str.split("")

        this.dealWithData(res[2])
        this.$toast.clear()
      })
      .catch(() => {
        this.$toast.clear()
      })
  },
  mounted() {
    this.$nextTick(() => {
      window.addEventListener("scroll", this.handlePageScroll)
    })
  },
  beforeDestroy() {
    window.removeEventListener("scroll", this.handlePageScroll)
  },
  methods: {
    handlePageScroll() {
      this.scrollTop = window.pageYOffset || document.documentElement.scrollTop || document.body.scrollTop
    },
    handelScrollStep(nextStep) {
      this.$nextTick(async () => {
        const res = await this.$common.querySelector(`#configStep${nextStep}`)
        if (res.top > window.innerHeight) {
          window.scrollTo({
            top: window.innerHeight + this.scrollTop,
            behavior: "smooth",
          })
        } else {
          window.scrollTo({
            top: res.top + this.scrollTop,
            behavior: "smooth",
          })
        }
      })
    },
    handlePlayVideo(type) {
      this.videoConfig[type].isOpenVideo = !this.videoConfig[type].isOpenVideo
    },
    handleVideoEnd(type) {
      this.videoConfig[type].isWatchVideo = !this.videoConfig[type].isWatchVideo
    },
    handleOpenVideo(type) {
      this.videoPlay = true
      this.$nextTick(() => {
        setTimeout(() => {
          this.$nextTick(() => {
            this.videoUrl = this.videoConfig[type].videoUrl
          })
        }, 500)
      })
    },
    activeStep(step) {
      if (step === 1) {
        return this.config.step2 === -1 && this.config.step3 === -1
      } else if (step === 2) {
        return this.config.step3 === -1
      } else if (step === 3) {
        return this.config.step3 !== -1
      }
    },
    isActiveLetter(index) {
      return this.letterMark.map(item => item.index).includes(index)
    },
    handleClickLetter(index, type) {
      const tIndex = this.letterMark.findIndex(item => item.index === index)
      if (tIndex !== -1) {
        this.letterMark.splice(tIndex, 1)
      } else {
        const arr = JSON.parse(
          JSON.stringify([
            ...this.letterMark,
            {
              name: type === 1 ? this.letterList1[index] : this.letterList2[index],
              index: index,
            },
          ]),
        )
        arr.sort((a, b) => a.index - b.index)
        this.letterMark = arr
      }
      // 隐藏手图标
      if (type === 1) {
        this.isShowLetterHand1 = false
      } else {
        this.isShowLetterHand2 = false
      }

      // 重置数据
      this.config.checkLetterType = -1
      this.config.step3 = -1
      this.letterStr = ""
    },
    handleLetterStrInput() {
      this.config.step3 = -1
    },
    getLetterMark(data) {
      const letterArr = this.letterStr.split("").filter(item => item !== " ") // 标记mark的时候去处空格
      let letterMark = []
      let findIndex = 0
      for (let j = 0; j < letterArr.length; j++) {
        for (let i = findIndex; i < data.length; i++) {
          if (letterMark.length === letterArr.length) break
          if (data[i] === letterArr[j] && !letterMark.find(item => item.itemIndex === j)) {
            letterMark.push({
              name: data[i],
              index: i,
              itemIndex: j,
            })
            findIndex = i + 1
            continue
          }
        }
      }
      return letterMark
    },
    handleCancelLetter() {
      this.resetConfig()
      this.config.checkLetterType = 0
      // 返回关闭商场配置
      this.$refs.cModal.showModal({
        title: "提示",
        confirmText: "确认关闭",
        cancelText: "取消",
        success: res => {
          if (res.confirm) {
            this.$common.setLocalData("billAutoCloseCurrentMallCheck", "true")
            this.$common.goBack()
          }
        },
      })
    },
    insertConsecutiveSpaces(arrayA, arrayB) {
      let concatArray = []
      for (let i = 0; i < arrayA.length; i++) {
        if (i !== arrayA.length - 1) {
          let startIndex = arrayA[i].index
          let endIndex = arrayA[i + 1].index
          let arr = []
          for (let j = startIndex + 1; j < endIndex; j++) {
            arr.push({
              name: arrayB[j],
              index: j,
            })
          }
          // 索引间如果出现连续的空格,则插入空格
          if (arr.length && arr.map(item => item.name).every(item => item === " ")) {
            concatArray = [...concatArray, arrayA[i], ...arr]
          } else {
            concatArray = [...concatArray, arrayA[i]]
          }
        } else {
          concatArray = [...concatArray, arrayA[i]]
        }
      }
      return concatArray
    },
    handleConfirmLetter(type) {
      if (!this.letterMark.length) {
        this.handelScrollStep("Letter")
        return
      } else {
        let targetData = []
        let letterMark = JSON.parse(JSON.stringify(this.letterMark))
        if (type === 1) {
          targetData = this.insertConsecutiveSpaces(letterMark, this.letterList1)
        } else if (type === 2) {
          targetData = this.insertConsecutiveSpaces(letterMark, this.letterList2)
        }
        const str = targetData.map(item => item.name).join("")
        if (this.letterStr && str !== this.letterStr) {
          this.config.step3 = -1
        }
        this.letterStr = str
        this.config.checkLetterType = 1
        this.handelScrollStep("Letter")
      }
    },
    resetConfig() {
      // 重置数据
      this.config.checkLetterType = -1
      this.config.step3 = -1
      this.letterStr = ""
      this.letterMark = []
    },
    handleConfirmStep(step, value) {
      if (step === 1) {
        if (this.config.step2 != value) {
          this.resetConfig()
          if (value === 0) {
            this.isShowLetterHand2 = true
          } else if (value === 1) {
            this.isShowLetterHand1 = true
          }
        }
        this.config.step2 = value
        this.handelScrollStep(`2_${value}`)
      } else if (step === 2) {
        if (!this.letterStr) return
        this.config.step3 = -1
        this.getCheckResult(
          {
            mallFeature: this.letterStr,
            mallReceiptMode: this.config.step2 === 1 ? 1 : 2,
          },
          true,
          () => {
            this.handelScrollStep("3")
          },
        )
      }
    },
    handleReEdit() {
      window.scrollTo({
        top: 0,
        behavior: "smooth",
      })
    },
    async handleApply() {
      if (this.isSubmit) return
      this.isSubmit = true
      try {
        await this.updateConfig({
          mallFeature: this.letterStr,
          mallReceiptMode: this.config.step2 === 1 ? 1 : 2,
          updateType: 5,
        })
        this.$common.goBack()
      } catch (e) {}
      this.isSubmit = false
    },
    dealWithData(result) {
      result.shopConfigDetail.shopLogo = this.$common.getShopLogoImage(result.shopConfigDetail.shopLogo, 100, 100, 1, 100)

      if (result.shopConfigDetail.shopFloorList) {
        result.shopConfigDetail.shopAddress = result.shopConfigDetail.shopFloorList.map(item => `${item.floorName} ${item.doorNo}`).join(";")
      } else {
        result.shopConfigDetail.shopAddress = ""
      }

      this.shopReceiptImgUrl = result.shopConfigDetail.shopReceiptImgUrl

      this.rotateAngle = result.shopConfigDetail.rotateAngle

      this.manualRotateAngle = result.shopConfigDetail.manualRotateAngle

      // 视频未录制，先隐藏
      // if (result.haveSetConfig) {
      //   this.videoConfig.forEach(item => {
      //     item.isWatchVideo = true
      //   })
      // } else {
      //   this.videoConfig.forEach(item => {
      //     item.isWatchVideo = false
      //   })
      // }

      // 待配置状态下，重置识别模式和标识
      if (result.shopConfigDetail.billCheckStatus === 1) {
        result.shopConfigDetail.mallReceiptMode = 0
        result.shopConfigDetail.mallFeature = ""
      }

      this.configData = result

      // 如果状态为配置成功或配置异常，则恢复配置步骤
      if (result.shopConfigDetail.billCheckStatus === 2 || result.shopConfigDetail.billCheckStatus === 3) {
        this.currentMallCheck = result.currentMallCheck
        if (result.shopConfigDetail.mallFeature) {
          if (result.shopConfigDetail.mallReceiptMode === 1) {
            // AI小票（风眼）
            this.config.checkLetterType = 1
            this.config.step2 = 1
            this.isShowLetterHand1 = false
            this.isShowLetterHand2 = false
            this.letterStr = result.shopConfigDetail.mallFeature
            this.letterMark = this.getLetterMark(this.letterList1)
            this.getCheckResult(
              {
                mallFeature: this.letterStr,
                mallReceiptMode: result.shopConfigDetail.mallReceiptMode,
              },
              false,
            )
          } else if (result.shopConfigDetail.mallReceiptMode === 2) {
            // 票面文字（扫描仪）
            this.config.checkLetterType = 1
            this.config.step2 = 0
            this.isShowLetterHand1 = false
            this.isShowLetterHand2 = false
            this.letterStr = result.shopConfigDetail.mallFeature
            this.letterMark = this.getLetterMark(this.letterList2)
            this.getCheckResult(
              {
                mallFeature: this.letterStr,
                mallReceiptMode: result.shopConfigDetail.mallReceiptMode,
              },
              false,
            )
          }
        }
      }
      this.config.step1 = 1
    },
    getConfigData() {
      return new Promise(async (resolve, reject) => {
        try {
          const res = await getByShopId({
            mallId: this.queryData.mallId,
            shopId: this.queryData.shopId,
            needQueryIdentifyResult: false,
          })
          if (res.m === 1 && res.d && res.d.bizCode === 1) {
            resolve(res.d.data)
          } else {
            reject()
          }
        } catch (e) {
          reject()
        }
      })
    },
    getIdentifyContent(receiptMode) {
      return new Promise(async (resolve, reject) => {
        try {
          const res = await getReceiptIdentifyContent({
            mallId: this.queryData.mallId,
            shopId: this.queryData.shopId,
            receiptMode,
            receiptImgUrl: this.queryData.receiptImgUrl,
          })
          if (res.m === 1 && res.d && res.d.bizCode === 1) {
            const { identifyContent } = res.d.data
            if (identifyContent) {
              resolve(identifyContent)
            } else {
              resolve("")
            }
          } else {
            reject()
          }
        } catch (e) {
          reject()
        }
      })
    },
    async getCheckResult(query = {}, loading = true, cb) {
      if (loading) {
        this.$toast.loading({
          message: "结果查询中",
          forbidClick: true,
        })
      }
      try {
        const res = await getMallCheckResult({
          mallId: this.queryData.mallId,
          shopId: this.queryData.shopId,
          shopReceiptImgUrl: this.queryData.receiptImgUrl,
          ...query,
        })
        if (res.m === 1 && res.d && res.d.bizCode === 1) {
          let result = res.d.data
          if (result.shopFloorList) {
            result.shopAddress = result.shopFloorList.map(item => `${item.floorName} ${item.doorNo}`).join(";")
          } else {
            result.shopAddress = ""
          }
          result.identifiedShopLogo = this.$common.getShopLogoImage(result.identifiedShopLogo, 100, 100, 1, 100)
          result.shopLogo = this.$common.getShopLogoImage(result.shopLogo, 100, 100, 1, 100)

          this.resultData = result

          // 展示识别结果
          if (this.resultData.identifiedMallId) {
            this.config.step3 = 1
          } else {
            this.config.step3 = 0
          }

          cb && cb()
        }
      } catch (e) {}
      if (loading) {
        this.$toast.clear()
      }
    },
    updateConfig(query = {}) {
      return new Promise(async (resolve, reject) => {
        try {
          const res = await updateShopConfig({
            id: this.queryData.id,
            mallId: this.queryData.mallId,
            shopId: this.queryData.shopId,
            shopReceiptImgUrl: this.queryData.receiptImgUrl,
            ...query,
          })
          if (res.m === 1 && res.d && res.d.bizCode === 1) {
            resolve()
          } else {
            reject()
          }
        } catch (e) {
          reject()
        }
      })
    },
    handlePreviewImg() {
      this.$refs.previewRef.show({
        url: this.shopReceiptImgUrl,
        rotateAngle: this.rotateAngle,
        manualRotateAngle: this.manualRotateAngle,
      })
    },
  },
}
</script>

<style lang="scss" scoped>
body {
  background: #fff;
}

@keyframes fingerHandle {
  0% {
    transform: none;
  }
  70% {
    transform: scale3d(0.8, 0.8, 0.8);
  }
  100% {
    transform: none;
  }
}

// 字体颜色
.warn-text--color {
  color: #f56c6c;
}

.success-text--color {
  color: #67c23a;
}

.info-text--color {
  color: #e6a23c;
}

.line-through--color {
  position: relative;
  &::after {
    content: "";
    position: absolute;
    bottom: 1px;
    left: 0;
    width: 100%;
    height: 4px;
    border-radius: 10px;
    background: rgba(#f56c6c, 0.3);
  }
}

// 按钮类型
.step-btns {
  display: flex;
  margin-top: 13px;
  .step-btn {
    flex: 1;
    height: 40px;
    display: flex;
    align-items: center;
    justify-content: center;
    border-radius: 20px;
    font-size: 14px;
    font-weight: 500;
    position: relative;
    background: linear-gradient(90deg, #ec977d 0%, #f76666 100%);
    color: #fff;
    & + .step-btn {
      margin-left: 12px;
    }
    &--normal {
      background: #f3f3f3;
      color: #000;
    }
    &--default {
      background: #ddd;
      color: #fff;
    }
    &--active {
      opacity: 0.8;
      font-family: "iconfont";
      &::before {
        content: "\e605已选";
        position: absolute;
        right: 0;
        top: -7px;
        background: #67c23a;
        border-radius: 7px 7px 7px 0px;
        padding: 2px 4px;
        font-size: 10px;
        color: #fff;
        opacity: 1;
      }
    }
    // &--type1 {
    //   background: #f56c6c;
    //   color: #fff;
    // }
    // &--type2 {
    //   background: #67c23a;
    //   color: #fff;
    // }
    // &--type3 {
    //   background: #f3f3f3;
    //   color: #000;
    // }
    // &--type4 {
    //   background: linear-gradient(90deg, #ec977d 0%, #f76666 100%);
    //   color: #fff;
    // }
  }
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

.config-steps {
  padding: 16px 16px 80px;
}

.config-steps-shopinfo {
  display: flex;
  align-items: center;
  // margin-top: 14px;
  padding: 12px 16px;
  background: #ffffff;
  box-shadow: 0px 0px 10px 0px rgba(0, 0, 0, 0.08);
  border-radius: 8px;
  & + .config-steps-item {
    margin-top: 10px;
  }
  .logo {
    width: 52px;
    height: 52px;
    border-radius: 4px;
    margin-right: 9px;
  }
  .content {
    flex: 1;
    min-width: 0;
    margin-right: 8px;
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
    color: #999999;
    font-weight: 500;
  }
}

.config-steps-item {
  background: #ffffff;
  box-shadow: 0px 0px 10px 0px rgba(0, 0, 0, 0.08);
  border-radius: 8px;
  &.config-steps-item--active {
    box-shadow: 0px 0px 10px 0px rgba(255, 56, 56, 0.3);
  }
  & + .config-steps-item {
    margin-top: 10px;
  }

  .steps-header {
    padding: 10px 0;
    margin: 0 15px;
    display: flex;
    align-items: center;
    .title {
      font-size: 14px;
      color: #333;
      position: relative;
      padding-left: 10px;
      &::before {
        content: "";
        position: absolute;
        top: 50%;
        left: 0;
        transform: translateY(-50%);
        width: 3px;
        height: 12px;
        background: $bg_blue;
        border-radius: 2px;
      }
    }
    .video-btn {
      display: flex;
      align-items: center;
      margin-left: auto;
      padding: 3px 6px;
      font-size: 10px;
      color: #38adff;
      font-weight: 500;
      border-radius: 9px;
      background: rgba(56, 173, 255, 0.19);
      .iconfont {
        font-size: 10px;
        margin-right: 2px;
      }
    }
    & + .steps-content {
      border-top: 1px solid #f4f4f4;
    }
  }

  .steps-content {
    margin: 0 12px;
    padding-bottom: 18px;
    overflow: hidden;
  }

  .steps-video {
    position: relative;
    margin-top: 10px;
    height: 181px;
    .steps-video-mask {
      position: relative;
      display: flex;
      align-items: center;
      justify-content: center;
      width: 100%;
      height: 100%;
      &::after {
        content: "";
        position: absolute;
        top: 0;
        left: 0;
        width: 100%;
        height: 100%;
        opacity: 0.14;
        background: #38adff;
        border-radius: 6px;
      }
      .iconfont {
        position: relative;
        font-size: 49px;
        color: $theme-color;
      }
      video {
        width: 100%;
        height: 100%;
      }
    }
  }

  .shop-info {
    display: flex;
    align-items: center;
    margin-top: 14px;
    .logo {
      width: 50px;
      height: 50px;
      margin-right: 12px;
    }
    .content {
      flex: 1;
      min-width: 0;
      .name {
        font-size: 16px;
        color: #333333;
        font-weight: 500;
      }
      .floor {
        font-size: 12px;
        color: #999999;
        margin-top: 5px;
        font-weight: 500;
      }
    }
    .status {
      font-size: 12px;
      font-weight: 500;
      text-align: right;
    }
    .iconfont {
      font-size: 18px;
    }
  }

  .step-line {
    border-bottom: 1px solid #f4f4f4;
  }

  .tip {
    font-size: 16px;
    color: #000000;
    margin-top: 16px;
  }

  .mark {
    margin-top: 14px;
    padding: 11px 17px;
    background: #f7f7f7;
    border-radius: 6px;
    .type {
      font-size: 14px;
      color: #606267;
    }
    .name {
      font-size: 18px;
      margin-top: 6px;
    }
  }

  .letter-mark {
    position: relative;
    margin-top: 9px;
    background: #f3f3f3;
    border-radius: 6px;
    .letter-list {
      position: relative;
      text-align: center;
      max-height: 195px;
      overflow-y: auto;
      padding: 7px 5px 0;
      .letter-item {
        display: inline-flex;
        align-items: center;
        justify-content: center;
        vertical-align: top;
        width: 26px;
        height: 31px;
        font-size: 13px;
        color: #444444;
        margin-right: 8px;
        margin-bottom: 7px;
        background: #fff;
        border-radius: 5px;
        &.letter-item--active {
          background: linear-gradient(90deg, #ec977d 0%, #f76666 100%);
          color: #fff;
        }
      }
      .letter-item-line {
        display: inline-flex;
        margin-top: 5px;
        width: 2px;
        height: 22px;
        background: #aaa;
        border-radius: 5px;
        margin-right: 8px;
      }
    }
    .letter-ani-icon {
      position: absolute;
      right: 37%;
      bottom: -15px;
      width: 37px;
      height: 35px;
      background: url(https://i1.mallcoo.cn/sp_mall/79ned23a-5cc3-4b58-9d0a-ea4151d55429.png) center center / 100% auto no-repeat;
      animation: fingerHandle 1s ease infinite both;
      z-index: 2;
    }
  }

  .letter-input {
    width: 100%;
    margin-top: 10px;
    padding: 0 12px;
    background: #ffffff;
    border: 1px solid rgba(204, 204, 204, 1);
    border-radius: 6px;
    height: 35px;
    font-size: 13px;
    color: #333;
    font-weight: 500;
  }

  .ul {
    margin-top: 8px;
    font-size: 12px;
    color: #606267;
    .li {
      word-break: break-all;
      &.has-dot {
        position: relative;
        padding: 0 9px;
        line-height: 23px;
        &::before {
          content: "";
          width: 4px;
          height: 4px;
          background: #d8d8d8;
          border-radius: 50%;
          position: absolute;
          top: 4px;
          left: 0;
        }
      }
    }
    &.ul-line {
      border: 1px dashed #979797;
      border-radius: 6px;
      padding: 10px;
      margin: 8px 18px 0;
      .li {
        line-height: 20px;
      }
    }
    &.ul-bg {
      background: #f7f7f7;
      border-radius: 6px;
      padding: 14px 9px 9px;
      .li {
        line-height: 1.2;
        color: #606267;
        & + .li {
          margin-top: 7px;
        }
      }
    }
    &.ul-ex {
      padding: 0 18px;
      .li {
        color: #999;
        line-height: 1.4;
      }
    }
    &.ul-normal {
      .li {
        line-height: 20px;
      }
    }
  }

  .compare-data {
    .identify-data {
      margin-top: 10px;
      background: #f7f7f7;
      border-radius: 6px;
      padding: 12px 14px;
      .title {
        font-size: 28prx;
        font-weight: 500;
        color: #333333;
        text-align: center;
      }
      .value {
        margin-top: 9px;
        font-size: 14px;
        font-weight: 500;
        word-break: break-all;
      }
    }
    .chang-btn {
      margin-top: 13px;
      font-size: 14px;
      font-weight: 500;
      color: #38adff;
      text-align: center;
    }
  }
}

.full-page-video {
  position: fixed;
  left: 0;
  top: 0;
  width: 100%;
  height: 100%;
  z-index: 1000;
  display: flex;
  align-items: center;
  justify-content: center;
  .full-page-video-mask {
    position: absolute;
    top: 0;
    left: 0;
    width: 100%;
    height: 100%;
    background: #000;
  }
  video {
    position: relative;
    width: 100%;
  }
}
</style>
