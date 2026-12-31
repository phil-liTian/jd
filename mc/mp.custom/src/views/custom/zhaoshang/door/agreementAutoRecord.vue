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
                <el-col :span="6">
                  <el-form-item label="通道"  prop="configId">
                    <!-- <el-input v-model="searchData.ChannelID" clearable></el-input> -->
                    <el-select v-model="searchData.configId" placeholder="请选择" clearable>
                      <el-option
                        v-for="item in channel"
                        :key="String(item.Id)"
                        :label="item.ChannelName"
                        :value="String(item.Id)"
                      >
                      </el-option>
                    </el-select>
                  </el-form-item>
                </el-col>
                <el-col :span="8">
                  <el-form-item label="手机号/会员卡号" prop="keyWord">
                    <el-input v-model="searchData.keyWord" clearable></el-input>
                  </el-form-item>
                </el-col>
                <el-col :span="10">
                  <el-form-item label="开门时间">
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
               <el-button plain size="small" @click="exportData" type="primary"
              >导出</el-button>
          </div>
  
          <div class="mg-result-box">
            <el-table v-loading="table.listLoading" :data="tableData" ref="multipleTable" stripe>
              <el-table-column prop="Mobile" label="手机号"></el-table-column>
              <el-table-column prop="CardNo" label="会员卡号"></el-table-column>
              <el-table-column prop="ChannelID" label="通道编号"></el-table-column>
              <el-table-column prop="ChannelName" label="通道名称"></el-table-column>
              <el-table-column prop="CreateTime" label="授权时间"> </el-table-column>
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
  import { getAgreementAutoRecordPage, getSelectConfigList,exportAgreementAutoRecord } from "@/api/zhaoshang-api";
  import { mapGetters } from "vuex";
  import { uploadFile } from "@/utils";
  export default {
    components: { Pagination },
    data() {
      return {
        searchData: {
          pageIndex: 1,
          pageSize: 10,
          configId: "",
          keyWord: "",
          datetime:""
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
        },
        channel: []
      };
    },
    computed: {
      ...mapGetters(["mallId"])
    },
    mounted() {
      this.searchData.configId=this.$route.query.id || undefined
      this.getList();
      getSelectConfigList({ MallID: this.mallId }).then(res => {
        this.channel = res.d.data;
      });
    },
    methods: {
        exportData(){
            exportAgreementAutoRecord(this.searchData).then(res => {
        if (res.d && res.d.bizCode!=0) {
          this.$confirm("导出成功是否到下载中心下载?", "提示", {
            confirmButtonText: "确定",
            cancelButtonText: "取消",
            type: "warning"
          })
            .then(() => {
              let gourl = `${process.env.VUE_APP_DownloadCenter}?mallID=${this.mallId}`;
              window.open(gourl);
            })
            .catch(() => {});
        } else {
          this.$message.error(res.e||res.d.msg);
        }
      });
    },
      dateChangeHandle(val) {
        if (val) {
          this.searchData.timeStart = val[0];
          this.searchData.timeEnd = val[1];
        } else {
          this.searchData.timeStart = "";
          this.searchData.timeEnd = "";
        }
      },
      handleChange(file) {
        if (file) {
          uploadFile({ file: file.raw }).then(res => {
            if (res.m == 1) {
              importEmployee({ fileName: file.name, fileUrl: res.d }).then(response => {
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
      getList(c) {
        if (c) {
          this.searchData.pageIndex = 1;
          this.searchData.pageSize = 10;
        }
        this.table.listLoading = true;
        getAgreementAutoRecordPage(this.searchData).then(response => {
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
      downloadTemp() {
        window.open(
          `https://oss.mallcoo.cn/public/762axf63-4e2f-46b2-b7b8-8d3da1d7971c.xlsx?alias=保级模板.xlsx`
        );
      },
      goImportRecord() {
        this.$router.push({
          path: "/a/custom/xtd/importRecord",
          query: { mallId: this.mallId }
        });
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
  