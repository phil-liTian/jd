<template>
  <div class="clientpage">
    <el-form :model="ruleForm" :rules="rules" ref="ruleFormRef" label-width="150px">
      <el-form-item label="域名">
        <el-input v-model="ruleForm.Host" size="small" disabled></el-input>
      </el-form-item>
      <el-form-item label="接口名称">
        <el-select v-model="ruleForm.ApiName" placeholder="请选择">
          <el-option v-for="item in ApiNameList" :key="item.value" :label="item.name" :value="item.value"> </el-option>
        </el-select>
      </el-form-item>
      <el-form-item label="AppID" prop="AppID">
        <el-input v-model="ruleForm.AppID" size="small" placeholder="请输入【AppID】"></el-input>
      </el-form-item>
      <el-form-item label="公钥" prop="PublicKey">
        <el-input v-model="ruleForm.PublicKey" size="small" placeholder="请输入【公钥】"></el-input>
      </el-form-item>
      <el-form-item label="回调地址" prop="CallbackUrl">
        <el-input v-model="ruleForm.CallbackUrl" size="small" placeholder="请输入【回调地址】"></el-input>
      </el-form-item>
      <el-form-item>
        <el-button type="primary" @click="submitForm('ruleFormRef')">授权登录</el-button>
      </el-form-item>
    </el-form>
  </div>
</template>

<script lang="ts">
import { defineComponent, reactive, ref, toRefs, onMounted, computed, watch } from 'vue'
import { useRoute, useRouter } from 'vue-router'

export default defineComponent({
  name: 'sign',
  components: {},
  setup() {
    let state = reactive({
      navkey: 0,
    })

    const ruleFormRef = ref()
    const ruleForm = reactive({
      Host: '//m.mallcoo.cn/a/open/',
      ApiName: 'User/V1/OAuth/BaseInfo/',
      AppID: '',
      PublicKey: '',
      CallbackUrl: 'http://www.mallcoo.cn/?a=1&b=2&c=3',
    })
    const rules = {
      AppID: { required: true, message: '请输入AppID', trigger: 'blur' },
      PublicKey: { required: true, message: '请输入公钥', trigger: 'blur' },
      CallbackUrl: { required: true, message: '请输入回调地址', trigger: 'blur' },
    }
    const ApiNameList = [
      {
        name: '用户基础信息授权页面V1',
        value: 'User/V1/OAuth/BaseInfo/',
      },
      {
        name: '用户会员卡信息授权页面V1',
        value: 'User/V1/OAuth/CardInfo/',
      },
      {
        name: '用户基础信息授权页面V2',
        value: 'User/V2/OAuth/BaseInfo/',
      },
      {
        name: '用户会员卡信息授权页面V2',
        value: 'User/V2/OAuth/CardInfo/',
      },
    ]

    const submitForm = (formName: any) => {
      ruleFormRef.value.validate((valid: any) => {
        if (valid) {
          var postUrl = `${ruleForm.Host}${ruleForm.ApiName}?AppID=${encodeURIComponent(ruleForm.AppID)}&PublicKey=${encodeURIComponent(
            ruleForm.PublicKey
          )}&CallbackUrl=${encodeURIComponent(ruleForm.CallbackUrl)}`
          window.open(postUrl)
        } else {
          console.log('error submit!!')
          return false
        }
      })
    }

    onMounted(async () => {})

    return {
      ...toRefs(state),
      ruleFormRef,
      ruleForm,
      rules,
      ApiNameList,
      submitForm,
    }
  },
})
</script>

<style lang="scss" scoped>
.clientpage {
  width: 100%;
  height: 100%;
  background: #fff;
  display: flex;
  position: relative;
  text-align: left;
  margin-top: 50px;
  .el-form {
    width: 100%;
    .el-select {
      width: 100%;
    }
  }
}
</style>
