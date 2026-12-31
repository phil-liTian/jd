<template>
  <div class="customer-detail-tab">
    <el-tabs v-model="activeTab" type="border-card" class="detail-sub-tabs">
      <el-tab-pane label="基本信息" name="basic">
        <BasicInfoTab :customer-info="customerInfo" />
      </el-tab-pane>
      <el-tab-pane v-if="checkPermission('API_customer_phone_change_query')" label="手机号变更记录" name="mobileChange" lazy>
        <MobileChangeRecordTab :customer-id="customerInfo?.id" :cust-prog-id="progId" />
      </el-tab-pane>
      <el-tab-pane v-if="checkPermission('API_customer_freeze_query')" label="冻结/解冻记录" name="freeze" lazy>
        <FreezeRecordTab :customer-id="customerInfo?.id" :cust-prog-id="progId" />
      </el-tab-pane>
      <el-tab-pane v-if="checkPermission('API_customer_external_binding_list')" label="外部系统绑定" name="externalBinding" lazy>
        <ExternalBindingTab :customer-id="customerInfo?.id" :cust-prog-id="progId" />
      </el-tab-pane>
      <el-tab-pane v-if="checkPermission('API_customer_profile_update_query')" label="资料更新记录" name="profileUpdate" lazy>
        <ProfileUpdateRecordTab :customer-id="customerInfo?.id" :cust-prog-id="progId" />
      </el-tab-pane>
    </el-tabs>
  </div>
</template>

<script setup lang="ts">
import { ref } from 'vue'
import type { CustomerDetail360 } from '../types'
import checkPermission from '@/utils/permission'
import BasicInfoTab from './detail-tabs/BasicInfoTab.vue'
import MobileChangeRecordTab from './detail-tabs/MobileChangeRecordTab.vue'
import FreezeRecordTab from './detail-tabs/FreezeRecordTab.vue'
import ExternalBindingTab from './detail-tabs/ExternalBindingTab.vue'
import ProfileUpdateRecordTab from './detail-tabs/ProfileUpdateRecordTab.vue'

defineProps<{ customerInfo?: CustomerDetail360; progId?: number | string }>()

const activeTab = ref('basic')
</script>