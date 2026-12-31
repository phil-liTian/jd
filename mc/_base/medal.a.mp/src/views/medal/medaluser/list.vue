<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-search-box">
          <el-form label-width="170px" size="large">
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="用户ID">
                  <el-input
                    v-model="searchData.userID"
                    placeholder="请输入用户ID"
                    clearable
                  ></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="手机号">
                  <el-input
                    v-model="searchData.mobile"
                    placeholder="请输入手机号"
                    clearable
                  ></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="状态">
                  <el-select
                    v-model="searchData.isBlack"
                    style="width: 100%"
                    clearable
                    placeholder="请选择状态"
                  >
                    <el-option :value="false" label="正常"></el-option>
                    <el-option :value="true" label="黑名单"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row :gutter="24"> </el-row>
            <el-form-item>
              <el-button size="small" icon="el-icon-search" round @click="getList">搜索</el-button>
            </el-form-item>
          </el-form>
        </div>
        <div class="mg-result-box">
          <el-table
            v-loading="table.listLoading"
            :data="this.table.pageData"
            ref="multipleTable"
            stripe
          >
            <el-table-column prop="userID" label="用户ID" width="220"></el-table-column>
            <el-table-column prop="mobile" label="手机号" width="280"></el-table-column>
            <el-table-column label="状态" width="200">
              <template slot-scope="scope">
                {{ convertUserStatus(scope.row.isBlack) }}
              </template>
            </el-table-column>
            <el-table-column label="操作">
              <template slot-scope="scope">
                <el-button
                  v-if="scope.row.isBlack == false && checkPermission('BlackUser')"
                  @click="UserBlack(scope.row.userID)"
                  type="text"
                  size="small"
                  >移入黑名单</el-button
                >
                <el-button
                  v-if="scope.row.isBlack == true && checkPermission('BlackUser')"
                  @click="RemoveUserBlack(scope.row.userID)"
                  type="text"
                  size="small"
                  >移出黑名单</el-button
                >
                <el-button
                  v-if="checkPermission('UserDetail')"
                  @click="viewUserDetail(scope.row.userID)"
                  type="text"
                  size="small"
                  >查看明细</el-button
                >
                <el-link
                  v-if="checkPermission('UserCenterDetail')"
                  :href="ConvertUserCenterUrl(scope.row.cardID)"
                  target="_blank"
                  style="color: #409eff; font-size: 12px; margin: 0 10px 0 10px"
                  >用户详情</el-link
                >
                <el-button
                  v-if="checkPermission('ReissueMedal')"
                  @click="
                    openreissueMedalWindow(scope.row.userID, scope.row.mobile, scope.row.mallCardNo)
                  "
                  type="text"
                  size="small"
                  >补发勋章</el-button
                >
              </template>
            </el-table-column>
          </el-table>
        </div>
        <div class="mg-pagination-box">
          <pagination
            v-show="table.totalCount > 0"
            :total="table.totalCount"
            :page.sync="table.pageIndex"
            :limit.sync="table.pageSize"
            @pagination="pagination"
          />
        </div>
        <div>
          <el-dialog
            title="补发勋章"
            :visible.sync="dialogReissueMedalVisible"
            style="width: 60%; margin: 0 auto"
          >
            <el-form :model="formData" ref="form" :rules="formRules">
              <el-form-item label="选择勋章" prop="medalID">
                <el-select
                  v-model="formData.medalID"
                  filterable
                  placeholder="请选择勋章"
                  style="width: 300px"
                >
                  <el-option
                    v-for="item in medallist"
                    :key="item.id"
                    :label="item.name"
                    :value="item.id"
                  >
                    <span style="float: left">{{ item.id }}</span>
                    <span
                      style="
                        float: right;
                        color: #409eff;
                        font-size: 13px;
                        max-width: 400px;
                        text-overflow: ellipsis;
                        overflow: hidden;
                      "
                      >{{ item.name }}</span
                    >
                  </el-option>
                </el-select>
              </el-form-item>
            </el-form>
            <div slot="footer" class="dialog-footer">
              <el-button @click="dialogReissueMedalVisible = false">取 消</el-button>
              <el-button type="primary" @click="reissueMedal">确认发放</el-button>
            </div>
          </el-dialog>
        </div>
        <div>
          <UserDetail ref="UserDetailRef" :userID="this.userID"></UserDetail>
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import Pagination from "@/components/Pagination";
import UserDetail from "../medaluser/userdetail.vue";
import { mapGetters } from "vuex";
import config from "@/utils/config";
import {
  getMedalUserList,
  updateUserBlackStatus,
  reissueMedal,
  getMedalList
} from "@/api/medaluser";
export default {
  components: { Pagination, UserDetail },
  data() {
    return {
      formData: {
        mallID: "",
        source: 2
      },
      searchData: {},
      formRules: {
        medalID: [{ required: true, message: "必填", trigger: "change" }]
      },
      table: {
        pageIndex: 1,
        pageSize: 10,
        totalCount: 0,
        pageData: [],
        listLoading: true
      },
      userID: 0,
      medallist: [],
      dialogReissueMedalVisible: false
    };
  },
  created() {
    this.getList();
    this.getMedalList();
  },
  computed: {
    ...mapGetters(["mallId", "mallInfo"])
  },
  mounted() {
    this.formData.mallID = this.mallId;
  },
  methods: {
    onSubmit() {},
    convertUserStatus(isBlack) {
      if (isBlack) {
        return "黑名单";
      } else {
        return "正常";
      }
    },
    //获取勋章列表
    async getMedalList() {
      let res = await getMedalList({ mallID: this.mallId });
      if (res.m == 1) {
        this.medallist = res.d;
      }
    },
    //用户详情
    async viewUserDetail(userID) {
      this.userID = userID;
      this.$refs.UserDetailRef.showDialog();
    },
    ConvertUserCenterUrl(cardID) {
      var url = `${config.userCenter}/Member/MallMemberDetail/${cardID}?mallID=${this.mallId}&groupID=1`;
      return url;
    },
    //拉黑用户
    async UserBlack(userID) {
      let res = await updateUserBlackStatus({ id: userID, status: 0 });
      if (res.m == 1) {
        if (res.d) {
          this.$message.success("拉入黑名单成功");
          this.getList();
        } else {
          this.$message.error("拉入黑名单失败");
        }
      }
    },
    openreissueMedalWindow(userID, mobile, mallCardNo) {
      this.formData.userID = userID;
      this.formData.mobile = mobile;
      this.formData.mallCardNo = mallCardNo;
      this.dialogReissueMedalVisible = true;
    },
    //补发勋章
    reissueMedal() {
      this.$confirm("确认向用户发放该勋章吗？发出后不可撤回！", "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning"
      })
        .then(() => {
          this.$refs.form.validate(async (valid, error) => {
            if (!valid) {
              return false;
            } else {
              this.formData.medalName = this.medallist.find(
                n => n.id == this.formData.medalID
              ).name;
              let res = await reissueMedal(this.formData);
              if (res.m == 1) {
                if (res.d) {
                  this.$message.success("发放成功");
                  this.dialogReissueMedalVisible = false;
                } else {
                  this.$message.error("发放失败");
                }
              }
            }
          });
        })
        .catch(() => {});
    },
    //移除拉黑
    async RemoveUserBlack(userID) {
      let res = await updateUserBlackStatus({ id: userID, status: 1 });
      if (res.m == 1) {
        if (res.d) {
          this.$message.success("移除黑名单成功");
          this.getList();
        } else {
          this.$message.error("移除黑名单失败");
        }
      }
    },
    async getList() {
      this.table.listLoading = true;
      var pageIndex = this.table.pageIndex;
      var pageSize = this.table.pageSize;
      var mobile = this.searchData.mobile;
      var isBlack = this.searchData.isBlack;
      await getMedalUserList({
        pageIndex: pageIndex,
        pageSize: pageSize,
        mobile: mobile,
        isBlack: isBlack,
        userID: this.searchData.userID,
        mallID: this.mallId
      })
        .then(res => {
          this.table.listLoading = false;
          if (res.m == 1) {
            this.table.pageData = res.d.data;
            this.table.totalCount = res.d.totalCount;
          } else {
            this.table.pageData = [];
            this.table.totalCount = 0;
          }
        })
        .catch(async () => {
          this.table.listLoading = false;
        });
    },
    pagination(e) {
      this.table.pageIndex = e.page;
      this.table.pageSize = e.limit;
      this.table.listLoading = true;
      this.getList();
    }
  }
};
</script>