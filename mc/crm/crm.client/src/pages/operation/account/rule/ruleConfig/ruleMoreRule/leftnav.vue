<template>
  <div class="nav-tit">
    <h5>子规则列表</h5>
    <span>{{ showRuleList.length }}</span>
  </div>
  <div class="list">
    <div class="item" :class="{ active: item.selected }" v-for="(item, index) in showRuleList" :key="ruleKey" @click="selectRule(index)">
      <div class="item-l">
        <h4>{{ showRuleTitle(item) }}</h4>
        <span>ID:{{ index + 1 }} 优先级：{{ item.vgrRank }}</span>
      </div>
      <div class="item-r" v-if="showRuleList.length > 1">
        <el-icon @click="deteleRule(index)"><Delete /></el-icon>
      </div>
    </div>
  </div>
  <div class="add-btn">
    <el-button type="primary" plain @click="addRule">添加子规则</el-button>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import { Delete } from '@element-plus/icons-vue'
import { getLocalesKey } from '@/i18n'
import storGlobal from '@/stores'
const globalStore = storGlobal()

let props = defineProps<{
  propInfo?: object
  showRuleList?: Array<any>
}>()
const emit = defineEmits(['add-rule', 'delete-rule', 'select-rule'])

const initFilter = ref()
if (props.propInfo) {
  initFilter.value = props.propInfo.vecCondition
}

// 子规则标题兼容两种形态：接口回的是扁平字符串，历史数据可能是多语言对象；
// 字符串为空（新建草稿）时回落到 vgrTitleMap 的当前语言值
const showRuleTitle = (item) => {
  const title = item.vgrTitle
  if (title && typeof title === 'object') {
    return title[getLocalesKey()] || ''
  }
  return title || item.vgrTitleMap?.[getLocalesKey()] || ''
}

const ruleKey = ref(0)

const addRule = () => {
  emit('add-rule')
}
const deteleRule = (idx) => {
  emit('delete-rule', idx)
}
const selectRule = (idx) => {
  emit('select-rule', idx)
}

const groupFilterRef = ref(null)
const exportParam = () => {
  const filters = groupFilterRef.value.exportfilter()
  return filters
}

onMounted(() => {})

defineExpose({
  exportParam
})
</script>

<style scoped lang="scss">
.nav-tit {
  padding: 0 10px;
  line-height: 40px;
  font-size: 14px;
  color: #333;
  display: flex;
  justify-content: space-between;
  h5 {
    font-size: 14px;
  }
}
.list {
  padding: 10px;
  .item {
    display: flex;
    align-items: center;
    justify-content: space-between;
    border-radius: 8px;
    padding: 10px;
    margin-bottom: 10px;
    border-left: 4px solid #fff;
    box-shadow: 0 4px 12px 0 rgba(0, 0, 0, 0);
    cursor: pointer;
    &:hover,
    &.active {
      border-left: 4px solid #409eff;
      box-shadow: 0 4px 12px 0 rgba(0, 0, 0, 0.1);
    }
    .item-l {
      h4 {
        font-size: 16px;
        line-height: 26px;
      }
      span {
        color: #606266;
      }
    }
    .item-r {
      color: #606266;
      .el-icon {
        cursor: pointer;
      }
    }
  }
}
.add-btn {
  width: 100%;
  height: 60px;
  position: absolute;
  margin-top: 20px;
  padding: 15px 10px;
  border-top: 1px solid #e4e7ed;
  display: flex;
  align-items: center;
  justify-content: center;
  .el-button {
    width: 100%;
    height: 40px;
  }
}
</style>
