<template>
  <div class="lz-pane">
    <el-form
      class="lz-query-criteria"
      :label-width="100"
      status-icon
      ref="listQuery"
      :model="listQuery">
      <el-form-item label="用户ID" prop="userId">
        <el-input
          v-clearEmoij
          style="width: 300px"
          v-model.trim="listQuery.userId"
          placeholder="请输入用户ID"
          maxlength="30"
          clearable />
      </el-form-item>
      <el-form-item label="管理员名称" prop="username">
        <el-input
          v-clearEmoij
          style="width: 300px"
          v-model.trim="listQuery.username"
          placeholder="请输入管理员名称"
          maxlength="30"
          clearable />
      </el-form-item>
      <div style="margin-left: 20px">
        <el-button type="primary" @click="search">查询</el-button>
        <el-button @click="reset">重置</el-button>
        <el-button v-permission="['POST /admin/admin/addShopManager']" type="primary" @click="batchAddShopManager">添加门店管理员</el-button>
      </div>

      <el-table v-loading="listLoading" :data="list" element-loading-text="正在查询中。。。" border fit highlight-current-row>
        <el-table-column align="center" min-width="80" label="用户ID" prop="userId" />
        <el-table-column align="center" label="管理员名称" prop="username" />
        <el-table-column align="center" label="真实姓名" prop="realName" />
        <el-table-column align="center" label="手机号" prop="phone" />
        <el-table-column align="center" label="门店" prop="shopNameList">
          <template v-slot="scope">
            <div style="display: flex;justify-content: center;align-items: center">
              <div>{{ scope.row.shopNameList }}</div>
              <el-icon style="margin-left: 5px;cursor: pointer" v-if="scope.row.shopNameListSize > 1" @click="getShopList(1, scope.row.userId)">
                <MoreFilled />
              </el-icon>
            </div>

          </template>
        </el-table-column>
        <el-table-column align="center" label="创建时间" prop="createTime" />
        <el-table-column align="center" label="操作" class-name="small-padding fixed-width" min-width="150">
          <template v-slot="scope">
            <el-button
              v-permission="['POST /admin/admin/resetPassword']"
              type="primary"
              size="small"
              @click="handleReset(scope.row)">重置密码
            </el-button>
            <el-button
              type="primary"
              size="small"
              v-permission="['POST /admin/admin/updateShopManager']"
              @click="updateFrom(scope.row)">编辑
            </el-button>
            <el-button
              type="danger"
              v-permission="['GET /admin/admin/deleteShopManager']"
              size="small"
              @click="del(scope.row)">删除
            </el-button>
          </template>
        </el-table-column>
      </el-table>
    </el-form>
    <pagination
      v-show="total > 0"
      :total="total"
      v-model:current-page="listQuery.pageNum"
      v-model:page-size="listQuery.pageSize"
      @pagination="getList" />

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
            placeholder="请输入管理员名称"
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
            v-model="dataForm.phone"
            placeholder="请输入手机号"
            onkeyup="value=value.replace(/[^0-9]/g,'')"
            maxlength="11"
            show-word-limit />
        </el-form-item>
        <el-form-item label="选择门店" prop="chooseShop">
          <el-button
            type="text"
            @click="getShopList(0)">选择门店（{{ chooseIds.length }}）
          </el-button>
        </el-form-item>
      </el-form>
      <div slot="footer" class="dialog-footer">
        <el-button @click="dialogFormVisible = false">取消</el-button>
        <el-button v-if="dialogStatus == 'create'" type="primary" v-debounce @click="createData">确定</el-button>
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
        <el-button type="primary" @click="resetPsd">确定</el-button>
      </div>
    </lz-dialog>
    <lz-dialog title="门店" v-model="ifMyTreeList" draggable>
      <el-tree
        ref="serviceTreeRef"
        :data="myShopList"
        :props="{ label: 'name', children: 'childNode' }"
        :expand-on-click-node="true"
        node-key="code"
        default-expand-all
      />
    </lz-dialog>

    <lz-dialog title="选择门店" v-model="ifAllTreeList" draggable>
      <div style="height: 500px;display: flex">
        <el-card style="flex: 1">
          <el-input v-clearEmoij v-model.trim="filterText" placeholder="请输入门店名称" maxlength="30" clearable />
          <el-scrollbar max-height="450px">
            <el-tree
              ref="tree"
              :data="allShopList"
              show-checkbox
              :props="{ label: 'name', children: 'childNode' }"
              :expand-on-click-node="true"
              :default-expanded-keys="chooseIds"
              :default-checked-keys="ids"
              node-key="id"
              :filter-node-method="filterNode"
              @check="check"
            />
          </el-scrollbar>
        </el-card>
        <el-card style="flex: 1;margin-left: 10px">
          <div style="display: flex;align-items: center">
            <el-input v-clearEmoij v-model.trim="shopName" placeholder="请输入门店名称" clearable maxlength="30" />
            <el-button size="small" type="primary" @click="searchShop" style="margin-left: 10px">搜索</el-button>
          </div>

          <el-scrollbar max-height="450px" class="el-s">
            <div v-for="(item, index) in checkedNodes" :kay="index">
              <el-tag size="large" closable style="margin: 5px 0;width: 100%;justify-content: space-between" @close="delItem(item)" v-if="item.show">
                <div style="display: flex;align-items: center;justify-content: space-between">
                  <div>{{ item.name }}</div>
                </div>
              </el-tag>
            </div>

          </el-scrollbar>

        </el-card>
      </div>
      <div
        slot="footer"
        class="dialog-footer"
        style="margin-top: 20px">
        <el-button @click="ifAllTreeList = false">取消</el-button>
        <el-button type="primary" @click="configShopList">确定</el-button>
      </div>

    </lz-dialog>

  </div>
</template>

<script>
import { getList, del, addShopManager, updateShopManager, shopTreeList, selectShopDeptManager } from '../../api/shopAdmin';
import { resetPassword } from '@/api/admin';
import { SemiSelect } from '@element-plus/icons-vue';

export default {
  name: 'shopAdmin',
  data() {
    const checkValueUsername = (rule, value, callback) => {
      if (this.dataForm.username === undefined || this.dataForm.username === '') {
        callback(new Error('登录名称不能为空！'));
      }
      if (this.dataForm.username === undefined || this.dataForm.username.length < 6) {
        callback(new Error('登录名称长度至少为6个字符'));
      }
      callback();
    };
    const checkValueNewpsw = (rule, value, callback) => {
      if (this.dataForm.password === undefined || this.dataForm.password === '') {
        callback(new Error('密码不能为空！'));
      }
      if (this.strengthLevel <= 1) {
        callback(new Error('密码强度低！'));
      }
      callback();
    };
    const checkValueRealName = (rule, value, callback) => {
      if (this.dataForm.realName === '') {
        callback(new Error('真实姓名不能为空！'));
      }
      if (this.dataForm.realName === undefined || this.dataForm.realName === '') {
        callback(new Error('真实姓名不能为空! '));
      }
      if (this.dataForm.realName.length > 30) {
        callback(new Error('登录名称长度最多30个字符'));
      }
      callback();
    };
    const checkValuePhone = (rule, value, callback) => {
      if (this.dataForm.phone === '') {
        callback(new Error('手机号不能为空！'));
      }
      if (this.dataForm.phone.length !== 11) {
        callback(new Error('手机号为11位'));
      }
      callback();
    };
    const checkValueChooseShop = (rule, value, callback) => {
      if (this.chooseIds.length === 0) {
        callback(new Error('未选择门店！'));
      }
      callback();
    };
    return {
      ifMyTreeList: false,
      myShopList: [],
      ifAllTreeList: false,
      allShopList: [],
      filterText: '',
      shopName: '',
      checkedNodes: [],
      ids: [],
      chooseIds: [],
      list: [],
      total: 0,
      listLoading: true,
      listQuery: {
        pageNum: 1,
        pageSize: 20,
        userId: null,
        username: '',
      },
      status: null,
      dialogFormVisible: false,
      dialogStatus: '',
      textMap: {
        update: '编辑门店管理员',
        create: '新建门店管理员',
        createBatch: '选择门店',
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
        chooseShop: [{
          required: true,
          validator: checkValueChooseShop,
          trigger: ['blur', 'change'],
        }],
      },
      dataForm: {
        id: '',
        username: '',
        password: '',
        realName: '',
        phone: '',
      },
      strengthLevel: 0,
      borderColor: '#ec3701',
      readonlyFlag: true,
      isPwd: true,
      icons: [SemiSelect, SemiSelect, SemiSelect],
      resetForm() {
        this.dataForm = {
          id: '',
          username: '',
          password: '',
          realName: '',
          phone: '',
        };
      },
      resetDialog: false,
    };
  },
  created() {
    this.getList();
  },
  watch: {
    filterText(val) {
      this.$refs.tree.filter(val);
    },
  },
  methods: {
    searchShop() {
      this.getArrayByName(this.checkedNodes, this.shopName);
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

    check(data, allData) {
      this.checkedNodes = [];
      this.ids = [];
      allData.checkedNodes.forEach((item) => {
        if (!item.childNode) {
          item.show = true;
          this.checkedNodes.push(item);
          this.ids.push(item.id);
        }
      });
    },
    filterNode(value, data) {
      if (!value) return true;
      return data.name.indexOf(value) !== -1;
    },

    delItem(item) {
      this.checkedNodes.splice(this.checkedNodes.indexOf(item), 1);
      this.ids = [];
      this.checkedNodes.forEach((item0) => {
        this.ids.push(item0.id);
      });
      this.$refs.tree.setCheckedKeys(this.ids, true);
    },

    configShopList() {
      this.chooseIds = this.ids;
      if (this.chooseIds.length > 0) {
        this.$refs.dataForm.clearValidate('chooseShop');
      }
      this.ifAllTreeList = false;
    },

    getShopList(type, userId) {
      shopTreeList({
        userId,
        shopType: 52,
      })
        .then((res) => {
          if (type === 0) {
            this.ifAllTreeList = true;

            this.allShopList = res.data.data;
            this.checkedNodes = [];
            this.ids = [];

            this.allShopList[0].childNode.forEach((item) => {
              if (item.childNode !== null) {
                item.childNode.forEach(((item0) => {
                  if (this.chooseIds.includes(item0.id)) {
                    console.log(item0.name, '-----------nn---');
                    item0.disabled = false;
                    item0.show = true;
                    this.checkedNodes.push(item0);
                    this.ids.push(item0.id);
                  }
                }));
              }
              if (item.childNode == null) {
                item.disabled = true;
              }
            });
          } else {
            this.myShopList = res.data.data;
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
      this.shopName = '';
    },
    getList() {
      this.listLoading = true;
      getList(this.listQuery)
        .then((response) => {
          this.list = response.data.data.records;
          this.total = response.data.data.total;
          this.listLoading = false;
        })
        .catch(() => {
          this.list = [];
          this.total = 0;
          this.listLoading = false;
        });
    },
    search() {
      this.listQuery.pageNum = 1;
      this.getList();
    },
    reset() {
      this.listQuery.userId = '';
      this.listQuery.username = '';
      this.getList();
    },
    batchAddShopManager() {
      this.strengthLevel = 0;
      this.borderColor = '#ccc';
      this.resetForm();
      this.dialogStatus = 'create';
      this.dialogFormVisible = true;
      this.$nextTick(() => {
        this.$refs.dataForm.clearValidate();
      });
    },
    inputData() {
      const tempStr = this.dataForm.password.toString()
        .replace(/\s+/g, '');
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

    inputName() {
      const tempStr = this.dataForm.username.toString();
      const regStr = /[\uD83C|\uD83D|\uD83E][\uDC00-\uDFFF][\u200D|\uFE0F]|[\uD83C|\uD83D|\uD83E][\uDC00-\uDFFF]|[0-9|*|#]\uFE0F\u20E3|[0-9|#]\u20E3|[\u203C-\u3299]\uFE0F\u200D|[\u203C-\u3299]\uFE0F|[\u2122-\u2B55]|\u303D|[\A9|\AE]\u3030|\uA9|\uAE|\u3030/ig;
      this.dataForm.username = tempStr.replace(/[^A-Za-z0-9_]/g, '')
        .replace(regStr, '');
    },
    inputFocus() {
      this.readonlyFlag = false;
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
          this.dataForm.ids = this.chooseIds;
          addShopManager(this.dataForm)
            .then((response) => {
              this.search();
              this.dialogFormVisible = false;
              this.chooseIds = [];
              ElMessage.success({
                title: '成功',
                message: '新建管理员成功',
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
    async updateFrom(row) {
      this.strengthLevel = 0;
      this.borderColor = '#ccc';
      this.dataForm = { ...row };

      this.dataForm.username = row.username;
      this.dataForm.realName = row.realName;
      this.dataForm.phone = row.phone;
      this.dataForm.password = '';

      await this.getDeptIds(row.userId);

      this.dialogStatus = 'update';
      this.dialogFormVisible = true;
      this.$nextTick(() => {
        this.$refs.dataForm.clearValidate();
      });
    },

    async getDeptIds(id) {
      await selectShopDeptManager({ id })
        .then((response) => {
          this.chooseIds = response.data.data.deptIds;
          this.ids = response.data.data.deptIds;
        });
    },

    clearFrom() {
      this.dataForm.id = null;
      this.dataForm.username = '';
      this.dataForm.password = '';
      this.dataForm.realName = '';
      this.dataForm.phone = '';
    },
    handleReset(row) {
      this.borderColor = '#6ba001';
      this.strengthLevel = 3;
      this.dataForm = { ...row };

      this.dataForm.password = '123456Aa.';
      this.isPwd = true;
      this.resetDialog = true;
      this.$nextTick(() => {
        this.$refs.dataForm.clearValidate();
      });
    },
    resetPsd() {
      this.$refs.dataForm.validate((valid) => {
        if (valid) {
          resetPassword({
            newPassword: this.dataForm.password,
            userId: this.dataForm.userId,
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
    updateData() {
      this.$refs.dataForm.clearValidate('chooseShop');

      this.$refs.dataForm.validate((valid) => {
        if (valid) {
          this.dataForm.deptIds = this.chooseIds;
          updateShopManager(this.dataForm)
            .then(() => {
              this.getList();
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
    del(row) {
      ElMessageBox.confirm('是否删除用户?', '提示', {
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        type: 'warning',
      })
        .then(() => {
          del({ id: row.userId })
            .then((response) => {
              ElMessage.success('删除用户成功');
              this.getList();
            })
            .catch(() => {
              ElMessage.error('删除用户失败');
            });
        });
    },
  },
};
</script>
<style lang="scss" scoped>

:root {
  --border-color: #666;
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

.el-s {
  padding-right: 10px;
}

</style>
