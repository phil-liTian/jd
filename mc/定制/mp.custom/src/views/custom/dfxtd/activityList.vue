<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>

      <customTable ref="customTab" v-model="searchData" :SearchFun="getActivityList">
        <template #SearchContent>
          <el-form ref="form" label-width="170px" size="large">
            <el-row>
              <el-col :span="8">
                <el-form-item label="内容标题">
                  <el-input placeholder="内容标题" v-model="searchData.activityTitle" clearable></el-input>
                </el-form-item>
              </el-col>

              <el-col :span="8">
                <el-form-item label="展示时间">
                  <custom-date-time
                    ref="custombeginEnd"
                    v-model="searchData"
                    beginKey="startTime"
                    endKey="endTime"
                  ></custom-date-time>
                </el-form-item>
              </el-col>
            </el-row>
          </el-form>
        </template>

        <template #ActionBtn>
          <el-button plain size="small" v-if="checkPermission('DongFangXinTianDi_InviteActivityEdit')" @click="gotoEdit()" type="primary">新增活动</el-button>
          <el-button plain size="small" v-if="checkPermission('DongFangXinTianDi_InviteRecordList')" @click="gotoOrderList()" type="primary">邀请记录</el-button>
        </template>

        <template #TableContent>
          <el-table-column prop="id" width="100" label="ID"></el-table-column>
          <el-table-column prop="activityNo" width="160" label="活动编号"></el-table-column>
          <el-table-column prop="title" label="活动名称"></el-table-column>
          <el-table-column prop="showTime" width="180" label="活动时间">
            <template slot-scope="{ row }">
              <span v-html="row.startTime + '<br/>' + row.endTime"></span>
            </template>
          </el-table-column>
          <el-table-column prop="cardTitle" label="邀新目标等级"></el-table-column>
          <el-table-column prop="limitCount" label="邀新名额"></el-table-column>
          <el-table-column prop="hasRewardCoupon" label="是否送券">
            <template slot-scope="{ row }">
              <span>{{ row.hasRewardCoupon ? "是" : "" }}</span>
            </template>
          </el-table-column>
          <el-table-column prop="hasProtection" label="是否保级">
            <template slot-scope="{ row }">
              <span>{{ row.hasProtection ? "是" : "" }}</span>
            </template>
          </el-table-column>
          <el-table-column prop="status" label="状态">
            <template slot-scope="{ row }">
              <el-tag :type="orderStatusCssInit(row.status)">{{
                orderStatusInit(row.status)
              }}</el-tag>
            </template>
          </el-table-column>
          <!-- <el-table-column prop="bizStatus" width="150" label="状态"></el-table-column> -->
          <el-table-column prop="createTime" width="160" label="创建时间/创建人">
            <template slot-scope="{ row }">
              <span>{{ row.createTime }},{{ row.creator }}</span>
            </template>
          </el-table-column>
          <!-- <el-table-column prop="creator" width="200" label="创建人"></el-table-column> -->
          <el-table-column prop="updateTime" width="160" label="修改时间/修改人">
            <template slot-scope="{ row }">
              <span>{{ row.updateTime }},{{ row.updator }}</span>
            </template>
          </el-table-column>
          <!-- <el-table-column prop="updator" width="200" label="修改人"></el-table-column> -->
          <el-table-column prop="operation" width="200" label="操作">
            <template slot-scope="{ row }">
              <el-button type="text" size="small" @click="clipboard(row, $event)">复制活动链接</el-button>
              <el-button type="text" size="small" v-if="checkPermission('DongFangXinTianDi_InviteRecordList')" @click="gotoOrderList(row.id)">邀请记录</el-button>
              <el-button type="text" size="small" v-if="checkPermission('DongFangXinTianDi_InviteActivityEdit')" @click="gotoEdit(row.id)">编辑 </el-button>
              <el-button type="text" size="small" v-if="checkPermission('DongFangXinTianDi_InviteActivity_ChangeStatus') && row.status !== 1" @click=" changeStatus(row.id, 1)">上架
              </el-button>
              <el-button type="text" size="small" v-if="checkPermission('DongFangXinTianDi_InviteActivity_ChangeStatus') && row.status !== 1" @click=" changeStatus(row.id, -1)">删除
              </el-button>
              <el-button type="text" size="small" v-if="checkPermission('DongFangXinTianDi_InviteActivity_ChangeStatus') && row.status === 1" @click=" changeStatus(row.id, 2)">下架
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
import { formatImgUrl } from "@/utils";
import handleClipboard from "@/utils/clipboard";

import { mapGetters } from "vuex";
import {
  CopyActivityByID,
  ChangeActivityStatus,
  GetActivityList
} from "@/api/dfxtd-api";

export default {
  components: {
    customTable,
    customDateTime
  },
  data() {
    return {
      formData: {},
      searchData: {
        activityTitle: "",
        startTime: "",
        endTime: ""
      }

    };
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  mounted() {
  },
  methods: {
    getActivityList: GetActivityList,
    orderStatusInit(status) {
      if (status == 1) return "已上架";
      else return "已下架";
    },
    orderStatusCssInit(status) {
      if (status == 1) return "success";
      else return "info";
    },
    clipboard(row, event) {
      handleClipboard(`https://m.mallcoo.cn/a/custom/${this.mallId}/DFXTD/inviteActivity?Id=${row.activityNo}`, event);
    },
    gotoCopy(gid) {

      var self = this;
      self
        .$confirm(
          "此操作将会复制该活动, 是否确认?",
          "提示",
          {
            confirmButtonText: "确定",
            cancelButtonText: "取消",
            type: "warning"
          }
        )
        .then(() => {
          CopyActivityByID({ id: gid }).then(response => {
            if (response.m == 1) {
              debugger;
              if (response.d.bizCode == 1 && response.d.data > 0) {
                self.$message({
                  message: "复制成功",
                  type: "success",
                  onClose: () => {
                    self.$refs.customTab.getList();
                  }
                });
                window.open(
                  `${process.env.VUE_APP_LOCAL}a/custom/dfxtd/activityDetail?mallid=${this.mallId}&id=${response.d.data}`
                );
              } else {
                self.$message.error(response.d.msg);
              }
            } else {
              self.$message.error(response.e);
            }
          });
        })
        .catch(() => { });

    },
    gotoOrderList(id) {
      if (id) {
        window.open(
          `${process.env.VUE_APP_LOCAL}a/custom/dfxtd/inviteRecordList?mallid=${this.mallId}&id=${id}`
        );
      } else {
        window.open(
          `${process.env.VUE_APP_LOCAL}a/custom/dfxtd/inviteRecordList?mallid=${this.mallId}`
        );
      }
    },
    gotoEdit(id) {
      if (id) {
        window.open(
          `${process.env.VUE_APP_LOCAL}a/custom/dfxtd/activityDetail?mallid=${this.mallId}&id=${id}`
        );
      } else {
        window.open(
          `${process.env.VUE_APP_LOCAL}a/custom/dfxtd/activityDetail?mallid=${this.mallId}`
        );
      }
    },
    resetFun() {
      this.searchData = {
        activityTitle: null,
        startTime: "",
        endTime: ""
      };
    },
    formatImgUrl(path, width, height) {
      return formatImgUrl(path, width, height);
    },
    changeStatus(gid, type) {
      var self = this;
      self
        .$confirm(
          "此操作将会" + (type == 1 ? "上架" : type == 2 ? "下架" : "删除") + "该活动, 是否确认?",
          "提示",
          {
            confirmButtonText: "确定",
            cancelButtonText: "取消",
            type: "warning"
          }
        )
        .then(() => {
          debugger;
          ChangeActivityStatus({ id: gid, status: type }).then(response => {
            if (response.m == 1) {
              if (response.d.bizCode == 1 && response.d.data) {
                self.$message({
                  message: "修改成功",
                  type: "success",
                  onClose: () => {
                    // self.getStoredCardList();
                    self.$refs.customTab.getList();
                    // window.location.reload();
                  }
                });
              } else {
                self.$message.error(response.d.msg);
              }
            } else {
              self.$message.error(response.e);
            }
          });
        })
        .catch(() => { });
    },
    
  }
};
</script>
<style lang="scss" scoped>
</style>