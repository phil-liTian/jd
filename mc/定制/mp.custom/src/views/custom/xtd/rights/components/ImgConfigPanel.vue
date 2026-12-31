<template>
  <div>
    <!-- 统一图 / 按卡级 切换 -->
    <el-radio-group
      :value="mode"
      class="radio-group-mb"
      @input="onModeInput"
    >
      <el-radio label="single">统一图</el-radio>
      <el-radio label="byLevel">按卡级</el-radio>
    </el-radio-group>

    <!-- 统一一张 -->
    <div v-if="mode === 'single'" class="img-dialog-body">
      <custom-upload
        :ShowSty="showSty"
        :height="0"
        :width="0"
        :fKey="commonKey"
        :value="commonValue"
      />
      <p class="form-tip img-dialog-tip">{{ tip }}</p>
    </div>

    <!-- 按卡级 tabs -->
    <template v-else>
      <el-tabs v-model="activeTab" type="border-card">
        <el-tab-pane
          v-for="(item, idx) in list"
          :key="item.CardLevelID"
          :name="'' + item.CardLevelID"
          :label="tabLabel(item, idx)"
        >
          <div class="img-dialog-body">
            <custom-upload
              :ShowSty="showSty"
              :height="0"
              :width="0"
              fKey="Image"
              :value="item"
            />
          </div>
        </el-tab-pane>
      </el-tabs>
      <p class="form-tip" style="margin-top:8px">{{ tip }}</p>
    </template>
  </div>
</template>

<script>
import customUpload from '@/components/customUploadV2'

export default {
  name: 'ImgConfigPanel',
  components: { customUpload },
  props: {
    // 'single' | 'byLevel'
    mode: { type: String, default: 'single' },
    // 统一图上传的字段名
    commonKey: { type: String, required: true },
    // 统一图上传绑定的对象
    commonValue: { type: Object, required: true },
    // 按卡级列表（每项含 CardLevelID / Image）
    list: { type: Array, default: () => [] },
    // 上传预览尺寸
    showSty: { type: Object, required: true },
    // 提示文案
    tip: { type: String, default: '' },
    // tab 文案函数
    tabLabel: { type: Function, required: true }
  },
  data() {
    return {
      // 当前选中卡级 tab（组件内部维护）
      activeTab: this.firstCardLevelId()
    }
  },  watch: {
    // list 变化（切换配置目标）时，重置到第一个卡级
    list() {
      this.activeTab = this.firstCardLevelId()
    }
  },
  methods: {
    firstCardLevelId() {
      const first = this.list && this.list[0]
      return first ? '' + first.CardLevelID : ''
    },
    onModeInput(val) {
      this.$emit('update:mode', val)
      if (val === 'byLevel') {
        this.activeTab = this.firstCardLevelId()
      }
    }
  }
}
</script>

<style scoped>
.radio-group-mb {
  display: block;
  margin-bottom: 10px;
}
.img-dialog-body {
  display: flex;
  flex-direction: column;
  align-items: center;
  padding: 8px 0 4px;
}
.img-dialog-tip {
  margin-top: 10px;
}
.form-tip {
  font-size: 12px;
  color: #909399;
  margin-top: 6px;
  line-height: 1.5;
}
</style>