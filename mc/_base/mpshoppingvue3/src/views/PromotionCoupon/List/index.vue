<template>
  <el-card >
     <h3>营销活动</h3>
    <el-divider />
    <el-form style="padding: 20px">
      <!-- 第一行活动卡片 -->
      <el-row :gutter="20">
        <el-col :span="8">

          <el-form-item class="activity-div" @click="gotoPage('PromotionCoupon-DiscountCouponList')">
            <el-image  src="https://i1.mallcoo.cn/sp_mall/8385kb2b-4656-499e-8b37-5dae3e6b1d81.png" alt="优惠券" class="activity-icon" />
            <div class="activity-content">
              <div class="activity-name">优惠券</div>
              <div class="activity-desc">用户下单时使用券实现订单立减或折扣优惠</div>
            </div>
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item class="activity-div" @click="gotoPage('Seckill-Index')">
            <el-image  src="https://i1.mallcoo.cn/sp_mall/8e81k928-4382-486a-bea3-4db74b0b992d.png" alt="秒杀" class="activity-icon" />
            <div class="activity-content">
              <div class="activity-name">秒杀</div>
              <div class="activity-desc">快速抢购引导顾客更多消费</div>
            </div>
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item class="activity-div" @click="gotoPage('MoneyOff-Index')">
            <el-image  src="https://i1.mallcoo.cn/sp_mall/8282k263-3e3b-4d2c-bff8-7d09bd186acd.png" alt="满减/满折" class="activity-icon" />
            <div class="activity-content">
              <div class="activity-name">满减/满折</div>
              <div class="activity-desc">满N元立减和打折优惠</div>
            </div>
          </el-form-item>
        </el-col>
         <el-col :span="8">
          <el-form-item v-if="mallConfig.IsOpenRebate" class="activity-div" @click="gotoPage('SCActivity-Index')">
            <el-image  src="https://i1.mallcoo.cn/sp_mall/8386k11b-ef23-40e6-a616-93bca7fe24b7.png" alt="补差" class="activity-icon" />
            <div class="activity-content">
              <div class="activity-name">补差</div>
              <div class="activity-desc">商场补贴商户，营销玩法更多元化</div>
            </div>
          </el-form-item>
          <el-form-item v-else class="activity-div activity-disabled" >
            <el-image  src="https://i1.mallcoo.cn/sp_mall/8386k11b-ef23-40e6-a616-93bca7fe24b7.png" alt="补差" class="activity-icon" />
            <div class="activity-content">
              <div class="activity-name">补差</div>
              <div class="activity-desc" style="color: red">需要开启分账才能使用补差功能</div>
            </div>
          </el-form-item>
        </el-col>
        <el-col v-if="hasGroupActivity" :span="8">
          <el-form-item class="activity-div" @click="gotoPage('GroupActivity-Index')">
            <el-image  src="https://i1.mallcoo.cn/sp_mall/8e8ck6a7-c6c5-454f-b3db-f7048b4cc9e3.png" alt="拼团" class="activity-icon" />
            <div class="activity-content">
              <div class="activity-name">拼团</div>
              <div class="activity-desc">用户开团后邀请好友拼团，提升转化和裂变</div>
            </div>
          </el-form-item>
        </el-col>
        <el-col v-if="hasDistribution" :span="8">
          <el-form-item class="activity-div" @click="gotoPage('DisActivity-Index')">
            <el-image  src="https://i1.mallcoo.cn/sp_mall/8d8ak1bd-7af1-4e4c-9e0b-1761f9767f52.png" alt="分销" class="activity-icon" />
            <div class="activity-content">
              <div class="activity-name">分销</div>
              <div class="activity-desc">鼓励店员及用户参与商品推广，带动商品销售</div>
            </div>
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item class="activity-div" @click="gotoPage('MemberActivity-Index')">
            <el-image  src="https://i1.mallcoo.cn/sp_mall/8d8akb8d-0771-4975-8270-e0bcf3eb1f50.png" alt="会员权益" class="activity-icon" />
            <div class="activity-content">
              <div class="activity-name">会员权益</div>
              <div class="activity-desc">充分利用会员权益，提升会员活跃和转化</div>
            </div>
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item class="activity-div" @click="gotoPage('PointsCash-Index')">
            <el-image  src="https://i1.mallcoo.cn/sp_mall/828dk997-3ba4-4372-8e42-fc820785beeb.png" alt="积分抵现" class="activity-icon" />
            <div class="activity-content">
              <div class="activity-name">积分抵现</div>
              <div class="activity-desc">积分抵现下单优惠，提升会员活跃和商品销售</div>
            </div>
          </el-form-item>
        </el-col>
      </el-row>

      <!-- 支持叠加优惠配置 -->
      <el-form-item v-if="checkPermission('DiscountOverlaySetting')">
        <div style="font-weight: 600;">支持叠加优惠</div>
        <el-switch
          v-model="foldBtnChecked"
          @change="handleFoldBtnChange"
          style="margin-left: 12px"
        />
        <div v-show="foldBtnChecked" style="padding-left: 10px">
          <el-checkbox v-model="couponAndMoneyOff" @change="handleSavePromotionFold">
            优惠券与满减
            <span style="color: red; font-size: 12px; margin-left: 5px">需要升级最新版小程序</span>
          </el-checkbox>
        </div>
      </el-form-item>
    </el-form>
  </el-card>
</template>

<script lang="ts" setup>
import { ref, computed, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import { ElMessage } from 'element-plus'
import store from '@/store'
import { savePromotionFold } from './api'
import type { MallConfig, SavePromotionFoldRequest } from './etypes'
import checkPermission from '@/utils/permission'

const router = useRouter()

// 商场配置
const mallConfig = ref<MallConfig>({
  MallID: 0,
  IsOpenRebate: false,
  CouponAndMoneyOff: false
})

// 叠加优惠开关
const foldBtnChecked = ref(false)
const couponAndMoneyOff = ref(false)

// 权限检查
const hasGroupActivity = computed(() => checkPermission('GroupActivityList'))
const hasDistribution = computed(() => checkPermission('DistributionActivityList'))

// 获取商场配置
const loadMallConfig = async () => {
  mallConfig.value = store.getters.mallConfig
  // CouponAndMoneyOff 是后端实际控制字段，总开关和子项保持同步
  foldBtnChecked.value = mallConfig.value.CouponAndMoneyOff
  couponAndMoneyOff.value = mallConfig.value.CouponAndMoneyOff
}

// 跳转到对应页面
const gotoPage = (name: string) => {
  router.push({
    name,
    query: {
      mallId: store.getters.mallId
    }
  })
}

// 叠加优惠开关变化
const handleFoldBtnChange = (val: boolean) => {
  // 总开关和 couponAndMoneyOff（优惠券与满减）子配置保持联动：
  // 关闭总开关时，所有子配置强制设为 false，并立即保存
  // 开启总开关时，不自动勾选子配置，交由用户手动勾选后保存
  if (!val) {
    couponAndMoneyOff.value = false
    handleSavePromotionFold()
  }
}

// 保存优惠叠加配置
const handleSavePromotionFold = async () => {
  try {
    const data: SavePromotionFoldRequest = {
      mallId: store.getters.mallId,
      couponAndMoneyOff: couponAndMoneyOff.value
    }
    const res = await savePromotionFold(data)
    if (res.Code === 1) {
      ElMessage.success('保存成功')
    } else {
      ElMessage.error(`保存失败：${res.Message}`)
    }
  } catch (error) {
    ElMessage.error('操作失败，请重试')
  }
}

onMounted(() => {
  loadMallConfig()
})
</script>

<style scoped lang="scss">
.activity-div {
  background-color: #f8f8f8;
  border-radius: 4px !important;
  padding: 20px;
  display: flex;
  align-items: center;
  cursor: pointer;
  transition: all 0.3s;

  &:hover {
    background-color: #f0f0f0;
    transform: translateY(-2px);
    box-shadow: 0 2px 8px rgba(0, 0, 0, 0.1);
  }

  &.activity-disabled {
    cursor: not-allowed;

    &:hover {
      transform: none;
      box-shadow: none;
    }
  }

  .activity-icon {
    width: 44px;
    height: 44px;
    margin-right: 10px;
  }

  .activity-content {
    flex: 1;

    .activity-name {
      color: #000;
      font-weight: 500;
      font-size: 18px;
      margin-bottom: 8px;
    }

    .activity-desc {
      font-size: 14px;
      color: #888;
      line-height: 1.5;
    }
  }
}
</style>