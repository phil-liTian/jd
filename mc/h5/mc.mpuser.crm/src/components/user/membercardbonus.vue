<template>
  <div class="member-card-box">
    <el-form  v-if="showSearch" ref="form" size="large" label-width="130px" class="mg-b-20">
      <el-row :gutter="18">
        <el-col :span="9">
          <el-form-item label="可用项目">
            <el-select
              v-model="searchData.projectId"
              style="width: 100%"
              clearable
              placeholder="请选择项目"
            >
              <el-option
                :value="item.id"
                :label="item.name"
                v-for="item in groupProjects"
                :key="item.id"
              ></el-option>
            </el-select>
          </el-form-item>
        </el-col>
        <el-col :span="9">
          <el-form-item label="会员池or积分池">
            <el-select
              v-model="searchData.businessPoolType"
              style="width: 100%"
              clearable
              placeholder="请选择"
            >
              <el-option :value="1" label="会员池"></el-option>
              <el-option :value="2" label="积分池"></el-option>
              <el-option :value="3" label="会员积分池"></el-option>
            </el-select>
          </el-form-item>
        </el-col>
      </el-row>
      <el-row>
        <el-col :span="6">
          <el-form-item>
            <el-button size="small" @click="searchHandle" icon="el-icon-search" round>搜索</el-button>
          </el-form-item>
        </el-col>
      </el-row>
    </el-form>
    <div class="pg-result-box hasloading">
      <LoadingArea v-show="history.loading" />
      <transition name="fade">
        <el-row :gutter="24">
          <el-col
            :span="12"
            class="mg-b-20"
            v-for="(item, index) in history.tableData"
            :key="index"
          >
            <div class="mebonus-item">
              <div class="mebonus-in">
                <div class="mebonus-top">
                  <div class="mebonus-left">
                    <i class="el-icon-s-home mebonus-icon"></i>
                    <span class="mebonus-tit mg-l-15">{{ item.name }}</span>
                  </div>
                  <div class="mebonus-right">{{ businessType[item.businessType] }}</div>
                </div>
                <el-form label-width="130px" class="user-form">
                  <template v-if="item.businessType == 1 || item.businessType == 3">
                    <el-form-item label="消费成长值：" class="mg-b-0">
                        {{
                        (item.consumeGrowthValue === null ) ? 0 : item.consumeGrowthValue
                        }}
                      </el-form-item>
                      <el-form-item label="不动产成长值：" class="mg-b-0">
                        {{
                        (item.isAssetAccount === null || item.isAssetAccount === 0 ) ? '未激活' : item.assetGrowthValue
                        }}
                      </el-form-item>
                    <el-form-item label="会员卡号：" class="mg-b-0">
                      {{
                      item.cardNo
                      }}
                    </el-form-item>
                    <el-form-item label="会员卡等级：" class="mg-b-0">
                      {{
                      item.cardTitle
                      }}
                      <span :class="statusClass[item.bizStatus]" style="float:right">
                      {{
                        bizStatus[item.bizStatus]
                      }}
                      </span>
                    </el-form-item>
                    <el-form-item label="会员有效期：" class="mg-b-0">
                      {{
                      item.cardEndTime
                      }}
                    </el-form-item>
                  </template>
                  <el-form-item
                    label="剩余可用积分："
                    class="mg-b-0"
                    v-if="item.businessType == 2 || item.businessType == 3"
                  >{{ item.bonus }}</el-form-item>
                  <el-form-item v-if="item.businessType == 2"
                    label="创建时间："
                    class="mg-b-0"
                  >{{ item.createTime }}</el-form-item>
                  <el-form-item v-else
                    label="开卡时间："
                    class="mg-b-0"
                  >{{ item.registerTime }}</el-form-item>
                  <el-form-item label="可用项目：" class="mg-b-0">
                    <p class="project-tip" @click="tapProjectHandle(item.projects)">
                      {{
                      projectHandle(item.projects)
                      }}
                    </p>
                  </el-form-item>
                </el-form>
              </div>
            </div>
          </el-col>
        </el-row>
      </transition>
      <EmptyArea v-show="!history.loading && !history.tableData.length" style="top:30px" />
    </div>
    <div class="pg-pagination-box" v-if="history.total>history.pageSize">
      <el-pagination
        @current-change="handleCurrentChange"
        :current-page.sync="history.currentPage"
        :page-size="history.pageSize"
        layout="total, prev, pager, next"
        :total="history.total"
      ></el-pagination>
    </div>
    <el-dialog title="可用项目" :visible.sync="isShowProjectDialog" width="700px">
      <el-form ref="projectform" label-width="130px">
        <el-form-item label="可用项目：">
          <div class="project-dialogcon">{{ projectCon }}</div>
        </el-form-item>
      </el-form>
      <div slot="footer" class="dialog-footer">
        <el-button @click="isShowProjectDialog = false" size="medium">取消</el-button>
        <el-button @click="isShowProjectDialog = false" type="primary" size="medium">确 定</el-button>
      </div>
    </el-dialog>
  </div>
</template>
<script>
import { mapGetters } from "vuex";
import { getUserPool } from "@/api/user/index";
import { businessType, projectHandle,bizStatus } from "@/utils/enum.js";
export default {
  name: "MemberCardBonus",
  props: {
    memberbonusPools: {
      type: Array,
      value: [],
    },
    groupProjects: {
      type: Array,
      value: [],
    },
    showSearch: {
      type: Boolean,
      value: true,
      default:true
    },
    pageSize: {
      type: Number,
      value: 4,
      default:4
    }
  },
  data() {
    return {
      searchData: {},
      statusClass: {
        1: "status-green",
        2: "status-red",
      },
      history: {
        pageIndex: 1,
        pageSize: 4,
        currentPage: 1,
        prePageIndex: 1,
        total: 0,
        loading: true,
        tableData: [],
      },
      isShowProjectDialog: false,
      projectCon: "",
      businessType,
      bizStatus,
    };
  },
  computed: {
    ...mapGetters(["groupId", "projectId","userId"]),
  },
  mounted() {
    this.history.pageSize=this.pageSize;
    this.getUserPool();
  },
  methods: {
    tapProjectHandle(projects) {
      const con = projectHandle(projects);
      if (con.length < 30) {
        return;
      }
      this.projectCon = con;
      this.isShowProjectDialog = true;
    },
    handleCurrentChange(currentpage) {
      this.history.pageIndex = currentpage;
      this.history.prePageIndex = currentpage;
      this.getUserPool();
    },
    searchHandle() {
      this.history.total = 0;
      this.history.loading = true;
      this.history.tableData = [];
      this.history.prePageIndex = 1;
      this.history.pageIndex = 1;
      this.getUserPool();
    },
    getUserPool() {
      let { userId, groupId,projectId } = this,
        { pageIndex, pageSize, prePageIndex } = this.history,
        data = {
          pageIndex,
          pageSize,
          prePageIndex,
          userId,
          groupId,
          projectId,
          ...this.searchData,
        };

      getUserPool(data).then((res) => {
        let { bizCode, data, msg } = res || {},
          { list, totalCount } = data || {};
        this.history.tableData = list;
        this.history.total = totalCount;
        this.history.loading = false;
        if (bizCode != 1) {
          this.$message({
            message: msg,
            type: "warning",
          });
        }
      });
    },
    projectHandle,
  },
};
</script>
<style scoped lang="scss">
.member-card-box {
  //min-height: 300px;
}
.project-dialogcon {
  max-height: 350px;
  overflow-y: auto;
}
::v-deep.mebonus-item {
  background: #ffffff;
  box-shadow: 0 0 24px 0 rgba(0, 0, 0, 0.08);
  border-radius: 2px;
  min-height: 168px;
  min-width: 390px;
  .project-tip {
    height: 32px;
    overflow: hidden;
    text-overflow: ellipsis;
    white-space: nowrap;
  }
  .el-form-item__content {
    word-break: break-all;
  }
  .el-form-item__label {
    text-align: left !important;
    padding-left: 20px !important;
  }
  .mebonus-in {
    padding: 10px 12px;
  }
  .mebonus-top {
    display: flex;
    justify-content: space-between;
    align-items: center;
  }
  .mebonus-left {
    display: flex;
    align-items: center;
  }
  .mebonus-icon {
    color: #81c2ff;
    font-size: 20px;
  }
  .mebonus-tit {
    display: inline-block;
    width: 280px;
    font-size: 16px;
    color: #303133;
  }
  .user-form {
    margin-top: 15px;
  }
}
</style>