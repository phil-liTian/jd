<template>
  <el-dialog v-model="showProxy" title="自提点地址管理" width="80%" :close-on-click-modal="false">
    <el-form :inline="true" :model="pickUpForm">
      <el-form-item>
        <el-select
          style="width: 200px"
          v-model="pickUpForm.ProvinceID"
          placeholder="请选择省/市/区"
          clearable
          filterable
          @change="handlePickUpProvinceChange"
        >
          <el-option v-for="province in provinceList" :key="province.ID" :label="province.Name" :value="province.ID" />
        </el-select>
      </el-form-item>
      <el-form-item>
        <el-select
          style="width: 200px"
          v-if="pickUpForm.ProvinceID"
          v-model="pickUpForm.CityID"
          placeholder="请选择市"
          clearable
          filterable
          @change="handlePickUpCityChange"
        >
          <el-option v-for="city in pickUpCityList" :key="city.ID" :label="city.Name" :value="city.ID" />
        </el-select>
      </el-form-item>
      <el-form-item>
        <el-select
          style="width: 200px"
          v-if="pickUpForm.CityID"
          v-model="pickUpForm.DistrictID"
          placeholder="请选择区"
          clearable
          filterable
        >
          <el-option
            v-for="district in pickUpDistrictList"
            :key="district.ID"
            :label="district.Name"
            :value="district.ID"
          />
        </el-select>
      </el-form-item>
      <el-form-item>
        <el-input
          v-model="pickUpForm.Address"
          placeholder="请填写自提点的具体地址，5-40字以内"
          maxlength="40"
          clearable
          style="width: 300px"
        />
      </el-form-item>
      <el-form-item>
        <el-button v-if="pickUpForm.ID > 0" type="primary" @click="handleUpdatePickUp">保存</el-button>
        <el-button v-else type="primary" @click="handleAddPickUp">添加</el-button>
        <el-button v-if="pickUpForm.ID > 0" @click="handleCancelPickUp">取消</el-button>
      </el-form-item>
    </el-form>
    <div class="pick-up-list">
      <div v-for="(point, index) in pickUpPointList" :key="point.ID" class="pick-up-item">
        <span>
          地址{{ index + 1 }}：{{ point.PText }} {{ point.CText }} {{ point.AText }}
          {{ point.Address }}
        </span>
        <el-space>
          <el-button type="primary" plain size="small" @click="handleEditPickUp(point)">编辑</el-button>
          <el-button type="danger" plain size="small" :icon="Delete" @click="handleDeletePickUp(point)">删除</el-button>
        </el-space>
      </div>
    </div>
    <template #footer>
      <el-button @click="showProxy = false">取消</el-button>
    </template>
  </el-dialog>
</template>

<script setup lang="ts">
import { ref, reactive, watch } from 'vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import { Delete } from '@element-plus/icons-vue'
import * as API from '../api'
import type { City, District, PickUpPoint } from '../etypes'
import { RegionGetProvincesAPI } from '@/api/general'
import store from '@/store'

const props = defineProps({
  show: Boolean,
  shopId: {
    type: Number,
    default: 0,
  },
  provinceList: {
    type: Array as () => { ID: number; Name: string }[],
    default: () => [],
  },
})

const emit = defineEmits(['update:show'])
const showProxy = useVModel(props, 'show', emit)

const pickUpForm = reactive({
  ID: 0,
  ProvinceID: undefined as number | undefined,
  CityID: undefined as number | undefined,
  DistrictID: undefined as number | undefined,
  Address: '',
  MallID: store.getters.mallId,
  ShopID: props.shopId,
  GroupID: store.getters.groupId,
})

const pickUpCityList = ref<City[]>([])
const pickUpDistrictList = ref<District[]>([])
const pickUpPointList = ref<PickUpPoint[]>([])

// 弹窗打开时加载列表
watch(showProxy, (val) => {
  if (val) {
    pickUpForm.ShopID = props.shopId
    getPickUpPointList()
  }
})

// 省份改变
const handlePickUpProvinceChange = async (provinceID: number, type?: string) => {
  if (type !== 'api') {
    pickUpForm.CityID = undefined
    pickUpForm.DistrictID = undefined
    pickUpCityList.value = []
    pickUpDistrictList.value = []
  }
  if (provinceID) {
    try {
      const res: any = await RegionGetProvincesAPI({ depth: 2, parentID: provinceID })
      if (res.Code === 1) {
        pickUpCityList.value = res.Data?.Shens || []
      }
    } catch (error) {
      console.error('获取城市列表失败', error)
    }
  }
}

// 城市改变
const handlePickUpCityChange = async (cityID: number, type?: string) => {
  if (type !== 'api') {
    pickUpForm.DistrictID = undefined
    pickUpDistrictList.value = []
  }
  if (cityID) {
    try {
      const res: any = await RegionGetProvincesAPI({ depth: 3, parentID: cityID })
      if (res.Code === 1) {
        pickUpDistrictList.value = res.Data?.Qus || []
      }
    } catch (error) {
      console.error('获取区县列表失败', error)
    }
  }
}

// 获取自提点列表
const getPickUpPointList = async () => {
  try {
    const res: any = await API.DeliverTemplateGetPickUpListAPI({
      MallID: store.getters.mallId,
      ShopID: props.shopId,
      mgroupId: store.getters.groupId,
    })
    if (res.Code === 1) {
      pickUpPointList.value = res.Data || []
    }
  } catch (error) {
    console.error('获取自提点列表失败', error)
  }
}

// 添加自提点
const handleAddPickUp = async () => {
  if (!pickUpForm.ProvinceID || !pickUpForm.CityID || !pickUpForm.DistrictID || !pickUpForm.Address) {
    ElMessage.warning('请完整填写自提点信息')
    return
  }
  try {
    const res: any = await API.DeliverTemplateSavePickUpAPI({mallID:store.getters.mallId,ShopID:store.getters.shopId,GroupID:store.getters.groupId, PID:pickUpForm.ProvinceID,CID:pickUpForm.CityID,AID:pickUpForm.DistrictID,Address:pickUpForm.Address, ID: 0,OperateID:store.getters.userInfo.ID ,Operator:store.getters.userInfo.Name})
    if (res.Code === 1) {
      ElMessage.success('添加成功')
      getPickUpPointList()
      handleCancelPickUp()
    } else {
      ElMessage.error(res.Message || '添加失败')
    }
  } catch (error) {
    ElMessage.error('添加失败')
  }
}

// 更新自提点
const handleUpdatePickUp = async () => {
  if (!pickUpForm.ProvinceID || !pickUpForm.CityID || !pickUpForm.DistrictID || !pickUpForm.Address) {
    ElMessage.warning('请完整填写自提点信息')
    return
  }
  try {
    const res: any = await API.DeliverTemplateSavePickUpAPI({mallID:store.getters.mallId,ShopID:store.getters.shopId,GroupID:store.getters.groupId, PID:pickUpForm.ProvinceID,CID:pickUpForm.CityID,AID:pickUpForm.DistrictID,Address:pickUpForm.Address,ID:pickUpForm.ID,OperateID:store.getters.userInfo.ID,Operator:store.getters.userInfo.Name })
    if (res.Code === 1) {
      ElMessage.success('保存成功')
      getPickUpPointList()
      handleCancelPickUp()
    } else {
      ElMessage.error(res.Message || '保存失败')
    }
  } catch (error) {
    ElMessage.error('保存失败')
  }
}

// 编辑自提点
const handleEditPickUp = async (point: PickUpPoint) => {
  pickUpForm.ID = point.ID
  pickUpForm.ProvinceID = point.PID
  pickUpForm.CityID = point.CID
  pickUpForm.DistrictID = point.AID
  pickUpForm.Address = point.Address
  if (point.PID) {
    await handlePickUpProvinceChange(point.PID, 'api')
  }
  if (point.CID) {
    await handlePickUpCityChange(point.CID, 'api')
  }
}

// 删除自提点
const handleDeletePickUp = async (point: PickUpPoint) => {
  try {
    const checkRes: any = await API.DeliverTemplatePickUpConfigIsBindAPI({
      mallID: store.getters.mallId,
      pickUpConfigID: point.ID,
      groupID: store.getters.groupId,
    })
    const confirmMessage = checkRes.Data ? '当前提货点已关联了商品，是否确定删除？' : '确认删除该自提点？'
    await ElMessageBox.confirm(confirmMessage, '提示', {
      confirmButtonText: '确定',
      cancelButtonText: '取消',
      type: 'warning',
    })
    const res: any = await API.DeliverTemplateDeletePickUpAPI({
      PickUpConfigID: point.ID,
      mallID: store.getters.mallId,
      shopID: props.shopId,
      groupId: store.getters.groupId,
    })
    if (res.Code === 1) {
      ElMessage.success('删除成功')
      getPickUpPointList()
    } else {
      ElMessage.error(res.Message || '删除失败')
    }
  } catch (error) {
    if (error !== 'cancel') {
      ElMessage.error('删除失败')
    }
  }
}

// 取消编辑
const handleCancelPickUp = () => {
  pickUpForm.ID = 0
  pickUpForm.ProvinceID = undefined
  pickUpForm.CityID = undefined
  pickUpForm.DistrictID = undefined
  pickUpForm.Address = ''
  pickUpCityList.value = []
  pickUpDistrictList.value = []
}
</script>

<style scoped lang="scss">
.pick-up-list {
  margin-top: 20px;
  max-height: 300px;
  overflow-y: auto;
}

.pick-up-item {
  display: flex;
  justify-content: space-between;
  align-items: center;
  padding: 10px 12px;
  margin-bottom: 10px;
  background-color: #f5f7fa;
  border-radius: 4px;
}

.pick-up-item span {
  color: #303133;
}
</style>