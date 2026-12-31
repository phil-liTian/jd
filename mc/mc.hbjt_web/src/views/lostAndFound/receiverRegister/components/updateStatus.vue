<template>
  <el-dialog
    v-model="show"
    title="状态变更"
    width="500"
    destroy-on-close
  >
    <jt-form
      ref="formRef"
      v-model:value="formData"
      :action-col-options="{ span: 4 }"
      :row-props="{ gutter: 30 }"
      :col-props="{ span: 20}"
      :form-config="{rules}"
      :form-items="updateStatusFormItems"
      :show-action-button-group="false"
    />
    
    <template #footer>
      <div class="dialog-footer">
        <el-button
          round
          @click="show = false"
        >
          取消
        </el-button>
        <el-button
          type="primary"
          round
          :loading="loading"
          @click="onSubmit"
        >
          确定
        </el-button>
      </div>
    </template>
  </el-dialog>
</template>


<script setup lang="ts">
import { toRefs, watch, reactive, ref,computed } from 'vue'
import { useUpdateStatusFormItems } from '../options'
import http from '@/api/lostProperty'
import type { FormInstance } from 'element-plus'
import type { StatusType } from '../type'
const show = defineModel<boolean>('show')
const props = defineProps<{
    statusData: StatusType
}>()
const emit = defineEmits<{
    (e: 'onSubmit'): void
}>()
const formRef = ref<FormInstance>()
const state = reactive({
    formData: {
      recruitmentStatus:''
    },
    RawRecruitmentStatus:{},
    loading:false
})
const { formData,loading,RawRecruitmentStatus } = toRefs(state)

const rules = reactive({
    recipientMobile: [
        { required: true, message: '请选择输入领取人手机号', trigger: 'blur' },
        { pattern:/^1[3-9]\d{9}$/,message:'手机号格式不正确',trigger: 'blur'}
    ]
})
watch(() => show.value, (v) => {
    if (v) {
        formData.value = JSON.parse(JSON.stringify(props.statusData))
        RawRecruitmentStatus.value = props.statusData.recruitmentStatus
    }
})
const onSubmit = async () => {
  try{
      await formRef.value.submit()
      let params = {}
      loading.value = true

      if(props.statusData.recruitmentStatus === 2){
        params = {
          recruitmentStatus:formData.value.recruitmentStatus,
           id:formData.value.id
        }
      }else{
        params = {
          recruitmentStatus:formData.value.recruitmentStatus,
          recipientMobile:formData.value.recipientMobile,
          recipient:formData.value.recipient,
          recipientNo:formData.value.recipientNo,
          recruitmentOrderNo:formData.value.recruitmentOrderNo,
          id:formData.value.id
        }
      }
      await http.requestPostUpdateRegistrationStatus(params)
      show.value = false
      emit('onSubmit')
  }finally{
    loading.value = false
  }
}
const updateStatusFormItems = computed(()=>useUpdateStatusFormItems(formData.value.recruitmentStatus,RawRecruitmentStatus.value))
</script>