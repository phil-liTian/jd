<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-search-box">
          <el-form ref="form" label-width="170px" size="large" :model="form">
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="中奖时间">
                  <el-date-picker
                    v-model="searchData.DateTime"
                    type="daterange"
                    range-separator="至"
                    style="width: 100%"
                    value-format="yyyy-MM-dd"
                  ></el-date-picker>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="奖品名称">
                  <el-input v-model="searchData.Name" placeholder="请输入奖品名称" clearable></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="状态">
                  <el-select style="width: 100%" v-model="searchData.Status" clearable placeholder="请选择状态">
                    <el-option :value="0" label="未领取"></el-option>
                    <el-option :value="1" label="已领取"></el-option>
                    <el-option :value="2" label="已发货"></el-option>
                    <el-option :value="3" label="已回库"></el-option>
                    <el-option :value="4" label="已完成"></el-option>
                    <el-option :value="5" label="已过期"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="活动名称">
                  <el-input v-model="searchData.LotteryName" placeholder="请输入活动名称" clearable></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="用户昵称">
                  <el-input v-model="searchData.UserName" placeholder="请输入用户昵称" clearable></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="手机号">
                  <el-input v-model="searchData.UserMobile" placeholder="请输入手机号" clearable></el-input>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="活动类型">
                  <el-select v-model="searchData.LotteryType" style="width: 100%" clearable placeholder="请选择活动类型">
                    <el-option :value="1" label="幸运抽奖"></el-option>
                    <el-option :value="2" label="口红机"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>

            <el-form-item>
              <el-button size="default" :icon="Search" round>搜索</el-button>
            </el-form-item>
          </el-form>
        </div>
        <div class="mg-operation-box">
          <el-button plain size="default" type="primary">创建项目</el-button>
        </div>

        <div class="mg-result-box">
          <el-table :data="tableData" ref="multipleTable" stripe>
            <el-table-column prop="date" label="日期" width="180"></el-table-column>
            <el-table-column prop="name" label="姓名" width="180"></el-table-column>
            <el-table-column prop="address" label="地址">
              <template v-slot="scope">
                {{ scope.row.address }}
                <el-tag type="success" effect="dark" class="mg-l-10">正常</el-tag>
                <span class="status-blue mg-l-10">正常</span>
                <span class="status-red mg-l-10">正常</span>
                <span class="status-orange mg-l-10">正常</span>
                <span class="status-green mg-l-10">正常</span>
              </template>
            </el-table-column>
            <el-table-column prop="operation" label="操作">
              <template v-slot="scope">
                <el-button type="text" size="small" @click="$router.push({ name: 'SampleDetail', query: { mallID: 10296 } })">查看</el-button>
                <el-button type="text" size="small" @click="deleteHandle">删除</el-button>
                <el-button type="text" size="small" @click="editHandle">编辑</el-button>
              </template>
            </el-table-column>
          </el-table>
        </div>
        <div class="mg-pagination-box">
          <el-pagination
            v-show="table.total > 0"
            :total="table.total"
            v-model:page="table.pageIndex"
            v-model:limit="table.pageSize"
            layout="total, prev, pager, next, jumper"
            @current-change="paginationFunc"
          />
        </div>
      </div>
    </div>
  </div>
</template>

<script lang="ts">
import { defineComponent } from 'vue'
import { Search } from '@element-plus/icons-vue'
export default defineComponent({
  setup() {
    return {
      Search,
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
      searchData: {
        // LotteryType: 1,
        PrizeType: 1,
      },
      formData: {}, //表单数据
      table: {
        pageIndex: 1,
        pageSize: 10,
        total: 20,
        pageData: [],
        listLoading: true,
      },
      formRules: {
        ID: [{ required: true, message: '必填', trigger: 'change' }],
        ExpNo: [{ required: true, message: '必填', trigger: 'blur' }],
      },
      dialogVisible: false,
      dialogExpVisible: false,
      dialogExpInfoVisible: false,
      ExpData: { ExpNo: '' },
      dialogOPVisible: false,
      tableOP: {
        pageData: [],
        listLoading: true,
      },
      imageUrl: '',
      expOptions: [],
      expOptions_2: [],
      lotteryID: 0,
      tableData: [
        {
          date: '2016-05-02',
          name: '王小虎',
          province: '上海',
          city: '普陀区',
          address: '上海市普陀区金沙江路 1518 弄',
          zip: 200333,
          tag: '家',
        },
        {
          date: '2016-05-04',
          name: '王小虎',
          province: '上海',
          city: '普陀区',
          address: '上海市普陀区金沙江路 1517 弄',
          zip: 200333,
          tag: '公司',
        },
        {
          date: '2016-05-01',
          name: '王小虎',
          province: '上海',
          city: '普陀区',
          address: '上海市普陀区金沙江路 1519 弄',
          zip: 200333,
          tag: '家',
        },
        {
          date: '2016-05-03',
          name: '王小虎',
          province: '上海',
          city: '普陀区',
          address: '上海市普陀区金沙江路 1516 弄',
          zip: 200333,
          tag: '公司',
        },
      ],
    }
  },
})
</script>
<style lang="scss">
.avatar-uploader .el-upload {
  border: 1px dashed #d9d9d9;
  border-radius: 6px;
  cursor: pointer;
  position: relative;
  overflow: hidden;
}
.avatar-uploader .el-upload:hover {
  border-color: #409eff;
}
.avatar-uploader-icon {
  font-size: 28px;
  color: #8c939d;
  width: 120px;
  height: 120px;
  line-height: 120px;
  text-align: center;
}
.avatar {
  width: 120px;
  height: 120px;
  display: block;
}
</style>
