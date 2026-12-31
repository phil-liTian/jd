<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{categoryInfo.Name}}-{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-search-box">
          <!-- <el-form ref="form" label-width="100px" size="large">
            <el-row>
              <el-col :span="8">
                <el-form-item label="分类名称">
                  <el-input placeholder="分类名称" v-model="searchData.Name" clearable> </el-input>
                </el-form-item>
              </el-col>
            </el-row>
            <el-form-item>
              <el-button size="small" icon="el-icon-search" round @click="getList(1)"
                >查询</el-button
              >
            </el-form-item>
          </el-form> -->
        </div>

        <div class="mg-operation-box">
          <el-button plain size="small" @click="add()" type="primary">新增</el-button>
        </div>

        <div class="mg-result-box">
          <el-table
            v-loading="table.listLoading"
            :data="tableData"
            ref="multipleTable"
            stripe
            @sort-change="tabSort"
          >
            <el-table-column prop="Id" label="编号" width="50"></el-table-column>
            <el-table-column prop="Title" label="标题"></el-table-column>
            <el-table-column prop="SystemDesc" label="跳转地址"></el-table-column>
            <el-table-column label="展示时间" width="300">
              <template slot-scope="{ row }">
                {{ row.StartTime ? row.StartTime + "至" + row.EndTime : "" }}
              </template>
            </el-table-column>
            <el-table-column prop="UserGroupName" label="适用人群"></el-table-column>
            <el-table-column prop="TriggerName" label="触发条件"></el-table-column>
            <!-- <el-table-column prop="StatusName" label="状态"></el-table-column> -->
            <el-table-column prop="UpdateTime" label="最后修改" width="250">
              <template slot-scope="{ row }">
                <span>{{ row.UpdateTime }}</span
                ><span v-if="row.Updator">/{{ row.Updator }}</span>
              </template>
            </el-table-column>
            <el-table-column label="操作" width="120" align="center">
              <template slot-scope="{ row }">
                <el-button type="text" size="small" @click="edit(row)">编辑</el-button>
                <!-- <el-button
                  type="text"
                  size="small"
                  @click="updateStatus(row.Id, 0)"
                  v-if="row.Status == 1"
                  >冻结</el-button
                >
                <el-button
                  type="text"
                  size="small"
                  @click="updateStatus(row.Id, 1)"
                  v-if="row.Status == 0"
                  >解冻</el-button
                > -->
                <el-button type="text" size="small" @click="updateStatus(row.Id, -1)"
                  >删除</el-button
                >
              </template>
            </el-table-column>
          </el-table>
        </div>
      </div>
    </div>
    <el-dialog
      :title="'新增轮播图'"
      :visible.sync="updateFormVisible"
      width="800px"
      v-if="updateFormVisible"
    >
      <el-form :model="updateFormData" :rules="rules" ref="updateFormData" label-width="180px">
        <el-form-item
          label="标题"
          prop="Title"
          :rules="[{ required: true, message: '请填写标题', trigger: 'blur' }]"
        >
          <el-input v-model="updateFormData.Title" placeholder="请填写标题"></el-input>
        </el-form-item>

        <el-form-item
          label="图片"
          prop="Image"
          :rules="[{ required: true, message: '请选择图片', trigger: 'blur' }]"
        >
          <customUpload
            :ShowSty="{ width: 150, height: 64 }"
            :height="320"
            :width="750"
            :check="true"
            fKey="Image"
            v-model="updateFormData"
          >
          </customUpload>
          <span
            class="el-upload__tip"
            style="color: #f56c6c; background-color: #fef0f0; padding: 10px; border-radius: 4px"
            >建议上传图片宽度尺寸为750Px*320Px的图片</span
          >
        </el-form-item>
        <el-form-item
          label="展示时间"
          prop="StartTime"
          :rules="[{ required: true, message: '请选择展示时间', trigger: 'blur' }]"
        >
          <custom-date-time
            ref="custombeginEnd"
            v-model="updateFormData"
            beginKey="StartTime"
            endKey="EndTime"
          ></custom-date-time>
        </el-form-item>
        <el-form-item
          label="适用人群"
          :rules="[{ required: true, message: '请选择适用人群', trigger: 'blur' }]"
          prop="UserGroup"
        >
          <el-select v-model="updateFormData.UserGroup" class="wd-400">
            <el-option :value="0" :label="'不限制'"></el-option>
            <el-option :value="1" :label="'非登录用户'"></el-option>
            <el-option :value="2" :label="'登录用户'"></el-option>
            <el-option :value="3" :label="'非会员'"></el-option>
            <el-option :value="4" :label="'会员'"></el-option>
          </el-select>
        </el-form-item>
        <el-form-item
          label="触发条件"
          :rules="[{ required: true, message: '请选择触发条件', trigger: 'blur' }]"
          prop="Trigger"
        >
          <el-select v-model="updateFormData.Trigger" class="wd-400">
            <el-option :value="0" :label="'每次进入'"></el-option>
            <el-option :value="1" :label="'首次进入'"></el-option>
          </el-select>
        </el-form-item>
        <el-form-item label="跳转链接">
          <custom-system
            ref="editActivitySys"
            :sysId="updateFormData.SystemId"
            v-model="updateFormData.SystemId"
          ></custom-system>
        </el-form-item>
        <!-- <el-form-item label="权重">
          <el-input-number v-model="addModel.Weight" controls-position="right"></el-input-number>
        </el-form-item> -->
      </el-form>
      <div slot="footer" class="dialog-footer">
        <el-button type="primary" @click="doUpdateBanner">确 认</el-button>
      </div>
    </el-dialog>
  </div>
</template>

<script>
import Pagination from "@/components/Pagination";
import {
  getNationalCategoryBanner,
  updateNationalCategoryBanner,
  updateCategoryBannerStatus,
  getCategory
} from "@/api/tianhuan-api";
import { mapGetters } from "vuex";
import { MemberCardConfig } from "@/api/common";
import customSystem from "@/components/custom-system";
import moment from "moment";
import customUpload from "@/components/customUpload/customCropper";
import customDateTime from "@/components/customDateTimeV2";
export default {
  components: { Pagination, customSystem, customUpload, customDateTime },
  data() {
    return {
      categoryId: 0,
       categoryInfo: {
        Name: ""
      },
      searchData: {
        TradeStartTime: moment(new Date()).format("YYYY-MM-DD 00:00:00"),
        TradeEndTime: moment(new Date())
          .add(1, "days")
          .format("YYYY-MM-DD 00:00:00")
      },
      table: {
        pageIndex: 1,
        pageSize: 10,
        total: 20,
        listLoading: true
      },
      updateFormData: {
        Name: ""
      },
      tableData: [],
      updateFormVisible: false,
      blackOrders: [],
      currentBlackID: 0,
      memberCardConfigData: []
    };
  },
  mounted() {
    this.categoryId = this.$route.query.id || 0;
    if (!this.categoryId) {
      this.$message({
        type: "fail",
        message: "页面异常",
        onClose: () => {
          this.$router.go(-1);
        }
      });
    } else {
      getCategory({ Id: this.categoryId }).then(res => {
        if (res.m == 1) {
          if (res.d.bizCode == 1 && res.d.data) {
            this.getList();
            this.categoryInfo = _.cloneDeep(res.d.data)
          } else {
            this.$message({
              type: "fail",
              message: res.d.msg || "",
              onClose: () => {
                this.$router.go(-1);
              }
            });
          }
        } else {
          this.$message({
            type: "fail",
            message: res.m,
            onClose: () => {
              this.$router.go(-1);
            }
          });
        }
      })

    }

    //this.getMemberCardConfig();
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  methods: {
    updateStatus(id, status) {
      var message = "";
      if (status == 0) {
        message = "冻结";
      } else if (status == 1) {
        message = "解冻";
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
      this.$confirm("此操作将会" + message + "该轮播图, 是否确认" + message + "?", "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning"
      })
        .then(() => {
          updateCategoryBannerStatus({ id: id, status: status }).then(response => {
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
    getMemberCardConfig() {
      MemberCardConfig({}).then(res => {
        if (res.m == 1 && res.d && res.d.bizCode == 1 && res.d.data) {
          this.memberCardConfigData = res.d.data.sort((a, b) => {
            return a.CardLevel - b.CardLevel;
          });
        }
      });
    },
    add() {
      this.updateFormData = _.cloneDeep({
        CategoryId: this.categoryId,
        Image: "",
        SystemId: "0",
        Title: "",
        UserGroup: 0,
        Trigger: 0,
        StartTime: "",
        EndTime: ""
      });
      this.updateFormVisible = true;
    },
    edit(row) {
      this.updateFormData = _.cloneDeep({ ...row });
      this.updateFormVisible = true;
    },
    doUpdateBanner() {
      this.$refs.updateFormData.validate(async valid => {
        if (valid) {
          var sysData = await this.$refs.editActivitySys.getSysfunctionData();
          this.updateFormData.LinkUrl = sysData.Url;
          this.updateFormData.SystemId = sysData.SysId;
          if (!sysData.ResDesc ||sysData.ResDesc !== undefined || !sysData.ResDesc.includes("undefined")) {
           this.updateFormData.SystemDesc = sysData.ResDesc;
          }
          updateNationalCategoryBanner({ ...this.updateFormData }).then(res => {
            if (res.m == 1) {
              if (res.d.bizCode == 1) {
                this.$message.success("保存成功");
                this.getList();
                this.updateFormVisible = false;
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
    tabSort(v1) {
      let sorttype = null;
      if (v1.order == "descending") {
        sorttype = 1;
      } else if (v1.order == "ascending") {
        sorttype = 2;
      }
      this.searchData.Sort = sorttype;
      this.getList(1);
    },
    async getList(c) {
      if (c) {
        this.table.pageIndex = 1;
        this.searchData.pageIndex = 1;
        this.searchData.pageSize = 10;
      }
      this.searchData.ReserveTime_Start = null;
      this.searchData.ReserveTime_End = null;
      if (this.searchData.ReserveTime) {
        this.searchData.ReserveTime_Start = this.searchData.ReserveTime[0] + " 00:00:00";
        this.searchData.ReserveTime_End = this.searchData.ReserveTime[1] + " 23:59:59";
      }

      getNationalCategoryBanner({ ...this.searchData, CategoryId: this.categoryId }).then(
        response => {
          if (response.m == 1) {
            this.tableData = response.d.data;
            //this.table.total = response.d.data.totalCount;
          }
          this.table.listLoading = false;
          console.log(this.tableData, "this.tableData");
        }
      );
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
</style>
