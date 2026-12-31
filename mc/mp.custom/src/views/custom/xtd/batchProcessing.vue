<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-search-box">
          <el-form ref="form" label-width="170px" size="large" :model="searchData">
            <el-row>
              <el-col :span="8">
                <el-form-item label="批处理类型">
                  <el-select v-model="searchData.type">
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

        <div class="mg-operation-box">
            <div>
          <el-button slot="trigger" size="small" type="primary" plain @click="showDetail()">延长保级明细</el-button>
          <el-upload
            class="upload-demo"
            ref="uploadFile"
            accept=".xls,.xlsx"
            action=""
            :multiple="false"
            :on-change="handleChange"
            :auto-upload="false"
            :limit="1"
            :show-file-list="false"
          >
            <el-button slot="trigger" size="small" type="primary" plain>批量延长保级</el-button>
          </el-upload>
          <el-button size="small" @click="downloadTemp()" style="margin-left: 10px"
            ><i class="el-icon-download"></i>下载批量延长保级模板</el-button
          >
             <el-link type="danger" disabled style="color: #f56c6c; margin-left: 10px"
            >一次性处理不超过5000条数据</el-link
          >
          </div>
          <div style="margin-top:10px">
         <el-button slot="trigger" size="small" type="primary" plain @click="showUpdateCardDetail()">调整卡级明细</el-button>
          <el-upload
            class="upload-demo"
            ref="uploadFile"
            accept=".xls,.xlsx"
            action=""
            :multiple="false"
            :on-change="handleUpdateCardLevelChange"
            :auto-upload="false"
            :limit="1"
            :show-file-list="false"
          >
            <el-button slot="trigger" size="small" type="primary" plain>批量调整卡级</el-button>
          </el-upload>
          <el-button size="small" @click="downloadUpdateCardLevelTemp()" style="margin-left: 10px"
            ><i class="el-icon-download"></i>下载批量调整卡级模板</el-button
          >
          <el-link type="danger" disabled style="color: #f56c6c; margin-left: 10px"
            >一次性处理不超过5000条数据</el-link
          >
          </div>
        </div>

        <div class="mg-result-box">
          <el-table v-loading="table.listLoading" :data="tableData" ref="multipleTable" stripe>
            <el-table-column prop="createTime" label="创建时间" width="180">
              <template slot-scope="{ row }">
                {{ $moment(row.createTime).format("YYYY-MM-DD HH:mm:ss") }}
              </template>
            </el-table-column>
            <el-table-column prop="id" label="记录ID"> </el-table-column>
            <el-table-column prop="type" label="批处理类型" width="150">
              <template slot-scope="{ row }">
                {{ typeStatus[row.type] }}
              </template>
            </el-table-column>
            <el-table-column prop="fileName" label="文件名称" width="200">
              <template slot-scope="{ row }">
                <div
                  @click="downloadFile(row.id, row.fileUrl, row.fileName)"
                  style="cursor: pointer"
                >
                  {{ row.fileName }}
                </div>
              </template>
            </el-table-column>
            <el-table-column prop="processingStatus" label="处理状态">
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
            <el-table-column prop="creator" label="创建人" width="150"></el-table-column>
            <el-table-column prop="updateTime" label="最后更新时间" width="150">
              <template slot-scope="{ row }">
                {{ $moment(row.updateTime).format("YYYY-MM-DD HH:mm:ss") }}
              </template>
            </el-table-column>
            <el-table-column label="操作" width="250" fixed="right">
              <template slot-scope="{ row }">
                <el-button
                  type="text"
                  size="small"
                  @click="executeUpdateCardLevel(row.id)"
                  v-if="row.processingStatus == 0 && row.type == 2"
                  >执行</el-button
                >
                <el-button
                  type="text"
                  size="small"
                  @click="execute(row.id)"
                  v-else-if="row.processingStatus == 0 && row.type == 1"
                  >执行</el-button
                >
                <el-button
                  type="text"
                  size="small"
                  @click="showLogs(row.id)"
                  v-if="row.processingStatus && row.processingStatus != 0"
                  >操作记录</el-button
                >
                <el-button
                  type="text"
                  size="small"
                  @click="showUpdateCardDetail(row.id)"
                  v-if="row.processingStatus && row.processingStatus != 0 && row.type == 2"
                  >记录明细
                </el-button>
                <el-button
                  type="text"
                  size="small"
                  @click="showDetail(row.id)"
                  v-else-if="row.processingStatus && row.processingStatus != 0 && row.type == 1"
                  >记录明细
                </el-button>
                <el-button
                  type="text"
                  size="small"
                  @click="downloadFile(id, row.approvalFileUrl, row.approvalFileName)"
                  v-if="row.type == 1 && row.approvalFileName && row.approvalFileUrl"
                  >下载审批凭证</el-button
                >
                <el-upload
                  class="upload-demo"
                  :ref="`uploadApprovalVoucherFile${row.id}`"
                  action=""
                  :multiple="false"
                  :on-change="
                    function (file) {
                      return handleApprovalVoucherChange(file, row.id);
                    }
                  "
                  :auto-upload="false"
                  :limit="1"
                  :show-file-list="false"
                  v-else-if="row.type == 1"
                >
                  <el-button type="text" size="small"> 上传审批凭证 </el-button>
                </el-upload>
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
        }
      ],
      typeStatus: {
        1: "延长保级",
        2: "调整卡级"
      }
    };
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  mounted() {
    this.getList();
  },
  methods: {
    showDetail(id) {
      this.$router.push({
        path: "/a/custom/xtd/relegationDetailed",
        query: { mallId: this.mallId, recordId: id }
      });
    },
    showUpdateCardDetail(id) {
      this.$router.push({
        path: "/a/custom/xtd/updateCardLevelDetailed",
        query: { mallId: this.mallId, recordId: id }
      });
    },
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
    //执行
    execute(id) {
      executeRelegation({ id }).then(response => {
        if (response.m == 1 && response.d) {
          if (response.d.bizCode == 1) {
            this.getList();
            this.$message.success("提交执行申请成功");
          } else {
            this.$message.error(response.d.msg || "网络异常，请稍后重试");
          }
        } else {
          this.$message.error(response.e || "网络异常，请稍后重试");
        }
      });
    },
    //执行
    executeUpdateCardLevel(id) {
      executeBatchUpdateMemberCardLevel({ id }).then(response => {
        if (response.m == 1 && response.d) {
          if (response.d.bizCode == 1) {
            this.getList();
            this.$message.success("提交执行申请成功");
          } else {
            this.$message.error(response.d.msg || "网络异常，请稍后重试");
          }
        } else {
          this.$message.error(response.e || "网络异常，请稍后重试");
        }
      });
    },
    //下载凭证
    async downloadFile(id, fileUrl, fileName) {
      window.open(`${fileUrl}?alias=${fileName}`);
    },
    handleChange(file) {
      if (file) {
        uploadFile({ file: file.raw }).then(res => {
          if (res.m == 1) {
            addRelegationRecord({ fileName: file.name, fileUrl: res.d }).then(response => {
              if (response.m == 1 && response.d) {
                if (response.d.bizCode == 1) {
                  this.getList();
                } else {
                  this.$message.error(response.d.msg || "网络异常，请稍后重试");
                }
              } else {
                this.$message.error(response.e || "网络异常，请稍后重试");
              }
            });
          } else {
            this.$message.error(response.d.msg || "上传文件失败");
          }
        });
        this.$refs.uploadFile.clearFiles();
      }
    },
    handleUpdateCardLevelChange(file) {
      if (file) {
        uploadFile({ file: file.raw }).then(res => {
          if (res.m == 1) {
            batchUpdateMemberCardLevel({ fileName: file.name, fileUrl: res.d }).then(response => {
              if (response.m == 1 && response.d) {
                if (response.d.bizCode == 1) {
                  this.getList();
                } else {
                  this.$message.error(response.d.msg || "网络异常，请稍后重试");
                }
              } else {
                this.$message.error(response.e || "网络异常，请稍后重试");
              }
            });
          } else {
            this.$message.error(response.d.msg || "上传文件失败");
          }
        });
        this.$refs.uploadFile.clearFiles();
      }
    },
    async handleApprovalVoucherChange(file, id) {
      if (file) {
        var res = await uploadFile({ file: file.raw });
        if (res.m == 1) {
          submitApprovalVoucher({
            recordId: id,
            approvalFileName: file.name,
            approvalFileUrl: res.d
          }).then(response => {
            if (response.m == 1 && response.d) {
              if (response.d.bizCode == 1) {
                this.getList();
              } else {
                this.$message.error(response.d.msg || "网络异常，请稍后重试");
              }
            } else {
              this.$message.error(response.e || "网络异常，请稍后重试");
            }
          });
        } else {
          this.$message.error(response.d.msg || "上传文件失败");
        }
        this.$refs[`uploadApprovalVoucherFile${id}`].clearFiles();
      }
    },
    add() {},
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
      // this.table.listLoading = true;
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
