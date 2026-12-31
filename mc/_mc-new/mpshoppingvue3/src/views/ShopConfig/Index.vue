<template>
  <div class="index-container">
    <el-card>
      <template #header>
        <span class="card-title">营销活动配置</span>
      </template>
      <el-form ref="formRef" :model="form" label-width="150px">
        <el-form-item label="配置商品会员折扣">
          <el-checkbox v-model="form.isOpenCLDiscount">开启折扣</el-checkbox>
          <span style="color: red; margin-left: 10px;">该功能仅支持新版微信小程序</span>
        </el-form-item>
        
        <template v-if="cardLevelModel.mallCardLevelList && cardLevelModel.mallCardLevelList.length > 0">
          <el-form-item 
            v-for="item in cardLevelModel.mallCardLevelList" 
            :key="'mall-' + item.id"
            :label="item.title"
          >
            <el-input-number 
              v-model="mallCardRateMap[item.id]" 
              :min="0.1" 
              :max="9.9" 
              :step="0.1" 
              :precision="1"
              placeholder="请输入折扣"
            />
            <span style="margin-left: 5px;">折</span>
          </el-form-item>
        </template>
        
        <template v-if="cardLevelModel.memberCardConfig && cardLevelModel.memberCardConfig.cardLevelList">
          <el-form-item 
            v-for="item in cardLevelModel.memberCardConfig.cardLevelList" 
            :key="'vip-' + item.id"
            :label="`${item.cardLevelName}（${cardLevelModel.memberCardConfig.name}）`"
          >
            <el-input-number 
              v-model="vipCardRateMap[item.id]" 
              :min="0.1" 
              :max="9.9" 
              :step="0.1" 
              :precision="1"
              placeholder="请输入折扣"
            />
            <span style="margin-left: 5px;">折</span>
          </el-form-item>
        </template>
        
        <el-form-item>
          <el-button type="primary" @click="handleSave">保存</el-button>
        </el-form-item>
      </el-form>
    </el-card>
  </div>
</template>

<script setup lang="ts">
import { ref, reactive, onMounted } from 'vue'
import { ElMessage } from 'element-plus'
import store from '@/store'
import { 
  ShopConfigGetShopMarketingConfigAPI, 
  ShopConfigSaveShopMarketingConfigAPI 
} from './api'
import type { ShopMarketingConfig, CardLevelModel } from './etypes'

defineOptions({
  name: 'ShopConfigIndex'
})

const formRef = ref()
const form = reactive<ShopMarketingConfig>({
  mallID: store.getters.mallId,
  shopID: undefined,
  isOpenCLDiscount: false,
  cardLevelDRConfigList: []
})

const cardLevelModel = reactive<CardLevelModel>({
  mallCardLevelList: [],
  memberCardConfig: undefined
})

const mallCardRateMap = ref<Record<number, number | string>>({})
const vipCardRateMap = ref<Record<number, number | string>>({})

const fetchData = async () => {
  try {
    const res: any = await ShopConfigGetShopMarketingConfigAPI(form.mallID!, form.shopID)
    if (res.Code === 1) {
      const data = res.Data
      form.isOpenCLDiscount = data.IsOpenCLDiscount || false
      
      if (data.CardLevelDRConfigList && data.CardLevelDRConfigList.length > 0) {
        data.CardLevelDRConfigList.forEach((item: any) => {
          const discountRate: number | string = item.DiscountRate < 1 ? item.DiscountRate * 10 : ''
          if (item.MembershipType === 0) {
            mallCardRateMap.value[parseInt(item.CardLevelID)] = discountRate
          } else if (item.MembershipType === 1) {
            vipCardRateMap.value[parseInt(item.CardLevelID)] = discountRate
          }
        })
      }
      
      if (data.MallCardLevelList) {
        cardLevelModel.mallCardLevelList = data.MallCardLevelList
      }
      if (data.MemberCardConfig) {
        cardLevelModel.memberCardConfig = data.MemberCardConfig
      }
    }
  } catch (error: any) {
    ElMessage.error(error?.message || '获取营销活动配置失败')
  }
}

const handleSave = async () => {
  const cardLevelDRConfigList: any[] = []
  
  Object.keys(mallCardRateMap.value).forEach(key => {
    const rate = mallCardRateMap.value[parseInt(key)]
    if (typeof rate === 'number' && rate > 0) {
      cardLevelDRConfigList.push({
        MembershipType: 0,
        CardLevelID: key,
        DiscountRate: rate / 10
      })
    }
  })
  
  Object.keys(vipCardRateMap.value).forEach(key => {
    const rate = vipCardRateMap.value[parseInt(key)]
    if (typeof rate === 'number' && rate > 0) {
      cardLevelDRConfigList.push({
        MembershipType: 1,
        CardLevelID: key,
        DiscountRate: rate / 10
      })
    }
  })
  
  form.cardLevelDRConfigList = cardLevelDRConfigList
  
  try {
    const res: any = await ShopConfigSaveShopMarketingConfigAPI(form)
    if (res.Code === 1) {
      ElMessage.success('保存成功')
    } else {
      ElMessage.error(res.Message || '保存失败')
    }
  } catch (error: any) {
    ElMessage.error(error?.message || '保存失败')
  }
}

onMounted(() => {
  fetchData()
})
</script>

<style scoped>
.index-container {
  padding: 20px;
}

.card-title {
  font-size: 16px;
  font-weight: bold;
}
</style>