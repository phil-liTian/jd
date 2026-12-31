<template>
  <jt-dialog :show="show" title="新增" @close="onClose" @ok="onSubmit">
    <el-form label-position="right" label-width="auto" :model="formParams" style="max-width: 600px" :rules="rules" ref="ruleFormRef">
      <el-form-item label="清算主体名称" prop="unitName">
        <el-input v-model="formParams.unitName" :maxlength="30" show-word-limit />
      </el-form-item>
      <el-form-item prop="shopIds" v-if="formParams.unitType === 2">
        <template #label>
          <form-label title="关联商户" :content="str1"></form-label>
        </template>
        <span style="cursor: pointer; color: #4fb0ff" @click="openShop">已选择{{ formParams.shopIds.length }}商户，点击可查看，修改</span>
      </el-form-item>
      <el-form-item prop="settlementDay">
        <template #label>
          <form-label title="清算日" :content="str2"></form-label>
        </template>
        <div style="position: relative">
          <el-input v-model="settlementDay" readonly @click="modeldayRef?.onShow()" />
          <model-day ref="modeldayRef" v-model="formParams.settlementDay"></model-day>
        </div>
      </el-form-item>
      <el-form-item prop="bonusCommission" v-if="formParams.unitType === 2 || formParams.unitType === 3">
        <template #label>
          <form-label title="积分手续费" :content="str3"></form-label>
        </template>
        <el-input v-model="formParams.bonusCommission" maxlength="6"><template #suffix>%</template></el-input>
      </el-form-item>
      <el-form-item prop="zipPwd">
        <template #label>
          <form-label title="解压密码" :content="str4"></form-label>
        </template>
        <el-input v-model="formParams.zipPwd" :maxlength="30" show-word-limit />
      </el-form-item>
    </el-form>
    <select-shop-new :alldata="shopData" ref="selectShopRef" @getShop="getShop" :activeids="formParams.shopIds"></select-shop-new>
  </jt-dialog>
</template>
<script setup lang="ts">
import { nextTick } from 'vue'
import selectShopNew from '../selectShopNew/index.vue'
import modelDay from '../modelDay/index.vue'
import formLabel from '../fromLabel/index.vue'
import { str1, str2, str3, str4 } from './options'
import type { DataType } from '../../liquidationList/options.ts'
import type { FormInstance } from 'element-plus'
import http from '@/api/liquidation'
import { useRoute } from 'vue-router'
const show = defineModel<boolean>()
const route = useRoute()
const modeldayRef = ref<InstanceType<typeof modelDay> | null>(null)
const row = {
  shopIds: [],
  unitName: '',
  settlementDay: '',
  bonusCommission: '',
  zipPwd: '',
  id: '',
  unitType: 2,
}
const formParams = ref<DataType>({ ...row })
const settlementDay = computed({
  get() {
    return formParams.value.settlementDay ? formParams.value.settlementDay + '号' : ''
  },
  set(v) {
    formParams.value.settlementDay = v
  },
})
const bonusCommissionRule = (_, val, cb) => {
  if (!val) return cb(new Error('积分手续费不能为空'))
  const regex = /^(?:100(?:\.0{1,2})?|[0-9]{1,2}(?:\.[0-9]{1,2})?)$/
  if (!regex.test(val)) {
    cb(new Error('只能输入0-100的正数，小数点后最多两位'))
  }
  cb()
}
const rules = ref({
  unitName: [{ required: true, message: '请输入清算主体名称', trigger: 'blur' }],
  settlementDay: [{ required: true, message: '请输入清算日', trigger: 'change' }],
  bonusCommission: [{ validator: bonusCommissionRule, trigger: 'blur', required: true }],
  shopIds: [{ required: true, message: '请选择商户', trigger: 'blur' }],
  // zipPwd: [{ required: true, message: '请输入解压密码', trigger: 'blur' }],
})
const selectShopRef = ref<InstanceType<typeof selectShopNew> | null>(null)
const ruleFormRef = ref<FormInstance>()
const shopData = ref<{ category: { id: number; name: string }; shops: Array<{ id: number; name: string }> }[]>([])
const { currentData } = defineProps<{
  currentData: DataType
}>()
watch(
  () => currentData,
  (newVal) => {
    formParams.value = {
      ...newVal,
    }
    if (!newVal.id) {
      nextTick(() => {
        ruleFormRef.value?.clearValidate()
      })
    }
  }
)
// 获取商户数据
const getShopList = async () => {
  let { shops } = await http.requestGetShopList({
    projectId: route.query.projectId as string,
    psuId: formParams.value.id as string,
  })
  shopData.value = shops.map((item) => {
    return {
      name: item.category.name,
      id: item.category.id,
      ...item,
    }
  })
}
const getShop = (data: number[]) => {
  formParams.value.shopIds = data
}
const emits = defineEmits(['onSubmitAfter'])
const onSubmit = async () => {
  // 提交逻辑
  if (ruleFormRef.value) {
    await ruleFormRef.value.validate()
    const {projectId } = route.query
    const params = {
      ...formParams.value,
      projectId: projectId as string,
    }
    if (formParams.value.id) {
      delete params.shops
      await http.requestTlementUnitUpdate(params)
    } else {
      await http.requestTlementUnitAdd(params)
    }
    emits('onSubmitAfter', formParams.value.id ? '编辑' : '新增')
    show.value = false
  }
}
const onClose = () => {
  formParams.value = { ...row }
  ruleFormRef.value?.clearValidate()
  show.value = false
}
const openShop = async () => {
  await getShopList()
  selectShopRef.value?.show()
}
</script>
