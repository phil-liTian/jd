<template>
  <el-dialog
    v-model="otherStatus"
    :title="type==='update'?'物品状态变更':type==='cancel'?'取消登记':'取消原因'"
    width="500"
    @close="onClose"
    destroy-on-close
  >
    <template v-if="type === 'update'">
      <!-- 物品变更 -->
      <div class="form-style">
        <div class="left">
          当前失物状态:
        </div>
        <div class="right">
          <el-select v-model="lostArticleStatus">
            <el-option
              label="已找到"
              :value="1"
            />
            <el-option
              label="未找到"
              :value="-1"
            />
          </el-select>
        </div>
      </div>
    </template>
    <template v-else>
      <!-- 取消登记 -->
      <div class="form" v-if="type==='cancel'">
        <el-form
          ref="ruleFormRef"
          :model="cancelForm"
          :rules="rules"
          label-width="auto"
        >
          <el-form-item
            label="确定取消当前失物登记？"
            prop="reason"
          >
            <el-input
              v-model="cancelForm.reason"
              :rows="4"
              type="textarea"
              placeholder="请输入取消原因"
            />
          </el-form-item>
        </el-form>
      </div>
      <div v-else>
        <el-input
          v-model="infoData.remark"
          :rows="4"
          disabled
          type="textarea"
          />
      </div>
    </template>
    <template #footer>
      <div class="dialog-footer">
        <el-button
          round
          @click="otherStatus = false"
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
<script lang="ts" setup>
import { ref } from 'vue'
import http from '@/api/lostProperty'
const otherStatus = defineModel<boolean>('show')
const emit = defineEmits(['onSubmitAfter'])
const cancelForm= ref({
    reason: ''
})
const lostArticleStatus = ref(-1)
const props = defineProps({
  infoData: {
    type: Object,
    required: true
  },
  type: {
    type: String,
    default: 'update' // 'update' or 'cancel'
  }
})
const rules = {
  reason: { required: true, message: '请输入取消原因', trigger: 'blur' },
}

watch(otherStatus,(v)=>{
  if(v){
    if(props.type === 'update'){
      lostArticleStatus.value = props.infoData.lostArticleStatus
    }
  }
})
const loading = ref(false)
const ruleFormRef = ref(null)
const onSubmit = async ()=> {
  if(props.type === 'update') {
    // 处理物品状态更新逻辑
    try{
      const params = {
        id: props.infoData.id,
        lostArticleStatus: lostArticleStatus.value
      }
      loading.value = true;
      await http.requestPostUpdateLost(params)
     
      
      emit('onSubmitAfter');
      otherStatus.value = false;
    }finally{
      loading.value = false;
    }
  } else {
    // 处理取消登记逻辑
    ruleFormRef.value.validate(async (valid) => {
      if (valid) {
        // 提交取消登记请求
        console.log(valid)
        loading.value = true;
        try{
          await http.requestPostCancelLost({
            id: props.infoData.id,
            remark: cancelForm.value.reason
          })
          emit('onSubmitAfter');
          otherStatus.value = false;
        }
        finally{
          loading.value = false;
        }
      }
    })
  }
}

  const onClose=()=>{
    cancelForm.value.reason = ''
  }
</script>
<style scoped lang="scss">
.form-style{
  .left{
    margin-bottom: 20px;
  }
}
</style>