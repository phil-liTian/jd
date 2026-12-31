<template>
  <div>
    <andor-box v-if="selectData.length" :value="0" :show-root="list.length > 1" :filter="false" margin="6">
      <template #content>
        <div class="tag-tree-row" v-for="(item, index) in list" :key="index">
          <andor-box v-if="item.length > 0" :value="1" :show-root="item.length > 1" :filter="false" margin="6">
            <template #content>
              <div class="tag-tree-col" v-for="(item2, index2) in item" :key="index2">
                <div class="tag-tree-item">{{ item2 }}</div>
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

    <el-row justify="space-between">
      <el-button type="primary" link @click="handleAdd(0, 'and')">{{ buttonText }}</el-button>
      <el-form v-if="selectData.length && props.canSearch">
        <div class="tag-tree-search">
          标签人数：<el-button v-if="totalNum === ''" type="primary" link
            ><span style="width: 20px" v-if="isLoading"
              ><el-icon class="is-loading"><Loading /></el-icon></span
            ><span @click="handleSearch" v-else>点击查看</span></el-button
          >
          <template v-else
            >{{ totalNum }}人<el-button type="primary" link
              ><el-icon @click="handleSearch" size="14" :class="{ 'is-loading': isLoading }"><RefreshRight /></el-icon></el-button
          ></template>
        </div>
      </el-form>
    </el-row>
  </div>

  <!-- 添加标签弹窗 -->
  <addTagDialog v-model="dialogTagVisible" :tags="selectData" @confirm="handleConfirm"></addTagDialog>
</template>

<script setup lang="ts">
import useMarketStore from '@/stores/market'
import addTagDialog from './addTagDialog.vue'
import andorBox from '../AndOrBox/index.vue'
import _ from 'lodash'

const marketStore = useMarketStore()

const route = useRoute()
const projectID = ref(route.query.projectID)

const emit = defineEmits<{
  (e: 'update:modelValue', data: any): void
}>()

interface Props {
  canSearch?: boolean
  disabled?: boolean
  buttonText?: string
  modelValue: any
}

const props = withDefaults(defineProps<Props>(), {
  canSearch: true,
  disabled: false,
  buttonText: '+ 添加标签',
  modelValue: [],
})

const dialogTagVisible = ref(false)
const operatorType = ref('and') // 且: and 或 or
const operatorIndex = ref(0) // 添加列索引

const isLoading = ref(false)
const totalNum: any = ref<string | number>('')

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
  if (!list.value.length) {
    totalNum.value = ''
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

const handleSearch = async () => {
  if (isLoading.value) return
  isLoading.value = true
  const searchList = list.value.filter((item: any) => (Array.isArray(item) ? item.length !== 0 : true))
  if (searchList.length) {
    const res: any = await queryTargetTagsCount({
      projectID: projectID.value,
      targetTags: searchList,
      blackTags: [],
    })
    if (res.bizCode === 1) {
      totalNum.value = res.data || 0
    } else {
      totalNum.value = 0
    }
  }
  isLoading.value = false
}
</script>

<style lang="scss" scoped></style>
