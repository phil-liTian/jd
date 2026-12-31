<template>
  <el-card >
    <div class="mb-4">
      <strong style="font-size: 20px">退款中心</strong>
    </div>
    <el-divider></el-divider>
    <div class="mb-4">
      <h4>手动退款</h4>
      <el-text type="danger">
        注：
        <br />1、该功能不涉及到第三方退款流程，比如京东开普勒，享库存，昂捷订单除外；
        <br />2、退款不退运费，涉及到运费需要单独处理；
        <br />3、针对海库订单，可以退款，但是最好提前与海库侧确认订单能否取消，一般海库订单2个小时后才会在第三方创建订单，一旦创建订单成功，就无法退款或售后
        <br />4、针对券商品，该退款不会更新券的状态，如需需要单独处理
        <br />5、请谨慎处理，如有疑问请联系研发（咚咚：nixiaodong3）
      </el-text>
    </div>
    <el-divider></el-divider>
    <el-form ref="formRef" :model="form" label-width="120px" size="large">
      <el-row :gutter="20">
        <el-col :span="20">
          <el-form-item label="订单号" required>
            <el-input v-model.trim="form.orderNo" placeholder="请输入订单号" clearable style="width: 400px">
              <template #append>
                <el-button @click="handleGetOrderProduct">获取商品</el-button>
              </template>
            </el-input>
          </el-form-item>
        </el-col>
      </el-row>
      <el-row :gutter="20">
        <el-col :span="20">
          <el-form-item label="选择退款商品">
            <el-radio-group v-model="form.orderDetailId" @change="handleRadioChange">
              <el-radio v-for="item in productList" :key="item.OrderDetailId" :label="item.OrderDetailId">
                {{ item.ProductName }}
                <br />
                ({{ item.ProductSpecCode }}-{{ item.PropertyValueNames }})
              </el-radio>
            </el-radio-group>
          </el-form-item>
        </el-col>
      </el-row>
      <el-row :gutter="20">
        <el-col :span="20">
          <el-form-item label="商品数量">
            <el-input-number v-model="form.qty" :min="0" label="数量" style="width: 400px" />
          </el-form-item>
        </el-col>
      </el-row>
      <el-row :gutter="20">
        <el-col :span="20">
          <el-form-item label="退款原因">
            <el-input
              v-model.trim="form.reason"
              type="textarea"
              :rows="2"
              placeholder="退款原因"
              clearable
              style="width: 400px"
            />
          </el-form-item>
        </el-col>
      </el-row>
      <el-form-item>
        <el-row :gutter="20">
          <el-col :span="8">
            <el-button size="default"  type="primary" :loading="loading" @click="handleRefund">
              退款
            </el-button>
          </el-col>
          <el-col :span="8">
            <el-button size="default" round :loading="loading" @click="handleRefundPostFee">
              退运费（需先退款，再退运费）
            </el-button>
          </el-col>
        </el-row>
      </el-form-item>
    </el-form>
  </el-card>
</template>

<script lang="ts" setup>
import { ref, reactive } from 'vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import  checkPermission  from '@/utils/permission'
import { getOrderProduct, refundByHand, refundPostFee } from './api'
import type { RefundForm, OrderProduct } from './etypes'

const loading = ref(false)
const formRef = ref()
const productList = ref<OrderProduct[]>([])

const form = reactive<RefundForm>({
  orderNo: '',
  reason: '',
  orderDetailId: '',
  qty: 0
})

// 选择商品时更新数量
const handleRadioChange = () => {
  const selectedProduct = productList.value.find((item) => item.OrderDetailId === form.orderDetailId)
  if (selectedProduct) {
    form.qty = selectedProduct.Qty
  }
}

// 获取商品列表
const handleGetOrderProduct = async () => {
  if (!form.orderNo) {
    ElMessage.error('请先输入订单编号')
    return
  }

  try {
    const result:any = await getOrderProduct(form.orderNo)
    if (result?.Code === 1) {
      productList.value = result.Data || []
      if (productList.value.length === 0) {
        ElMessage.warning('未找到订单商品信息')
      }
    } else {
      ElMessage.error(result?.Message || '获取商品信息失败')
    }
  } catch (error) {
    ElMessage.error('获取商品信息失败')
  }
}

// 手动退款
const handleRefund = async () => {
  if (!form.orderNo) {
    ElMessage.error('请输入订单编号')
    return
  }
  if (!form.reason) {
    ElMessage.error('请输入退款原因')
    return
  }
  if (!form.orderDetailId) {
    ElMessage.error('请选择退款商品')
    return
  }

  if (loading.value) {
    ElMessage.warning('正在执行中....')
    return
  }

  try {
    await ElMessageBox.confirm(
      '强制退款会直接触发系统自动退款流程，不会征求用户意见，需要谨慎操作?',
      '提示',
      {
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        type: 'warning'
      }
    )

    loading.value = true
    const result = await refundByHand(form)
    if (result?.Code === 1) {
      ElMessage.success('操作成功')
      // 重置表单
      form.orderNo = ''
      form.reason = ''
      form.orderDetailId = ''
      form.qty = 0
      productList.value = []
    } else {
      ElMessage.error(result?.Message || '操作失败')
    }
  } catch (error) {
    // 用户取消操作
  } finally {
    loading.value = false
  }
}

// 退运费
const handleRefundPostFee = async () => {
  if (!form.orderNo) {
    ElMessage.error('请输入订单编号')
    return
  }
  if (!form.reason) {
    ElMessage.error('请输入退款原因')
    return
  }
  if (!form.orderDetailId) {
    ElMessage.error('请选择退款商品')
    return
  }

  if (loading.value) {
    ElMessage.warning('正在执行中....')
    return
  }

  try {
    await ElMessageBox.confirm(
      '强制退运费会直接触发系统自动退款流程，不会征求用户意见，需要谨慎操作?',
      '提示',
      {
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        type: 'warning'
      }
    )

    loading.value = true
    const result = await refundPostFee(form)
    if (result?.Code === 1) {
      ElMessage.success('操作成功')
      // 重置表单
      form.orderNo = ''
      form.reason = ''
      form.orderDetailId = ''
      form.qty = 0
      productList.value = []
    } else {
      ElMessage.error(result?.Message || '操作失败')
    }
  } catch (error) {
    // 用户取消操作
  } finally {
    loading.value = false
  }
}

// 权限检查
if (!checkPermission('DevelopOperate')) {
  ElMessage.error('您没有权限访问此页面')
}
</script>

<style scoped lang="scss"></style>