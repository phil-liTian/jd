<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-search-box">
          <el-form ref="form" label-width="170px" size="large">
            <!-- <el-row>
              <el-col :span="8">
                <el-form-item label="词条显示内容">
                  <el-input placeholder="输入词条显示内容" v-model="searchData.Content" clearable>
                  </el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="词条备注">
                  <el-input placeholder="输入词条备注" v-model="searchData.Remarks" clearable>
                  </el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="状态">
                  <el-select
                    v-model="searchData.Status"
                    clearable
                    style="width:100%"
                    placeholder="全部"
                  >
                    <el-option :label="'上架'" :value="1"></el-option>
                    <el-option :label="'下架'" :value="0"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row> -->
            <el-form-item>
              <el-button size="small" icon="el-icon-search" round @click="getList(1)"
                >查询</el-button
              >
            </el-form-item>
          </el-form>
        </div>

        <div class="mg-operation-box">
          <el-button plain size="small" @click="add" type="primary">新增</el-button>
          <!-- <el-button plain size="small" @click="batchUpdateStatus(0)" type="primary"
            >批量下架</el-button
          >
          <el-button plain size="small" @click="batchUpdateStatus(1)" type="primary"
            >批量上架</el-button
          >
          <el-button plain size="small" @click="batchUpdateStatus(-1)" type="primary"
            >批量删除</el-button
          > -->
        </div>

        <div class="mg-result-box">
          <el-table
            v-loading="table.listLoading"
            :data="tableData"
            ref="multipleTable"
            stripe
          >
            <el-table-column prop="Id" label="编号"></el-table-column>
            <el-table-column prop="ChannelID" label="通道编号"></el-table-column>
            <el-table-column prop="ChannelName" label="通道名称"></el-table-column>
            <el-table-column prop="Bonus" label="所需积分">
              <template slot-scope="{ row }">
                {{ row.NeedBonus?row.Bonus:"无" }}
              </template>
            </el-table-column>
            <el-table-column prop="OpenLimitByDay" label="单日上限"></el-table-column>
            <el-table-column prop="UpdateTime" label="操作人/操作时间" width="300">
              <template slot-scope="{ row }"> {{ row.Updator }}/{{ row.UpdateTime }} </template>
            </el-table-column>
            <el-table-column label="操作" width="180" fixed="right">
              <template slot-scope="{ row }">
                <el-button type="text" size="small" @click="edit(row.Id)">修改</el-button>
                <el-button type="text" size="small" @click="goOpenDoorRecord(row.Id)">开门记录</el-button>
                <el-button type="text" size="small" @click="goAgreementAutoRecord(row.Id)">授权记录</el-button>
              </template>
            </el-table-column>
          </el-table>
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import Pagination from "@/components/Pagination";
import customUpload from "@/components/customUpload";
import customSystem from "@/components/custom-system";
import { formatImgUrl } from "@/utils";
import { getConfigList } from "@/api/zhaoshang-api";
import { GetShops } from "@/api/shjl-api";
import { mapGetters } from "vuex";
export default {
  components: { Pagination, customUpload, customSystem },
  data() {
    return {
      searchData: {
        Content: "",
        Remarks: "",
        Status: ""
      },
      table: {
        pageIndex: 1,
        pageSize: 10,
        total: 0,
        listLoading: true
      },
      tableData: [],
      isShowEditDialog: false,
      isShowEditRankDialog: false,
      dialogFormData: {
        Name: "",
        Thumbnail: "",
        TagNo: "",
        Id: ""
      },
      dialogTitle: "",
      Ids: []
    };
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  mounted() {
    this.getList();
    this.getShopData();
  },
  methods: {
    statusStrInit(status) {
      if (status == 1) return "上架";
      else if (status == 0) return "下架";
      else return "未知";
    },
    formatImgUrl(path, width, height) {
      return formatImgUrl(path, width, height);
    },
    reset() {
      this.searchData.pageIndex = 1;
      this.searchData.pageSize = 10;
    },
    async getList(c) {
      if (c) {
        this.searchData.pageIndex = 1;
        this.searchData.pageSize = 10;
      }
      getConfigList({MallID:this.mallId}).then(response => {
        if (response.m == 1) {
          this.tableData = response.d.data;
          //this.table.total = response.d.data.totalCount;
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
    },
    updateStatus(id, status) {
      var message = "";
      if (status == 0) {
        message = "下架";
      } else if (status == 1) {
        message = "上架";
      } else if (status == -1) {
        message = "删除";
      }
      if (!message) {
        this.$message({
          type: "fail",
          message: "操作异常"
        });
        return;
      }
      this.$confirm("此操作将会" + message + "该搜索词条, 是否确认" + message + "?", "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning"
      })
        .then(() => {
          updateSearchFoundStatus({ id: id, status: status }).then(response => {
            if (response.m == 1 && response.d.bizCode == 1) {
              this.$message({
                type: "success",
                message: "操作成功!"
              });
              this.getList(1);
            } else {
              this.$message({
                type: "fail",
                message: response.e || response.d.msg
              });
            }
          });
        })
        .catch(() => {});
    },
    batchUpdateStatus(status) {
      var message = "";
      if (status == 0) {
        message = "下架";
      } else if (status == 1) {
        message = "上架";
      } else if (status == -1) {
        message = "删除";
      }
      if (!message) {
        this.$message({
          type: "fail",
          message: "操作异常"
        });
        return;
      }
      //批量删除
      if (!this.Ids || this.Ids.length <= 0) {
        this.$message.error("请选择需要" + message + "的词条");
      } else {
        this.$confirm("此操作将会" + message + "所有选择词条,是否确认" + message + "?", "提示", {
          confirmButtonText: "确定",
          cancelButtonText: "取消",
          type: "warning"
        })
          .then(() => {
            updateSearchFoundStatus({ ids: this.Ids, status: status }).then(response => {
              if (response.m == 1 && response.d.bizCode == 1) {
                this.$message({
                  type: "success",
                  message: "操作成功!"
                });
                this.getList();
              } else {
                this.$message({
                  type: "fail",
                  message: response.e || response.d.msg
                });
              }
            });
          })
          .catch(() => {});
      }
    },
    add() {
      this.$router.push(`configEdit?mallid=${this.mallId}`);
    },
    goOpenDoorRecord(id){
      this.$router.push(`openDoorRecord?mallid=${this.mallId}&id=${id}`);
    },
    goAgreementAutoRecord(id){
      this.$router.push(`agreementAutoRecord?mallid=${this.mallId}&id=${id}`);
    },
    save() {
      this.$refs.dialogFormData.validate(async valid => {
        if (valid) {
          var sysData = await this.$refs.editSys.getSysfunctionData();
          this.dialogFormData.Url = sysData.Url;
          this.dialogFormData.SystemId = sysData.SysId;
          this.dialogFormData.SystemDesc = sysData.ResDesc;

          updateSearchFound({ ...this.dialogFormData, Id: this.dialogFormData.id }).then(res => {
            if (res.m == 1) {
              if (res.d.bizCode == 1) {
                this.$message.success("保存成功");
                this.getList();
                this.isShowEditDialog = false;
              } else {
                this.$message.error(res.d.msg);
              }
            } else {
              this.$message.error(res.m);
            }
          });
        }
      });
    },
    modifyRank(id) {
      GetLabel({ id: id }).then(res => {
        if (res.m == 1 && res.d.bizCode == 1) {
          this.dialogFormData = {
            Name: res.d.data.Name,
            Id: res.d.data.id,
            Rank: res.d.data.Rank,
            IsModifyRank: true
          };
          this.isShowEditDialog = true;
          this.dialogTitle = "修改权重";
        } else {
          this.$message({
            type: "fail",
            message: res.e || res.d.msg
          });
        }
      });
    },
    edit(id) {
      this.$router.push(`configEdit?mallid=${this.mallId}&id=${id}`);
    },
    getShopData() {
      GetShops({}).then(response => {
        this.shopData = response.data.data;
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
</style>
