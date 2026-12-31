<template>
  <div class="lz-pane">

    <!-- 查询和其他操作 -->
    <el-form
      class="lz-query-criteria"
      :label-width="100"
      status-icon
      ref="listQuery"
      :model="listQuery">
      <el-form-item label="登录名称" prop="username">
        <el-input oninput="value=value.replace(/[\W]/g,'')" v-model.trim="listQuery.username" placeholder="请输入登录名称" maxlength="30" clearable />
      </el-form-item>
      <el-form-item label="真实姓名" prop="realName">
        <el-input v-clearEmoij v-model.trim="listQuery.realName" placeholder="请输入真实姓名" maxlength="30" clearable />
      </el-form-item>

      <div style="display: flex; margin-left: 20px">
        <el-button type="primary" @click="handleFilter">查询</el-button>
        <el-button @click="reset">重置</el-button>
        <el-button v-permission="['POST /admin/admin/createAdmin']" type="primary" @click="batchAddDeptManager">添加用户</el-button>
      </div>

    </el-form>

    <el-table v-loading="listLoading" :data="list" element-loading-text="正在查询中。。。" border fit highlight-current-row>
      <el-table-column align="center" min-width="80" label="登录名称" prop="username" />
      <el-table-column align="center" label="真实姓名" prop="realName" />
      <el-table-column align="center" label="手机号" prop="phone" />
      <el-table-column align="center" label="隶属组织" prop="deptName">
        <template v-slot="scope">
          <div style="display: flex;justify-content: center;align-items: center">
            <div>{{ scope.row.deptName }}</div>
            <el-icon style="margin-left: 5px;cursor: pointer" v-if="scope.row.deptListSize > 1" @click="getDeptTreeList(1, scope.row.id)">
              <MoreFilled />
            </el-icon>
          </div>

        </template>
      </el-table-column>
      <el-table-column align="center" label="隶属角色" prop="roleIds">
        <template v-slot="scope">
          <template v-if="scope.row.roleIds.length < 1">
            <span>--</span>
          </template>
          <template v-else>
            <span style="display: flex;align-items: center">
              <el-tag>
                {{ formatRole(scope.row.roleIds[0]) }}
              </el-tag>
              <el-popover
                v-if="scope.row.roleIds.length > 1"
                placement="top-start"
                title=""
                width="200"
                trigger="hover"
              >
                <template v-slot>
                  <div style="display: flex;flex-direction: column;">
                    <template v-for="(item, index) in scope.row.roleIds" :key="item.value">
                      <el-tag v-if="index > 0" style="margin-bottom: 5px;padding: 0 5px">
                        {{ `${formatRole(item)}` }}
                      </el-tag>
                    </template>
                  </div>
                </template>
                <template #reference>
                  <el-icon style="margin-left: 5px;cursor: pointer"><MoreFilled /></el-icon>
                </template>
              </el-popover>
            </span>

          </template>
        </template>
      </el-table-column>
      <el-table-column align="center" label="创建时间" prop="addTime" />
      <!--        <el-table-column align="center" label="用户状态" prop="status">-->
      <!--          <template v-slot="scope">-->
      <!--            <span>-->
      <!--              {{scope.row.status == 0 ? '已开启' : '已停用'}}-->
      <!--            </span>-->
      <!--          </template>-->
      <!--        </el-table-column>-->
      <el-table-column align="center" label="操作" class-name="small-padding fixed-width" min-width="150">
        <template v-slot="scope">
          <el-button
            v-permission="['POST /admin/admin/resetPassword']"
            type="primary"
            size="small"
            @click="handleReset(scope.row)">重置密码
          </el-button>
          <el-button
            v-permission="['POST /admin/admin/updateDeptManager']"
            type="primary"
            size="small"
            @click="handleUpdate(scope.row)">编辑
          </el-button>
          <el-button
            v-permission="['GET /admin/admin/deleteAdmin']"
            type="danger"
            size="small"
            @click="handleDelete(scope.row)">删除
          </el-button>
        </template>
      </el-table-column>
    </el-table>

    <pagination
      v-show="total > 0"
      :total="total"
      v-model:current-page="listQuery.pageNum"
      v-model:page-size="listQuery.pageSize"
      @pagination="getList" />

    <!-- 添加或修改对话框 -->
    <lz-dialog :title="textMap[dialogStatus]" v-model="dialogFormVisible" @close="closeDia0">
      <el-form
        ref="dataForm"
        :rules="rules"
        :model="dataForm"
        status-icon
        label-position="left"
        label-width="100px"
        style="width: 400px; margin-left:50px;">
        <el-form-item label="登录名称" prop="username">
          <el-input
            @input="inputName"
            autocomplete="new-password"
            :disabled="dialogStatus == 'create' ? false : true"
            readonly
            onfocus="this.removeAttribute('readonly');"
            onblur="this.setAttribute('readonly',true);"
            v-model.trim="dataForm.username"
            placeholder="请输入登录名称"
            maxlength="30"
            show-word-limit />
        </el-form-item>
        <el-form-item label="登录密码" v-if="dialogStatus == 'update'">
          <el-input
            :disabled="true"
            readonly
            model-value="00000000"
            type="password"
          />
        </el-form-item>
        <el-form-item label="登录密码" prop="password" v-if="dialogStatus == 'create'">
          <el-input
            autocomplete="off"
            @input="inputData"
            @focus="inputFocus"
            readonly
            onfocus="this.removeAttribute('readonly');"
            onblur="this.setAttribute('readonly',true);"
            onkeyup="value=value.replace(/\s+/g,'')"
            v-model="dataForm.password"
            minlength="8"
            maxlength="30"
            placeholder="请输入8-30位的登录密码"
            :type="isPwd ? 'password' : 'text'"
            auto-complete="off">
            <template v-slot:append>
              <i :class="isPwd ? 'iconfont icon-iconzidingyi-29' : 'iconfont icon-iconzidingyi-28'" class="cursor-pointer" @click="isPwd = !isPwd" />
            </template>
          </el-input>
          <div class="the-rate-body">
            <div class="the-rate-body-show" :style="{ '--border-color': borderColor }">
              <el-rate
                v-model="strengthLevel"
                :icons="icons"
                :max="3"
                disabled
                :text-color="borderColor"
                disabled-void-icon="SemiSelect"
                :void-icon="'SemiSelect'"
                size="Large"
                :colors="{ 1: '#ec3701', 2: '#f78115', 3: '#6ba001' }"
              />
            </div>
            <div class="the-rate-hite" :style="{ '--border-color': borderColor }">
              {{ strengthLevel === 1 ? '强度低' : strengthLevel === 2 ? '强度中' : strengthLevel === 3 ? '强度高' : '强度' }}
            </div>
          </div>
        </el-form-item>
        <el-form-item label="真实姓名" prop="realName">
          <el-input
            v-clearEmoij
            autocomplete="new-password"
            v-model.trim="dataForm.realName"
            placeholder="请输入真实姓名"
            maxlength="30"
            show-word-limit />
        </el-form-item>
        <el-form-item label="手机号" prop="phone">
          <el-input
            autocomplete="new-password"
            v-model.trim="dataForm.phone"
            placeholder="请输入手机号"
            @blur="dataForm.phone = $event.target.value"
            onkeyup="value=value.replace(/[^0-9]/g,'')"
            maxlength="11"
          />
        </el-form-item>
        <el-form-item label="组织部门" prop="chooseDept">
          <el-button
            type="text"
            @click="getDeptList(0)">选择隶属部门（{{ chooseIds.length }}）
          </el-button>
        </el-form-item>
        <el-form-item label="用户角色" prop="roleIds">
          <el-select :loading="roleLoading" v-model="dataForm.roleIds" multiple @click="getRole" placeholder="请选择用户角色">
            <el-option
              v-for="item in roleOptions"
              :key="item.value"
              :label="item.label"
              :value="item.value" />
          </el-select>
        </el-form-item>
      </el-form>
      <div slot="footer" class="dialog-footer">
        <el-button @click="dialogFormVisible = false">取消</el-button>
        <el-button v-if="dialogStatus == 'create'" v-debounce type="primary" @click="createData">确定</el-button>
        <el-button v-else type="primary" v-debounce @click="updateData">确定</el-button>
      </div>
    </lz-dialog>

    <!-- 重置密码 -->
    <lz-dialog title="重置密码" v-model="resetDialog">
      <el-form
        ref="dataForm"
        :rules="rules"
        :model="dataForm"
        status-icon
        label-position="left"
        label-width="100px"
        style="width: 400px; margin-left:50px;">
        <el-form-item label="登录名称" prop="username">
          <el-input
            @input="inputName"
            autocomplete="new-password"
            :disabled="dialogStatus == 'create' ? false : true"
            readonly
            onfocus="this.removeAttribute('readonly');"
            onblur="this.setAttribute('readonly',true);"
            v-model.trim="dataForm.username"
            placeholder="请输入登录名称"
            maxlength="30"
            show-word-limit />
        </el-form-item>
        <el-form-item label="新密码" prop="password">
          <el-input
            autocomplete="off"
            @input="inputData"
            @focus="inputFocus"
            readonly
            onfocus="this.removeAttribute('readonly');"
            onblur="this.setAttribute('readonly',true);"
            onkeyup="value=value.replace(/\s+/g,'')"
            v-model="dataForm.password"
            minlength="8"
            maxlength="30"
            placeholder="请输入8-30位的登录密码"
            :type="isPwd ? 'password' : 'text'"
            auto-complete="off">
            <template v-slot:append>
              <i :class="isPwd ? 'iconfont icon-iconzidingyi-29' : 'iconfont icon-iconzidingyi-28'" class="cursor-pointer" @click="isPwd = !isPwd" />
            </template>
          </el-input>
          <div class="the-rate-body">
            <div class="the-rate-body-show" :style="{ '--border-color': borderColor }">
              <el-rate
                v-model="strengthLevel"
                :icons="icons"
                :max="3"
                disabled
                :text-color="borderColor"
                disabled-void-icon="SemiSelect"
                :void-icon="'SemiSelect'"
                size="Large"
                :colors="{ 1: '#ec3701', 2: '#f78115', 3: '#6ba001' }"
              />
            </div>
            <div class="the-rate-hite" :style="{ '--border-color': borderColor }">
              {{ strengthLevel === 1 ? '强度低' : strengthLevel === 2 ? '强度中' : strengthLevel === 3 ? '强度高' : '强度' }}
            </div>
          </div>
        </el-form-item>

      </el-form>
      <div slot="footer" class="dialog-footer">
        <el-button @click="resetDialog = false">取消</el-button>
        <el-button type="primary" v-debounce @click="resetPsd">确定</el-button>
      </div>
    </lz-dialog>

    <lz-dialog title="服务区" v-model="ifMyTreeList" draggable>
      <el-tree
        ref="serviceTreeRef"
        :data="myDeptList"
        :props="{ label: 'name', children: 'childNode' }"
        :expand-on-click-node="true"
        node-key="code"
        default-expand-all
      />
    </lz-dialog>

    <lz-dialog title="组织部门" v-model="ifAllTreeList" @close="filterText = '';deptName = ''" draggable>
      <div style="height: 500px;display: flex">
        <el-card style="flex: 1">
          <el-input v-clearEmoij v-model.trim="filterText" placeholder="请输入服务区名称" clearable maxlength="30" />
          <el-scrollbar max-height="450px">
            <el-tree
              ref="tree"
              :data="allDeptList"
              show-checkbox
              :props="{ label: 'name', children: 'childNode', disabled: 'disabled1' }"
              :expand-on-click-node="true"
              :default-expanded-keys="chooseIds"
              :default-checked-keys="chooseIds"
              node-key="code"
              :filter-node-method="filterNode"
              @check="check"
            />
          </el-scrollbar>
        </el-card>
        <!--        <el-card style="flex: 1;margin-left: 10px">-->
        <!--          <div style="display: flex;align-items: center">-->
        <!--            <el-input v-clearEmoij v-model.trim="deptName" placeholder="请输入门店名称" clearable maxlength="30" />-->
        <!--            <el-button size="small" type="primary" @click="searchDept" style="margin-left: 10px">搜索</el-button>-->
        <!--          </div>-->

        <!--          <el-scrollbar max-height="450px" class="el-s">-->
        <!--            <div v-for="(item, index) in checkedNodes" :kay="index">-->
        <!--              <el-tag size="large" closable style="margin: 5px 0;width: 100%;justify-content: space-between" @close="delItem(item)" v-if="item.show">-->
        <!--                <div style="display: flex;align-items: center;justify-content: space-between">-->
        <!--                  <div>{{ item.name }}</div>-->
        <!--                </div>-->
        <!--              </el-tag>-->
        <!--            </div>-->

        <!--          </el-scrollbar>-->

        <!--        </el-card>-->
      </div>
      <div
        slot="footer"
        class="dialog-footer"
        style="margin-top: 20px">
        <el-button @click="ifAllTreeList = false">取消</el-button>
        <el-button type="primary" @click="configDeptList">确定</el-button>
      </div>

    </lz-dialog>

  </div>
</template>

<script>
import { listAdmin, createAdmin, updateAdmin, deleteAdmin, resetPassword, selectServiceDeptManager } from '@/api/admin';
import { roleOptions } from '@/api/role';
import { uploadPath } from '@/api/storage';
import { getToken } from '@/utils/auth';
import { ChatDotRound, ChatLineRound, SemiSelect } from '@element-plus/icons-vue';
import { deptTreeList } from '../../api/admin';

export default {
  name: 'Admin',
  watch: {
    filterText(val) {
      this.$refs.tree.filter(val);
      if (val === '') {
        this.emptyText = '暂无数据';
      } else {
        this.emptyText = '';
      }
    },
  },
  data() {
    const checkValueUsername = (rule, value, callback) => {
      if (this.dataForm.username === undefined || this.dataForm.username === '') {
        callback(new Error('名称不能为空！'));
      }
      if (this.dataForm.username === undefined || this.dataForm.username.toString().length < 6) {
        callback(new Error('名称长度至少为6个字符'));
      }
      callback();
    };
    const checkValueNewpsw = (rule, value, callback) => {
      console.log(99999);
      console.log(this.list);
      if (this.dataForm.password === undefined || this.dataForm.password === '') {
        callback(new Error('密码不能为空！'));
      }
      if (this.strengthLevel <= 1) {
        callback(new Error('密码强度低！'));
      }
      callback();
    };
    const checkValuePhone = (rule, value, callback) => {
      if (this.list.phone === '') {
        callback(new Error('手机号不能为空！'));
      }
      if (this.dataForm.phone === undefined) {
        callback(new Error('手机号不能为空! '));
      }
      if (this.dataForm.phone.toString().length !== 11) {
        callback(new Error('手机号为11位'));
      }
      callback();
    };
    const checkValueRealName = (rule, value, callback) => {
      if (this.list.realName === '') {
        callback(new Error('真实姓名不能为空！'));
      }
      if (this.dataForm.realName === undefined || this.dataForm.realName === '') {
        callback(new Error('真实姓名不能为空! '));
      }
      if (this.dataForm.realName.toString().length > 30) {
        callback(new Error('登录名称长度最多30个字符'));
      }
      callback();
    };
    const checkValueChooseDept = (rule, value, callback) => {
      if (this.chooseIds.length === 0) {
        callback(new Error('未选择部门！'));
      }
      callback();
    };
    return {
      uploadPath,
      list: [],
      total: 0,
      isPwd: true,
      borderColor: '#ec3701',
      roleOptions: null,
      listLoading: true,
      shopOptions: [],
      tempPassword: '',
      readonlyFlag: true,
      listQuery: {
        pageNum: 1,
        pageSize: 20,
        username: '',
        realName: '',
        status: '',
      },
      ifAllTreeList: false,
      checkedNodes: [],
      deptName: '',
      allDeptList: [],
      chooseIds: [],
      ids: [],
      myDeptList: [],
      ifMyTreeList: false,
      adminOptions: [
        {
          value: '',
          label: '全部',
        }, {
          value: 0,
          label: '已开启',
        }, {
          value: 1,
          label: '已停用',
        }],
      dataForm: {
        id: '',
        username: '',
        password: '',
        realName: '',
        phone: '',
        roleIds: [],
      },
      dialogFormVisible: false,
      dialogStatus: '',
      filterText: '',
      textMap: {
        update: '编辑用户',
        create: '新建用户',
      },
      rules: {
        username: [
          {
            required: true,
            validator: checkValueUsername,
            trigger: 'blur',
          },
        ],
        password: [{
          required: true,
          validator: checkValueNewpsw,
          trigger: 'blur',
        }],
        realName: [{
          required: true,
          validator: checkValueRealName,
          trigger: 'blur',
        }],
        phone: [{
          required: true,
          validator: checkValuePhone,
          trigger: 'blur',
        }],
        chooseDept: [{
          required: true,
          validator: checkValueChooseDept,
          trigger: 'blur',
        }],
        roleIds: [{
          required: true,
          message: '请选择用户角色！',
          trigger: 'blur',
        }],
      },
      downloadLoading: false,
      strengthLevel: 0,
      icons: [SemiSelect, SemiSelect, SemiSelect],
      roleLoading: false,
      resetDialog: false,
    };
  },
  computed: {
    headers() {
      return {
        'X-Litemall-Admin-Token': getToken(),
      };
    },
  },
  async created() {
    this.dataForm = {
      id: undefined,
      username: undefined,
      password: undefined,
      realName: undefined,
      phone: undefined,
      roleIds: [],
    };
    await this.getRole();
    this.getList();
    // listShop(this.listQuery)
    //   .then((response) => {
    //     this.shopOptions = response.data.data.list;
    //   });
  },
  methods: {
    async getRole() {
      this.roleLoading = true;
      await roleOptions()
        .then((response) => {
          this.roleOptions = response.data.data.list;
        })
        .finally(() => {
          this.roleLoading = false;
        });
    },
    formatRole(roleId) {
      const arr = this.roleOptions.filter((item) => item.value === roleId);
      if (arr.length > 0) {
        return arr[0].label;
      }
      console.log(this.roleOptions, arr);
      return '';
    },
    inputFocus() {
      this.readonlyFlag = false;
      // this.dataForm.password = '';
      // this.strengthLevel = 0;
      // this.borderColor = '#ccc';
    },
    inputName() {
      const tempStr = this.dataForm.username.toString();
      const regStr = /[\uD83C|\uD83D|\uD83E][\uDC00-\uDFFF][\u200D|\uFE0F]|[\uD83C|\uD83D|\uD83E][\uDC00-\uDFFF]|[0-9|*|#]\uFE0F\u20E3|[0-9|#]\u20E3|[\u203C-\u3299]\uFE0F\u200D|[\u203C-\u3299]\uFE0F|[\u2122-\u2B55]|\u303D|[\A9|\AE]\u3030|\uA9|\uAE|\u3030/ig;
      this.dataForm.username = tempStr.replace(/[^A-Za-z0-9_]/g, '')
        .replace(regStr, '');
    },
    inputData() {
      const tempStr = this.dataForm.password.toString();
      const filter = /^[A-Za-z0-9\s\`\~\@\-\+\!\#\$\%\^\&\*\(\)\_\[\]{\}\\\|\;\'\'\:\"\"\,\.\/\<\>\?]+$/;
      if (tempStr && !filter.test(tempStr)) {
        ElMessage.warning({
          message: '密码中不能包含汉字或中文字符',
        });
        this.dataForm.password = '';
        return;
      }
      const regexHeight = new RegExp('(?=.*[0-9])(?=.*[A-Z])(?=.*[a-z])(?=.*[^a-zA-Z0-9]).{8,30}');
      const regexCenter = new RegExp('(?=.*[0-9])(?=.*[a-zA-Z])(?=.*[^a-zA-Z0-9]).{8,30}');
      const regex = new RegExp('(?=.*[0-9])(?=.*[a-zA-Z]).{8,30}');
      const regex2 = new RegExp('(?=.*[0-9]).{8,30}');
      const regex3 = new RegExp('(?=.*[a-zA-Z]).{8,30}');
      if (tempStr.length >= 8) {
        if (regexHeight.test(tempStr)) {
          this.borderColor = '#6ba001';
          this.strengthLevel = 3;
          return;
        }
        if (regexCenter.test(tempStr)) {
          this.borderColor = '#f78115';
          this.strengthLevel = 2;
          return;
        }
        if (regex.test(tempStr) || regex2.test(tempStr) || regex3.test(tempStr)) {
          this.borderColor = '#ec3701';
          this.strengthLevel = 1;
        }
      } else {
        this.borderColor = '#ccc';
        this.strengthLevel = 0;
      }
    },
    getList() {
      this.listLoading = true;
      const that = this;
      listAdmin(this.listQuery)
        .then((response) => {
          that.list = response.data.data.records;
          that.total = response.data.data.total;
          that.listLoading = false;
        })
        .catch(() => {
          that.list = [];
          that.total = 0;
          that.listLoading = false;
        });
    },
    handleFilter() {
      this.listQuery.pageNum = 1;
      this.getList();
    },
    resetForm() {
      this.dataForm = {
        id: undefined,
        username: undefined,
        password: undefined,
        realName: undefined,
        phone: undefined,
        roleIds: [],
      };
    },

    batchAddDeptManager() {
      this.strengthLevel = 0;
      this.borderColor = '#ccc';
      this.resetForm();
      this.dialogStatus = 'create';
      this.dialogFormVisible = true;
      this.$nextTick(() => {
        this.$refs.dataForm.clearValidate();
      });
    },
    handleCreate() {
      this.strengthLevel = 0;
      this.borderColor = '#ccc';
      this.resetForm();
      this.dialogStatus = 'create';
      this.dialogFormVisible = true;
      this.$nextTick(() => {
        this.$refs.dataForm.clearValidate();
      });
    },
    createData() {
      this.$refs.dataForm.validate((valid) => {
        if (valid) {
          if (this.strengthLevel <= 1) {
            ElMessage.warning({
              title: '失败',
              message: '密码强度低，请重新填写密码',
            });
            return;
          }
          if (this.chooseIds.length === 0) {
            ElMessage.warning({
              message: '请选择门店',
            });
            return;
          }
          this.dataForm.deptIds = this.chooseIds;
          createAdmin(this.dataForm)
            .then(() => {
              this.dialogFormVisible = false;
              ElMessage.success({
                title: '成功',
                message: '新增管理员成功',
              });
              this.getList();
            })
            .catch((response) => {
              ElMessage.error({
                title: '失败',
                message: response.data.errmsg,
              });
            });
        }
      });
    },

    async handleUpdate(row) {
      this.strengthLevel = 0;
      this.borderColor = '#ccc';
      this.dataForm = { ...row };

      this.dataForm.userId = row.id;
      this.dataForm.username = row.username;
      this.dataForm.realName = row.realName;
      this.dataForm.phone = row.phone;
      this.dataForm.password = '';

      await this.getDeptIds(row.id);

      this.dialogStatus = 'update';
      this.dialogFormVisible = true;
      this.$nextTick(() => {
        this.$refs.dataForm.clearValidate();
      });
    },

    async getDeptIds(id) {
      await selectServiceDeptManager({ id })
        .then((response) => {
          this.chooseIds = response.data.data.deptIds;
          this.ids = response.data.data.deptIds;
        });
    },

    handleReset(row) {
      this.borderColor = '#6ba001';
      this.strengthLevel = 3;
      this.dataForm = { ...row };

      this.dataForm.userId = row.id;
      this.dataForm.password = '123456Aa.';
      this.isPwd = true;
      this.resetDialog = true;
      this.$nextTick(() => {
        this.$refs.dataForm.clearValidate();
      });
    },
    updateData() {
      this.$refs.dataForm.validate((valid) => {
        if (valid) {
          this.dataForm.deptIds = this.chooseIds;
          updateAdmin(this.dataForm)
            .then(() => {
              for (const v of this.list) {
                if (v.id === this.dataForm.id) {
                  const index = this.list.indexOf(v);
                  this.list.splice(index, 1, this.dataForm);
                  break;
                }
              }
              this.dialogFormVisible = false;
              ElMessage.success({
                title: '成功',
                message: '更新管理员成功',
              });
            })
            .catch((response) => {
              ElMessage.error({
                title: '失败',
                message: response.data.errmsg,
              });
            });
        }
      });
    },

    resetPsd() {
      this.$refs.dataForm.validate((valid) => {
        if (valid) {
          resetPassword({
            newPassword: this.dataForm.password,
            userId: this.dataForm.id,
          })
            .then(() => {
              this.resetDialog = false;
              ElMessage.success(`密码已重置为：${this.dataForm.password}`);
            })
            .catch((response) => {
              ElMessage.error({
                title: '失败',
                message: response.data.errmsg,
              });
            });
        }
      });
    },
    handleDelete(row) {
      ElMessageBox.confirm('是否确认删除?', '提示', {
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        type: 'warning',
      })
        .then(() => {
          deleteAdmin({ id: row.id })
            .then((response) => {
              ElMessage.success('删除用户成功');
              this.getList();
            })
            .catch(() => {
              ElMessage.error('删除用户失败');
            });
        });
    },
    handleDownload() {
      this.downloadLoading = true;
      import('@/vendor/export2Excel').then((excel) => {
        const tHeader = ['管理员ID', '管理员名称', '管理员头像', '管理员角色'];
        const filterVal = ['id', 'username', 'avatar', 'roleIds'];
        const list = JSON.parse(JSON.stringify(this.list));
        list.map((item) => {
          item.roleIds = this.formatRole(item.roleIds[0]);
        });
        excel.export_json_to_excel2(
          tHeader,
          list,
          filterVal,
          '管理员信息',
        );
        this.downloadLoading = false;
      });
    },
    beforeAvatarUpload(file) {
      const isJPG = file.type === 'image/jpeg' || file.type === 'image/jpg' || file.type === 'image/png' || file.type === 'image/gif';
      let text = '';
      if (!isJPG) {
        text = '图片格式仅支持上传 JPG/PNG/JPEG 格式';
      }
      if (text !== '') {
        ElMessage.error(text);
      }
      return isJPG;
    },
    reset() {
      this.listQuery.username = '';
      this.listQuery.realName = '';
      this.listQuery.status = '';
      this.getList();
    },
    getDeptTreeList(type, userId) {
      deptTreeList({
        userId,
      })
        .then((res) => {
          if (type === 0) {
            this.ifAllTreeList = true;

            this.allDeptList = res.data.data;
          } else {
            this.myDeptList = res.data.data;
            this.ifMyTreeList = true;
          }
        })
        .catch(() => {
        });
    },
    filterNode(value, data) {
      if (!value) return true;
      return data.name.indexOf(value) !== -1;
    },
    check(data, allData) {
      // this.checkedNodes = [];
      this.ids = [];
      allData.checkedNodes.forEach((item) => {
        if (!item.childNode) {
          // item.show = true;
          // this.checkedNodes.push(item);
          this.ids.push(item.code);
        }
      });

      console.log(this.ids, '---ids----------');
    },
    configDeptList() {
      this.chooseIds = this.ids;
      this.ifAllTreeList = false;

      console.log(this.chooseIds, '====----cids-----');
    },

    searchDept() {
      this.getArrayByName(this.checkedNodes, this.deptName);
    },
    getArrayByName(list, keyWord) {
      const result = [];
      for (const key in list) {
        if ((list[key].name).indexOf(keyWord) >= 0) {
          list[key].show = true;
        } else {
          list[key].show = false;
        }
      }
    },
    getDeptList(type, userId) {
      deptTreeList({
        userId,
      })
        .then((res) => {
          if (type === 0) {
            this.ifAllTreeList = true;

            this.allDeptList = res.data.data;
          } else {
            this.myDeptList = res.data.data;
            this.ifMyTreeList = true;
          }
        })
        .catch(() => {
        });
    },
    closeDia0() {
      this.chooseIds = [];
      this.ids = [];
      this.checkedNodes = [];
      this.deptName = '';
    },
  },
};
</script>

<style scoped lang="scss">
:root {
  --border-color: #666;
}

.avatar-uploader .el-upload {
  border: 1px dashed #d9d9d9;
  border-radius: 6px;
  cursor: pointer;
  position: relative;
  overflow: hidden;
}

.the-rate-body {
  display: flex;
  justify-content: center;
  height: 30px;
  align-items: center;

  .the-rate-body-show {
    border: 2px solid var(--border-color);
    height: 10px;
    display: flex;
    align-items: center;
    border-radius: 5px;
    padding-left: 10px;
  }

  .the-rate-hite {
    font-size: 15px;
    margin: 0 10px;
    color: var(--border-color);
  }
}

.avatar-uploader .el-upload:hover {
  border-color: #20a0ff;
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
  width: 145px;
  height: 145px;
  display: block;
}
</style>
