<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <customTable
        ref="customTab"
        v-model="searchData"
        :SearchFun="IFSOfficeClubUserList"
        @selection-change="handleSelectionChange"
      >
        <template #SearchContent>
          <el-form ref="form" label-width="170px" size="large">
            <el-row>
              <el-col :span="7">
                <el-form-item label="用户名称">
                  <el-input placeholder="用户名称" v-model="searchData.Name" clearable> </el-input>
                </el-form-item>
              </el-col>
              <el-col :span="7">
                <el-form-item label="手机号">
                  <el-input placeholder="手机号" v-model="searchData.Mobile" clearable> </el-input>
                </el-form-item>
              </el-col>
              <el-col :span="7">
                <el-form-item label="会员卡号">
                  <el-input placeholder="会员卡号" v-model="searchData.CardNo" clearable>
                  </el-input>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="7">
                <el-form-item label="公司名称">
                  <el-input placeholder="公司名称" v-model="searchData.CompanyName" clearable>
                  </el-input>
                </el-form-item>
              </el-col>
              <el-col :span="7">
                <el-form-item label="公司地址">
                  <el-input placeholder="公司地址" v-model="searchData.CompanyAddress" clearable>
                  </el-input>
                </el-form-item>
              </el-col>
              <el-col :span="7">
                <el-form-item label="状态">
                  <el-select
                    clearable
                    :style="{ width: '100%' }"
                    v-model="searchData.Status"
                    filterable
                    placeholder="状态"
                  >
                    <el-option label="待审核" :value="0"></el-option>
                    <el-option label="审核通过" :value="1"></el-option>
                    <el-option label="审核不通过" :value="-1"></el-option>
                    <el-option label="作废" :value="2"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
          </el-form>
        </template>

        <template #ActionBtn>
          <el-button plain size="small" @click="Export()" type="primary">导出</el-button>
          <el-button plain size="small" @click="batchToVoid()" type="primary">批量作废</el-button>
        </template>
        <template #TableContent>
          <el-table-column type="selection" width="55"> </el-table-column>
          <el-table-column prop="UserId" label="用户id"></el-table-column>
          <el-table-column prop="UserName" label="用户名称"> </el-table-column>
          <el-table-column prop="Mobile" label="手机号"> </el-table-column>
          <el-table-column prop="CardNo" label="会员卡号"> </el-table-column>
          <el-table-column prop="CompanyName" label="公司名称"> </el-table-column>
          <el-table-column prop="CompanyAddress" label="公司地址"> </el-table-column>
          <el-table-column prop="Status" label="状态">
            <template slot-scope="{ row }">
              {{ Status[row.Status] }}
            </template>
          </el-table-column>
          <el-table-column prop="UpdateTime" width="250" label="最后修改">
            <template slot-scope="{ row }">
              <span>{{ row.UpdateTime }}&nbsp;{{ row.Updator }}</span>
            </template>
          </el-table-column>
          <el-table-column prop="operation" label="操作">
            <template slot-scope="{ row }">
              <el-button type="text" size="small" v-if="row.Status == 0" @click="edit(row)"
                >审核</el-button
              >
              <el-button type="text" size="small" v-if="row.Status != 0" @click="edit(row)"
                >查看</el-button
              >
              <el-button type="text" size="small" v-if="row.Status != 2" @click="ToVoidUser(row)"
                >作废</el-button
              >
            </template>
          </el-table-column>
        </template>
      </customTable>
    </div>
    <el-dialog
      title="审核Office Club用户"
      v-if="ShowUserInfo"
      :visible.sync="ShowUserInfo"
      width="500px"
    >
      <el-form :model="currUserInfo" label-width="120px">
        <el-form-item label="用户名称">
          <label>{{ currUserInfo.UserName }}</label>
        </el-form-item>
        <el-form-item label="手机号">
          <label>{{ currUserInfo.Mobile }}</label>
        </el-form-item>
        <el-form-item label="会员卡号">
          <label>{{ currUserInfo.CardNo }}</label>
        </el-form-item>
        <el-form-item label="公司名称">
          <label>{{ currUserInfo.CompanyName }}</label>
        </el-form-item>
        <el-form-item label="公司地址">
          <label>{{ currUserInfo.CompanyAddress }}</label>
        </el-form-item>
        <el-form-item label="门禁卡正面">
          <label>
            <el-image
              style="width: 100px; height: 100px"
              :src="formatImgUrl(currUserInfo.Positive, 200, 200)"
              fit="fill"
              :preview-src-list="[
                formatImgUrl(currUserInfo.Positive, 500, 800),
                formatImgUrl(currUserInfo.Verso, 500, 800)
              ]"
            ></el-image>
          </label>
        </el-form-item>
        <el-form-item label="门禁卡反面">
          <label>
            <el-image
              style="width: 100px; height: 100px"
              :src="formatImgUrl(currUserInfo.Verso, 200, 200)"
              fit="fill"
              :preview-src-list="[
                formatImgUrl(currUserInfo.Positive, 500, 800),
                formatImgUrl(currUserInfo.Verso, 500, 800)
              ]"
            ></el-image>
          </label>
        </el-form-item>
        <el-form-item label="审批意见">
          <label>
            <el-input
              type="textarea"
              placeholder="请输入审批意见"
              :autosize="{ minRows: 4 }"
              v-model="currUserInfo.ApprovalComments"
            >
            </el-input>
          </label>
        </el-form-item>
      </el-form>
      <div slot="footer" class="dialog-footer">
        <el-button type="primary" v-show="currUserInfo.Status == 0" @click="DoApproval(1)"
          >通 过</el-button
        >
        <el-button type="danger" v-show="currUserInfo.Status == 0" @click="DoApproval(-1)"
          >驳 回</el-button
        >
        <el-button
          @click="
            ShowUserInfo = false;
            currUserInfo = {};
          "
          >取 消</el-button
        >
      </div>
    </el-dialog>
  </div>
</template>

<script>
import customTable from "@/components/customTable";
import {
  IFSOfficeClubUserList,
  Approval,
  ToVoid,
  IFSOfficeClubUserListExport,
  BatchToVoid
} from "@/api/ifs-api";
import { formatImgUrl } from "@/utils";

import { mapGetters } from "vuex";
export default {
  components: {
    customTable
  },
  data() {
    return {
      Status: {
        0: "待审核",
        1: "审核通过",
        "-1": "审核不通过",
        2: "作废"
      },
      currUserInfo: {},
      ShowUserInfo: false,
      searchData: {
        Name: null,
        Mobile: null,
        CardNo: null,
        CompanyName: null,
        CompanyAddress: null,
        Status: null,
        pageInfo: {
          PageIndex: 1,
          PageSize: 10
        }
      },
      selectRows: [],
      isBatchToVoid: false
    };
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  methods: {
    formatImgUrl,
    IFSOfficeClubUserList,
    Export() {
      let that = this;
      IFSOfficeClubUserListExport(this.searchData).then(res => {
        if (res.d) {
          this.$confirm("导出成功是否到下载中心下载?", "提示", {
            confirmButtonText: "确定",
            cancelButtonText: "取消",
            type: "warning"
          })
            .then(() => {
              let gourl = `${process.env.VUE_APP_DownloadCenter}?mallID=${that.$route.query.mallid}&groupID=${that.$route.query.groupID}`;
              window.open(gourl);
            })
            .catch(() => {});
        }
      });
    },
    edit(row) {
      this.ShowUserInfo = true;
      this.currUserInfo = row;
    },
    DoApproval(status) {
      Approval({
        ApprovalComments: this.currUserInfo.ApprovalComments,
        Status: status,
        ID: this.currUserInfo.ID
      }).then(res => {
        if (res.d) {
          this.$message.success("审批成功");
          this.$refs.customTab.getList();
          this.ShowUserInfo = false;
        }
      });
    },
    ToVoidUser(row) {
      let then = this;
      then
        .$confirm("确定作废该用户?", "提示", {
          confirmButtonText: "确定",
          cancelButtonText: "取消",
          type: "warning"
        })
        .then(() => {
          ToVoid({ ID: row.ID }).then(res => {
            if (res.d) {
              then.$refs.customTab.getList();
              then.$message.success("作废成功");
            }
          });
        })
        .catch(() => {});
    },
    clearSelection() {
      this.selectRows = [];
      this.isBatchToVoid = false;
      this.$refs.customTab.clearSelection();
    },
    batchToVoid() {
        let that = this;
      if (that.selectRows) {
        let Ids = [];
        let userNames = "";
        that.selectRows.forEach(x => {
          userNames += `${x.UserName}、`;
          Ids.push(x.ID);
        });
        debugger
        that
          .$confirm(`确定作废${userNames.substr(0,userNames.length-1)}用户?`, "提示", {
            confirmButtonText: "确定",
            cancelButtonText: "取消",
            type: "warning"
          })
          .then(() => {
            BatchToVoid({ Ids: Ids }).then(res => {
              if (res.d) {
                that.$refs.customTab.getList();
                that.$message.success("作废成功");
              }
            });
          })
          .catch(() => {
            that.clearSelection();
          });
      }
    },
    handleSelectionChange(val) {
      this.selectRows = val;
    }
  }
};
</script>
<style scoped>
</style>
