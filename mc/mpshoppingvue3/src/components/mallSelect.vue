<template>
  <el-dialog v-model="showProxy" title="选择商场" center width="1100px">
    <el-text
      >已选择<el-text type="primary">{{ checkList?.length }}</el-text
      >家商家</el-text
    >
    <el-divider />
    <el-form-item>
      <el-checkbox v-model="checkObj.checkAll" label="全部商户" :disabled="checkObj.disabled" @change="handleParentCheckAll" />
      <el-select
        v-model="diaCheckList"
        multiple
        filterable
        clearable
        collapse-tags
        collapse-tags-tooltip
        placeholder="请输入搜索商场关键字"
        :disabled="checkObj.disabled"
        class="wd-300 mg-l-20"
      >
        <el-option v-for="(ktem, kndex) in list" :key="kndex" :label="ktem.name" :value="ktem.id"></el-option>
      </el-select>
    </el-form-item>
    <el-form-item>
      <el-checkbox-group v-model="diaCheckList" :disabled="checkObj.disabled">
        <el-space wrap>
          <el-checkbox-button v-for="(ktem, kndex) in list" :key="kndex" :value="ktem.id">{{ ktem.name }}</el-checkbox-button>
        </el-space>
      </el-checkbox-group>
    </el-form-item>
    <template #footer>
      <el-button type="primary" @click="sureHandler">确定</el-button>
      <el-button @click="showProxy = false">取消</el-button>
    </template>
  </el-dialog>
</template>
<script lang="ts" setup>
import store from '@/store'
const emit = defineEmits(['update:show', 'update:checkList'])
const props = defineProps({
  show: Boolean,
  checkList: Object,
})
const showProxy = useVModel(props, 'show', emit)
const checkObj = ref({
  checkAll: false,
  disabled: false,
})
const list = ref<any>([])
const checkList = useVModel(props, 'checkList', emit)
const diaCheckList = ref<any>([])
watch(
  () => checkList.value,
  (val) => {
    diaCheckList.value = val
  }
)
watch(
  () => showProxy.value,
  () => {
    diaCheckList.value = checkList.value
  }
)
watch(
  () => diaCheckList.value,
  (newvalue) => {
    checkObj.value.checkAll = newvalue?.length != 0 && newvalue?.length === list.value?.length
  }
)
onMounted(() => {
  getMallList()
})
const getMallList = async () => {
  const res: any = await getMallListByGroupId({ groupIdList: [store.getters.mallInfo.groupId], pageSize: 1000 })
  if (res?.d.bizCode === 1) {
    list.value = res?.d?.data?.data || []
  }
}
const sureHandler = () => {
  checkList.value = diaCheckList.value
  showProxy.value = false
}
//全部商户选中
const handleParentCheckAll = (val: any) => {
  diaCheckList.value = val ? list.value.map((item: any) => item.id) : []
}
</script>
<style lang="scss" scoped></style>
