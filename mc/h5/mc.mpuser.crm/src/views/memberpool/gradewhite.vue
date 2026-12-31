<template>
  <div class="app-container">
    <div class="pg-box">
      <div class="pg-tit-bar">
        <h1>降级白名单列表</h1>
      </div>
      <div class="pg-con-box">
        <div class="pg-search-box">
          <el-form ref="form" :model="tableSearchData" class="gradewhite-search-form search-form" size="large" label-width="170px">
            <el-row :gutter="20">
              <el-col :span="8">
                <el-form-item label="关键字">
                  <el-input
                    v-model="tableSearchData.keyword"
                    clearable
                    placeholder="请输入会员卡号、手机号"
                  />
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="开卡项目" v-if="!projectId">
                  <el-select
                    v-model="tableSearchData.kkProjectId"
                    style="width: 100%"
                    placeholder="请选择"
                    clearable
                  >
                    <el-option
                      v-for="(item, index) in projectOptions"
                      :key="index"
                      :label="item.name"
                      :value="item.id"
                    />
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="添加时间" v-if="!projectId" >
                  <el-date-picker
                    v-model="tableSearchData.createTime"
                    style="width: 100%"
                    clearable
                    type="datetimerange"
                    range-separator="至"
                    start-placeholder="开始时间"
                    end-placeholder="结束时间"
                    :default-time="['00:00:00', '23:59:59']"
                  />
                </el-form-item>
                <el-form-item label="标记时间" v-if="projectId" >
                  <el-date-picker
                    v-model="tableSearchData.updateTime"
                    style="width: 100%"
                    clearable
                    type="datetimerange"
                    range-separator="至"
                    start-placeholder="开始时间"
                    end-placeholder="结束时间"
                    :default-time="['00:00:00', '23:59:59']"
                  />
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item>
                  <el-button size="small" icon="el-icon-search" round @click="searchHandle"
                    >查询</el-button
                  >
                </el-form-item>
              </el-col>
            </el-row>
          </el-form>
        </div>
        <div class="pg-search-box pd-l-20 pd-b-20">
          <el-button
                v-if="checkPermission('GradeWhiteExport')"
                icon="el-icon-download"
                plain
                size="small"
                type="primary"
                @click="exportHandle"
                >导出
          </el-button>
          <el-button
                v-if="checkPermission('GradeWhiteListEdit') && !projectId"
                plain
                size="small"
                type="primary"
                @click="manage()"
                >管理
          </el-button>
          <el-button
            v-if="checkPermission('GradeWhiteListEdit') && !projectId"
            type="primary"
            size="small"
            plain
            :disabled="disabled"
            @click="add()"
            >新增降级白名单</el-button
          >
          <el-button
            v-if="checkPermission('GradeWhiteListEdit') && !projectId"
            size="small"
            type="primary"
            :disabled="disabled"
            plain
            @click="showImportDialog"
            >批量导入</el-button
          >
          <el-button
            v-if="checkPermission('GradeWhiteListEdit') && !projectId"
            size="small"
            type="primary"
            :disabled="disabled"
            plain
            @click="showImportDialog_logDelete"
            >批量移除</el-button
          >
          <el-button v-if="!projectId" type="primary" size="small" plain @click="showOpList">移除记录</el-button>
        </div>
        <div class="pg-result-box hasloading">
          <el-table v-loading="table.loading" :data="table.data" stripe>
            <el-table-column prop="cardNo" label="会员卡号" />
            <el-table-column prop="mobile" label="手机号" />
            <el-table-column prop="memberPoolId" label="会员池ID" />
            <el-table-column prop="memberPoolName" label="会员池名称" :formatter="memberPoolFormatter"/>
            <el-table-column prop="projectName" label="开卡项目" />
            <el-table-column v-if="projectId" prop="cardTypeTitle" label="当前卡等级" />
            <el-table-column prop="runTime" label="执行时间" width="180px" />
            <el-table-column v-if="projectId" prop="updater" label="标记人" />
            <el-table-column v-if="projectId" prop="updateTime" label="标记时间" width="180px" />
            <el-table-column v-if="!projectId" prop="creater" label="添加人" />
            <el-table-column v-if="!projectId" prop="createTime" label="添加时间" width="180px" />
            <el-table-column v-if="!projectId" prop="remark" label="备注" />
            <el-table-column
              v-if="!disabled && checkPermission('GradeWhiteListEdit') && !projectId"
              label="操作"
              width="100px"
            >
              <template slot-scope="{ row }">
                <el-button type="text" size="small" @click="remove(row.id)">移除</el-button>
              </template>
            </el-table-column>
          </el-table>
          <div v-if="table.total" class="pg-pagination-box">
            <el-pagination
              :current-page.sync="tableSearchData.pageIndex"
              :page-size="tableSearchData.pageSize"
              layout="total, prev, pager, next"
              :total="table.total"
              @current-change="handleCurrentChange"
            />
          </div>
        </div>

        <!-- 管理降级白名单弹框 -->
        <el-dialog title="管理" :visible.sync="manageDialog.visible" width="600px">
          <el-form ref="manageDialog" :model="manageDialog" :rules="manageRules"  label-width="170px">
            <el-form-item label="会员池" prop="memberPoolId">
              <el-select
                ref="manageMemberPoolIdSelect"
                v-model="manageDialog.memberPoolId"
                @change="getMemberBasicSet"
                style="width: 100%"
                clearable
                placeholder="请选择"
              >
                <el-option
                  v-for="item in poolsOptions"
                  :key="item.id"
                  :label="item.name"
                  :value="item.id"
                />
              </el-select>
            </el-form-item>
            <el-form-item label="降级白名单开关：">
              <div class="inner-text">
                <el-switch
                  v-model="manageDialog.isGradeWhiteList"
                  :disabled="disabled || !checkPermission('GradeWhiteListEdit')"
                  :inactive-value="0"
                  :active-value="1"
                />
                <span
                  >上传降级白名单后，系统会针对该批会员进行保级，不执行降级操作，下个周期执行降级时若不关闭此开关，仍会为该批会员进行保级。</span
                >
              </div>
            </el-form-item>
          </el-form>
          <div slot="footer" class="dialog-footer">
            <el-button @click="manageDialog.visible = false">取 消</el-button>
            <el-button type="primary" @click="changeSwitch()">确 定</el-button>
          </div>
        </el-dialog>

        <!-- 新增降级白名单弹框 -->
        <el-dialog title="新增降级白名单" :visible.sync="addDialog.visible" width="600px">
          <el-form ref="addDialog" :model="addDialog" :rules="addRules" label-width="140px">
            <el-row>
              <el-col :span="24">
                <el-form-item label="会员池" prop="memberPoolId">
                  <el-select
                    v-model="addDialog.memberPoolId"
                    style="width: 100%"
                    clearable
                    placeholder="请选择" 
                    @change="addMemberPoolIdChange"
                  >
                    <el-option
                      v-for="item in poolsOptions"
                      :key="item.id"
                      :label="item.name"
                      :value="item.id"
                    />
                  </el-select>
                </el-form-item>
                <div  v-show="addDialog.memberPoolId">
                  <el-form-item label="会员卡号/手机号" prop="keyword">
                    <el-input v-model="addDialog.keyword" placeholder="" @input="handleKeywordChange" />
                    <div v-show="addDialog.showMsg" class="info">
                      <div class="items">
                        <span class="lab">手机号：</span>
                        <span class="val">{{ addDialog.data.mobile }}</span>
                      </div>
                      <div class="items">
                        <span class="lab">会员卡号：</span>
                        <span class="val">{{ addDialog.data.cardNo }}</span>
                      </div>
                      <div class="items">
                        <span class="lab">会员等级：</span>
                        <span class="val">{{ addDialog.data.title }}</span>
                      </div>
                      <div class="items">
                        <span class="lab">用户昵称：</span>
                        <span class="val">{{ addDialog.data.userName }}</span>
                      </div>
                    </div>
                  </el-form-item>
                  <el-form-item label="备注" prop="remark">
                    <el-input
                      v-model="addDialog.remark"
                      autocomplete="off"
                      placeholder="请输入备注"
                      maxlength="20"
                      clearable
                    />
                  </el-form-item>
                </div>
              </el-col>
            </el-row>
          </el-form>
          <div slot="footer" class="dialog-footer">
            <el-button @click="addDialog.visible = false">取 消</el-button>
            <el-button type="primary" @click="addCore()">确 定</el-button>
          </div>
        </el-dialog>

        <!-- 移除记录弹框 -->
        <el-dialog title="移除记录" :visible.sync="removeDialog.visible" width="900px">
          <el-form :model="removeSearchData" label-width="100px">
            <el-row>
              <el-col :span="12">
                <el-form-item label="关键字">
                  <el-input
                    v-model="removeSearchData.keyword"
                    clearable
                    placeholder="请输入会员卡号、手机号"
                  />
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-form-item>
                <el-button size="small" icon="el-icon-search" round @click="removeOpListSearchHandle"
                  >查询</el-button
                >
              </el-form-item>
            </el-row>
          </el-form>
          <el-table :data="removeTable.data">
            <el-table-column label="会员卡号" prop="cardNo" />
            <el-table-column label="手机号" prop="mobile" />
            <el-table-column label="会员池名称" prop="memberPoolName" :formatter="memberPoolFormatter"/>
            <el-table-column label="操作人" prop="updater" />
            <el-table-column label="移除时间" prop="updateTime" />
          </el-table>
          <div v-if="removeTable.total" class="pg-pagination-box">
            <el-pagination
              :current-page.sync="removeSearchData.pageIndex"
              :page-size="removeSearchData.pageSize"
              layout="total, prev, pager, next"
              :total="removeTable.total"
              @current-change="handleRemoveOpListCurrentChange"
            />
          </div>
        </el-dialog>

        <!-- 批量导入弹框 -->
        <el-dialog
          title="批量导入降级白名单"
          :visible.sync="importDialog.visible"
          width="700px"
          :before-close="fileCloseHandle"
        >
          <el-form ref="importform" label-width="130px" :model="importForm">
            <el-form-item label="上传文件：" prop="fileList" class="mg-b-0">
              <el-upload
                :key="Math.random()"
                ref="upload"
                class="upload-format"
                action="#"
                :file-list="importForm.fileList"
                :on-change="fileChangeHandle"
                :on-remove="fileRemoveHandle"
                :auto-upload="false"
              >
                <el-button slot="trigger" size="small" type="primary"> 选取文件 </el-button>
              </el-upload>
            </el-form-item>
            <div style="color: red">
              <p class="mg-b-10">注意：</p>
              <p>
                1、请使用"下载模板"或"Excel导出"中提供的excel文件作为模板导入。
                <el-link type="primary" @click.prevent.stop="downTemplateHandle">
                  点击这里下载模板
                </el-link>
              </p>
              <p>2、表格内容请按照模板中要求填写</p>
              <p>
                3、若第一次上传的文件有A、B、C、D4名会员、而第二次上传的是A、C、D、E，那么降级白名单中实际包含A、B、C、D、E5名会员。
              </p>
            </div>
          </el-form>
          <div slot="footer" class="dialog-footer">
            <el-button size="medium" @click="cancelImportHandle"> 取 消 </el-button>
            <el-button type="primary" size="medium" @click="confirmImportHandle"> 确 定 </el-button>
          </div>
        </el-dialog>
        <!-- 批量移除弹框 -->
        <el-dialog
          title="批量移除降级白名单"
          :visible.sync="importDialog_logDelete.visible"
          width="700px"
          :before-close="fileCloseHandle_logDelete"
        >
          <el-form ref="importform_logDelete" label-width="130px" :model="importForm_logDelete">
            <el-form-item label="上传文件：" prop="fileList" class="mg-b-0">
              <el-upload
                :key="Math.random()"
                ref="upload"
                class="upload-format"
                action="#"
                :file-list="importForm_logDelete.fileList"
                :on-change="fileChangeHandle_logDelete"
                :on-remove="fileRemoveHandle_logDelete"
                :auto-upload="false"
              >
                <el-button slot="trigger" size="small" type="primary"> 选取文件 </el-button>
              </el-upload>
            </el-form-item>
            <div style="color: red">
              <p class="mg-b-10">注意：</p>
              <p>
                1、请使用"下载模板"或"Excel导出"中提供的excel文件作为模板导入。
                <el-link type="primary" @click.prevent.stop="downTemplateHandleRemove">
                  点击这里下载模板
                </el-link>
              </p>
              <p>2、表格内容请按照模板中要求填写</p>
              <p>
                3、如导入A、B、C 3名会员，但当前降级白名单中实际仅有A、B 2名会员，则最终实际移除仅A、B 2名会员
              </p>
            </div>
          </el-form>
          <div slot="footer" class="dialog-footer">
            <el-button size="medium" @click="cancelImportHandle_logDelete"> 取 消 </el-button>
            <el-button type="primary" size="medium" @click="confirmImportHandle_logDelete"> 确 定 </el-button>
          </div>
        </el-dialog>
      </div>
    </div>
  </div>
</template>

<script>
import { mapGetters } from "vuex";
import {
  getProjectOptions,
  getGroupProjects,
  switchGradeWhite,
  addGradeWhite,
  getMessageByMemberPoolIdMember,
  getGradeWhiteList,
  getMemberBasicSet,
  removeGradeWhite,
  getGradeWhiteOpLogList,
  uploadGradeWhite,
  logDeleteGradeWhite,
  gradewhiteExport
} from "@/api/memberpool";
import { downTemplate } from "@/api/projectbase";
import { parseTime, validTime } from "@/utils/index";
import { getGroupPool } from "@/api/project";
import project from "../../router/modules/project";

export default {
  name: "GradeWhite",
  props: ["id", "disabled"],
  data() {
    return {
      loading: false,
      poolsOptions: [],
      formData: {
        isGradeWhiteList: 0
      },
      projectOptions: [],
      addDialog: {
        visible: false,
        showMsg: false,
        keyword: "",
        data: {}
      },
      manageDialog: {
        visible: false,
        showMsg: false,
        keyword: "",
        memberPoolId: "",
        isGradeWhiteList : 1
      },
      addRules: {
        memberPoolId: {
          required: true,
          message: "请选择会员池",
          trigger: "change"
        },keyword: {
          required: true,
          message: "请输入会员卡号或手机号",
          trigger: "blur"
        },
        remark: {
          required: true,
          message: "请输入备注",
          trigger: "blur"
        },
      },
      manageRules: {
        memberPoolId: {
          required: true,
          message: "请选择会员池",
          trigger: "change"
        }
      },
      table: {
        loading: false,
        total: 0,
        currentPage: 1,
        data: []
      },
      tableSearchData: {
        pageIndex: 1,
        pageSize: 10
      },
      removeDialog: {
        visible: false
      },
      removeTable: {
        loading: false,
        total: 0,
        currentPage: 1,
        data: []
      },
      removeSearchData: {
        pageIndex: 1,
        pageSize: 10,
        keyword: ""
      },
      importDialog: {
        visible: false
      },
      importForm: {
        fileList: []
      },
      importDialog_logDelete: {
        visible: false
      },
      importForm_logDelete: {
        fileList: []
      }
    };
  },
  mounted() {
    this.getMemberpoolsList();
    // this.getMemberBasicSet();
    if(!this.projectId){
      this.getProjectOptions();
    }else{
      this.getGroupProjects();
    }
    this.getGradeWhiteList();
  },
  computed: {
    ...mapGetters(["groupId","projectId"])
  },
  methods: {
    addMemberPoolIdChange(){
      this.addDialog.keyword = ''
      this.addDialog.data = {}
      this.addDialog.showMsg = false
    },
    memberPoolFormatter(row, column){
      const memberPool = this.poolsOptions.find(item => row.memberPoolId === item.id);
      if(memberPool) {
        return memberPool.name;
      }
      return "";
    },
    getMemberpoolsList() {
      const { groupId, projectId } = this,
        data = { groupId, projectId };
      getGroupPool(data)
        .then(res => {
          if (res && res.bizCode == 1) {
            this.poolsOptions = res.data.filter(f => f.businessType == 1 || f.businessType == 3);
            this.getMembers();
          }
        })
        .catch(res => {});
    },
    // 修改开关
    changeSwitch() {
      this.$refs["manageDialog"].validate(valid => {
        if (!valid) {
          return false;
        }
        this.loading = true;
        const submitData = {
          memberPoolId: this.manageDialog.memberPoolId,
          isGradeWhiteList: this.manageDialog.isGradeWhiteList
        };
        switchGradeWhite(submitData).then(res => {
          this.loading = false;
          if (res && res.bizCode == 1) {
            this.$message({
              message: "保存成功",
              type: "success"
            });
            this.manageDialog = {
              visible: false,
              showMsg: false,
              keyword: "",
              memberPoolId: "",
              isGradeWhiteList: 0
            };
          } else {
            this.$message.error(res.msg);
          }
        });
      });
    },
    // 查询降级白名单开关
    getMemberBasicSet(id) {
      getMemberBasicSet({ memberPoolId: id }).then(res => {
        if (res && res.bizCode == 1) {
          this.manageDialog.isGradeWhiteList = res.data.isGradeWhiteList;
        } else {
          this.$message.error(res.msg);
        }
      });
    },
    getProjectOptions() {
      getProjectOptions({
        groupId: this.$store.getters.groupId
      })
        .then(res => {
          if (res && res.bizCode == 1) {
            this.projectOptions = res.data;
          }
        })
        .catch(res => {});
    },
    getGroupProjects() {
      getGroupProjects({
        projectId: this.$store.getters.projectId
      })
        .then(res => {
          if (res && res.bizCode == 1) {
            this.projectOptions2 = res.data.filter(p=>p.id === this.projectId);
          }
        })
        .catch(res => {});
    },
    // 列表查询
    getGradeWhiteList(submitData) {
      this.table.loading = true;
      submitData = submitData || {
        groupId: this.$store.getters.groupId,
        projectId: this.$store.getters.projectId,
        ...this.tableSearchData
      };
      getGradeWhiteList(submitData).then(res => {
        this.table.loading = false;
        if (res && res.bizCode == 1) {
          if(res.data){
            this.table.data = res.data?.list || [];
            this.table.total = res.data?.totalCount;
          }else{
            this.table.data = [];
            this.table.total = 0;
          }
        } else {
          this.$message.error(res.msg);
        }
      });
    },
    exportHandle()
    {
      this.$showExport
        .show({
          totalNum: this.table.total
        })
        .then(res => {
          if (res.type) {
            this.gradewhiteExport(res.type);
          }
        });
    },
    async gradewhiteExport(exportCount) {
      const updateTime = this.tableSearchData.updateTime;
      if (updateTime) {
        if (updateTime[0]) {
          this.tableSearchData.updateTimeStart = parseTime(
            updateTime[0],
            "{y}-{m}-{d} {h}:{i}:{s}"
          );
        }
        if (updateTime[1]) {
          this.tableSearchData.updateTimeEnd = parseTime(updateTime[1], "{y}-{m}-{d} {h}:{i}:{s}");
        }
      } else {
        this.tableSearchData.updateTimeStart = this.tableSearchData.updateTimeEnd = null;
      }
      const createTime = this.tableSearchData.createTime;
      if (createTime) {
        if (createTime[0]) {
          this.tableSearchData.createTimeStart = parseTime(
            createTime[0],
            "{y}-{m}-{d} {h}:{i}:{s}"
          );
        }
        if (createTime[1]) {
          this.tableSearchData.createTimeEnd = parseTime(createTime[1], "{y}-{m}-{d} {h}:{i}:{s}");
        }
      } else {
        this.tableSearchData.createTimeStart = this.tableSearchData.createTimeEnd = null;
      }
      const submitData = {
        groupId: this.$store.getters.groupId,
        projectId: this.$store.getters.projectId,
        ...this.tableSearchData
      };
     
      
      let res = await gradewhiteExport(submitData),
        { bizCode, data, msg } = res || {};
      if (bizCode == 1) {
        if (data) {
          const that = this,
            { groupId } = this;
          this.$confirm("任务生成成功, 是否前往下载中心?", "提示", {
            confirmButtonText: "确定",
            cancelButtonText: "取消",
            type: "success"
          })
            .then(() => {
              if (this.$store.getters.projectId) {
                let projectId = this.$store.getters.projectId;
                // that.$router.push({
                //   name: "exportList",
                //   query: { groupId, projectId }
                // });
                that.$router.push({
                  name: "exportProjectList",
                  query: { orgId: groupId, projectId, appId: 5 }
                });
              }
              else {
                that.$router.push({
                name: "exportList",
                query: { orgId:groupId }
              });
              }
              
            })
            .catch(() => {});
        } else {
          this.$message({
            message: msg,
            type: "warning",
            onClose: () => {}
          });
        }
      }
    },

    // 上一页、下一页
    handleCurrentChange(currentpage) {
      this.tableSearchData.pageIndex = currentpage;
      this.tableSearchData.prePageIndex = currentpage;
      this.getGradeWhiteList();
    },
    // 查询
    searchHandle() {
      const updateTime = this.tableSearchData.updateTime;
      if (updateTime) {
        if (updateTime[0]) {
          this.tableSearchData.updateTimeStart = parseTime(
            updateTime[0],
            "{y}-{m}-{d} {h}:{i}:{s}"
          );
        }
        if (updateTime[1]) {
          this.tableSearchData.updateTimeEnd = parseTime(updateTime[1], "{y}-{m}-{d} {h}:{i}:{s}");
        }
      } else {
        this.tableSearchData.updateTimeStart = this.tableSearchData.updateTimeEnd = null;
      }
      const createTime = this.tableSearchData.createTime;
      if (createTime) {
        if (createTime[0]) {
          this.tableSearchData.createTimeStart = parseTime(
            createTime[0],
            "{y}-{m}-{d} {h}:{i}:{s}"
          );
        }
        if (createTime[1]) {
          this.tableSearchData.createTimeEnd = parseTime(createTime[1], "{y}-{m}-{d} {h}:{i}:{s}");
        }
      } else {
        this.tableSearchData.createTimeStart = this.tableSearchData.createTimeEnd = null;
      }

      this.getGradeWhiteList();
    },
    // 新增白名单
    add() {
      // 找出ID最小的会员池并在新增弹框中默认选中
      if (this.poolsOptions.length > 0) {
        const minIdPool = this.poolsOptions.reduce((min, current) =>
          current.id < min.id ? current : min
        );
        this.addDialog = {
          visible: true,
          memberPoolId: minIdPool.id,
          showMsg: false,
          keyword: "",
          data: {}
        };
      }
    },
    // 管理
    manage() {
      const minIdPool = this.poolsOptions.reduce((min, current) =>
        current.id < min.id ? current : min
      );
      this.manageDialog = {
        visible: true,
        showMsg: false,
        keyword: "",
        memberPoolId: minIdPool.id,
        isGradeWhiteList: 0
      };
      this.getMemberBasicSet(minIdPool.id)
      
    },
    
    handleKeywordChange(value) {
      const submitData = {
        mobileOrCardNo: this.addDialog.keyword,
        memberPoolId: this.addDialog.memberPoolId
      };
      getMessageByMemberPoolIdMember(submitData).then(res => {
        if (res && res.bizCode == 1) {
          this.addDialog.showMsg = true;
          this.addDialog.data =
            res.data == null
              ? {}
              : {
                  memberId: res.data.id,
                  userId: res.data.userId,
                  cardNo: res.data.cardNo,
                  mobile: res.data.mobile,
                  title: res.data.title,
                  userName: res.data.userName
                };
        } else {
          this.$message.error(res.msg);
        }
      });
    },
    addCore() {
      this.$refs["addDialog"].validate(valid => {
        if (!valid) {
          return false;
        }
        if (!this.addDialog.data.memberId) {
          this.$message.error("会员不存在");
          return;
        }

        const submitData = {
          memberPoolId: this.addDialog.memberPoolId,
          memberId: this.addDialog.data.memberId,
          remark: this.addDialog.remark
        };
        addGradeWhite(submitData).then(res => {
          if (res && res.bizCode == 1) {
            this.addDialog.visible = false;
            this.$message({
              message: "添加成功",
              type: "success"
            });
            this.searchHandle();
          } else {
            this.$message.error(res.msg);
          }
        });
      });
    },
    // 移除白名单
    remove(id) {
      this.$confirm("此操作将永久移除降级白名单, 是否继续?", "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning"
      })
        .then(() => {
          removeGradeWhite({ id }).then(res => {
            if (res && res.bizCode == 1) {
              this.$message({
                type: "success",
                message: "移除成功!"
              });
              this.searchHandle();
            } else {
              this.$message({
                type: "error",
                message: res.msg
              });
            }
          });
        })
        .catch(() => {
          this.$message({
            type: "info",
            message: "已取消移除"
          });
        });
    },
    // 显示移除记录列表弹框
    showOpList() {
      this.removeDialog.visible = true;
      this.removeSearchData.keyword = "";
      this.removeSearchData.pageIndex = 1;
      this.removeOpListSearchHandle();
    },
    // 移除记录列表查询
    removeOpListSearchHandle() {
      this.removeTable.loading = true;
      const submitData = {
        groupId: this.$store.getters.groupId,
        ...this.removeSearchData
      };
      getGradeWhiteOpLogList(submitData).then(res => {
        this.removeTable.loading = false;
        if (res && res.bizCode == 1) {
          this.removeTable.data = res.data.list;
          this.removeTable.total = res.data.totalCount;
        } else {
          this.$message.error(res.msg);
        }
      });
    },
    // 上一页、下一页
    handleRemoveOpListCurrentChange(currentpage) {
      this.removeSearchData.pageIndex = currentpage;
      this.removeSearchData.prePageIndex = currentpage;
      this.removeOpListSearchHandle();
    },
    // 批量导入降级白名单
    showImportDialog() {
      this.importDialog.visible = true;
    },
    // 批量导入删除降级白名单
    showImportDialog_logDelete() {
      this.importDialog_logDelete.visible = true;
    },
    
    fileChangeHandle(data, fileList) {
      const arr = fileList.slice(fileList.length - 1);
      this.importForm = { file: data.raw, fileList: [...arr] };
    },
    fileChangeHandle_logDelete(data, fileList) {
      const arr = fileList.slice(fileList.length - 1);
      this.importForm_logDelete = { file: data.raw, fileList: [...arr] };
    },
    fileRemoveHandle() {
      this.importForm = { fileList: [] };
    },
    fileRemoveHandle_logDelete() {
      this.importForm_logDelete = { fileList: [] };
    },
    fileCloseHandle() {
      this.importForm = { fileList: [] };
      this.importDialog.visible = false;
    },
    fileCloseHandle_logDelete() {
      this.importForm_logDelete = { fileList: [] };
      this.importDialog_logDelete.visible = false;
    },
    confirmImportHandle() {
      uploadGradeWhite(this.$store.getters.groupId, this.importForm).then(res => {
        const { m, d, e } = res;
        if (m === 1) {
          if (d.bizCode === 1) {
            this.importDialog.visible = false;
            this.importForm = {};
            this.$message({
              message: "导入成功",
              type: "success",
              duration: 2000,
              onClose: () => {
                //this.getList();
                this.getGradeWhiteList();
              }
            });
          } else {
            this.$message({
              showClose: true,
              message: d.msg || "导入失败",
              type: "warning",
              duration: 2000,
              onClose: () => {
                this.importForm.fileList = [];
              }
            });
          }
        } else {
          this.$message({
            showClose: true,
            message: e || "导入失败",
            type: "warning"
          });
        }
      });
    },
    confirmImportHandle_logDelete() {
      logDeleteGradeWhite(this.$store.getters.groupId, this.importForm_logDelete).then(res => {
        const { m, d, e } = res;
        if (m === 1) {
          if (d.bizCode === 1) {
            this.importDialog_logDelete.visible = false;
            this.importForm_logDelete = {};
            this.$message({
              message: "移除成功",
              type: "success",
              duration: 2000,
              onClose: () => {
                //this.getList();
                this.getGradeWhiteList();
              }
            });
          } else {
            this.$message({
              showClose: true,
              message: d.msg || "移除失败",
              type: "warning",
              duration: 2000,
              onClose: () => {
                this.importForm_logDelete.fileList = [];
              }
            });
          }
        } else {
          this.$message({
            showClose: true,
            message: e || "导入失败",
            type: "warning"
          });
        }
      });
    },
    cancelImportHandle() {
      this.importForm = { fileList: [] };
      this.importDialog.visible = false;
    },
    cancelImportHandle_logDelete() {
      this.importForm_logDelete = { fileList: [] };
      this.importDialog_logDelete.visible = false;
    },
    downTemplateHandle() {
      downTemplate({ type: "gradeWhiteList" });
    },
    downTemplateHandleRemove() {
      downTemplate({ type: "gradeWhiteListRemove" });
    }
  }
};
</script>

<style lang="scss" scoped>
.gradewhite-main {
  .gradewhite-search-form {
    padding-top: 20px;
  }
  .under-line {
    color: #409eff;
    text-decoration: underline;
  }
}
</style>
