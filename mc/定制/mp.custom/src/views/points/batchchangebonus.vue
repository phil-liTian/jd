<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <customTable ref="customTab" :hasSearchBtn="false" v-model="searchData" :SearchFun="getBonusChangeBatchList" :LoadInit="loadInit">
        <template #ActionBtn>
          <div v-if="checkPermission('Member_ChangeBonus')">
            <el-upload
              class="upload-demo"
              ref="uploadFile"
              :disabled="loading"
              accept=".xls,.xlsx"
              action=""
              :multiple="false"
              :on-change="importChange"
              :auto-upload="false"
              :limit="1"
              :show-file-list="false"
            >
              <el-button slot="trigger" :loading="loading" size="small" type="primary" plain><i class="el-icon-upload"></i>批量扣减导入</el-button>
              <el-link href="https://oss.mallcoo.cn/public/7dqa970c-9e88-4e76-8a13-b679ac877fd7.xlsx?alias=%e4%bc%9a%e5%91%98%e7%a7%af%e5%88%86%e6%89%b9%e9%87%8f%e6%89%a3%e5%87%8f%e6%a8%a1%e6%9d%bf.xlsx" style="margin-left:30px;" type="primary">点击此处下载批量扣减导入模板</el-link>
            </el-upload>
          </div>
        </template>
        <template #TableContent>
          <el-table-column prop="batchNo" label="批次号"></el-table-column>
          <el-table-column  label="总数量" width="120">
            <template slot-scope="scope1">
              <span v-if="scope1.row.batchStatus!=0">
                {{ scope1.row.total}}</span>
                <span v-else>
                  --
                </span>
            </template>
          </el-table-column>
          <el-table-column prop="successCount" label="成功数" width="120"></el-table-column>
          <el-table-column prop="failCount" label="失败数" width="120"></el-table-column>
          <el-table-column prop="unknowCount" label="未执行数" width="120"></el-table-column>
          <el-table-column prop="batchStatus" label="状态" width="120">
            <template slot-scope="scope1">
              <span v-if="scope1.row.batchStatus!=2" :class="`status${scope1.row.batchStatus}`">
                {{ ImportStatus[scope1.row.batchStatus] }}</span>
              <div v-else>
                <span v-if="scope1.row.failCount>0&&scope1.row.failCount==scope1.row.total" class="status0">
                  全部失败</span>
                <span v-else-if="scope1.row.successCount==scope1.row.total" class="status2">
                全部成功</span>
                <span v-else class="status1">部分成功</span>
              </div>
            </template>
          </el-table-column>
          <el-table-column  label="导入文件" >
            <template slot-scope="scope1">
              <el-link :href="scope1.row.fileUrl" type="primary">{{scope1.row.fileName}}</el-link>
            </template>
          </el-table-column>
          <el-table-column prop="createTime" label="导入时间">
            <template slot-scope="scope1">
              {{ $moment(scope1.row.createTime).format("YYYY-MM-DD HH:mm:ss") }}
            </template>
          </el-table-column>
          <el-table-column prop="updateTime" label="完成时间">
            <template slot-scope="scope1">
              {{ $moment(scope1.row.updateTime).format("YYYY-MM-DD HH:mm:ss") }}
            </template>
          </el-table-column>
          <el-table-column prop="creator" label="操作人"></el-table-column>

          <el-table-column prop="operation" label="操作">
              <template slot-scope="{ row }">
                <div v-if="row.total>0">
                  <el-button
                    type="text"
                    size="small"
                    v-if="checkPermission('Member_ChangeBonus')&&(row.batchStatus==0||row.failCount>0||row.unknowCount>0)"
                    @click="reChange(row.batchNo)"
                    >重新执行</el-button
                  >
                  <el-button  v-if="row.batchStatus!=0" type="text" size="small" @click="changeRecord(row.batchNo)">查看记录</el-button>
                </div>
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
import { getBonusChangeBatchList,importBonusChangeData,reChangeBonusChange } from "@/api/common";
import { mapGetters } from "vuex";
import { uploadFile } from "@/utils";
export default {
  components: {
    customTable,
    customDateTime
  },
  data() {
    return {
      loading:false,
      searchData: {
        
      },
      ImportStatus: {
        0: "等待导入",
        1: "执行中",
        2: "执行完成"
      },
      intervalId: null
    };
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  methods: {
    getBonusChangeBatchList: getBonusChangeBatchList,
    importChange(file) {
      if (file) {
        this.loading = true;
        uploadFile({ file: file.raw }).then(res => {
          if (res.m == 1) {
            importBonusChangeData({ FileUrl: res.d, FileName: file.name }).then(response => {
              this.loading = false;
              if (response.m == 1 && response.d) {
                if (response.d.bizCode == 1) {
                 
                  this.$message({
                    message: "异步导入中，请等待导入数据处理结果！",
                    type: "success"
                  });
                  this.$refs.customTab.getList()
                } else {
                  this.$message.error(response.d.msg || "网络异常，请稍后重试");
                }
              } else {
                this.$message.error(response.e || "网络异常，请稍后重试");
              }
              
            });
          } else {
            this.loading = false;
            this.$message.error(res.d.msg || "上传文件失败");
          }
        });
        this.$refs.uploadFile.clearFiles();
      }
    },
    changeRecord(no) {
        this.$router.push(`ChangeBonusRecords?mallid=${this.mallId}&batchNo=${no}`);
    },
    reChange(no){
      this.$confirm('重试不会重复积分,仅会处理`积分失败`或`未积分`的数据，是否确认操作?', '提示', {
                confirmButtonText: '确定',
                cancelButtonText: '取消',
                type: 'warning'
            }).then(() => {
              reChangeBonusChange({ batchNo: no }).then(response => {
              if (response.m == 1) {
                this.$message({
                    message: "重新执行中，请稍后刷新列表！！！",
                    type: "success"
                  });
                  this.$refs.customTab.getList()
              }})
            }).catch(() => {
          });
    },
    loadInit(data)
    {
      if(data.some(t => t.batchStatus !=2)){
        if (this.intervalId) {
          clearInterval(this.intervalId);
        }
        this.startAutoRefresh();
      }
    },
    startAutoRefresh()
    {
      // 每隔3秒刷新一次数据
      this.intervalId = setInterval(()=>{
        this.$refs.customTab.getList()
      }, 3000);
    }
  },
  mounted() {
    
  },
  beforeDestroy() {
    if (this.intervalId) {
        clearInterval(this.intervalId);
        this.intervalId = null;
      }
  }
};
</script>
<style scoped>
.status2 {
  color: green;
}

.status1 {
  color: #ffb848;
}

.status0 {
  color: #f2a0c3;
}

</style>
  