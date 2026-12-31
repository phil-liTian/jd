<template>
  <el-dialog v-model="dialogVisible" title="退款审核" width="600px" @close="handleClose">
    <el-form ref="formRef" :model="formData" label-width="100px">
      <el-form-item>
        <el-text type="info">确认审核通过么？确认前请先选择用户退货地址：</el-text>
      </el-form-item>

      <el-form-item label="退货地址">
        <el-radio-group v-model="addressType" @change="handleAddressTypeChange">
          <el-radio :value="1">选择已有地址</el-radio>
          <el-radio :value="2">使用新地址</el-radio>
        </el-radio-group>
        <el-link
          v-if="addressType === 1 && !isPclOrder"
          type="primary"
          :href="shopAddressUrl"
          target="_blank"
          style="margin-left: 10px"
        >
          地址库管理
        </el-link>
      </el-form-item>

      <el-form-item v-if="addressType === 1" label="选择地址">
        <el-select
          v-model="formData.shopAddressID"
          placeholder="请选择已有地址"
          filterable
          style="width: 400px"
        >
          <el-option
            v-for="addr in shopAddressList"
            :key="addr.id"
            :label="addr.label"
            :value="addr.id"
          />
        </el-select>
      </el-form-item>

      <template v-if="addressType === 2">
        <el-form-item label="联系人" required>
          <el-input
            v-model="newAddress.contact"
            placeholder="请输入联系人"
            maxlength="15"
            style="width: 400px"
          />
        </el-form-item>

        <el-form-item label="联系方式" required>
          <el-select v-model="newAddress.contactType" style="width: 100px">
            <el-option label="手机" :value="1" />
            <el-option label="座机" :value="2" />
          </el-select>
          <el-input
            v-model="newAddress.contactNumber"
            placeholder="区号、座机号、分机号之前请用'-'隔开"
            maxlength="20"
            style="width: 290px; margin-left: 10px"
          />
        </el-form-item>

        <el-form-item label="省市区" required>
          <el-select
            v-model="newAddress.provinceID"
            placeholder="请选择省份"
            filterable
            style="width: 120px"
            @change="handleProvinceChange"
          >
            <el-option
              v-for="item in provinceList"
              :key="item.id"
              :label="item.name"
              :value="item.id"
            />
          </el-select>
          <el-select
            v-if="cityList.length > 0"
            v-model="newAddress.cityID"
            placeholder="请选择城市"
            filterable
            style="width: 120px; margin-left: 8px"
            @change="handleCityChange"
          >
            <el-option
              v-for="item in cityList"
              :key="item.id"
              :label="item.name"
              :value="item.id"
            />
          </el-select>
          <el-select
            v-if="districtList.length > 0"
            v-model="newAddress.districtID"
            placeholder="请选择区"
            filterable
            style="width: 120px; margin-left: 8px"
            @change="handleDistrictChange"
          >
            <el-option
              v-for="item in districtList"
              :key="item.id"
              :label="item.name"
              :value="item.id"
            />
          </el-select>
          <el-select
            v-if="townList.length > 0"
            v-model="newAddress.townID"
            placeholder="请选择镇"
            filterable
            style="width: 120px; margin-left: 8px"
          >
            <el-option
              v-for="item in townList"
              :key="item.id"
              :label="item.name"
              :value="item.id"
            />
          </el-select>
        </el-form-item>

        <el-form-item label="详细地址" required>
          <el-input
            v-model="newAddress.address"
            placeholder="请输入详细地址"
            maxlength="50"
            style="width: 400px"
          />
        </el-form-item>
      </template>
    </el-form>
    <template #footer>
      <el-button type="primary" :loading="submitting" @click="handleConfirm">确定</el-button>
      <el-button @click="handleClose">关闭</el-button>
    </template>
  </el-dialog>
</template>

<script setup lang="ts">
import { ref, reactive, watch, computed } from 'vue'
import { ElMessage } from 'element-plus'
import { ShopAddressGetListAPI, ShopAddressEditAPI } from '@/views/ShopAddress/api'
import { RegionGetProvincesAPI } from '@/api/general'
import store from '@/store'
interface Props {
  visible: boolean
  returnId: number
  mallId: number
  shopId: number
  isPclOrder?: boolean
}

interface Emits {
  (e: 'update:visible', value: boolean): void
  (e: 'confirm', data: { shopAddressID: number; newAddress?: any; addressType: number }): void
}

interface AddressOption {
  id: number
  label: string
}

interface Region {
  id: number
  name: string
}

const props = defineProps<Props>()
const emit = defineEmits<Emits>()

const formRef = ref()
const dialogVisible = ref(false)
const addressType = ref(1)
const submitting = ref(false)
const shopAddressList = ref<AddressOption[]>([])
const provinceList = ref<Region[]>([])
const cityList = ref<Region[]>([])
const districtList = ref<Region[]>([])
const townList = ref<Region[]>([])

const formData = reactive({
  shopAddressID: null,
})

const newAddress = reactive({
  contact: '',
  contactType: 1,
  contactNumber: '',
  provinceID: 0,
  cityID: 0,
  districtID: 0,
  townID: 0,
  address: '',
})

const shopAddressUrl = computed(() => `${config.local}/a/shopping/ShopAddress/Edit?shopID=${props.shopId}&mallId=${store.getters.mallId}`)

watch(
  () => props.visible,
  async (val) => {
    dialogVisible.value = val
    if (val) {
      addressType.value = 1
      formData.shopAddressID = null
      newAddress.contact = ''
      newAddress.contactType = 1
      newAddress.contactNumber = ''
      newAddress.provinceID = 0
      newAddress.cityID = 0
      newAddress.districtID = 0
      newAddress.townID = 0
      newAddress.address = ''
      cityList.value = []
      districtList.value = []
      townList.value = []

      if (!props.isPclOrder) {
        await loadShopAddressList()
      }
      await loadRegions(0, 1)
    }
  }
)

watch(dialogVisible, (val) => {
  if (!val) emit('update:visible', false)
})

const loadShopAddressList = async () => {
  try {
    const res: any = await ShopAddressGetListAPI({ MallID: props.mallId, ShopID: props.shopId, PageSize: 999 })
    if (res?.Code === 1 && res?.Data?.ShopAddressList) {
      shopAddressList.value = res.Data.ShopAddressList.map((a: any) => ({
        id: a.ID,
        label: `【${a.Contact} 收】${a.Province || ''}${a.City || ''}${a.District || ''}${a.Town || ''}${a.Address || ''}  ${a.Mobile || a.Phone || ''}`,
      }))
    } else {
      shopAddressList.value = []
    }
  } catch {
    shopAddressList.value = []
  }
}

const loadRegions = async (parentId: number, depth: number) => {
  try {
    const res: any = await RegionGetProvincesAPI({ parentId, depth })
    const list: Region[] = (res?.regionList || res?.Data?.regionList || []).map((r: any) => ({
      id: r.ID,
      name: r.Name,
    }))
    if (depth === 1) provinceList.value = list
    else if (depth === 2) cityList.value = list
    else if (depth === 3) districtList.value = list
    else if (depth === 4) townList.value = list
  } catch { /* silent */ }
}

const handleProvinceChange = async () => {
  newAddress.cityID = 0
  newAddress.districtID = 0
  newAddress.townID = 0
  cityList.value = []
  districtList.value = []
  townList.value = []
  if (newAddress.provinceID) await loadRegions(newAddress.provinceID, 2)
}

const handleCityChange = async () => {
  newAddress.districtID = 0
  newAddress.townID = 0
  districtList.value = []
  townList.value = []
  if (newAddress.cityID) await loadRegions(newAddress.cityID, 3)
}

const handleDistrictChange = async () => {
  newAddress.townID = 0
  townList.value = []
  if (newAddress.districtID) await loadRegions(newAddress.districtID, 4)
}

const handleAddressTypeChange = () => {
  formData.shopAddressID = null
}

const handleConfirm = async () => {
  if (addressType.value === 1) {
    if (!formData.shopAddressID || formData.shopAddressID <= 0) {
      ElMessage.warning('请选择已有地址')
      return
    }
    emit('confirm', { shopAddressID: formData.shopAddressID, addressType: 1 })
    return
  }

  if (!newAddress.contact) { ElMessage.warning('请输入联系人'); return }
  if (!newAddress.contactNumber) { ElMessage.warning('请输入联系方式'); return }
  if (!newAddress.provinceID || !newAddress.cityID || !newAddress.districtID) {
    ElMessage.warning('请选择完整的省市区信息')
    return
  }
  if (!newAddress.address) { ElMessage.warning('请输入详细地址'); return }

  submitting.value = true
  try {
    const body: any = {
      MallID: props.mallId,
      ShopID: props.shopId,
      Contact: newAddress.contact,
      Address: newAddress.address,
      ProvinceID: newAddress.provinceID,
      CityID: newAddress.cityID,
      DistrictID: newAddress.districtID,
      TownID: newAddress.townID || 0,
    }
    if (newAddress.contactType === 1) body.Mobile = newAddress.contactNumber
    else body.Phone = newAddress.contactNumber

    const res: any = await ShopAddressEditAPI(body)
    if (res?.success || res?.Code === 1) {
      const newId = res?.id || res?.Data?.ID || 0
      emit('confirm', { shopAddressID: newId, addressType: 2, newAddress: { ...newAddress } })
    } else {
      ElMessage.error(res?.err || res?.Message || '新建地址保存失败')
    }
  } catch {
    ElMessage.error('新建地址保存失败，请重试')
  } finally {
    submitting.value = false
  }
}

const handleClose = () => {
  dialogVisible.value = false
}
</script>
