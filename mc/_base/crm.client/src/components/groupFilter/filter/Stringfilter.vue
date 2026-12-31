<template>
  <div class="filter-string" v-if="showrow && !['EMPTY', 'NOT_EMPTY'].includes(showrow.operator)">
    <!-- 等于 不等于 包含 不包含 -->
    <el-input v-if="['EQ', 'NOT_EQUALS', 'LIKE', 'NOT_LIKE'].includes(showrow.operator)" v-model="showrow.values[0]" :disabled="isDisabled" />
    <!-- 在集合中 不在集合中 -->
    <div class="multiple-list" v-if="['IN', 'NIN'].includes(showrow.operator)">
      <ul>
        <li v-for="(item, index) in showrow.values">
          {{ item }}
          <span v-if="!isDisabled" @click="del(index)">删除</span>
        </li>
      </ul>
      <el-input v-model="multipleVal" @change="changeInput" :disabled="isDisabled" />
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { getLocalesKey } from '@/i18n'
import _ from 'lodash'

const props = defineProps<{
  row?: any
  isDisabled?: any
}>()
const emit = defineEmits(['changeitem'])
let showrow = props.row
const init = () => {}

const multipleVal = ref('')
const del = (idx) => {
  showrow.values.splice(idx, 1)
}
const changeInput = () => {
  if (multipleVal.value && !showrow.values.includes(multipleVal.value)) {
    showrow.values.push(multipleVal.value)
    multipleVal.value = ''
  }
}

onMounted(() => {
  init()
})
</script>
<style lang="scss">
.filter-string {
  .operator {
    flex-shrink: 0;
  }
  .multiple-list {
    display: flex;
    ul {
      display: flex;
      align-items: center;
      flex-wrap: wrap;
      li {
        min-width: 90px;
        height: 27px;
        line-height: 25px;
        border-radius: 20px;
        background: #e9f3ff;
        border: 1px solid #cdd6e1;
        font-size: 14px;
        color: #666;
        position: relative;
        margin-right: 5px;
        margin-bottom: 5px;
        padding: 0 8px;
        overflow: hidden;
        text-overflow: ellipsis;
        white-space: nowrap;
        cursor: pointer;
        text-align: center;
        &:hover {
          span {
            display: flex;
          }
        }
        span {
          display: none;
          align-items: center;
          justify-content: center;
          position: absolute;
          top: 0;
          left: 0;
          width: 100%;
          height: 100%;
          line-height: 32px;
          border-radius: 30px;
          background: #929daa;
          border: 1px solid #929daa;
          color: #fff;
        }
      }
    }
  }
  .el-input {
    flex-shrink: 0;
    width: 120px;
    height: 32px;
  }
}
</style>
