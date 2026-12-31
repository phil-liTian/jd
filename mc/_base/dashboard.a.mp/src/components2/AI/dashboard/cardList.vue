<template>
  <div class="ai-card-list">
    <div class="toptips" style="font-size: 12px;margin-bottom: 10px;">请选择参与AI 智能分析的卡片：</div>
    <ul>
      <li v-for="item in cardList" :key="item.id" @click="checkCards(item)">
        <el-button v-if="item.numbers <= 1000 && item.numbers > 0" class="canclick" :class="{ active: item.checked }" size="small">
          <span>{{ item.name }}</span>
          <i v-if="item.checked" class="el-icon-check"></i>
        </el-button>
        <el-tooltip v-if="item.numbers == 0" class="item" effect="dark" content="当前卡片无数据，暂不支持AI智能分析" placement="top-start">
          <el-button disabled size="small">
            <span>{{ item.name }}</span>
          </el-button>
        </el-tooltip>
        <el-tooltip v-if="item.numbers > 1000" class="item" effect="dark" content="当前卡片数据超过1000条，暂不支持AI智能分析" placement="top-start">
          <el-button disabled size="small">
            <span>{{ item.name }}</span>
          </el-button>
        </el-tooltip>
      </li>
    </ul>
    <div v-if="limitNumber > 1000"><span style="color: red; font-size: 12px">所选卡片数据总条数已超过 AI 智能总结上限</span></div>
    <div v-if="limitNumber <= 1000" class="ai-card-btn">
      <el-button :class="{ unClick: !checkedCards.length }" :disabled="!checkedCards.length" type="primary" size="small" round @click="nextStep">
        分析
      </el-button>
    </div>
    <div v-if="limitNumber > 1000" class="ai-card-btn ai-card-btn-diabled">
      <el-button class="unClick" disabled type="primary" size="small" round @click="nextStep">
        分析
      </el-button>
    </div>
  </div>
</template>

<script>
export default {
  name: 'aiCardList',
  props: ['checkedCardIds', 'dashboard', 'showAIPop'],
  data() {
    return {
      cardList: [],
      checkedCards: [],
      limitNumber: 0,
    }
  },
  watch: {
    showAIPop: function() {
      if (this.showAIPop) {
        this.init()
      }
    },
  },
  created() {
    this.checkedCards = this.checkedCardIds || []
    this.init()
  },
  methods: {
    async init() {
      let allCards = ''
      await new Promise(resolve => {
        this.$eventBus.$emit('getAllCardsNumber', params => {
          allCards = params
          resolve()
        })
      })
      this.cardList = this.dashboard.bookmarks.map(x => {
        return {
          id: x.id,
          name: x.name,
          checked: this.checkedCards.includes(x.id),
          numbers: allCards.find(c => c.id == x.id)?.numbers || 0,
        }
      })
    },
    async checkCards(item) {
      item.checked = !item.checked
      this.checkedCards = this.cardList.filter(x => x.checked).map(x => x.id)
      await new Promise(resolve => {
        this.$eventBus.$emit('getCheckCardsNumber', this.checkedCards, params => {
          this.limitNumber = params
          resolve()
        })
      })
    },
    nextStep() {
      this.$emit('step-change', this.checkedCards)
    },
  },
}
</script>

<style lang="scss" scoped>
.ai-card-list {
  .toptips {
    @include theme_color2($theme-light);
  }
  ul {
    width: 100%;
    max-height: 400px;
    overflow-y: auto;
    display: flex;
    flex-wrap: wrap;
    padding-bottom: 40px;
    li {
      width: calc(50% - 5px);
      margin-bottom: 10px;
      &:nth-child(odd) {
        margin-right: 10px;
      }
      ::v-deep .el-button {
        width: 100%;
        padding: 9px 5px;
        background: none;
        @include theme_border_color($theme-border-light);
        &.canclick {
          @include theme_color2($theme-light);
          &.active,
          &:hover {
            border: 1px solid $highcolor-lan2;
            @include high_bg2($highcolor-cheng2);
            @include high_color1($highcolor-cheng);
          }
        }

        > span {
          width: 100%;
          display: flex;
          justify-content: space-between;
          span {
            overflow: hidden;
            text-overflow: ellipsis;
            white-space: nowrap;
            text-align: left;
          }
        }
      }
    }
  }
  .ai-card-btn {
    text-align: right;
    margin-top: 20px;
    .unClick {
      border: 1px solid #d8d8d8;
      background: #d8d8d8;
      border-radius: 16px;
      color: #fff;
    }
  }
}
</style>
