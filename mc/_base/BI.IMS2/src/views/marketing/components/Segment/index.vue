<template>
  <div v-if="form">
    <el-select v-if="!form.segmentID" v-model="form.segmentID" clearable @change="handleChange" style="width: 320px" :disabled="props.disabled">
      <el-option v-for="item in marketStore.segmentData" :label="item.name" :value="item.id" :key="item.id"></el-option>
    </el-select>
    <template v-else>
      <div class="tag-tree-row">
        <div class="tag-tree-col">
          <div class="tag-tree-item">
            {{ form.name }}
          </div>
          <el-icon size="22" color="#d9d9d9" class="tag-delete-btn" @click="handleDelete"><CircleClose /></el-icon>
        </div>
      </div>
      <el-form style="margin-top: 10px">
        <div class="tag-tree-search">
          分群人数：<el-button v-if="totalNum === ''" type="primary" link
            ><span v-if="isLoading" style="width: 20px"
              ><el-icon class="is-loading"><Loading /></el-icon></span
            ><span v-else @click="handleSearch">点击查看</span></el-button
          >
          <template v-else
            >{{ totalNum }}人<el-button type="primary" link
              ><el-icon @click="handleSearch" size="14" :class="{ 'is-loading': isLoading }"><RefreshRight /></el-icon></el-button
          ></template>
        </div>
      </el-form>
    </template>
  </div>
</template>

<script lang="ts" setup>
import useMarketStore from '@/stores/market'
const marketStore = useMarketStore()

const emit = defineEmits<{
  (e: 'update:modelValue', data: boolean): void
}>()

interface Props {
  disabled?: boolean
  modelValue: any
}

const props = withDefaults(defineProps<Props>(), {
  disabled: false,
  modelValue: {},
})

const form = computed({
  get() {
    return props.modelValue
  },
  set(value) {
    emit('update:modelValue', value)
  },
})

const totalNum = ref<string | number>('')
const isLoading = ref(false)

const handleChange = (e) => {
  if (e) {
    form.value.name = marketStore.segmentData.find((item) => item.id === e)?.name || ''
  } else {
    form.value.name = ''
  }
}

const handleDelete = () => {
  if (props.disabled) return
  form.value.name = ''
  form.value.segmentID = ''
  totalNum.value = ''
}

const handleSearch = async () => {
  if (!form.value.segmentID) return
  isLoading.value = true
  const res: any = await getSegmentCountWithBlack({
    blackTags: [],
    segmentID: form.value.segmentID,
  })
  if (res.bizCode === 1) {
    totalNum.value = res.data || 0
  } else {
    totalNum.value = 0
  }
  isLoading.value = false
}
</script>

<style lang="scss" scoped></style>
