<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>
          {{ this.$route.meta.title }}
        </h1>
      </div>
      <customTable ref="customTab" v-model="searchData" :SearchFun="getOfficeCertList" :ResetFun="resetFun">
        <template #SearchContent>
          <el-form ref="form" label-width="170px" size="large">
            <el-row>
              <!-- <el-col :span="8">
                <el-form-item label="姓名">
                  <el-input
                    placeholder="请输入姓名"
                    v-model="searchData.name"
                    clearable
                  ></el-input>
                </el-form-item>
              </el-col> -->
              <el-col :span="8">
                <el-form-item label="手机号">
                  <el-input placeholder="请输入手机号" v-model="searchData.mobile" clearable></el-input>
                </el-form-item>
              </el-col>
              

              <el-col :span="8">
                <el-form-item label="申请时间">
                  <custom-date-time ref="applyTime" v-model="searchData" beginKey="applyStartTime"
                    endKey="applyEndTime"></custom-date-time>
                </el-form-item>
              </el-col>
            </el-row>
          </el-form>
        </template>

        <template #ActionBtn>
          <el-button plain size="small" @click="Export()" type="primary" icon="el-icon-download">导出</el-button>
        </template>

        <template #TableContent>
          <el-table-column prop="userId" label="用户ID"></el-table-column>
          <el-table-column prop="userName" label="姓名"></el-table-column>
          <el-table-column prop="mobile" label="手机号"></el-table-column>
          <el-table-column prop="status" label="认证状态" width="100" >
            <template slot-scope="{ row }">
              <el-tag v-if="row.status === -1" type="danger">已取消</el-tag>
              <el-tag v-if="row.status === 2" type="success">已认证</el-tag>
          
            </template>
          </el-table-column>
          <el-table-column prop="applyTime" label="申请时间"></el-table-column>

          <el-table-column label="操作" fixed="right">
            <template slot-scope="{ row }">

              <el-button v-if="row.status !== -1" type="text" size="small" style="color: #f56c6c;"
                @click="handleDelete(row)">
                取消认证
              </el-button>
            </template>
          </el-table-column>
        </template>
      </customTable>
    </div>


  </div>
</template>

<script>
import customTable from "@/components/customTableV2";
import customDateTime from "@/components/customDateTimeV2";
import { getOfficeCertList, exportOfficeCertList, deleteCertification } from "@/api/hangtiankej";

export default {
  components: {
    customTable,
    customDateTime
  },
  data() {
    return {
      searchData: {
        name: null,
        mobile: null,
        applyStartTime: null,
        applyEndTime: null
      },
      detailDialogVisible: false,
      detailData: {}
    };
  },
  methods: {
    getOfficeCertList,
    resetFun() {
      this.searchData = {
        name: null,
        mobile: null,
        applyStartTime: null,
        applyEndTime: null
      };
      this.$refs.customTab.getList();
    },

    Export() {
      const params = {
        MallID: this.$store.getters.mallId,
        name: this.searchData.name,
        mobile: this.searchData.mobile
      };

      if (this.searchData.applyStartTime) {
        params.startTime = this.searchData.applyStartTime;
      }
      if (this.searchData.applyEndTime) {
        params.endTime = this.searchData.applyEndTime;
      }

      this.$confirm('确定要导出当前筛选条件下的数据吗？', '导出确认', {
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        type: 'warning'
      }).then(() => {
        exportOfficeCertList(params).then(res => {
          if (res.d.bizCode === 1) {
            this.$message.success('导出任务已创建，请到下载中心查看');
          } else {
            this.$message.error(res.message || '导出失败');
          }
        }).catch(err => {
          this.$message.error(err.message || '导出失败');
        });
      }).catch(() => {
        // 取消导出
      });
    },
    handleDelete(row) {
      this.$confirm('确定要取消该写字楼认证记录吗？', '删除确认', {
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        type: 'warning'
      }).then(() => {
        const params = {
          mallID: this.$store.getters.mallId,
          id: row.certId,
          type: 1 // 1表示写字楼认证
        };

        deleteCertification(params).then(res => {
          if (res.d.bizCode === 1) {
            this.$message.success('删除成功');
            this.$refs.customTab.getList(); // 刷新列表
          } else {
            this.$message.error(res.message || '删除失败');
          }
        }).catch(err => {
          this.$message.error(err.message || '删除失败');
        });
      }).catch(() => {
        // 取消删除
      });
    }
  }
};
</script>

<style scoped lang="scss">
.app-container {
}

.dialog-footer {
  text-align: right;
}
</style>