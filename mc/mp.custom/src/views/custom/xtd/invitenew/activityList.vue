<template>
    <div class="app-container">
      <div class="mg-box">
        <div class="mg-tit-bar">
          <h1>{{ this.$route.meta.title }}</h1>
        </div>
        <div class="mg-con-box">
          <div class="mg-search-box">
            <el-form ref="form" label-width="170px" size="large">
              <el-row>
                <el-col :span="6">
                  <el-form-item label="活动名称">
                    <el-input v-model="searchData.Name" clearable></el-input>
                  </el-form-item>
                </el-col>
                <el-col :span="8">
                  <el-form-item label="状态">
                    <el-select
                      v-model="searchData.Status"
                      placeholder="请选择"
                      clearable
                    >
                      <el-option
                        label="已上线"
                        :value="1"
                      >
                      </el-option>
                        <el-option
                        label="已下线"
                        :value="0"
                      >
                      </el-option>
                    </el-select>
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
            <el-button size="small" type="primary" plain @click="addActivity()">新增活动</el-button>
            <el-button size="small" type="primary" plain @click="goConfig()">全局配置</el-button>
          </div>
          <div class="mg-result-box">
            <el-table v-loading="table.listLoading" :data="tableData" ref="multipleTable" stripe>
              <el-table-column prop="ID" label="活动ID" width="80" align="center"></el-table-column>
              <el-table-column prop="Name" label="活动名称" > </el-table-column>
              <el-table-column prop="CreateTime" label="创建时间" width="150">
                <template slot-scope="{ row }">
                  {{ $moment(row.CreateTime).format("YYYY-MM-DD HH:mm:ss") }}
                </template>
              </el-table-column>
              <el-table-column label="活动状态" width="100">
                <template slot-scope="{ row }">
                  {{ statusEnum[row.Status] }}
                </template>
              </el-table-column>
              <el-table-column prop="updateTime" label="修改人/修改时间" width="250">
                <template slot-scope="{ row }">
                  {{ `${row.Updator}/${$moment(row.UpdateTime).format("YYYY-MM-DD HH:mm:ss")}` }}
                </template>
              </el-table-column>
              <el-table-column prop="operation" width="350" label="操作" align="center">
                <template slot-scope="{ row }">
                  <el-button
                    type="text"
                    size="small"
                    @click="editActivity(row.ID)"
                    >编辑</el-button
                  >
                  <el-button
                    type="text"
                    size="small"
                    @click="offActivity(row.ID, row.Name)"
                    v-if="row.Status==1"
                    >下线</el-button
                  >
                   <el-button
                    type="text"
                    size="small"
                    @click="onlineActivity(row.ID, row.Name)"
                    v-if="row.Status==0"
                    >上线</el-button
                  >
                  <el-button
                    type="text"
                    size="small"
                    @click="deleteActivity(row.ID, row.Name)"
                    >删除</el-button
                  >
                  <el-button type="text" size="small" @click="activityCouponEdit(row.ID)"
                    >商户券配置</el-button
                  >
                  <el-button type="text" size="small" @click="receiveRecord(row.ID)"
                    >领取记录</el-button
                  >  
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
    </div>
  </template>
  
  <script>
  import Pagination from "@/components/Pagination";
  import customDateTime from "@/components/customDateTimeV2";
  import { getInviteNewActivityList,updateInviteNewActivityStatus} from "@/api/xtd-api";
  import { mapGetters } from "vuex";
  export default {
    components: { Pagination, customDateTime },
    data() {
      return {
        searchData: {
          pageIndex: 1,
          pageSize: 10,
          TimeStart: "",
          TimeEnd: "",
          Name: "",
          Status: ""
        },
        table: {
          pageIndex: 1,
          pageSize: 10,
          total: 0,
          listLoading: true
        },
        tableData: [],
        statusEnum: {
          1: "已上线",
          0: "已下线",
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
      goConfig(){
        this.$router.push(`inviteNewConfig?mallid=${this.mallId}`);
      },
        activityCouponEdit(id){
            this.$router.push(`inviteNewActivityCouponList?mallid=${this.mallId}&id=${id}`);
        },
      editActivity(id) {
        this.$router.push(`inviteNewActivityEdit?mallid=${this.mallId}&id=${id}`);
      },
      addActivity() {
        this.$router.push(`inviteNewActivityEdit?mallid=${this.mallId}`);
      },
      receiveRecord(id) {
          this.$router.push(`inviteNewRecord?mallid=${this.mallId}&id=${id}`);
      },
      deleteActivity(id, name){
        this.$confirm(
          `将对【${name}】执行删除操作, 是否确认?`,
          "删除",
          {
            confirmButtonText: "确定",
            cancelButtonText: "取消",
            type: "warning"
          }
        )
          .then(() => {
            updateInviteNewActivityStatus({ id: id, status:-1 }).then(response => {
              if (response.m == 1) {
                if (response.d.bizCode == 1) {
                  this.$message.success("删除成功!");
                  this.getList(1);
                } else {
                  this.$message.error(response.d.msg);
                }
              } else {
                this.$message.error(response.e || "网络异常，请稍后重试！");
              }
            });
          })
          .catch(() => {});
      },
      offActivity(id, name) {
        this.$confirm(
          `将对【${name}】执行下线操作, 是否确认?`,
          "下线",
          {
            confirmButtonText: "确定",
            cancelButtonText: "取消",
            type: "warning"
          }
        )
          .then(() => {
            updateInviteNewActivityStatus({ id: id, status: 0 }).then(response => {
              if (response.m == 1) {
                if (response.d.bizCode == 1) {
                  this.$message.success("下线成功!");
                  this.getList(1);
                } else {
                  this.$message.error(response.d.msg);
                }
              } else {
                this.$message.error(response.e || "网络异常，请稍后重试！");
              }
            });
          })
          .catch(() => {});
      },
      onlineActivity(id, name) {
        this.$confirm(
          `将对【${name}】执行上线操作, 是否确认?`,
          "上线",
          {
            confirmButtonText: "确定",
            cancelButtonText: "取消",
            type: "warning"
          }
        )
          .then(() => {
            updateInviteNewActivityStatus({ id: id, status: 1 }).then(response => {
              if (response.m == 1) {
                if (response.d.bizCode == 1) {
                  this.$message.success("上线成功!");
                  this.getList(1);
                } else {
                  this.$message.error(response.d.msg);
                }
              } else {
                this.$message.error(response.e || "网络异常，请稍后重试！");
              }
            });
          })
          .catch(() => {});
      },
      getList(c) {
        if (c) {
          this.searchData.pageIndex = 1;
          this.searchData.pageSize = 10;
        }
  
        getInviteNewActivityList(this.searchData).then(response => {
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
        this.table.listLoading = true;
        this.searchData.pageIndex = this.table.pageIndex;
        this.searchData.pageSize = this.table.pageSize;
        this.getList();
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
  