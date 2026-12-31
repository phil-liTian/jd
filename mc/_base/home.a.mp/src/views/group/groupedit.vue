<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-edit-box wd-500">
          <el-form ref="form" :model="form" :rules="rules" label-width="150px" size="large">
            <div class="secondlevel-title mg-b-20">
              <strong>基础配置</strong>
            </div>
            <el-form-item label="项目类型：" prop="projectType">
              <el-radio-group
                :disabled="thisProjectType == 2 || (form.projectType == 2 && changeTypeDisabled)"
                v-model="form.projectType"
                @change="changeTypeDisabled = false"
              >
                <el-radio :label="1">单项目</el-radio>
                <el-radio :label="2">集团项目</el-radio>
              </el-radio-group>
            </el-form-item>
            <el-form-item label="集团类型：" prop="enType">
              <el-radio-group v-model="form.enType">
                <el-radio :label="1">正式集团</el-radio>
                <el-radio :label="2">测试集团</el-radio>
              </el-radio-group>
            </el-form-item>
            <el-form-item label="集团名称：" prop="name">
              <el-input v-model="form.name" clearable placeholder="请输入集团名称"></el-input>
            </el-form-item>
            <el-form-item v-if="form.projectType == 2" label="CRM类型：" prop="crmType">
              <el-select
                v-model="form.crmType"
                placeholder="请选择CRM类型"
                clearable
                :disabled="thisCrmType > 0 && changeTypeDisabled && groupId > 0"
              >
                <!-- <el-option label="云CRM1.0" :value="1"></el-option> -->
                <el-option label="云CRM2.0" :value="3"></el-option>
                <el-option label="云CRM3.0" :value="6"></el-option>
                <el-option label="私有化CRM2.0" :value="4"></el-option>
                <el-option label="私有化CRM3.0" :value="5"></el-option>
                <el-option label="第三方CRM" :value="2"></el-option>
              </el-select>
            </el-form-item>
            <el-form-item
              v-if="form.projectType == 2 && !(form.crmType == 4 || form.crmType == 5)"
              prop="privateCRMGroupID"
              label="私有化CRM编号："
            >
              <el-input
                v-model="form.privateCRMGroupID"
                clearable
                placeholder="请输入私有化CRM编号"
                maxlength="15"
              ></el-input>
            </el-form-item>
            <el-form-item
              v-if="form.projectType == 2 && (form.crmType == 4 || form.crmType == 5)"
              prop="privateCRMGroupIDMuster"
              label="私有化CRM编号："
            >
              <el-input
                v-model="form.privateCRMGroupIDMuster"
                clearable
                placeholder="请输入私有化CRM编号"
                maxlength="15"
              ></el-input>
            </el-form-item>
            <el-form-item
              v-if="form.projectType == 2"
              label="集团会员积分模式："
              prop="groupBonusType"
            >
              <el-radio-group
                class="wd-1000"
                v-model="form.groupBonusType"
                :disabled="thisGroupBonusType > 0 && changeTypeDisabled && groupId > 0"
              >
                <div class="radio-item mg-b-20">
                  <el-radio :label="1">全集团会员积分通</el-radio>
                  <el-link type="info" :underline="false" class="mg-b-10 link-disabled"
                    >全集团所有项目会员卡、积分通用</el-link
                  >
                </div>
                <div class="radio-item mg-b-20">
                  <el-radio :label="2" class="radio-item">集团下部分项目会员积分通</el-radio>
                  <el-link type="info" :underline="false" class="mg-b-10 link-disabled"
                    >集团下部分项目会员卡、积分通用。可以支持建立多个项目组合，组合下会员积分通</el-link
                  >
                </div>
                <div class="radio-item mg-b-0">
                  <el-radio :label="3" class="radio-item">每个项目单独会员积分体系</el-radio>
                  <el-link type="info" :underline="false" class="mg-b-10 link-disabled"
                    >集团下每个项目都是单独的会员积分体系</el-link
                  >
                </div>
              </el-radio-group>
            </el-form-item>
            <el-form-item v-if="form.projectType == 2" label="业务池：">
              <div v-if="form.groupBonusType == 1" class="wd-1000">
                <label style="color: #f56c6c">集团创建完成，即生成当前集团所属会员积分池</label>
              </div>
              <div v-if="form.groupBonusType == 2 || form.groupBonusType == 3" class="wd-1000">
                <label style="color: #f56c6c"
                  >请在集团创建完成后，去业务池管理功能中单独创建会员池和积分池。项目创建时选择已创建的会员池和积分池。</label
                >
              </div>
            </el-form-item>
            <el-form-item label="简介：" prop="desc">
              <el-input
                class="wd-500"
                type="textarea"
                v-model="form.desc"
                clearable
                placeholder="简要描述集团基本信息，不可超过50个汉字"
                maxlength="50"
                show-word-limit
                rows="4"
              ></el-input>
            </el-form-item>

            <div v-if="groupId > 0" class="mg-operation-box wd-1000">
              <strong>项目管理</strong>
            </div>
            <el-form-item v-if="groupId > 0" prop="desc">
              <el-button
                v-if="form.projectType == 2 && checkPermission('AddMallToGroup')"
                size="small"
                type="primary"
                icon="el-icon-plus"
                @click="showDilag"
                >添加项目</el-button
              >
            </el-form-item>
            <el-form-item v-if="groupId > 0">
              <div class="wd-1000">
                <el-table
                  v-if="table.pageData && table.pageData.length"
                  ref="multipleTable"
                  :data="table.pageData"
                  stripe
                >
                  <el-table-column prop="name" label="项目名称" min-width="10%" />
                  <el-table-column prop="id" label="项目ID" min-width="5%" />
                  <el-table-column prop="mainID" label="主数据系统项目ID" min-width="10%" />
                  <el-table-column
                    prop="privateCRMMallID"
                    label="私有化CRM项目ID"
                    min-width="10%"
                  />
                  <el-table-column prop="updator" label="所属业务池" min-width="10%">
                    <template slot-scope="scope">
                      <div
                        v-html="
                          '会员池：' +
                          scope.row.memberPoolId +
                          '<br/>' +
                          '积分池：' +
                          scope.row.bonusPoolId
                        "
                      />
                    </template>
                  </el-table-column>
                  <el-table-column prop="operation" label="操作" min-width="5%">
                    <template slot-scope="scope">
                      <el-button
                        v-if="checkPermission('AddMallToGroup')"
                        type="text"
                        size="small"
                        @click="showDilag(scope.row)"
                        >编辑</el-button
                      >
                      <el-button
                        v-if="form.projectType == 2 && checkPermission('RMMallToGroup')"
                        type="text"
                        size="small"
                        @click="removeMall(scope.row)"
                        >删除</el-button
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
            </el-form-item>
            <el-form-item>
              <el-button
                v-if="checkPermission('MallGroupEdit')"
                type="primary"
                @click.prevent="saveGroup()"
                >确认</el-button
              >
              <el-button @click="$router.back(-1)">返回</el-button>
            </el-form-item>
          </el-form>
        </div>
      </div>

      <el-dialog :title="dialog.title" :visible.sync="dialogvisable">
        <el-form
          ref="addForm"
          :model="addForm"
          :rules="addFormRules"
          label-width="150px"
          size="large"
        >
          <el-form-item label="项目名称：" label-width="200px" prop="id">
            <el-select
              v-model="addForm.id"
              placeholder="请选择项目"
              filterable
              clearable
              class="wd-400"
              @change="selectMall($event)"
              :disabled="this.dialog.disabled"
            >
              <el-option
                v-for="item in mallBriList"
                :key="item.id"
                :label="'[' + item.id + ']' + item.name"
                :value="item.id"
              />
            </el-select>
          </el-form-item>
          <el-form-item label="主数据系统项目ID：" label-width="200px" prop="mainID">
            <el-input
              class="wd-400"
              v-model="addForm.mainID"
              clearable
              placeholder="请输入主数据系统项目ID"
            ></el-input>
          </el-form-item>
          <el-form-item
            v-if="!(form.crmType == 4 || form.crmType == 5)"
            label="私有化CRM项目ID："
            label-width="200px"
            prop="privateCRMMallID"
          >
            <el-input
              class="wd-400"
              v-model="addForm.privateCRMMallID"
              clearable
              placeholder="请输入私有化CRM项目ID"
              maxlength="15"
            ></el-input>
          </el-form-item>
          <el-form-item
            v-if="form.crmType == 4 || form.crmType == 5"
            label="私有化CRM项目ID："
            label-width="200px"
            prop="privateCRMMallIDMuster"
          >
            <el-input
              class="wd-400"
              v-model="addForm.privateCRMMallIDMuster"
              clearable
              placeholder="请输入私有化CRM项目ID"
              maxlength="15"
            ></el-input>
          </el-form-item>
          <el-form-item
            v-if="this.form.groupBonusType == 1"
            label="业务池："
            label-width="200px"
            prop="poolId"
          >
            <el-select
              v-model="addForm.poolId"
              placeholder="请选择业务池"
              filterable
              clearable
              class="wd-400"
              :disabled="this.dialog.disabled || this.bonusPoolDisabled"
            >
              <el-option
                v-for="item in groupBusinessPoolList_3"
                :key="item.id"
                :label="'[' + item.id + ']' + item.name"
                :value="item.id"
              />
            </el-select>
          </el-form-item>
          <el-form-item
            v-if="this.form.groupBonusType == 2"
            label="会员池："
            label-width="200px"
            prop="memberPoolId"
          >
            <el-select
              v-model="addForm.memberPoolId"
              placeholder="请选择会员池"
              filterable
              clearable
              class="wd-400"
              @change="memberPoolChange($event)"
              :disabled="this.dialog.disabled || this.memberPoolDisabled"
            >
              <el-option
                v-for="item in groupBusinessPoolList_1"
                :key="item.id"
                :label="'[' + item.id + ']' + item.name"
                :value="item.id"
              />
            </el-select>
          </el-form-item>
          <el-form-item
            v-if="this.form.groupBonusType == 2"
            label="积分池："
            label-width="200px"
            prop="bonusPoolId"
          >
            <el-select
              v-model="addForm.bonusPoolId"
              placeholder="请选择积分池"
              filterable
              clearable
              class="wd-400"
              @change="bonusPoolChange($event)"
              :disabled="this.dialog.disabled || this.bonusPoolDisabled"
            >
              <el-option
                v-for="item in groupBusinessPoolList_2"
                :key="item.id"
                :label="'[' + item.id + ']' + item.name"
                :value="item.id"
              />
            </el-select>
          </el-form-item>
          <el-form-item
            v-if="this.form.groupBonusType == 3"
            label="业务池名称："
            label-width="200px"
            prop="poolName"
          >
            <el-input
              class="wd-400"
              v-model="addForm.poolName"
              clearable
              placeholder="请输入业务池名称"
              :disabled="addForm.poolId > 0"
            ></el-input>
          </el-form-item>
        </el-form>
        <el-link
          type="info"
          :underline="false"
          class="mg-b-10 link-disabled"
          style="margin-left: 80px; margin-top: 50px"
          >注意：如没有您需要选择的业务池，请前往业务池管理进行配置，配置完成后重新编辑</el-link
        >
        <div v-if="groupId > 0" class="mg-operation-box"></div>
        <div slot="footer" class="dialog-footer">
          <el-button @click="dialogvisable = false">取 消</el-button>
          <el-button type="primary" @click="addMall()">确 定</el-button>
        </div>
      </el-dialog>
    </div>
  </div>
</template>


<script>
import Pagination from "@/components/Pagination";
import { getGroupInfo, updateGroup, addGroup } from "@/api/group/groupapi";
import {
  getMallSimInfo,
  getSingleMallList,
  getMallPageList,
  updateGroupId,
  deleteGroupId
} from "@/api/mall/mallapi";
import { getByGroupId } from "@/api/pool/poolapi";
export default {
  components: { Pagination },
  data() {
    return {
      form: {
        projectType: 2,
        enType: 1,
        name: "",
        crmType: null,
        privateCRMGroupId: "",
        groupBonusType: 1,
        desc: ""
      },
      rules: {
        name: [{ required: true, message: "请输入名称", trigger: "blur" }],
        projectType: [{ required: true, message: "请选择项目类型", trigger: "blur" }],
        enType: [{ required: true, message: "请选择集团类型", trigger: "blur" }],
        crmType: [{ required: true, message: "请选择CRM类型", trigger: "blur" }],
        privateCRMGroupID: [
          { pattern: /^[0-9]\d*$/, message: "请输入正确的私有化CRM编号", trigger: "blur" }
        ],
        privateCRMGroupIDMuster: [
          { required: true, message: "请输入私有化CRM编号", trigger: "blur" },
          { pattern: /^[0-9]\d*$/, message: "请输入正确的私有化CRM编号", trigger: "blur" }
        ]
      },
      thisProjectType: 2,
      changeTypeDisabled: true,

      addForm: {
        id: null,
        privateCRMMallID: "",
        malinID: "",
        poolId: null,
        memberPoolId: null,
        bonusPoolId: null,
        poolName: ""
      },
      addFormRules: {
        id: [{ required: true, message: "请选择项目", trigger: "blur" }],
        privateCRMMallID: [
          { pattern: /^[0-9]\d*$/, message: "请输入正确的私有化CRM编号", trigger: "blur" }
        ],
        privateCRMMallIDMuster: [
          { required: true, message: "请输入私有化CRM编号", trigger: "blur" },
          { pattern: /^[0-9]\d*$/, message: "请输入正确的私有化CRM编号", trigger: "blur" }
        ],
        poolId: [{ required: true, message: "请选择业务池", trigger: "blur" }],
        memberPoolId: [{ required: true, message: "请选择会员池", trigger: "blur" }],
        bonusPoolId: [{ required: true, message: "请选择积分池", trigger: "blur" }],
        poolName: [{ required: true, message: "请输入业务池名称", trigger: "blur" }]
      },

      table: {
        pageIndex: 1,
        pageSize: 10,
        total: 0,
        pageData: [],
        listLoading: true
      },
      dialog: {
        id: null,
        title: "添加项目",
        visable: false,
        disabled: false
      },
      dialogvisable: false,

      groupId: null,
      mallBriList: [],
      groupBusinessPoolList: [],
      groupBusinessPoolList_1: [],
      groupBusinessPoolList_2: [],
      groupBusinessPoolList_3: [],
      memberPoolDisabled: false,
      bonusPoolDisabled: false
    };
  },
  created() {
    this.groupId = this.$route.query.id;
    this.table.pageData = this.tableData;
    this.loadGroup();
    this.loadMallPage();
    this.getPoolList();
  },
  methods: {
    async loadGroup() {
      if (this.groupId > 0) {
        const res = await getGroupInfo({ groupId: this.groupId });
        if (res.m === 1 && res.d.bizCode == 1) {
          this.form = res.d.data;
          this.thisProjectType = res.d.data.projectType;
          this.thisCrmType = res.d.data.crmType;
          this.thisGroupBonusType = res.d.data.groupBonusType;
          // this.form.privateCRMGroupID = res.d.data.privateCRMGroupID;
          // this.form.privateCRMGroupIDMuster = res.d.data.privateCRMGroupID;
          this.$set(this.form, "privateCRMGroupID", res.d.data.privateCRMGroupID);
          this.$set(this.form, "privateCRMGroupIDMuster", res.d.data.privateCRMGroupID);
          this.form.groupBonusType = res.d.data.groupBonusType;
        }
      }
    },
    async loadMallPage() {
      this.table.listLoading = true;
      if (this.groupId > 0) {
        try {
          var req = {
            pageIndex: this.table.pageIndex,
            pageSize: this.table.pageSize,
            groupIdList: [this.groupId],
            fields: [
              "_id",
              "Name",
              "PrivateCRMMallID",
              "MainID",
              "Status",
              "BonusPoolID",
              "MemberPoolID"
            ],
            fieldCludeType: 1
          };
          const res = await getMallPageList(req);
          if (res.m && res.d) {
            this.table.pageData = res.d.data.data;
            this.table.total = res.d.data.totalCount;
          } else {
            this.table.total = 0;
          }
        } catch (e) {
          this.table.listLoading = false;
          this.table.pageData = [];
          this.table.total = 0;
        }
        this.table.listLoading = false;
      }
    },
    paginationFunc(e) {
      this.table.pageIndex = e.page;
      this.table.pageSize = e.limit;
      this.table.listLoading = true;
      this.loadMallPage();
    },
    saveGroup() {
      this.$refs.form.validate(async val => {
        if (val) {
          var form = this.form;
          form.id = this.groupId;
          if (form.crmType == 4 || form.crmType == 5) {
            form.privateCRMGroupID = form.privateCRMGroupIDMuster;
          }
          if (this.groupId > 0) {
            var res = await updateGroup(form);
            if (res.m === 1 && res.d && res.d.bizCode == 1 && res.d.data == true) {
              this.$message({
                message: "保存成功",
                type: "success"
              });
              this.$router.push({
                name: "groupList"
              });
            } else if (res.message) {
              this.$message({
                message: res.message,
                type: "warning"
              });
            }
          } else {
            var res = await addGroup(form);
            if (res.m === 1 && res.d && res.d.bizCode && res.d.data) {
              this.$message({
                message: "新增集团成功",
                type: "success"
              });
              this.$router.push({
                name: "groupList"
              });
            } else if (res.d.msg) {
              this.$message({
                message: res.d.msg,
                type: "warning"
              });
            }
          }
        }
      });
    },
    //加载商场下拉框
    async getSingleMallList() {
      try {
        const res = await getSingleMallList();
        if (res.m === 1) {
          this.mallBriList = res.d.data;
        }
      } catch (e) {
        this.mallBriList = [];
      }
    },
    //加载集团业务池
    async getPoolList() {
      try {
        const res = await getByGroupId({ groupId: this.groupId });
        if (res.m === 1) {
          this.groupBusinessPoolList = res.d.data;
          if (res.d.data.length > 0) {
            this.groupBusinessPoolList_1 = res.d.data.filter(obj => {
              return obj.businessType == 1 || obj.businessType == 3;
            });
            this.groupBusinessPoolList_2 = res.d.data.filter(obj => {
              return obj.businessType == 2 || obj.businessType == 3;
            });
            this.groupBusinessPoolList_3 = res.d.data.filter(obj => {
              return obj.businessType == 3;
            });
          }
        }
      } catch (e) {
        this.groupBusinessPoolList = [];
      }
    },

    async showDilag(data) {
      this.addForm = {};
      this.dialogvisable = true;
      if (data.id > 0) {
        this.dialog.title = "编辑项目";
        this.dialog.disabled = true;
        await this.selectMall(data.id);
      } else {
        this.dialog.title = "添加项目";
        this.dialog.disabled = false;
        this.memberPoolDisabled = false;
        this.bonusPoolDisabled = false;
        this.getSingleMallList();
      }
    },
    //加载选中的商场
    async selectMall(e) {
      if (e > 0) {
        const res = await getMallSimInfo({ mallId: e });
        if (res && res.m == 1 && res.d.data) {
          this.dialog.id = res.d.data.id;
          this.addForm.id = res.d.data.id;
          this.addForm.name = res.d.data.name;
          //this.addForm.mainID = res.d.data.mainID;
          this.$set(this.addForm, "mainID", res.d.data.mainID);
          //this.addForm.privateCRMMallID = res.d.data.privateCRMMallID;
          this.$set(this.addForm, "privateCRMMallID", res.d.data.privateCRMMallID);
          this.$set(this.addForm, "privateCRMMallIDMuster", res.d.data.privateCRMMallID);
          //编辑的弹窗加载以下数据
          if (this.dialog.disabled == true) {
            this.addForm.id = "[" + res.d.data.id + "]" + res.d.data.name;
            this.addForm.memberPoolId = res.d.data.memberPoolId;
            this.addForm.bonusPoolId = res.d.data.bonusPoolId;
            this.addForm.poolId = res.d.data.memberPoolId;
            var pool = this.groupBusinessPoolList.filter(x => {
              return x.id == this.addForm.poolId;
            });
            if (pool) {
              this.addForm.poolName = pool[0].name;
            }
          }
        }
      }
    },
    //保存商场
    async addMall() {
      this.$refs.addForm.validate(async val => {
        if (val) {
          this.addForm.id = this.dialog.id;
          this.addForm.groupId = this.groupId;
          if (this.form.crmType == 4 || this.form.crmType == 5) {
            this.addForm.privateCRMMallID = this.addForm.privateCRMMallIDMuster;
          }
          try {
            const res = await updateGroupId(this.addForm);
            if (res.m === 1 && res.d && res.d.bizCode == 1 && res.d.data == true) {
              this.$message({
                message: "保存成功",
                type: "success"
              });
              this.table.pageIndex = 1;
              this.loadMallPage();
              this.dialog = {};
              this.dialogvisable = false;
            } else {
              this.$message({
                message: res.message || res.d.msg,
                type: "warning"
              });
            }
          } catch (e) {
            this.$message.error("保存失败");
          }
        }
      });
    },
    async removeMall(data) {
      this.addForm.id = data.id;
      this.addForm.groupId = this.groupId;
      try {
        const res = await deleteGroupId(this.addForm);
        if (res.m === 1) {
          this.$message({
            message: "删除成功",
            type: "success"
          });
          this.loadMallPage();
        } else {
          this.$message.error("删除失败");
        }
      } catch (e) {
        this.$message.error("删除失败");
      }
    },
    async memberPoolChange(e) {
      if (e) {
        var selectPool = this.groupBusinessPoolList_1.filter(obj => {
          return obj.id == e;
        })[0];
        if (selectPool.businessType == 3) {
          this.addForm.bonusPoolId = e;
          this.bonusPoolDisabled = true;
        } else if (this.bonusPoolDisabled) {
          this.addForm.bonusPoolId = null;
          this.bonusPoolDisabled = false;
        }
      } else if (this.bonusPoolDisabled) {
        this.bonusPoolDisabled = false;
        this.addForm.bonusPoolId = null;
      }

      this.$forceUpdate();
    },
    async bonusPoolChange(e) {
      if (e) {
        var selectPool = this.groupBusinessPoolList_2.filter(obj => {
          return obj.id == e;
        })[0];
        if (selectPool.businessType == 3) {
          this.addForm.memberPoolId = e;
          this.memberPoolDisabled = true;
        } else if (this.memberPoolDisabled) {
          this.addForm.memberPoolId = null;
          this.memberPoolDisabled = false;
        }
      } else if (this.memberPoolDisabled) {
        this.memberPoolDisabled = false;
        this.addForm.memberPoolId = null;
      }

      this.$forceUpdate();
    }
  }
};
</script>
<style>
.avatar-uploader .el-upload {
  border: 1px dashed #d9d9d9;
  border-radius: 6px;
  cursor: pointer;
  position: relative;
  overflow: hidden;
}
.avatar-uploader .el-upload:hover {
  border-color: #409eff;
}
.avatar-uploader-icon {
  font-size: 28px;
  color: #8c939d;
  width: 120px;
  height: 120px;
  line-height: 120px;
  text-align: center;
}
.avatar {
  width: 120px;
  height: 120px;
  display: block;
}
.el-radio-vertical {
  display: block;
  line-height: 40px;
  white-space: normal;
  margin-right: 0;
}
</style>