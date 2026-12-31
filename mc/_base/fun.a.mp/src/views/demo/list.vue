<template>
  <div class="app-container">
    <!-- title -->
    <div class="pg-tit-bar">
      <h1>客户管理</h1>
      <div class="act">
        <el-button type="primary">新建项目</el-button>
        <el-button>模板下载</el-button>
        <el-button @click="dialogFormVisible = true">打开表单dialog</el-button>
      </div>
    </div>
    <!-- 容器 -->
    <div class="pg-box">
      <!-- 普通搜 -->
      <div class="pg-search">
        <div class="fields">
          <el-form :inline="true" :model="formInline">
            <el-form-item label="审批人">
              <el-input v-model="formInline.user" placeholder="审批人"></el-input>
            </el-form-item>
            <el-form-item label="活动区域">
              <el-select v-model="formInline.region" placeholder="活动区域">
                <el-option label="区域一" value="shanghai"></el-option>
                <el-option label="区域二" value="beijing"></el-option>
              </el-select>
            </el-form-item>
            <el-form-item>
              <el-button type="primary">查询</el-button>
              <span class="advanced_search" @click="onChangeSearType">{{ enum_sear_type[sear_type] }}</span>
            </el-form-item>
          </el-form>
        </div>
        <div class="extra"></div>
      </div>
      <!-- 高级搜 -->
      <div v-if="sear_type === 'sear_advanced'" class="pg-search-advanced mg-t-15">
        <el-form ref="form" :model="form" label-width="120px">
          <el-row :gutter="10">
            <el-col :lg="8">
              <div class="grid-content">
                <el-form-item label="活动名称活动">
                  <el-input v-model="form.name"></el-input>
                </el-form-item>
              </div>
            </el-col>
            <el-col :lg="8">
              <div class="grid-content">
                <el-form-item label="活动时间">
                  <el-col :span="11">
                    <el-date-picker v-model="form.date1" type="date" placeholder="选择日期" style="width: 100%;"></el-date-picker>
                  </el-col>
                  <el-col class="line" :span="2">-</el-col>
                  <el-col :span="11">
                    <el-time-picker v-model="form.date2" placeholder="选择时间" style="width: 100%;"></el-time-picker>
                  </el-col>
                </el-form-item>
              </div>
            </el-col>
            <el-col :lg="8">
              <div class="grid-content">
                <el-form-item label="活动区域">
                  <el-select v-model="form.region" placeholder="请选择活动区域">
                    <el-option label="区域一" value="shanghai"></el-option>
                    <el-option label="区域二" value="beijing"></el-option>
                  </el-select>
                </el-form-item>
              </div>
            </el-col>
            <el-col :lg="8">
              <div class="grid-content">
                <el-form-item label="特殊资源">
                  <el-radio-group v-model="form.resource">
                    <el-radio label="线上品牌商赞助"></el-radio>
                    <el-radio label="线下场地免费"></el-radio>
                  </el-radio-group>
                </el-form-item>
              </div>
            </el-col>
            <el-col :lg="8">
              <div class="grid-content">
                <el-form-item label="活动区域">
                  <el-select v-model="form.region" placeholder="请选择活动区域">
                    <el-option label="区域一" value="shanghai"></el-option>
                    <el-option label="区域二" value="beijing"></el-option>
                  </el-select>
                </el-form-item>
              </div>
            </el-col>
            <el-col :lg="8">
              <div class="grid-content">
                <el-form-item label="活动名称">
                  <el-input v-model="form.name"></el-input>
                </el-form-item>
              </div>
            </el-col>
          </el-row>
        </el-form>
      </div>
    </div>
    <form-valid :dialogFormVisible.sync="dialogFormVisible"></form-valid>
  </div>
</template>

<script>
import formValid from './components/formValid'
export default {
  name: 'A1',
  components: { formValid },
  data() {
    return {
      sear_type: 'sear_normal',
      enum_sear_type: {
        sear_normal: '普通搜索',
        sear_advanced: '高级搜索',
      },
      formInline: {
        user: '',
        region: '',
      },
      form: {
        name: '',
        region: '',
        date1: '',
        date2: '',
        delivery: false,
        type: [],
        resource: '',
        desc: '',
      },

      dialogTableVisible: false,
      dialogFormVisible: false,
      form1: {
        name: '',
        region: '',
        date1: '',
        date2: '',
        delivery: false,
        type: [],
        resource: '',
        desc: '',
      },
      formLabelWidth: '120px',
    }
  },
  methods: {
    onSubmit() {
      this.$message('submit!')
    },
    onCancel() {
      this.$message({
        message: 'cancel!',
        type: 'warning',
      })
    },
    onChangeSearType() {
      if (this.sear_type === 'sear_advanced') {
        this.sear_type = 'sear_normal'
      } else {
        this.sear_type = 'sear_advanced'
      }
    },
  },
}
</script>

<style scoped>
.line {
  text-align: center;
}
.pg-search-advanced {
  margin-right: 20px;
}
</style>
