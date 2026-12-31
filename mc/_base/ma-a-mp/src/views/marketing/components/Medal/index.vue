<template>
  <div style="margin-top: 10px">
    <andor-box v-if="selectData.length" :value="0" :show-root="list.length > 1" :filter="false" margin="6">
      <template #content>
        <div class="tag-tree-row" v-for="(item, index) in list" :key="index">
          <andor-box v-if="item.length > 0" :value="1" :show-root="item.length > 1" :filter="false" margin="6">
            <template #content>
              <div class="tag-tree-col" v-for="(item2, index2) in item" :key="index2">
                <div class="tag-tree-item">
                  {{ item2.medalName }}
                </div>
                <el-icon size="22" color="#d9d9d9" class="tag-add-btn" v-if="index2 === item.length - 1" @click="handleAdd(index, 'or')"
                  ><CirclePlus
                /></el-icon>
                <el-icon size="22" color="#d9d9d9" class="tag-delete-btn" @click="handleDelete(index, index2)"><CircleClose /></el-icon>
              </div>
            </template>
          </andor-box>
        </div>
      </template>
    </andor-box>

    <el-button type="primary" link @click="handleAdd(0, 'and')">+ 添加勋章</el-button>
  </div>

  <!-- 添加标签弹窗 -->
  <addMedalDialog v-model="dialogTagVisible" :medals="selectData" @confirm="handleConfirm"></addMedalDialog>
</template>

<script setup lang="ts">
import addMedalDialog from './addMedalDialog.vue'
import andorBox from '../AndOrBox/index.vue'
import _ from 'lodash'

const emit = defineEmits<{
  (e: 'update:modelValue', data: any): void
}>()

interface Props {
  disabled?: boolean
  modelValue: any
}

const props = withDefaults(defineProps<Props>(), {
  disabled: false,
  modelValue: {},
})

const dialogTagVisible = ref(false)
const operatorType = ref('and') // 且: and 或 or
const operatorIndex = ref(0) // 添加列索引

// 选择的标签列表
const list = computed({
  get() {
    return props.modelValue || []
  },
  set(value: any) {
    emit('update:modelValue', value)
  },
})

const selectData = computed(() => _.flattenDeep(list.value))

const handleDelete = (index, index2) => {
  if (props.disabled) return
  list.value[index].splice(index2, 1)
  if (!list.value[index].length) {
    list.value.splice(index, 1)
  }
}

const handleAdd = (index, type) => {
  if (props.disabled) return
  operatorIndex.value = index
  operatorType.value = type
  dialogTagVisible.value = true
}

const handleConfirm = (e) => {
  if (!e.length) return
  if (operatorType.value === 'and') {
    list.value.push(e)
  } else if (operatorType.value === 'or') {
    list.value[operatorIndex.value] = [...list.value[operatorIndex.value], ...e]
  }
}
</script>

<style lang="scss" scoped></style>
