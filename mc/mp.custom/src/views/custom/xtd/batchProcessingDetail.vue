<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ pageTitle }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-search-box">
          <el-form ref="form" label-width="170px" size="large" :model="searchData">
            <el-row>
              <el-col :span="8">
                <el-form-item label="批处理类型">
                  <el-select v-model="searchData.type" clearable placeholder="请选择批处理类型">
                    <el-option
                      v-for="item in typeEnums"
                      :key="item.key"
                      :value="item.key"
                      :label="item.value"
                    >
                    </el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="12">
                <el-form-item label="创建时间">
                  <el-date-picker
                    v-model="searchData.datetime"
                    type="datetimerange"
                    range-separator="至"
                    style="width: 100%"
                    start-placeholder="开始日期"
                    end-placeholder="结束日期"
                    value-format="yyyy-MM-dd HH:mm:ss"
                    @change="dateChangeHandle"
                  ></el-date-picker>
                </el-form-item>
              </el-col>
            </el-row>
            <el-form-item>
              <el-button size="small" icon="el-icon-search" round @click="getList(1)"
                >查询</el-button
              >
            </el-form-item>
          </el-form>
        </div>

        <div class="mg-result-box">
          <el-table v-loading="table.listLoading" :data="tableData" ref="multipleTable" stripe>
            <el-table-column prop="createTime" label="创建时间" width="180">
              <template slot-scope="{ row }">
                {{ $moment(row.createTime).format("YYYY-MM-DD HH:mm:ss") }}
              </template>
        </el-table-column>
            <el-table-column prop="id" label="记录ID" width="100"> </el-table-column>
            <el-table-column prop="type" label="批处理类型" >
              <template slot-scope="{ row }">
                {{ typeStatus[row.type] }}
              </template>
            </el-table-column>
            <el-table-column prop="fileName" label="文件名称">
              <template slot-scope="{ row }">
                <div @click="downloadFile(row.fileUrl, row.fileName)" style="cursor: pointer">
                  {{ row.fileName }}
                </div>
              </template>
            </el-table-column>
            <el-table-column prop="processingStatus" label="处理状态" width="180">
              <template slot-scope="{ row }">
                {{ processingStatus[row.processingStatus] }}
              </template>
            </el-table-column>
            <el-table-column prop="PetNickName" label="已执行条数" width="100">
              <template slot-scope="{ row }">
                <span v-if="row.processingStatus == 2">
                  {{ row.successCount }}/{{ row.count }}
                </span>
              </template>
            </el-table-column>
            <!-- <el-table-column prop="PetNickName" label="执行结果" width="100">
              <template slot-scope="{ row }">
                <span v-if="row.ResultUrl">
                  <el-link @click="downloadFile(row.fileUrl, row.fileName)">下载</el-link>
                </span>
              </template>
            </el-table-column> -->
            <el-table-column prop="creator" label="创建人" width="150"></el-table-column>
            <el-table-column prop="updateTime" label="最后更新时间" width="150">
              <template slot-scope="{ row }">
                {{ $moment(row.updateTime).format("YYYY-MM-DD HH:mm:ss") }}
              </template>
            </el-table-column>
          </el-table>
        </div>
        <div class="mg-pagination-box">
          <pagination
            v-show="table.total > 0"
            :total="table.total"
            :page.sync="table.pageIndex"
            :limit.sync="table.pageSize"
            @pagination="paginationFunc"
          />
        </div>
      </div>
    </div>
    <el-dialog title="操作记录" :visible.sync="dialoglogVisible">
      <el-table :data="logsData">
        <el-table-column property="operatorTime" label="操作时间" width="200">
          <template slot-scope="{ row }">
            {{ $moment(row.operatorTime).format("YYYY-MM-DD HH:mm:ss") }}
          </template>
        </el-table-column>
        <el-table-column property="operatorName" label="操作人" width="200"></el-table-column>
        <el-table-column property="remarks" label="操作内容"></el-table-column>
      </el-table>
    </el-dialog>
  </div>
</template>

<script>
import Pagination from "@/components/Pagination";
import {
  getRelegationRecord,
  batchUpdateMemberCardLevel,
  submitApprovalVoucher,
  executeBatchUpdateMemberCardLevel,
  getRelegationRecordLogs,
  executeRelegation,
  addRelegationRecord
} from "@/api/xtd-api";
import { mapGetters } from "vuex";
import { uploadFile } from "@/utils";
export default {
  components: { Pagination },
  data() {
    return {
      searchData: {
        pageIndex: 1,
        pageSize: 10,
        datetime: "",
        createTimeStart: "",
        createTimeEnd: "",
        type: ""
      },
      table: {
        pageIndex: 1,
        pageSize: 10,
        total: 0,
        listLoading: true
      },
      logsData: [],
      tableData: [],
      dialoglogVisible: false,
      processingStatus: {
        "-1": "处理失败",
        0: "未执行",
        1: "执行中",
        2: "处理成功"
      },
      typeEnums: [
        {
          key: 1,
          value: "延长保级"
        },
        {
          key: 2,
          value: "调整卡级"
        },
        {
          key: 3,
          value: "导入员工"
        },
        {
          key: 4,
          value: "导入商户品牌Banner图片"
        },
        {
          key: 5,
          value: "导入商户推荐菜"
        },
        {
          key: 6,
          value: "导入商户餐饮标签"
        },
        {
          key: 7,
          value: "导入商户额外字段"
        },
        {
          key: 8,
          value: "导入业态增值服务"
        }
      ],
      /**
       * 1:延长保级
       * 2:调整卡级
       * 3.导入员工
       * 4.导入商户品牌Banner图片
       * 5.导入商户推荐菜
       * 6.导入商户餐饮标签
       * 7.导入商户额外字段
       * 8.导入业态增值服务
       */
      typeStatus: {
        1: "延长保级",
        2: "调整卡级",
        3: "导入员工",
        4: "导入商户品牌Banner图片",
        5: "导入商户推荐菜",
        6: "导入商户餐饮标签",
        7: "导入商户额外字段",
        8: "导入业态增值服务"
      },
      pageTitle: ""
    };
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  mounted() {
    if (this.$route.query.type) {
      this.searchData.type = Number(this.$route.query.type);
    }
    if (this.$route.query.title) {
      this.pageTitle = this.$route.query.title;
    } else {
      this.pageTitle = this.$route.meta && this.$route.meta.title ? this.$route.meta.title : "批量处理明细";
    }
    this.getList();
  },
  methods: {
    showLogs(id) {
      getRelegationRecordLogs({ id }).then(response => {
        if (response.m == 1 && response.d) {
          if (response.d.bizCode == 1) {
            this.logsData = response.d.data;
            this.dialoglogVisible = true;
          } else {
            this.$message.error(response.d.msg || "网络异常，请稍后重试");
          }
        } else {
          this.$message.error(response.e || "网络异常，请稍后重试");
        }
      });
    },
    dateChangeHandle(val) {
      if (val) {
        this.searchData.createTimeStart = val[0];
        this.searchData.createTimeEnd = val[1];
      } else {
        this.searchData.createTimeStart = "";
        this.searchData.createTimeEnd = "";
      }
    },
    getList(c) {
      if (c) {
        this.searchData.pageIndex = 1;
        this.searchData.pageSize = 10;
      }
      this.table.listLoading = true;
      getRelegationRecord(this.searchData).then(response => {
        if (response.m == 1 && response.d) {
          if (response.d.bizCode == 1) {
            this.tableData = response.d.data.data;
            this.table.total = response.d.data.totalCount;
            if (c) {
              this.table.pageIndex = 1;
              this.table.pageSize = 10;
            }
          } else {
            this.$message.error(response.d.msg || "网络异常，请稍后重试");
          }
        } else {
          this.$message.error(response.e || "网络异常，请稍后重试");
        }
        this.table.listLoading = false;
      });
    },
    paginationFunc(e) {
      this.table.pageIndex = e.page;
      this.table.pageSize = e.limit;
      this.searchData.pageIndex = this.table.pageIndex;
      this.searchData.pageSize = this.table.pageSize;
      this.getList();
    },
    downloadUpdateCardLevelTemp() {
      window.open(
        `https://oss.mallcoo.cn/public/7e4bsde5-83e5-4822-883e-2539cd947199.xlsx?alias=%e8%b0%83%e6%95%b4%e5%8d%a1%e7%ba%a7%e6%a8%a1%e6%9d%bf+.xlsx`
      );
    },
    downloadTemp() {
      window.open(
        `https://oss.mallcoo.cn/public/762axf63-4e2f-46b2-b7b8-8d3da1d7971c.xlsx?alias=保级模板.xlsx`
      );
    },
    //下载凭证
    async downloadFile(fileUrl, fileName) {
      window.open(`${fileUrl}?alias=${fileName}`);
    }
  }
};
</script>
<style scoped>
.top20 {
  margin-top: 20px;
}
.max {
  width: 100%;
}
.tiaozhengtip {
  margin-top: 10px;
  margin-left: 10px;
}
.upload-demo {
  display: inline-block;
  margin-left: 10px;
}
</style>