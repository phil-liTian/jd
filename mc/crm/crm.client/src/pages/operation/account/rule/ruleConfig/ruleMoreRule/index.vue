<template>
  <div class="rule-morerule">
    <div class="morerule-nav">
      <div class="nav-tit"><h5>多子规则计算逻辑</h5></div>
      <el-select v-model="vgcRuleCalculate" placeholder="请选择计算逻辑">
        <el-option label="按优先级" :value="1" />
        <el-option label="取最大值" :value="2" />
        <el-option label="取最小值" :value="3" />
      </el-select>
      <p>决定当用户同时命中多个子规则时，最终积分如何计算</p>
      <leftnav :key="ruleKey" :showRuleList="showRuleList" @add-rule="addRule" @delete-rule="deleteRule" @select-rule="selectRule" />
    </div>
    <div class="morerule-config" :key="ruleKey" v-if="currentRule">
      <div class="config-tit">
        <h3>规则详情配置</h3>
        <!-- <span>ID:1</span> -->
      </div>
      <div class="config-name">
        <div class="name-item">
          <label><i style="color: #f56c6c; margin-right: 4px">*</i>子规则名称</label>
          <el-input-i18n v-model="currentRule.vgrTitleMap" placeholder="请输入规则名称" :maxlength="255" show-word-limit />
        </div>
        <div class="name-item">
          <label><i style="color: #f56c6c; margin-right: 4px">*</i>优先级</label>
          <el-input v-model.number="currentRule.vgrRank" :max="99999" :maxlength="6"></el-input>
          <div class="priority-tip">数字越大，优先级越高</div>
        </div>
      </div>
      <morerulefilter ref="morerulefilterRef" :propInfo="currentRule" :triggerId="triggerId" />
      <integral ref="integralRef" :triggerId="triggerId" :propInfo="currentRule" :accountInfo="props.accountInfo" />
      <ruleTime ref="ruleTimeRef" :propInfo="currentRule" />
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import _ from 'lodash'
import { useRouter } from 'vue-router'
import { ElMessage } from 'element-plus'
import { getLocalesKey } from '@/i18n'
import leftnav from './leftnav.vue'
import morerulefilter from './morerulefilter.vue'
import integral from './integral/index.vue'
import ruleTime from './ruleTime.vue'
import storGlobal from '@/stores'
const globalStore = storGlobal()

let props = defineProps<{
  propInfo?: object
  triggerId?: any
  accountInfo?: any
}>()

// 子规则逻辑
const vgcRuleCalculate = ref(1)
const showRuleList = ref([])
const ruleKey = ref(0)
const currentRule = ref(null)

const init = () => {
  if (props.propInfo && props.propInfo.ruleList) {
    vgcRuleCalculate.value = props.propInfo.vgcRuleCalculate

    // 后端编辑详情可能只回 vgrTitle 单值不回 vgrTitleMap，Map 为空或缺当前语言键时回落单值，避免有数据却显示为空
    showRuleList.value = props.propInfo.ruleList.map((x) => {
      const map = { zh_CN: '', zh_HK: '', en_US: '', ...(x.vgrTitleMap || {}) }
      if (!map[getLocalesKey()] && x.vgrTitle) {
        map[getLocalesKey()] = x.vgrTitle
      }
      return { ...x, vgrTitleMap: map }
    })
    showRuleList.value[0].selected = true
    currentRule.value = showRuleList.value.find((x) => x.selected)
  } else {
    addRule()
  }
}

const addRule = () => {
  if (showRuleList.value.length) {
    showRuleList.value.push({ vgrTitle: '', vgrTitleMap: { zh_CN: '子规则' + (showRuleList.value.length + 1), zh_HK: '', en_US: '' }, vgrRank: 10, selected: false })
  } else {
    showRuleList.value.push({ vgrTitle: '', vgrTitleMap: { zh_CN: '子规则' + (showRuleList.value.length + 1), zh_HK: '', en_US: '' }, vgrRank: 10, selected: true })
    currentRule.value = showRuleList.value.find((x) => x.selected)
  }
}
const deleteRule = (idx) => {
  if (showRuleList.value[idx].selected && showRuleList.value.length > 0) {
    showRuleList.value.splice(idx, 1)
    showRuleList.value[0].selected = true
  } else {
    showRuleList.value.splice(idx, 1)
  }
  currentRule.value = showRuleList.value.find((x) => x.selected)
  ruleKey.value++
}
const selectRule = (idx) => {
  if (!showRuleList.value[idx].selected) {
    showRuleList.value.forEach((x) => {
      if (x.selected) {
        const currentParam = getSelectParam()
        x.vgrTitle = currentParam.vgrTitle
        x.vgrTitleMap = currentParam.vgrTitleMap
        x.vgrRank = currentParam.vgrRank
        x.vgrCaDsl = currentParam.vgrCaDsl
        x.vgrEffectiveTime = currentParam.vgrEffectiveTime
        x.vgrExpireTime = currentParam.vgrExpireTime
        x.selected = false
        x.baseFqn = currentParam.baseFqn
        x.pointCalcType = currentParam.pointCalcType
      }
    })

    showRuleList.value[idx].selected = true
    currentRule.value = showRuleList.value.find((x) => x.selected)
    ruleKey.value++
  }
}

const morerulefilterRef = ref(null)
const integralRef = ref(null)
const ruleTimeRef = ref(null)
const getSelectParam = () => {
  const copyRule = _.cloneDeep(currentRule.value) || {}
  if (!copyRule.vgrTitleMap[getLocalesKey()]) {
    ElMessage.error('子规则名称不能为空！')
    return
  }
  // 子规则名称各语种不超过 255 字符（与后端一致）
  if (Object.values(copyRule.vgrTitleMap || {}).some((v) => (v || '').length > 255)) {
    ElMessage.error('子规则名称不能超过255个字符')
    return
  }
  if (!copyRule.vgrRank && copyRule.vgrRank !== 0) {
    ElMessage.error('优先级不能为空！')
    return
  }
  const filtersParam = morerulefilterRef.value.exportfilter()
  const integralParam = integralRef.value.exportParam()
  const ruleTimeParam = ruleTimeRef.value.exportParam()
  if (!integralParam) {
    return
  }
  if (!ruleTimeParam) {
    ElMessage.error('积分有效期配置不能为空！')
    return
  }
  return {
    vgrTitle: copyRule.vgrTitleMap[getLocalesKey()],
    vgrTitleMap: copyRule.vgrTitleMap,
    vgrRank: copyRule.vgrRank,
    baseFqn: integralParam.baseFqn,
    pointCalcType: integralParam.pointCalcType,
    vgrCaDsl: {
      filters: [
        {
          operator: 'AND',
          filter: filtersParam ? [filtersParam] : [],
          rules: integralParam.rules,
          expressions: integralParam.expressions
        }
      ]
    },
    vgrEffectiveTime: ruleTimeParam.vgrEffectiveTime,
    vgrExpireTime: ruleTimeParam.vgrExpireTime
  }
}
const exportParam = () => {
  const ruleList = showRuleList.value
    .map((x, idx) => {
      if (x.selected) {
        const currentParam = getSelectParam()
        return currentParam
      } else {
        return x
      }
    })
    .filter((x) => x)
  if (ruleList.length && ruleList.length == showRuleList.value.length) {
    return { ruleList, vgcRuleCalculate: vgcRuleCalculate.value }
  } else {
    return null
  }
}

onMounted(() => {
  init()
})

defineExpose({
  exportParam
})
</script>

<style scoped lang="scss">
.rule-morerule {
  min-height: 500px;
  display: flex;
  margin-bottom: 15px;
  border-radius: 8px;
  border: 1px solid #ebeef5;
  box-shadow: 0 2px 12px 0 rgba(0, 0, 0, 0.1);
  .morerule-nav {
    width: 310px;
    position: relative;
    border-right: 1px solid #e4e7ed;
    border-bottom: 1px solid #e4e7ed;
    padding-top: 10px;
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
    .el-select {
      width: calc(100% - 20px);
      margin: 0 10px 10px;
    }
    > p {
      font-size: 12px;
      color: #606266;
      padding-left: 10px;
    }
  }
  .morerule-config {
    flex: 1;
    padding: 15px;
    .config-tit {
      width: 100%;
      display: flex;
      align-items: center;
      justify-content: space-between;
      border-bottom: 1px solid #ebeef5;
      padding-bottom: 10px;
      margin-bottom: 10px;
      span {
        padding: 5px 10px;
        border-radius: 8px;
        background: #efefef;
      }
    }
    .config-name {
      display: flex;
      .name-item {
        flex: 1;
        &:first-of-type {
          margin-right: 20px;
        }
        label {
          display: block;
          margin-bottom: 5px;
        }
      }
    }
  }
}


.priority-tip {
  margin-top: 2px;
  font-size: 12px;
  font-weight: normal;
  color: #a8abb2;
  line-height: 1.2;
}
</style>
