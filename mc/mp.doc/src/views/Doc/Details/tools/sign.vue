<template>
  <div class="signpage">
    <el-form :model="ruleForm" :rules="rules" ref="ruleFormRef" label-width="150px">
      <el-form-item label="PublicKey" prop="PublicKey">
        <el-input v-model="ruleForm.PublicKey" size="small" placeholder="请输入【公钥】"></el-input>
      </el-form-item>
      <el-form-item label="PrivateKey" prop="PrivateKey">
        <el-input v-model="ruleForm.PrivateKey" size="small" placeholder="请输入【私钥】"></el-input>
      </el-form-item>
      <el-form-item label="TimeStamp" prop="TimeStamp">
        <el-input v-model="ruleForm.TimeStamp" size="small" placeholder="请输入【时间戳】"></el-input>
      </el-form-item>
      <el-form-item label="Request Body json" prop="JsonData">
        <el-input v-model="ruleForm.JsonData" type="textarea" size="small" placeholder="请输入【完整Json格式字符串】"></el-input>
      </el-form-item>
      <el-form-item label="Sign">
        <el-input v-model="ruleForm.SignData" type="textarea" disabled></el-input>
      </el-form-item>
      <el-form-item>
        <el-button type="primary" @click="submitForm('ruleFormRef')">生成</el-button>
        <el-button @click="resetForm">清除结果</el-button>
      </el-form-item>
      <p style="color: red">
        注:入参为DateTime类型的时间字段请传UTC格式字符串,例：2019-08-27T14:52:45+08:00 ; 入参为string类型的时间字段请传标准时间格式，例：2019-01-01 10:23:20
      </p>
    </el-form>
  </div>
</template>

<script lang="ts">
import { defineComponent, reactive, ref, toRefs, onMounted, computed, watch } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import axios from 'axios'

export default defineComponent({
  name: 'sign',
  components: {},
  setup() {
    let state = reactive({
      navkey: 0,
    })

    const ruleFormRef = ref()
    const ruleForm: any = reactive({
      PublicKey: '',
      PrivateKey: '',
      TimeStamp: '',
      JsonData: '{}',
      SignData: '',
    })
    const rules = {
      PublicKey: { required: true, message: '请输入公钥', trigger: 'blur' },
      PrivateKey: { required: true, message: '请输入私钥', trigger: 'blur' },
      TimeStamp: { required: true, message: '请输入时间戳', trigger: 'blur' },
      JsonData: { required: true, message: '请输入完整Json格式字符串', trigger: 'blur' },
    }

    const initTimeStamp = () => {
      const now = new Date()
      const year = now.getFullYear()
      const month = String(now.getMonth() + 1).padStart(2, '0')
      const day = String(now.getDate()).padStart(2, '0')
      const hours = String(now.getHours()).padStart(2, '0')
      const minutes = String(now.getMinutes()).padStart(2, '0')
      const seconds = String(now.getSeconds()).padStart(2, '0')

      ruleForm.TimeStamp = `${year}${month}${day}${hours}${minutes}${seconds}`
    }

    const submitForm = (formName: any) => {
      ruleFormRef.value.validate((valid: any) => {
        if (valid) {
          let params = new URLSearchParams()
          params.append('PublicKey', ruleForm.PublicKey)
          params.append('PrivateKey', ruleForm.PrivateKey)
          params.append('TimeStamp', ruleForm.TimeStamp)
          params.append('JsonData', ruleForm.JsonData)

          axios.post('https://opensdx.mp.mallcoo.cn/Tool/PostSignature', params).then((v) => {
            ruleForm.SignData = v || ''
            initTimeStamp()
          })
        } else {
          console.log('error submit!!')
          return false
        }
      })
    }
    const resetForm = () => {
      ruleForm.SignData = ''
    }

    onMounted(async () => {
      initTimeStamp()
    })

    return {
      ...toRefs(state),
      ruleFormRef,
      ruleForm,
      rules,
      submitForm,
      resetForm,
    }
  },
})
</script>

<style lang="scss" scoped>
.signpage {
  width: 100%;
  height: 100%;
  background: #fff;
  display: flex;
  position: relative;
  text-align: left;
  margin-top: 50px;
  .el-form {
    width: 100%;
  }
}
</style>
