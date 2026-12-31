<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ title }}</h1>
      </div>
      <div class="mg-main mg-con-box">
        <el-row>
          <el-col v-if="tableData.length == 0">
            <el-result icon="success" title="提交成功" subTitle="已成功更新">
              <template slot="extra">
                <el-button type="primary" @click="goBack">继续邀请</el-button>
                <el-button @click="goBack">返回</el-button>
              </template>
            </el-result>
          </el-col>
          <el-col v-if="tableData.length > 0">
            <el-result icon="error" title="提交失败" subTitle="请核对并修改以下信息后，再重新提交。"></el-result>
          </el-col>
        </el-row>
        <template v-if="tableData.length > 0">
          <div>以下为导入失败的成员列表，可 <el-button type="text" @click="exportExcel">下载错误报告</el-button>，修改后重新导入</div>
          <!-- 表格 -->
          <div class="mt20" v-if="tableData.length > 0">
            <el-table :data="tableData">
              <el-table-column type="index" label="序号" width="180">
              </el-table-column>
              <el-table-column prop="name" label="账号" width="180">
              </el-table-column>
              <el-table-column prop="inviteesUserName" label="姓名">
              </el-table-column>
              <el-table-column prop="mobile" label="手机号">
              </el-table-column>
              <el-table-column prop="shopIdList" label="商户名称">
              </el-table-column>
              <el-table-column prop="roleIdList" label="角色">
              </el-table-column>
              <el-table-column prop="error" label="失败原因">
              </el-table-column>
            </el-table>
          </div>
        </template>

      </div>
      <div class="mt20 mg-main-model-btn" v-if="tableData.length > 0">
        <el-button type="primary" @click="goBack">重新提交</el-button>
        <el-button @click="goBack">返回</el-button>
      </div>
    </div>

  </div>
</template>

<script>
import * as XLSX from 'xlsx';

export default {
  data () {
    return {
      sendType: 1,
      title: "邀请结果",
      tableData: [
        {
          name: '测试账号',
          address: '测试账号',
        }
      ],
      formData: {}
    };
  },
  created () {
    console.log(this.$route.params)
    this.tableData = this.$route.params.errorList
    this.formData = this.$route.params
  },
  mounted () {

  },
  methods: {
    goBack () {
      this.$router.go(-1)
    },
    exportExcel () {
      if (!this.tableData || this.tableData.length === 0) {
        this.$message.warning('没有数据可以导出');
        return;
      }

      const data = this.tableData.map(item => ({
        账号: item.name,
        姓名: item.inviteesUserName,
        手机号: item.mobile,
        商户名称: item.shopIdList,
        角色: item.roleIdList,
        失败原因: item.error
      }));

      const ws = XLSX.utils.json_to_sheet(data);
      const wb = XLSX.utils.book_new();
      XLSX.utils.book_append_sheet(wb, ws, "错误报告");
      XLSX.writeFile(wb, "错误报告.xlsx");
    },
  },
};
</script>

<style lang="scss" scoped>
.mg-main {
  margin-left: 20px;

  .title {
    line-height: 60px;
    padding: 0 20px;
    font-size: 18px;
  }

  width: 100%;
}

.mg-con-box {
  padding: 20px;
}

.mg-main-model {
  margin-bottom: 60px;

  .model-title {
    font-size: 16px;
  }

  .model-tips {
    color: #909399;
  }

  div {
    margin-bottom: 20px;
  }


}

.mt20 {
  margin-top: 20px;
}

.mg-main-model-btn {
  width: 100%;
  display: flex;
  justify-content: center;
  margin-top: auto;
  margin-bottom: 20px
}
</style>
