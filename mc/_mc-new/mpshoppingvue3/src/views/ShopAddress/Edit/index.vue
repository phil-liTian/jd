<template>

    <el-card shadow="never">
      <template #header>
        <span class="card-header">地址配置</span>
      </template>

      <el-form ref="formRef" :model="form" :rules="formRules" label-width="120px">
        <el-form-item label="联系人姓名" prop="contact">
          <el-input v-model="form.contact" placeholder="请输入联系人姓名，限15个字" maxlength="15" show-word-limit style="width: 300px" />
        </el-form-item>

        <el-form-item label="手机号" prop="mobile">
          <el-input v-model="form.mobile" placeholder="请输入手机号" maxlength="11" @input="handleMobileInput" style="width: 300px" />
        </el-form-item>

        <el-form-item label="座机号">
          <el-input v-model="form.phone_1" placeholder="区号" maxlength="5" @input="handlePhoneInput" style="width: 120px" />
          <span class="mx-2">-</span>
          <el-input v-model="form.phone_2" placeholder="座机号" maxlength="8" @input="handlePhoneInput" style="width: 150px" />
          <span class="mx-2">-</span>
          <el-input v-model="form.phone_3" placeholder="分机号(选填)" maxlength="10" @input="handlePhoneInput" style="width: 150px" />
        </el-form-item>

        <el-form-item label="商户地址" prop="provinceID">
          <el-select
            v-model="form.provinceID"
            placeholder="请选择省份"
            filterable
            @change="handleProvinceChange"
            style="width: 200px"
          >
            <el-option v-for="item in provinces" :key="item.ID" :label="item.Name" :value="item.ID" />
          </el-select>
          <el-select
            v-if="form.provinceID"
            v-model="form.cityID"
            placeholder="请选择城市"
            filterable
            @change="handleCityChange"
            style="width: 200px; margin-left: 10px"
          >
            <el-option v-for="item in cities" :key="item.ID" :label="item.Name" :value="item.ID" />
          </el-select>
          <el-select
            v-if="form.cityID"
            v-model="form.districtID"
            placeholder="请选择区县"
            filterable
            @change="handleDistrictChange"
            style="width: 200px; margin-left: 10px"
          >
            <el-option v-for="item in districts" :key="item.ID" :label="item.Name" :value="item.ID" />
          </el-select>
          <el-select
            v-if="form.districtID"
            v-model="form.townID"
            placeholder="请选择乡镇"
            filterable
            style="width: 200px; margin-left: 10px"
          >
            <el-option v-for="item in towns" :key="item.ID" :label="item.Name" :value="item.ID" />
          </el-select>
        </el-form-item>

        <el-form-item label="详细地址" prop="address">
          <el-input v-model="form.address" placeholder="请输入详细地址" maxlength="50" show-word-limit style="width: 500px" />
        </el-form-item>

        <el-form-item>
          <el-button type="primary" @click="handleSubmit">保存</el-button>
          <el-button @click="handleCancel">取消</el-button>
        </el-form-item>
      </el-form>
    </el-card>
</template>

<script setup lang="ts">
import { ref, reactive, onMounted } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { ElMessage } from 'element-plus'
import type { FormInstance, FormRules } from 'element-plus'
import {
  ShopAddressGetDetailAPI,
  ShopAddressEditAPI, 
} from '../api'
import { RegionGetProvincesAPI } from '@/api/general'
import type { FormData, Region } from '../etypes'
import store from '@/store'

defineOptions({
  name: 'ShopAddressEdit'
})

const router = useRouter()
const route = useRoute()

const formRef = ref<FormInstance>()
const loading = ref(false)

// 表单数据
const form = ref<FormData>({
  id: Number(route.query.id || 0),
  mallID: Number(route.query.mallID) || store.getters.mallId,
  shopID: Number(route.query.shopID) || store.getters.shopId,
  groupID: Number(route.query.groupID) || store.getters.groupId,
  contact: '',
  mobile: '',
  phone_1: '',
  phone_2: '',
  phone_3: '',
  provinceID: undefined,
  cityID: undefined,
  districtID: undefined,
  townID: undefined,
  address: ''
})

// 地区数据
const provinces = ref<Region[]>([])
const cities = ref<Region[]>([])
const districts = ref<Region[]>([])
const towns = ref<Region[]>([])

// 表单验证规则
const formRules: FormRules = {
  contact: [
    { required: true, message: '请输入联系人姓名', trigger: 'blur' },
    { max: 15, message: '联系人姓名不能超过15个字', trigger: 'blur' }
  ],
  mobile: [
    {
      pattern: /^1[3-9]\d{9}$/,
      message: '请输入正确的手机号',
      trigger: 'blur'
    }
  ],
  provinceID: [
    { required: true, message: '请选择省份', trigger: 'change' }
  ],
  address: [
    { required: true, message: '请输入详细地址', trigger: 'blur' },
    { max: 50, message: '详细地址不能超过50个字', trigger: 'blur' }
  ]
}

// 手机号输入限制
const handleMobileInput = (value: string) => {
  form.value.mobile = value.replace(/[^\d]/g, '')
}

// 座机号输入限制
const handlePhoneInput = (value: string) => {
  // 通过 v-model 自动更新，不需要额外处理
}

// 获取省份列表
const fetchProvinces = async () => {
  try {
    const res: any = await RegionGetProvincesAPI({depth:1,parentID:'-1'})
    if (res.Code === 1) {
      provinces.value = res.Data?.Shens || []
    }
  } catch (error) {
    console.error('获取省份列表失败', error)
  }
}

// 省份变化
const handleProvinceChange = async (value: number,type?:string) => {
  if(type !== 'api'){
  form.value.cityID = undefined
  form.value.districtID = undefined
  form.value.townID = undefined
  cities.value = []
  districts.value = []
  towns.value = []
  }


  if (value) {
    try {
      const res: any = await RegionGetProvincesAPI({ depth: 2, parentID: value })
      if (res.Code === 1) {
        cities.value = res.Data?.Shens || []
      }
    } catch (error) {
      console.error('获取城市列表失败', error)
    }
  }
}

// 城市变化
const handleCityChange = async (value: number,type?:string) => {
  if(type !== 'api'){
  form.value.districtID = undefined
  form.value.townID = undefined
  districts.value = []
  towns.value = []
}
  if (value) {
    try {
      const res: any = await RegionGetProvincesAPI({ depth: 3, parentID: value })
      if (res.Code === 1) {
        districts.value = res.Data?.Qus || []
      }
    } catch (error) {
      console.error('获取区县列表失败', error)
    }
  }
}

// 区县变化
const handleDistrictChange = async (value: number,type?:string) => {
  if(type !== 'api'){
  form.value.townID = undefined
  towns.value = []
}
  if (value) {
    try {
      const res: any = await RegionGetProvincesAPI({ depth: 4, parentID: value })
      if (res.Code === 1) {
        towns.value = res.Data?.Towns || []
      }
    } catch (error) {
      console.error('获取乡镇列表失败', error)
    }
  }
}

// 获取详情数据
const fetchDetail = async (id: number) => {
  loading.value = true
  try {
    const res: any = await ShopAddressGetDetailAPI({id,mallID:store.getters.mallId,shopID:route.query.shopID})
    if (res.Code === 1) {
      const data = res.Data
      form.value.id = data.ID || 0
      form.value.mallID = data.MallID || store.getters.mallId
      form.value.shopID = data.ShopID
      form.value.groupID = data.GroupID
      form.value.contact = data.Contact || ''
      form.value.mobile = data.Mobile || ''

      // 处理座机号
      if (data.Phone) {
        const phoneList = data.Phone.split('-')
        form.value.phone_1 = phoneList[0] || ''
        form.value.phone_2 = phoneList[1] || ''
        form.value.phone_3 = phoneList[2] || ''
      }

      form.value.provinceID = data.ProvinceID
      form.value.cityID = data.CityID
      form.value.districtID = data.DistrictID
      form.value.townID = data.TownID
      form.value.address = data.Address || ''

      // 加载级联地区数据
      if (form.value.provinceID) {
        await handleProvinceChange(form.value.provinceID,'api')
      }
      if (form.value.cityID) {
        await handleCityChange(form.value.cityID,'api')
      }
      if (form.value.districtID) {
        await handleDistrictChange(form.value.districtID,'api')
      }
    } else {
      ElMessage.error(res.Message || '获取详情失败')
    }
  } catch (error: any) {
    ElMessage.error(error?.message || '获取详情失败')
  } finally {
    loading.value = false
  }
}

// 提交表单
const handleSubmit = async () => {
  if (!formRef.value) return

  await formRef.value.validate(async (valid: boolean) => {
    if (!valid) return

    // 合并座机号
    const phoneParts = []
    if (form.value.phone_1) phoneParts.push(form.value.phone_1)
    if (form.value.phone_2) phoneParts.push(form.value.phone_2)
    if (form.value.phone_3) phoneParts.push(form.value.phone_3)
    const phone = phoneParts.join('-')

    const submitData = {
      ID: Number(form.value.id) || 0,
      GroupID: Number(form.value.groupID) || 0,
      MallID: Number(form.value.mallID) || store.getters.mallId,
      ShopID: Number(form.value.shopID) || 0,
      Contact: form.value.contact,
      Mobile: form.value.mobile,
      Phone: phone || '',
      ProvinceID: form.value.provinceID || 0,
      CityID: form.value.cityID || 0,
      DistrictID: form.value.districtID || 0,
      TownID: form.value.townID || 0,
      Address: form.value.address,
      Status: 1
    }

    loading.value = true
    try {
      const res: any = await ShopAddressEditAPI(submitData)
      if (res.Code === 1) {
        ElMessage.success('保存成功')
        router.go(-1)
      } else {
        ElMessage.error(res.Message || '保存失败')
      }
    } catch (error: any) {
      ElMessage.error(error?.message || '保存失败')
    } finally {
      loading.value = false
    }
  })
}

// 取消
const handleCancel = () => {
  router.go(-1)
}

onMounted(async () => {
  // 获取路由参数
  const id = Number(route.query.id || 0)
  const { shopID, groupID } = route.query

  if (shopID) {
    form.value.shopID = Number(shopID)
  }
  if (groupID) {
    form.value.groupID = Number(groupID)
  }

  // 获取省份列表
  await fetchProvinces()

  // 如果是编辑模式，获取详情
  if (id > 0) {
    await fetchDetail(id)
  }
})
</script>

<style scoped>
.card-header {
  font-size: 16px;
  font-weight: bold;
}

.mx-2 {
  margin: 0 8px;
}
</style>
