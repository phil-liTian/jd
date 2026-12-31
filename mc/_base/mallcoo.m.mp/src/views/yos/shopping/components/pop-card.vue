<template>
  <div>
    <pop-modal title="修改定制信息" :isShow="isShow" @modalclick="handleModalClick">
      <div>
        <div class="card-tabs">
          <div class="card-tab-item" @click="handleClickTab(1)" :class="{ active: type === 1 }">酒标</div>
          <div class="card-tab-item" @click="handleClickTab(2)" :class="{ active: type === 2 }">文字</div>
        </div>

        <div class="card-content" v-show="type === 1">
          <div class="select-box">
            <div class="select-label">Logo</div>
            <div class="select-content">
              <div class="wineLabel-item" :class="{ opacity0_5: isOpenWineLabel, 'wineLabel-item--picker': wineLabel.Photo }" @click="handleToggleWineLabel">
                <span class="title">{{ wineLabel.Name }}</span>
                <div class="img-inner">
                  <div class="img-box" style="width: 38px;height: 40px;">
                    <img v-if="wineLabel.Photo" :src="$formatImg(wineLabel.Photo, 76, 80)" width="38" height="40" alt="" />
                  </div>
                </div>
                <span class="down-arrow" :class="{ in: isOpenWineLabel }"></span>
              </div>
              <div class="wineLabel-list" v-if="wineLabelList.length && isOpenWineLabel">
                <div
                  class="wineLabel-item"
                  :class="{ active: item.Selected }"
                  v-for="(item, index) in wineLabelList"
                  :key="item.ID"
                  @click="handleSelectWineLabel(index)"
                >
                  <span classs="title">{{ item.Name }}</span>
                  <div class="img-inner">
                    <img class="img" :src="$formatImg(item.Photo, 76, 80)" width="38" height="40" alt="" />
                  </div>
                  <span class="down-arrow"></span>
                </div>
              </div>
            </div>
          </div>
          <div class="select-box">
            <div class="select-label">背景</div>
            <div class="select-content">
              <div
                class="wineLabelBack-item"
                :class="{ opacity0_5: isOpenWineLabelBlack, 'wineLabelBack-item--picker': wineLabelBack.Photo }"
                @click="handleToggleWineLabelBlack"
              >
                <span class="title">{{ wineLabelBack.Name }}</span>
                <div class="img-inner">
                  <div class="img-box" style="width: 80px;height: 40px;">
                    <img v-if="wineLabelBack.Photo" :src="$formatImg(wineLabelBack.Photo, 160, 40)" width="80" height="40" alt="" />
                  </div>
                </div>
                <span class="down-arrow" :class="{ in: isOpenWineLabelBlack }"></span>
              </div>
              <div class="wineLabelBack-list" v-if="wineLabelBackList.length && isOpenWineLabelBlack">
                <div
                  class="wineLabelBack-item"
                  :class="{ active: item.Selected }"
                  v-for="(item, index) in wineLabelBackList"
                  :key="item.ID"
                  @click="handleSelectWineLabelBlack(index)"
                >
                  <span classs="title">{{ item.Name }}</span>
                  <div class="img-inner">
                    <img class="img" :src="$formatImg(item.Photo, 160, 40)" width="80" height="40" alt="" />
                  </div>
                  <span class="down-arrow"></span>
                </div>
              </div>
            </div>
          </div>
        </div>

        <div class="card-content card-content2" v-show="type === 2">
          <el-form label-position="top" label-width="80px" :model="cardData">
            <el-form-item label="私定人姓名">
              <div class="preview-input-item">
                <el-input style="margin-right: 5px;" class="box_flex" type="text" v-model="title" maxlength="20" clearable show-word-limit> </el-input>
                <div>
                  <el-button type="primary" size="small" @click="getH5Sreenshot(2)">生成</el-button>
                </div>
              </div>
              <div class="result-preview">
                <div class="img-inner">
                  <img v-if="titleImg" :src="titleImg" width="100%" />
                </div>
              </div>
            </el-form-item>
            <el-form-item label="寄语">
              <div class="preview-input-item">
                <el-input style="margin-right: 5px;" class="box_flex" type="textarea" :rows="4" v-model="content" maxlength="60" clearable show-word-limit>
                </el-input>
                <div>
                  <el-button type="primary" @click="getH5Sreenshot(3)">生成</el-button>
                </div>
              </div>
              <div class="result-preview">
                <div class="img-inner">
                  <img v-if="contentImg" :src="contentImg" width="144" />
                </div>
              </div>
            </el-form-item>
          </el-form>
        </div>
      </div>
    </pop-modal>
  </div>
</template>

<script>
import common from '@/utils/common_ad'
import { getCustomizeInfo, updateCustomizeInfo, getH5Sreenshot, getWineLabel } from '@/api/yos'
import PopModal from './pop-modal.vue'

export default {
  components: {
    PopModal,
  },
  props: {
    isShow: {
      type: Boolean,
      default: false,
    },
    wineData: {
      type: Object,
      default: () => {},
    },
  },
  watch: {
    wineData: {
      immediate: true,
      deep: true,
      handler(val) {
        if (Object.keys(val).length) {
          this.wineDataCopy = _.cloneDeep(val)
          this.getCustomizeInfo()
        }
      },
    },
  },
  data() {
    return {
      type: 1,
      isOpenWineLabel: false,
      isOpenWineLabelBlack: false,
      // 酒标
      wineLabel: {
        ID: 0,
        Name: '',
        Photo: '',
      },
      // 酒标背景
      wineLabelBack: {
        ID: 0,
        Name: '',
        Photo: '',
      },
      wineLabelList: [], // 酒标列表
      wineLabelBackList: [], // 酒标背景列表
      title: '',
      content: '',
      titleImg: '',
      contentImg: '',
      year: '',
      cardData: {
        MallID: '',
        COrderID: '', // 定制订单ID
        COrderDetailID: '', // 定制订单明细ID
        WineLabelID: '', // 酒标Id
        WineLabelBackID: '', // 酒标背景Id
        WineWishID: '', // 寄语配置Id
        WishTitle: '', // 定制文字标题
        WTFont: '', // 定制文字标题 字体
        WishContent: '', // 定制文字 寄语文案
        WCFont: '', // 定制文字寄语文案字体
        WCFontSize: '', // 定制文字寄语文案字体大小
        TitleImg: '', // 寄语主题 合成图
        ContentImg: '', // 寄语内容 合成图
      },
      // 寄语绘制映射值
      fontSizeArr: [
        {
          key: 0,
          val: 22,
        },
        {
          key: 33,
          val: 26,
        },
        {
          key: 66,
          val: 30,
        },
        {
          key: 99,
          val: 34,
        },
        {
          key: 100,
          val: 34,
        },
      ],
      wineDataCopy: {},
    }
  },
  methods: {
    handleClickTab(type) {
      this.type = type
    },
    handleModalClick(e) {
      if (e.type === 'cancel') {
        this.$emit('update:isShow', false)
      } else if (e.type === 'confirm') {
        this.updateCustomizeInfo()
      } else if (e.type === 'close') {
        this.$emit('update:isShow', false)
      }
    },
    $formatImg(url, w, h) {
      return common.formatImgUrl(url, w, h, 1, 100)
    },
    handleToggleWineLabel() {
      this.isOpenWineLabelBlack = false
      this.isOpenWineLabel = !this.isOpenWineLabel
    },
    handleToggleWineLabelBlack() {
      this.isOpenWineLabel = false
      this.isOpenWineLabelBlack = !this.isOpenWineLabelBlack
    },
    handleSelectWineLabel(index) {
      this.wineLabelList.forEach((item2, index2) => {
        if (index === index2) {
          item2.Selected = true
        } else {
          item2.Selected = false
        }
      })
      this.wineLabel = this.wineLabelList[index]
      this.cardData.WineLabelID = this.wineLabel.ID
      this.isOpenWineLabel = false
    },
    handleSelectWineLabelBlack(index) {
      this.wineLabelBackList.forEach((item2, index2) => {
        if (index === index2) {
          item2.Selected = true
        } else {
          item2.Selected = false
        }
      })
      this.wineLabelBack = this.wineLabelBackList[index]
      this.cardData.WineLabelBackID = this.wineLabelBack.ID
      this.isOpenWineLabelBlack = false
    },
    async getCustomizeInfo() {
      const { MallID, COrderID, COrderDetailID } = this.wineDataCopy
      const res = await getCustomizeInfo({
        MallID,
        COrderID,
        COrderDetailID,
      })
      if (res.Code === 1) {
        if (!common.isNullOrEmpty(res.Data)) {
          const { WineLabel, WineLabelBack, Wishes, TitleImg, ContentImg, Year } = res.Data

          this.cardData = {
            MallID,
            COrderID,
            COrderDetailID,
            WineLabelID: WineLabel.ID,
            WineLabelBackID: WineLabelBack.ID,
            WineWishID: Wishes.ID,
            WishTitle: Wishes.Title,
            WTFont: Wishes.TitleTypeface,
            WishContent: Wishes.Content,
            WCFont: Wishes.ContentTypeface,
            WCFontSize: Wishes.ContentSize,
            TitleImg,
            ContentImg,
          }

          this.title = Wishes.Title
          this.content = Wishes.Content
          this.titleImg = this.getNormalJPG(TitleImg, 460, 60)
          this.contentImg = this.getNormalJPG(ContentImg, 320, 512)
          this.year = Year

          this.getWineLabel()
        }
      }
    },
    async getWineLabel() {
      const { MallID, ActID } = this.wineDataCopy
      const res = await getWineLabel({
        CustomActivityId: ActID,
        MallID,
      })
      if (res.m === 1) {
        if (!common.isNullOrEmpty(res.d)) {
          this.wineLabelList = res.d.WineLabelList.map(item => {
            return {
              ID: item.ID,
              Name: item.Name,
              Photo: item.Photo,
              Selected: item.ID == this.cardData.WineLabelID,
            }
          })
          this.wineLabelBackList = res.d.WineLabelBackList.map(item => {
            return {
              ID: item.ID,
              Name: item.Name,
              Photo: item.Photo,
              Selected: item.ID == this.cardData.WineLabelBackID,
            }
          })

          const target = this.wineLabelList.find(item => item.ID == this.cardData.WineLabelID)
          if (target) {
            this.wineLabel = {
              ID: target.ID,
              Name: target.Name,
              Photo: target.Photo,
            }
          }

          const target2 = this.wineLabelBackList.find(item => item.ID == this.cardData.WineLabelBackID)
          if (target2) {
            this.wineLabelBack = {
              ID: target2.ID,
              Name: target2.Name,
              Photo: target2.Photo,
            }
          }
        }
      }
    },
    async updateCustomizeInfo() {
      if (this.title != this.cardData.WishTitle) {
        this.$message.error('私定人姓名图片未生成')
        return
      }
      if (this.content != this.cardData.WishContent) {
        this.$message.error('寄语图片未生成')
        return
      }
      let loading = this.$toast.loading({
        message: '修改中...',
        forbidClick: true,
      })

      try {
        const res = await updateCustomizeInfo({
          ...this.cardData,
        })
        if (res.Code === 1) {
          this.$message({
            message: '定制信息修改成功。',
            type: 'success',
          })
          this.$emit('update:isShow', false)
          this.$emit('confirm')
        } else {
          this.$message.error(res.Message)
        }
      } catch (e) {
        this.$message.error(e)
      }
      loading.clear()
    },

    getNormalJPG(url, w, h, type = 'jpg') {
      return url.replace('.png', '') + `_${w}x${h}_0_0_90.${type}`
    },

    async getH5Sreenshot(type) {
      let loading = this.$toast.loading({
        message: '生成中...',
        forbidClick: true,
      })

      let text = ''
      let fontType = ''
      let fontSize = null

      if (type === 2) {
        text = this.title.replace(/\r/g, '').replace(/\n/g, '<br/>')
        fontType = this.cardData.WTFont
      } else if (type === 3) {
        text = this.content.replace(/\r/g, '').replace(/\n/g, '<br/>')
        fontType = this.cardData.WCFont
        const findItem = this.fontSizeArr.find(item => item.val == this.cardData.WCFontSize)
        if (findItem) {
          fontSize = findItem.key
        }
      }

      let obj = {
        type,
        text: encodeURIComponent(text),
        year: this.year,
        fontType,
        fontSize,
      }

      let queryData = encodeURIComponent(JSON.stringify(obj))
      const url = `https://m${common.getEnv()}.mallcoo.cn/a/view/shopping/showImg?data=${queryData}`
      const className = `part${type}`

      try {
        const res = await getH5Sreenshot({
          url,
          className,
        })

        if (res.m === 1) {
          if (!common.isNullOrEmpty(res.d)) {
            if (type === 2) {
              this.cardData.WishTitle = this.title
              this.cardData.TitleImg = res.d
              this.titleImg = this.getNormalJPG(res.d, 460, 60)
            } else if (type === 3) {
              this.cardData.WishContent = this.content
              this.cardData.ContentImg = res.d
              this.contentImg = this.getNormalJPG(res.d, 320, 512)
            }
          }
        } else {
          this.$message.error(res.e)
        }
      } catch (e) {
        this.$message.error(e)
      }
      loading.clear()
    },
  },
}
</script>

<style lang="scss" scoped>
.card-tabs {
  margin-top: 20px;
  background: rgba(#e7ebf0, 0.5);
  border-radius: 4px;
  padding: 2px;
  display: flex;
  .card-tab-item {
    flex: 1;
    height: 28px;
    line-height: 28px;
    box-shadow: 0 2px 4px 0 rgba(0, 0, 0, 0.08);
    border-radius: 3px;
    font-size: 14px;
    color: rgba(#2f3542, 0.5);
    text-align: center;
    cursor: pointer;
    &.active {
      color: #2f3542;
      background: #fff;
    }
  }
}

.select-box {
  .select-label {
    font-size: 14px;
    color: rgba(47, 53, 66, 0.85);
    line-height: 22px;
    margin-top: 20px;
  }
  .select-content {
    position: relative;
    background: #ffffff;
    border: 1px solid rgba(#d9d9d9, 0.5);
    border-radius: 4px;
    margin-top: 4px;
    height: 80px;
    padding: 12px 0;
    .wineLabel-item,
    .wineLabelBack-item {
      display: flex;
      align-items: center;
      width: 100%;
      padding: 0 12px;
      .title {
        font-size: 14px;
        color: rgba(47, 53, 66, 0.8);
        text-overflow: ellipsis;
        overflow: hidden;
        white-space: nowrap;
      }
      .img-inner {
        padding: 9px;
        border-radius: 3.5px;
        margin-right: 12px;
        margin-left: auto;
      }
      .down-arrow {
        display: inline-block;
        width: 8px;
        height: 8px;
        margin-top: 6px;
        border: 4px solid transparent;
        border-top-color: rgba(#8c939e, 0.5);
        &.in {
          transform: rotate(180deg);
          margin-top: -2px;
        }
      }
      &.wineLabel-item--picker,
      &.wineLabelBack-item--picker {
        .img-inner {
          background: rgba(#e7ebf0, 0.28);
        }
        cursor: pointer;
        &.opacity0_5 {
          opacity: 0.5;
        }
      }
    }
    .wineLabel-list,
    .wineLabelBack-list {
      position: absolute;
      top: calc(100% + 4px);
      left: 0;
      width: 100%;
      height: 200px;
      z-index: 2;
      background: #fff;
      border-radius: 4px;
      box-shadow: 0 2px 8px 0 rgba(0, 0, 0, 0.08);
      -webkit-overflow-scrolling: touch;
      .wineLabel-item,
      .wineLabelBack-item {
        &.active {
          background: rgba(#38bdbf, 0.2);
        }
        &:not(.active) {
          &:hover {
            background: #f3f5f7;
          }
        }
      }
      overflow-y: auto;
      .down-arrow {
        visibility: hidden;
      }
    }
  }
}

.card-content2 {
  padding-top: 16px;
}

.card-content {
  height: 70vh;
  -webkit-overflow-scrolling: touch;
  overflow-y: auto;
  .result-preview {
    text-align: center;
    .img-inner {
      display: inline-block;
      vertical-align: top;
      margin-top: 8px;
    }
  }
}

.preview-input-item {
  display: flex;
}
</style>
