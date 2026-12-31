<template>
  <div class="portrait">
    <div class="portrait-head">
      <h3>画像人群</h3>
      <addTargetAudience v-if="selections.length < 3" :key="targetKey" btnname="对比人群" type="add" @change="changeTarget">
        <div class="add-btn">
          <i class="iconfont iconjia2"></i>
          <span>对比人群</span>
        </div>
      </addTargetAudience>
    </div>
    <div class="portrait-main" ref="compareElement" :class="{ 'more-item': selections.length > 1 }">
      <div
        class="item"
        :class="{ 'compare-item': index > 0 }"
        v-for="(item, index) in selections"
        :key="index"
        :style="{ width: selections.length > 1 ? compareWidth / selections.length - 22 + 'px' : '100%' }"
      >
        <div class="item-l">
          <span class="span1" v-text="index > 0 ? '对比人群' : '目标人群'"></span>
          <span class="span2">{{ item.name }}</span>
          <span class="span3" v-if="item.result">{{ item.result.count }}人</span>
          <span class="span4" v-if="item.result">(覆盖率：{{ (item.result.coverage * 100).toFixed(2) }}%)</span>
        </div>
        <div class="item-r">
          <addTargetAudience
            v-if="item.reference == 'attribute' && item.name"
            :key="targetKey"
            btnname="对比人群"
            type="edit"
            :editinfo="item"
            @change="v => changeTarget(v, 'edit', index)"
          >
            <div class="add-btn">
              <span>编辑</span>
            </div>
          </addTargetAudience>
          <span class="add-btn" @click="del(index)">删除</span>
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import { mapState } from 'vuex'
import _ from 'lodash'
import addTargetAudience from './switch/addTargetAudience.vue'

export default {
  props: ['selections'],
  data() {
    return {
      targetKey: 0,
      compareWidth: 0,
    }
  },
  components: { addTargetAudience },
  watch: {},
  computed: {
    ...mapState({}),
  },
  async created() {
    setTimeout(() => {
      this.init()
    }, 100)
  },
  methods: {
    init() {},
    changeTarget({ rule }, type, idx) {
      this.$emit('change', { rule, type, idx })
      this.targetKey++
    },
    del(idx) {
      this.$confirm(`是否确认删除?`, '提示', {
        dangerouslyUseHTMLString: true,
        confirmButtonText: '确 定',
        cancelButtonText: '取 消',
        type: 'warning',
      })
        .then(async () => {
          this.$emit('del', idx)
        })
        .catch(() => {})
    },

    exportParams() {
      return
    },
  },
  mounted() {
    this.compareWidth = this.$refs.compareElement && this.$refs.compareElement.offsetWidth
    const _this = this
    //浏览器变化 重新绘制图表
    window.addEventListener('resize', function() {
      // 变化后需要做的事
      clearTimeout(_this.resizetimer)
      _this.resizetimer = setTimeout(() => {
        _this.compareWidth = _this.$refs.compareElement && _this.$refs.compareElement.offsetWidth
      }, 300)
    })
  },
}
</script>

<style lang="scss" scoped>
.portrait-main {
  display: flex;
  background: #fff;
  &.more-item {
    .item {
      flex-shrink: 0;
      border: 1px solid #ecf0f9;
    }
  }
  .item {
    margin: 15px 8px 5px;
    padding: 10px;
    border-radius: 6px;
    display: flex;
    justify-content: space-between;
    .item-l {
      span {
        font-size: 14px;
        margin-right: 10px;
      }
      .span1 {
        padding: 3px 10px;
        background: rgba(95, 153, 255, 0.1);
        border-radius: 12px;
        color: #5f99ff;
      }
      .span2 {
        font-weight: 500;
      }
      .span3 {
        color: #5f99ff;
      }
      .span4 {
        font-size: 12px;
        color: #7b829d;
      }
    }
    .item-r {
      display: flex;
      .add-btn {
        width: 40px;
      }
      span {
        color: #5f99ff;
        cursor: pointer;
        margin-left: 10px;
      }
    }
  }
  .compare-item {
    background: #fafafa;
  }
}
</style>
