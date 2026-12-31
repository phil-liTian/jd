<template>
  <el-dialog
    v-model="showDialog"
    title="编辑商品渠道"
    width="600px"
    :close-on-click-modal="false"
    @close="handleClose"
  >
    <el-form ref="formRef" :model="form" :rules="rules" label-width="140px">
      <el-alert
        v-if="isGroup"
        title="提示：可以为集团商品分配不同的渠道，不同渠道的商品可关联不同的物流模版和商品抽佣比例"
        type="error"
        :closable="false"
        style="margin-bottom: 20px"
      />

      <el-form-item label="渠道名称" prop="Name">
        <el-input
          v-model="form.Name"
          placeholder="请输入渠道名称"
          maxlength="20"
          show-word-limit
          style="width: 400px"
        />
      </el-form-item>

      <el-form-item label="选择运费模板" prop="DeliverTemplateID">
        <el-select
          v-model="form.DeliverTemplateID"
          placeholder="请选择运费模板"
          filterable
          style="width: 400px"
        >
          <el-option
            v-for="item in deliverTemplates"
            :key="item.ID"
            :label="item.Name"
            :value="item.ID"
          />
        </el-select>
      </el-form-item>

      <el-form-item label="运费模板类型" prop="SourceType">
        <el-radio-group v-model="form.SourceType" @change="handleSourceTypeChange">
          <el-radio v-if="isGroup" value="1" label="集团" />
          <el-radio v-else value="1" label="猫酷平台" />
          <el-radio v-if="!isGroup" value="2" label="京东江湖" />
          <el-radio v-if="!isGroup" value="3" label="京东开普勒" />
          <el-radio v-if="!isGroup" value="5" label="享库存" />
          <el-radio v-if="!isGroup" value="6" label="JDVOP" />
          <el-radio v-if="!isGroup" value="7" label="京东国际（海库）" />
          <el-radio v-if="!isGroup" value="8" label="京东全球购" />
          <el-radio v-if="!isGroup" value="12" label="虚拟商品(橙券)" />
          <el-radio v-if="!isGroup" value="13" label="虚拟商品(京东菁选)" />
        </el-radio-group>
      </el-form-item>

      <div v-if="showCrossBorder">
        <el-form-item label="是否跨境交易" prop="IsCrossBorderTran">
          <el-radio-group v-model="form.IsCrossBorderTran">
            <el-radio :label="true">是</el-radio>
            <el-radio :label="false">否</el-radio>
          </el-radio-group>
        </el-form-item>

        <template v-if="form.IsCrossBorderTran">
          <el-form-item label="平台海关备案编号" prop="PlatformCustomsRecordNo">
            <el-input
              v-model="form.PlatformCustomsRecordNo"
              placeholder="请输入平台海关备案编号"
              maxlength="60"
              style="width: 400px"
            />
          </el-form-item>
          <el-form-item label="平台海关备案名称" prop="PlatformCustomsRecordName">
            <el-input
              v-model="form.PlatformCustomsRecordName"
              placeholder="请输入平台海关备案名称"
              maxlength="60"
              style="width: 400px"
            />
          </el-form-item>
        </template>
      </div>

      <el-form-item label="备注" prop="Comment">
        <el-col>
          <el-input
            v-model="form.Comment"
            type="textarea"
            :rows="6"
            maxlength="200"
            show-word-limit
            style="width: 400px"
            @input="handleCommentInput"
          />
          <el-text type="info">{{ commentLength }}/200</el-text>
        </el-col>
      </el-form-item>
    </el-form>

    <template #footer>
      <el-button @click="handleClose">取消</el-button>
      <el-button type="primary" :loading="submitting" @click="handleSubmit">
        提交
      </el-button>
    </template>
  </el-dialog>
</template>

<script lang="ts" setup>
import { ref, reactive, computed, watch } from 'vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import { useStore } from 'vuex'
import { getDeliverTemplates, getGroupDeliverTemplates, addUpdateChannel, addUpdateGroupChannel, getChannelList, getGroupChannelList } from '../api'
import { ProductSource3TP, type DeliverTemplateByTierTypeModel, type ProductChannelModel } from '../etypes'

interface Emits {
  (e: 'success'): void
}

const emit = defineEmits<Emits>()

const store = useStore()
const formRef = ref()
const isGroup = computed(() => !!store.getters.groupId)
const showDialog = ref(false)

// 表单数据
const form = reactive({
  ID: 0,
  Name: '',
  DeliverTemplateID: 0,
  SourceType: String(isGroup.value ? 1 : 1),
  Comment: '',
  IsCrossBorderTran: false,
  PlatformCustomsRecordNo: '',
  PlatformCustomsRecordName: '',
  GroupID: store.getters.groupId || 0,
  UpdateTime: ''
})

// 运费模板列表
const deliverTemplates = ref<DeliverTemplateByTierTypeModel[]>([])
const submitting = ref(false)
const commentLength = ref(0)
const lastDeliverID = ref(0)

// 是否显示跨境交易配置
const showCrossBorder = computed(() => {
  return form.SourceType === '7' || form.SourceType === '8'
})

// 表单验证规则
const rules = {
  Name: [
    { required: true, message: '请输入渠道名称', trigger: 'blur' },
    { max: 20, message: '渠道名称不能超过20个字符', trigger: 'blur' }
  ],
  DeliverTemplateID: [
    { required: true, message: '请选择运费模板', trigger: 'change' }
  ],
  SourceType: [
    { required: true, message: '请选择运费模板类型', trigger: 'change' }
  ],
  Comment: [
    { max: 200, message: '备注不能超过200个字符', trigger: 'blur' }
  ]
}

// 加载渠道详情
const loadChannelDetail = async (channelId: number) => {
  try {
    const res = isGroup.value
      ? await getGroupChannelList({ id: channelId, PageIndex: 1, GroupID: store.getters.groupId })
      : await getChannelList({ id: channelId, PageIndex: 1 })
    if (res.Code === 1 && res.Data?.ProductChannels?.length > 0) {
      const channel = res.Data.ProductChannels[0]
      form.ID = channel.ID
      form.Name = channel.Name
      form.DeliverTemplateID = channel.DeliverTemplateID
      form.SourceType = String(channel.SourceType) // 转换为字符串以匹配 el-radio 的 value 属性
      form.Comment = channel.Comment || ''
      form.IsCrossBorderTran = channel.IsCrossBorderTran || false
      form.PlatformCustomsRecordNo = channel.PlatformCustomsRecordNo || ''
      form.PlatformCustomsRecordName = channel.PlatformCustomsRecordName || ''
      form.UpdateTime = channel.UpdateTime || ''
      lastDeliverID.value = channel.DeliverTemplateID
      commentLength.value = (channel.Comment || '').length
      return true
    }
    return false
  } catch (error) {
    ElMessage.error('获取渠道详情失败')
    return false
  }
}

// 加载运费模板
const loadDeliverTemplates = async () => {
  try {
    const res = isGroup.value
      ? await getGroupDeliverTemplates(store.getters.groupId)
      : await getDeliverTemplates()
    if (res.Code === 1) {
      deliverTemplates.value = res.Data || []
      // 根据来源类型过滤
      if (!isGroup.value && (form.SourceType === '2' || form.SourceType === '3' || form.SourceType === '8' || form.SourceType === '6')) {
        deliverTemplates.value = deliverTemplates.value.filter((item) =>
          item.TransportFormTypeList.includes(1)
        )
      } else if (!isGroup.value) {
        deliverTemplates.value = deliverTemplates.value.filter((item) =>
          !item.TransportFormTypeList.includes(1)
        )
      }
    }
  } catch (error) {
    ElMessage.error('获取运费模板失败')
  }
}

// 来源类型改变
const handleSourceTypeChange = () => {
  form.DeliverTemplateID = 0
  loadDeliverTemplates()
}

// 备注输入处理
const handleCommentInput = () => {
  commentLength.value = form.Comment?.length || 0
}

// 提交
const handleSubmit = async () => {
  if (!formRef.value) return

  await formRef.value.validate(async (valid: boolean) => {
    if (!valid) return

    // 运费模板变更提示
    if (lastDeliverID.value > 0 && lastDeliverID.value !== form.DeliverTemplateID) {
      try {
        await ElMessageBox.confirm(
          '更改渠道运费模板后，所有关联该渠道的商品物流信息同步更改，请谨慎操作！',
          '提示',
          {
            confirmButtonText: '确定修改',
            cancelButtonText: '取消',
            type: 'warning'
          }
        )
      } catch {
        return
      }
    }

    submitting.value = true
    try {
      // 将 SourceType 转换回数字类型
      const submitData = {
        ...form,
        SourceType: Number(form.SourceType)
      }
      const apiFunc = isGroup.value ? addUpdateGroupChannel : addUpdateChannel
      const res = await apiFunc(submitData)
      if (res.Code === 1) {
        ElMessage.success('编辑成功')
        emit('success')
        handleClose()
      } else {
        ElMessage.error(res.Message || '编辑失败')
      }
    } catch (error) {
      ElMessage.error('编辑失败')
    } finally {
      submitting.value = false
    }
  })
}

// 关闭弹窗
const handleClose = () => {
  showDialog.value = false
  resetForm()
}

// 重置表单
const resetForm = () => {
  form.ID = 0
  form.Name = ''
  form.DeliverTemplateID = 0
  form.SourceType = String(isGroup.value ? 1 : 1)
  form.Comment = ''
  form.IsCrossBorderTran = false
  form.PlatformCustomsRecordNo = ''
  form.PlatformCustomsRecordName = ''
  form.UpdateTime = ''
  commentLength.value = 0
  lastDeliverID.value = 0
  formRef.value?.resetFields()
}

// 打开弹窗
const open = async (channelId: number) => {
  // 先调用接口获取详情
  const success = await loadChannelDetail(channelId)
  if (success) {
    // 加载运费模板
    await loadDeliverTemplates()
    // 显示弹框
    showDialog.value = true
  }
}

// 暴露方法给父组件
defineExpose({
  open
})
</script>