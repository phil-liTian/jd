<template>
  <div class="app-container">
    <!-- title -->
    <div class="pg-tit-bar">
      <h1>{{this.$route.meta.title}}</h1>
    </div>
    <!-- 容器 -->
    <div class="pg-box">
      <el-form :model="formData" ref="Form" label-width="200px" class="pd-t-30" :rules="formRules">
        <el-form-item label="奖品类别" prop="PrizeType">
          <el-radio-group v-model="formData.PrizeType">
            <el-radio :label="1" @change="changed">实物</el-radio>
            <el-radio :label="2" @change="changed">虚拟商品</el-radio>
            <!-- <el-radio :label="3" @change="changed">券</el-radio>
            <el-radio :label="4" @change="changed">积分</el-radio> -->
          </el-radio-group>
        </el-form-item>
        <el-form-item label="奖品名称" prop="Name">
          <el-input v-model="formData.Name" class="wd-300"></el-input>
        </el-form-item>
        <el-form-item label="">
          <el-button type="primary" @click="btnSure">保存</el-button>
        </el-form-item>
      </el-form>
    </div>
    <!--相关组件-->
    <dgproduct ref="dgproduct" @rowSelected="rowSelected"></dgproduct>
    <dgvproduct ref="dgvproduct" @rowSelected="rowSelected"></dgvproduct>
  </div>
</template>
<script>
import dgproduct from './components/dgproduct'
import dgvproduct from './components/dgvproduct'
import { addApi } from '@/api/prizecenter/prize'
export default {
  components: { dgproduct, dgvproduct },
  data() {
    return {
      formData: { Name: '', PrizeType: 0, mallID: 10008 },
      formRules: {
        Name: [{ required: true, message: '请输入名称', trigger: 'blur' }],
        PrizeType: [{ required: true, message: '请选择', trigger: 'change' }],
      },
    }
  },
  methods: {
    btnSure() {
      this.$refs.Form.validate(valid => {
        if (valid) {
          if (this.formData.RefID > 0) {
            this.addPrize()
          } else {
            this.$message.warning('请选择商品')
          }
        } else {
          return false
        }
      })
    },
    async addPrize() {
      let res = await addApi(this.formData)
      if (res.m == 1) {
        this.$message.success('添加成功')
      } else {
        this.$message.error('添加失败')
      }
    },
    rowSelected(e) {
      this.formData.Name = e.Name
      this.formData.PrizeType = e.PrizeType
      this.formData.RefID = e.RefID
      this.formData.Code = e.Code
    },
    changed(e) {
      switch (e) {
        case 1:
          this.$refs.dgproduct.showDialog()
          break
        case 2:
          this.$refs.dgvproduct.showDialog()
          break
        default:
          break
      }
    },
  },
}
</script>