<template>
  <div class="app-container role-edit-page" :class="{ 'version-page': isHistoryPage }">
    <div class="mg-main mg-box" :class="{ 'version-main': isHistoryPage }">
      <el-form
        ref="Form"
        :model="formData"
        label-width="170px"
        :rules="formRules"
        size="large"
      >
        <page-head
          v-if="!isHistoryPage"
          :name="$route.meta.title"
          :link="{ name: 'roleList' }"
          link-name="返回列表"
        >
          <template v-if="id && !isCopy" #actions>
            <span class="version-entry" @click="openVersionHistory">
              <img
                class="version-entry-icon"
                src="https://i1.mallcoo.cn/sp_mall/8ce3k6a1-6bfe-4ed0-b5c1-0f76cbb2c531.png"
                alt=""
              >
              <span style="color: #3662e3">查看变更记录</span>
            </span>
          </template>
        </page-head>

        <div v-else class="version-page-head">
          <span class="back-edit" @click="backToEdit">
            <i class="el-icon-back" /> 返回角色编辑
          </span>
          <h1>角色变更记录</h1>
          <el-button
            type="primary"
            :disabled="!selectedVersionItem || selectedVersionItem.current"
            @click="restoreSelectedVersion"
          >{{ selectedVersionItem && selectedVersionItem.current ? "当前版本" : "还原至此版本" }}</el-button>
        </div>

        <div :class="{ 'version-layout': isHistoryPage }">
          <div :class="{ 'version-role-content': isHistoryPage }">
        <div class="inner-box border-bot">
          <h2 v-if="isHistoryPage" class="version-role-name">{{ formData.name }}</h2>
          <el-form-item label="角色类型" prop="role">
            <el-radio-group v-model="formData.role" :disabled="isHistoryPage || roleDisabled">
              <el-radio v-if="checkUserAddRole(1)" :label="1">通用角色</el-radio>
              <el-radio v-if="checkUserAddRole(2)" :label="2">集团角色</el-radio>
              <el-radio v-if="checkUserAddRole(3)" :label="3">商场角色</el-radio>
            </el-radio-group>
          </el-form-item>
          <el-form-item
            v-if="formData.role == 2"
            label="所属集团"
            prop="groupId"
            :rules="[{ required: true, message: '必填', trigger: 'blur' }]"
          >
            <el-select
              v-model="formData.groupId"
              class="wd-300"
              placeholder="请选择"
              clearable
              filterable
              :disabled="isHistoryPage || groupDisabled"
            >
              <el-option
                v-for="item in groupIds"
                :key="item.id"
                :label="'[' + item.id + ']' + item.name"
                :value="item.id"
              />
            </el-select>
          </el-form-item>
          <el-form-item
            v-if="formData.role == 3"
            label="所属商场"
            prop="mallId"
            :rules="[{ required: true, message: '必填', trigger: 'blur' }]"
          >
            <el-select
              v-model="formData.mallId"
              class="wd-300"
              clearable
              placeholder="请选择"
              filterable
              :disabled="isHistoryPage || mallDisabled"
            >
              <el-option
                v-for="item in mallIds"
                :key="item.id"
                :label="'[' + item.id + ']' + item.name"
                :value="item.id"
              />
            </el-select>
          </el-form-item>
          <el-form-item label="角色名称" prop="name">
            <el-input
              v-model="formData.name"
              :disabled="isHistoryPage || nameDisabled"
              style="width: 300px"
              placeholder="请输入"
            />
          </el-form-item>
          <el-form-item label="角色描述" prop="desc">
            <el-input
              v-model="formData.desc"
              :disabled="isHistoryPage"
              style="width: 300px"
              placeholder="请输入"
            />
          </el-form-item>
        </div>

        <!-- 权限选择区域 -->
        <div class="inner-box permission-area" v-loading="permissionLoading" element-loading-text="加载中...">
          <!-- 搜索框 -->
          <div class="permission-search">
            <el-input
              v-model="searchKeyword"
              placeholder="搜索菜单、权限名称"
              prefix-icon="el-icon-search"
              clearable
              style="width: 260px"
            />
          </div>

          <!-- 平台 Tab（第一层级） -->
          <el-tabs v-model="activePlatformId" @tab-click="onPlatformTabClick">
            <el-tab-pane
              v-for="platform in filteredPlatformList"
              :key="platform.id"
              :label="platform.name"
              :name="String(platform.id)"
            />
          </el-tabs>

          <!-- App 层级（第二层）：checkbox 控制全选，点击 app 名切换展示 -->
          <div class="app-level-bar">
            <div
              v-for="app in filteredAppList"
              :key="app.appId"
              class="app-tab-item"
              :class="{ 'is-active': activeTabAppId == app.appId }"
              @click="onAppTabClick(app.appId)"
            >
              <el-checkbox
                :value="isAppAllChecked(app.appId)"
                :indeterminate="isAppIndeterminate(app.appId)"
                :disabled="isHistoryPage"
                @change="(v) => onAppAllChange(app.appId, v)"
                @click.native.stop
              />
              <span class="app-tab-label">{{ app.appName }}</span>
            </div>
          </div>

          <!-- 菜单权限树表格 -->
          <div class="permission-table-wrap">
            <table class="permission-table" v-if="filteredDisplayMenuList.length">
              <thead>
                <tr>
                  <th class="col-menu1">
                    <el-checkbox
                      :indeterminate="isAllIndeterminate"
                      :value="isAllChecked"
                      :disabled="isHistoryPage"
                      @change="onSelectAll"
                    >全选 一级菜单</el-checkbox>
                  </th>
                  <th class="col-menu2">二级菜单</th>
                  <th class="col-perm">二级及以上菜单权限</th>
                </tr>
              </thead>
              <tbody>
                <template v-for="menu1 in filteredDisplayMenuList">
                  <template v-if="menu1.menuList && menu1.menuList.length">
                    <tr
                      v-for="(menu2, idx) in menu1.menuList"
                      :key="menu1.menuId + '_' + menu2.menuId"
                    >
                      <td
                        v-if="idx === 0"
                        :rowspan="menu1.menuList.length"
                        class="col-menu1 menu1-cell"
                      >
                        <el-checkbox
                          :indeterminate="isMenu1Indeterminate(menu1)"
                          :value="isMenu1NoPerms(menu1) || isMenu1AllChecked(menu1)"
                          :disabled="isHistoryPage || isMenu1NoPerms(menu1)"
                          @change="(v) => onMenu1Change(menu1, v)"
                        >{{ menu1.menuName }}</el-checkbox>
                      </td>
                      <td class="col-menu2 menu2-cell">
                        <el-checkbox
                          :indeterminate="isMenu2Indeterminate(menu2)"
                          :value="isMenu2NoPerms(menu2) || isMenu2AllChecked(menu2)"
                          :disabled="isHistoryPage || isMenu2NoPerms(menu2)"
                          @change="(v) => onMenu2Change(menu2, v)"
                        >{{ menu2.menuName }}</el-checkbox>
                      </td>
                      <td class="col-perm perm-cell">
                        <div class="perm-cell-inner">
                          <!-- 直接挂载的权限点 -->
                          <perm-group-node
                            v-for="perm in (menu2.relatedPermissionIdList || [])"
                            :key="perm.menuId || perm.permissionId"
                            :node="perm"
                            :checked-perm-ids="checkedPermIds"
                            :code-map="codeMap"
                            :search-keyword="searchKeyword"
                            :show-all="!!menu1._showAll || !!menu2._showAll"
                            :disabled="isHistoryPage"
                            @perm-change="({ perm: p, checked }) => onPermChange(p, checked)"
                            @group-change="({ group, checked }) => onGroupChange(group, checked)"
                          />
                          <!-- menu2 下还有子菜单，按子菜单分组展示权限 -->
                       <template v-if="menu2.menuList && menu2.menuList.length">
                            <div
                              v-for="subMenu in menu2.menuList"
                              :key="subMenu.menuId"
                              class="perm-sub-menu-group"
                            >
                              <div class="perm-sub-menu-title">
                                <el-checkbox
                                  :indeterminate="isMenu2Indeterminate(subMenu)"
                                  :value="isMenu2NoPerms(subMenu) || isMenu2AllChecked(subMenu)"
                                  :disabled="isHistoryPage || isMenu2NoPerms(subMenu)"
                                  @change="(v) => onMenu2Change(subMenu, v)"
                                >{{ subMenu.menuName }}</el-checkbox>
                              </div>
                              <div class="perm-sub-menu-perms">
                                <perm-group-node
                                  v-for="perm in (subMenu.relatedPermissionIdList || [])"
                                  :key="perm.menuId || perm.permissionId"
                                  :node="perm"
                                  :checked-perm-ids="checkedPermIds"
                                  :code-map="codeMap"
                                  :search-keyword="searchKeyword"
                                  :show-all="!!menu1._showAll || !!menu2._showAll || !!subMenu._showAll"
                                  :disabled="isHistoryPage"
                                  @perm-change="({ perm: p, checked }) => onPermChange(p, checked)"
                                  @group-change="({ group, checked }) => onGroupChange(group, checked)"
                                />
                              </div>
                            </div>
                          </template>
                        </div>
                      </td>
                    </tr>
                  </template>
                  <!-- 一级菜单无二级菜单，直接挂载关联权限点 -->
                  <tr
                    v-else-if="menu1.relatedPermissionIdList && menu1.relatedPermissionIdList.length"
                    :key="menu1.menuId + '_direct'"
                  >
                    <td class="col-menu1 menu1-cell">
                      <el-checkbox
                        :indeterminate="isMenu1Indeterminate(menu1)"
                        :value="isMenu1NoPerms(menu1) || isMenu1AllChecked(menu1)"
                        :disabled="isHistoryPage || isMenu1NoPerms(menu1)"
                        @change="(v) => onMenu1Change(menu1, v)"
                      >{{ menu1.menuName }}</el-checkbox>
                    </td>
                    <td class="col-menu2" />
                    <td class="col-perm perm-cell">
                      <div class="perm-cell-inner" :style="{ marginLeft: '10px' }">
                        <perm-group-node
                          v-for="perm in (menu1.relatedPermissionIdList || [])"
                          :key="perm.menuId || perm.permissionId"
                          :node="perm"
                          :checked-perm-ids="checkedPermIds"
                          :code-map="codeMap"
                          :search-keyword="searchKeyword"
                          :show-all="!!menu1._showAll"
                          :disabled="isHistoryPage"
                          @perm-change="({ perm: p, checked }) => onPermChange(p, checked)"
                          @group-change="({ group, checked }) => onGroupChange(group, checked)"
                        />
                      </div>
                    </td>
                  </tr>
                  <tr v-else :key="menu1.menuId + '_empty'">
                    <td class="col-menu1 menu1-cell">
                      <el-checkbox disabled :value="true">{{ menu1.menuName }}</el-checkbox>
                    </td>
                    <td class="col-menu2" />
                    <td class="col-perm" />
                  </tr>
                </template>
              </tbody>
            </table>
            <div v-if="!filteredDisplayMenuList.length" class="empty-tip">暂无数据</div>
          </div>
        </div>

        <div v-if="!isHistoryPage" class="form-footer">
          <el-button @click="$router.go(-1)">取消</el-button>
          <el-button type="primary" @click="save">保存配置</el-button>
        </div>
          </div>

          <aside
            v-if="isHistoryPage"
            class="version-sidebar"
            @scroll.passive="onVersionScroll"
          >
            <div class="version-sidebar-title">历史记录</div>
            <div
              v-for="item in versionList"
              :key="item.id || item.version"
              class="version-item"
              :class="{ active: selectedVersion === item.version }"
              @click="selectVersion(item)"
            >
              <strong>{{ item.operateTime }}</strong>
              <span>{{ item.actionText }}</span>
              <small>{{ formatOperator(item) }}</small>
            </div>
            <div v-if="versionLoading" class="version-list-tip">加载中...</div>
            <div v-else-if="!versionList.length" class="version-list-tip">暂无变更记录</div>
            <div v-else-if="versionFinished" class="version-list-tip">没有更多了</div>
          </aside>
        </div>
      </el-form>
    </div>
  </div>
</template>

<script>
import {
  insertRoleApi,
  updateRoleApi,
  getRoleApi,
  getPermissionsByRoleIdApi,
  savePermissionApi,
  getRoleVersionListApi,
  getRoleVersionDetailApi,
  restoreRoleVersionApi,
} from "@/api/role/role";
import {
  getPlatformLevelListApi,
  getAppLevelListApi,
  getMenuPermissionTreeApi,
} from "@/api/role/role";
import { getMallListApi, getGroupListApi } from "@/api/authconfig/login";
import PermGroupNode from "./PermGroupNode.vue";

export default {
  name: "EditRole2",
  components: { PermGroupNode },
  data() {
    return {
      id: null,
      formData: {},
      formRules: {
        role: [{ required: true, message: "必填", trigger: "change" }],
        name: [{ required: true, message: "必填", trigger: "change" }],
      },
      groupDisabled: false,
      mallDisabled: false,
      nameDisabled: false,
      roleDisabled: false,
      groupIds: [],
      mallIds: [],
      userType: 0,

      // 平台层级（第一层 Tab）
      platformList: [],
      activePlatformId: "",

      // App 层级（第二层）
      allAppList: [],
      currentAppList: [],
      activeAppIds: [],
      activeTabAppId: "",

      // 菜单权限树，按 appId 索引
      treeByApp: {},

      // 展示用的一级菜单列表
      displayMenuList: [],

      // 已选中权限点 id 数组（用数组便于 Vue 响应式追踪）
      checkedPermIds: [],

      // permissionCode → [{ permissionId, path }] 联动映射
      codeMap: {},

      searchKeyword: "",
      // 初始化加载权限数据的 loading 状态
      permissionLoading: false,

      currentRoleVersion: 0,
      versionList: [],
      selectedVersion: null,
      versionPageIndex: 1,
      versionPageSize: 20,
      versionTotal: 0,
      versionLoading: false,
      versionFinished: false,
    };
  },
  computed: {
    isHistoryPage() {
      return this.$route.name === "roleVersionHistory";
    },
    roleId() {
      return this.$route.query && this.$route.query.ID;
    },
    isCopy() {
      return !!(this.$route.query && this.$route.query.IsCopy);
    },
    selectedVersionItem() {
      return this.versionList.find((item) => item.version === this.selectedVersion) || null;
    },
    filteredDisplayMenuList() {
      if (!this.searchKeyword) return this.displayMenuList;
      const kw = this.searchKeyword.toLowerCase();
      // 对匹配名称的菜单节点递归打上 _showAll 标记：
      // 当某个菜单节点名称本身匹配关键词时，其下所有子菜单、权限点都应完整展示
      const markNode = (node) => {
        const selfMatch = node.menuName && node.menuName.toLowerCase().includes(kw);
        if (selfMatch) {
          // 名称匹配，整个子树完整展示
          return { ...node, _showAll: true };
        }
        // 名称不匹配，则继续向下过滤保留有匹配的子菜单
        const filteredChildren = (node.menuList || [])
          .map((child) => markNode(child))
          .filter((child) => child !== null);
        // 权限点这一层可能存在「分组节点（isGroup=1）」或带 menuList 的中间节点，
        // 它们自身的名称也要参与匹配，不能先 flat 成叶子再比较（否则会丢掉分组名）
        const hasDirectPermMatch = (node.relatedPermissionIdList || []).some((p) =>
          this.permNodeMatchesKeyword(p, kw)
        );
        if (filteredChildren.length || hasDirectPermMatch) {
          return { ...node, menuList: filteredChildren, _showAll: false };
        }
        return null;
      };
      const result = [];
      this.displayMenuList.forEach((m1) => {
        const m1Match = m1.menuName && m1.menuName.toLowerCase().includes(kw);
        if (m1Match) {
          // 一级菜单名称匹配，展示该一级下所有内容，并标记 showAll
          result.push({ ...m1, _showAll: true });
          return;
        }
        // 过滤匹配的二级菜单：名称匹配的二级菜单及其子树完整展示（_showAll），
        // 否则递归保留有匹配的子节点
        const filteredMenu2 = (m1.menuList || [])
          .map((m2) => markNode(m2))
          .filter((m2) => m2 !== null);
        // 一级菜单可能直接挂载权限点（无二级菜单），这些权限点也要参与匹配
        const m1DirectMatch = (m1.relatedPermissionIdList || []).some((p) =>
          this.permNodeMatchesKeyword(p, kw)
        );
        if (filteredMenu2.length || m1DirectMatch) {
          result.push({ ...m1, menuList: filteredMenu2 });
        }
      });
      return result;
    },
    // 当前平台下，有筛选结果的 app tab 列表
    filteredAppList() {
      if (!this.searchKeyword) return this.currentAppList;
      return this.currentAppList.filter((app) => this.appMatchesKeyword(app.appId));
    },
    // 有筛选结果的平台 tab 列表：平台下所有 app 都没有匹配内容时，该平台不展示
    filteredPlatformList() {
      if (!this.searchKeyword) return this.platformList;
      return this.platformList.filter((platform) => {
        const platformCode = Number(platform.code);
        const apps = this.allAppList.filter((a) => Number(a.sysId) === platformCode);
        return apps.some((app) => this.appMatchesKeyword(app.appId));
      });
    },
    allLeafPerms() {
      const result = [];
      this.filteredDisplayMenuList.forEach((m1) => {
        // getMenuAllPerms 已兼容 m1 直接挂载权限点及子菜单递归
        this.getMenuAllPerms(m1).forEach((p) => result.push(p));
      });
      return result;
    },
    isAllChecked() {
      const all = this.allLeafPerms;
      return all.length > 0 && all.every((p) => this.checkedPermIds.indexOf(p.permissionId) > -1);
    },
    isAllIndeterminate() {
      const all = this.allLeafPerms;
      const cnt = all.filter((p) => this.checkedPermIds.indexOf(p.permissionId) > -1).length;
      return cnt > 0 && cnt < all.length;
    },
    // 选中的一级菜单和二级菜单的 menuId 集合
    menuIds() {
      const ids = new Set();
      const collectMenuIds = (menu, parentSet) => {
        const perms = this.getMenuAllPerms(menu);
        const hasChecked = perms.some((p) => this.checkedPermIds.indexOf(p.permissionId) > -1);
        if (hasChecked) {
          ids.add(menu.menuId);
          if (parentSet) parentSet.add(menu.menuId);
        }
        (menu.menuList || []).forEach((sub) => collectMenuIds(sub, hasChecked ? ids : null));
      };
      Object.values(this.treeByApp).forEach((app) => {
        (app.menuList || []).forEach((m1) => {
          // collectMenuIds 递归判断：兼容 m1 直接挂载权限点、m1→m2、m1→m2→sub 各种层级
          collectMenuIds(m1, null);
        });
      });
      return [...ids];
    },
  },
  watch: {
    searchKeyword() {
      this.syncSearchSelection();
    },
  },

  created() {
    if (this.$store.getters.userType === 3) {
      this.$router.push({ name: "noauth" });
    }
    this.getGroupList();
    this.getMallList();
    this.initPermissionData();
  },
  methods: {
    openVersionHistory() {
      this.$router.push({
        name: "roleVersionHistory",
        query: { ID: this.id },
      });
    },

    backToEdit() {
      this.$router.push({
        name: "roleEdit2",
        query: { ID: this.roleId },
      });
    },

    async loadCurrentRoleVersion() {
      const res = await getRoleApi(this.roleId);
      if (res.m === 141) {
        this.$router.push({ name: "noauth" });
        return false;
      }
      if (res.m === 530) {
        this.$router.push({ name: "roleList" });
        return false;
      }
      if (res.m === 1) {
        this.currentRoleVersion = Number(res.d.version || 0);
        return true;
      }
      return false;
    },

    async loadVersionList(reset = false) {
      if (this.versionLoading || (!reset && this.versionFinished)) return;
      if (reset) {
        this.versionPageIndex = 1;
        this.versionList = [];
        this.selectedVersion = null;
        this.versionFinished = false;
      }
      this.versionLoading = true;
      try {
        const res = await getRoleVersionListApi(this.roleId, {
          pageIndex: this.versionPageIndex,
          pageSize: this.versionPageSize,
        });
        if (res.m === 141) {
          this.$router.push({ name: "noauth" });
          return;
        }
        if (res.m === 530) {
          this.$router.push({ name: "roleList" });
          return;
        }
        if (res.m !== 1) return;
        const page = res.d || {};
        const rows = page.data || [];
        this.versionTotal = Number(page.totalCount || 0);
        this.versionList = reset ? rows : this.versionList.concat(rows);
        this.versionFinished = rows.length === 0 || this.versionList.length >= this.versionTotal;
        if (!this.versionFinished) this.versionPageIndex += 1;
        if (reset && rows.length) await this.selectVersion(rows[0], true);
      } finally {
        this.versionLoading = false;
      }
    },

    async selectVersion(item, force = false) {
      if (!item || (!force && this.selectedVersion === item.version)) return;
      this.selectedVersion = item.version;
      this.permissionLoading = true;
      try {
        const res = await getRoleVersionDetailApi(this.roleId, item.version);
        if (res.m === 141) {
          this.$router.push({ name: "noauth" });
          return;
        }
        if (res.m === 530) {
          this.$router.push({ name: "roleList" });
          return;
        }
        if (res.m === 533) {
          await this.loadVersionList(true);
          return;
        }
        if (res.m === 1) this.applyVersionDetail(res.d || {});
      } finally {
        this.permissionLoading = false;
      }
    },

    applyVersionDetail(detail) {
      const role = detail.role || {};
      this.ensureBelongOption(role);
      this.formData = {
        role: role.roleType,
        groupId: role.groupId,
        mallId: role.mallId,
        name: role.name,
        desc: role.desc,
      };
      this.checkedPermIds = (detail.permissions || []).map((item) => item.id);
      this.focusFirstCheckedApp();
    },

    ensureBelongOption(role) {
      if (role.groupId != null && !this.groupIds.some((item) => String(item.id) === String(role.groupId))) {
        this.groupIds.push({ id: role.groupId, name: role.groupName || "已删除集团" });
      }
      if (role.mallId != null && !this.mallIds.some((item) => String(item.id) === String(role.mallId))) {
        this.mallIds.push({ id: role.mallId, name: role.mallName || "已删除商场" });
      }
    },

    focusFirstCheckedApp() {
      const appId = Object.keys(this.treeByApp).find((id) =>
        this.getAppAllPerms(id).some((perm) => this.checkedPermIds.indexOf(perm.permissionId) > -1)
      );
      if (!appId) {
        this.refreshDisplayMenuList();
        return;
      }
      const app = this.allAppList.find((item) => String(item.appId) === String(appId));
      const platform = app && this.platformList.find((item) => Number(item.code) === Number(app.sysId));
      if (platform) this.activePlatformId = String(platform.id);
      this.rebuildCurrentAppList();
      this.activeTabAppId = app ? app.appId : appId;
      this.refreshDisplayMenuList();
    },

    formatOperator(item) {
      if (!item) return "";
      return item.operatorRealName
        ? `${item.operatorName || ""}（${item.operatorRealName}）`
        : (item.operatorName || "");
    },

    onVersionScroll(event) {
      const target = event.target;
      if (target.scrollTop + target.clientHeight >= target.scrollHeight - 40) {
        this.loadVersionList();
      }
    },

    async restoreSelectedVersion() {
      const item = this.selectedVersionItem;
      if (!item || item.current) return;
      const loading = this.$loading({
        lock: true,
        text: "正在还原版本",
        spinner: "el-icon-loading",
        background: "rgba(255, 255, 255, 0.75)",
      });
      try {
        const res = await restoreRoleVersionApi(this.roleId, item.version, {
          expectedVersion: this.currentRoleVersion,
        });
        if (res.m === 1) {
          this.$message.success("还原成功");
          this.backToEdit();
          return;
        }
        if (res.m === 141) {
          this.$router.push({ name: "noauth" });
          return;
        }
        if (res.m === 530) {
          this.$router.push({ name: "roleList" });
          return;
        }
        if ([533, 534, 535].includes(res.m)) {
          await this.loadCurrentRoleVersion();
          await this.loadVersionList(true);
        }
      } finally {
        loading.close();
      }
    },

    checkUserAddRole(roleType) {
      this.userType = this.$store.getters.userType;
      if (roleType === 1) return this.userType === 1;
      if (roleType === 2) return [1, 6, 8].includes(this.userType);
      if (roleType === 3) return [1, 6, 8, 2, 4].includes(this.userType);
    },

    async initPermissionData() {
      this.permissionLoading = true;
      try {
        await Promise.all([
          this.loadPlatformList(),
          this.loadAppList(),
          this.loadMenuPermissionTree(),
        ]);
        this.filterPermissionNavigation();
        this.activePlatformId = this.platformList.length
          ? String(this.platformList[0].id)
          : "";
        this.refreshAppList();
        const id = this.roleId;
        const isCopy = this.isCopy;
        if (id) {
          this.roleDisabled = true;
          if (!isCopy || this.isHistoryPage) {
            this.id = id;
            this.nameDisabled = true;
          }
          if (this.isHistoryPage) {
            const roleExists = await this.loadCurrentRoleVersion();
            if (!roleExists) return;
            await this.loadVersionList(true);
          } else {
            await this.getRole(id);
          }
        } else if (this.isHistoryPage) {
          this.$router.replace({ name: "roleList" });
        }
      } finally {
        this.permissionLoading = false;
      }
    },

    // 权限树决定 App 是否展示；没有可展示 App 的平台也隐藏。
    filterPermissionNavigation() {
      this.allAppList = this.allAppList.filter((app) =>
        Object.prototype.hasOwnProperty.call(this.treeByApp, String(app.appId))
      );
      this.platformList = this.platformList.filter((platform) =>
        this.allAppList.some((app) => Number(app.sysId) === Number(platform.code))
      );
    },

    async loadPlatformList() {
      try {
        const res = await getPlatformLevelListApi();
        this.platformList = res.d.data || [];
      } catch (e) {
        this.platformList = [];
      }
    },

    async loadAppList() {
      try {
        const res = await getAppLevelListApi();
        this.allAppList = res.d || [];
      } catch (e) {
        this.allAppList = [];
      }
    },

    async loadMenuPermissionTree() {
      try {
        const res = await getMenuPermissionTreeApi();
        const list = res.d?.data || [];
        const map = {};
        list.forEach((item) => {
          map[item.appId.slice(4)] = item;
        });
        this.treeByApp = map;
        this.buildCodeMap(list);
      } catch (e) {
        this.treeByApp = {};
      }
    },

    buildCodeMap(appList) {
      const map = {};
      appList.forEach((app) => {
        (app.menuList || []).forEach((m1) => {
          (m1.menuList || []).forEach((m2) => {
            this.flatPermissions(m2.relatedPermissionIdList).forEach((p) => {
              const code = p.permissionCode;
              if (!code) return;
              if (!map[code]) map[code] = [];
              const path = `${app.appName} > ${m1.menuName} > ${m2.menuName} > ${p.permissionName}`;
              map[code].push({ permissionId: p.permissionId, path });
            });
          });
        });
      });
      this.codeMap = map;
    },

    flatPermissions(permList) {
      if (!permList) return [];
      const result = [];
      permList.forEach((p) => {
        if (p.menuList && p.menuList.length) {
          // 有 menuList 的节点，递归展平 menuList
          result.push(...this.flatPermissions(p.menuList));
        } else if (p.isGroup === 1) {
          result.push(...this.flatPermissions(p.relatedPermissionIdList));
        } else {
          result.push(p);
        }
      });
      return result;
    },

    // 获取一个菜单节点下的所有叶子权限点（兼容 relatedPermissionIdList 和 menuList 递归）
    getMenuAllPerms(menu) {
      const perms = this.flatPermissions(menu.relatedPermissionIdList || []);
      (menu.menuList || []).forEach((sub) => {
        perms.push(...this.getMenuAllPerms(sub));
      });
      return perms;
    },

    // 判断权限点节点（可能是分组节点 / 带 menuList 的中间节点）自身或其后代是否匹配关键词
    permNodeMatchesKeyword(node, kw) {
      if (!node) return false;
      if (node.permissionName && node.permissionName.toLowerCase().includes(kw)) return true;
      if (node.menuName && node.menuName.toLowerCase().includes(kw)) return true;
      if ((node.menuList || []).some((c) => this.permNodeMatchesKeyword(c, kw))) return true;
      return (node.relatedPermissionIdList || []).some((c) => this.permNodeMatchesKeyword(c, kw));
    },

    // 判断某个 app 下是否有匹配当前搜索关键词的菜单/权限
    appMatchesKeyword(appId) {
      const appData = this.treeByApp[appId];
      if (!appData) return false;
      const kw = this.searchKeyword.toLowerCase();
      const nodeMatches = (node) => {
        if (node.menuName && node.menuName.toLowerCase().includes(kw)) return true;
        if ((node.relatedPermissionIdList || []).some((p) => this.permNodeMatchesKeyword(p, kw))) return true;
        return (node.menuList || []).some((sub) => nodeMatches(sub));
      };
      return (appData.menuList || []).some((m1) => nodeMatches(m1));
    },

    onPlatformTabClick() {
      this.activeTabAppId = "";
      // 复用搜索同步逻辑：有关键词时自动定位到第一个有匹配结果的 app
      this.syncSearchSelection();
    },

    refreshAppList() {
      this.rebuildCurrentAppList();
      this.activeTabAppId = this.currentAppList.length
        ? this.currentAppList[0].appId
        : "";

      this.refreshDisplayMenuList();
    },

    // 仅根据当前平台重建 app 列表，不改动 activeTabAppId
    rebuildCurrentAppList() {
      const platform = this.platformList.find((p) => String(p.id) === this.activePlatformId);
      const platformCode = platform ? Number(platform.code) : null;
      this.currentAppList = platformCode !== null
        ? this.allAppList.filter((a) => Number(a.sysId) === platformCode)
        : [];
    },

    // 保证 activeTabAppId 落在当前 app 列表内
    ensureActiveApp() {
      const valid = this.currentAppList.some((a) => a.appId === this.activeTabAppId);
      if (!valid) {
        this.activeTabAppId = this.currentAppList.length
          ? this.currentAppList[0].appId
          : "";
      }
    },

    // 搜索关键词变化时同步平台/app 的激活项
    // 注意：这里不能把 currentAppList / displayMenuList 直接清空，
    // 否则关键词从「无结果」改回「有结果」时数据源已丢失，无法恢复
    syncSearchSelection() {
      // 始终先基于 activePlatformId 重建 app 列表，保证数据源完整
      this.rebuildCurrentAppList();

      if (!this.searchKeyword) {
        this.ensureActiveApp();
        this.refreshDisplayMenuList();
        return;
      }

      // 当前平台在过滤后无匹配内容时，切换到第一个有匹配的平台
      const matchedPlatforms = this.filteredPlatformList;
      if (
        matchedPlatforms.length &&
        !matchedPlatforms.some((p) => String(p.id) === this.activePlatformId)
      ) {
        this.activePlatformId = String(matchedPlatforms[0].id);
        this.rebuildCurrentAppList();
      }

      // 当前 app 在过滤后无匹配内容时，切换到第一个有匹配的 app
      const matchedApps = this.filteredAppList;
      if (
        matchedApps.length &&
        !matchedApps.some((a) => a.appId === this.activeTabAppId)
      ) {
        this.activeTabAppId = matchedApps[0].appId;
      } else {
        this.ensureActiveApp();
      }

      this.refreshDisplayMenuList();
    },

    refreshDisplayMenuList() {
      const appData = this.treeByApp[this.activeTabAppId];
      this.displayMenuList = appData ? (appData.menuList || []) : [];
    },

    onAppTabClick(appId) {
      this.activeTabAppId = appId;
      this.refreshDisplayMenuList();
    },

    // 当前 app 所有叶子权限点
    getAppAllPerms(appId) {
      const appData = this.treeByApp[appId];
      if (!appData) return [];
      const result = [];
      (appData.menuList || []).forEach((m1) => {
        // getMenuAllPerms 已兼容 m1 直接挂载权限点及子菜单递归
        result.push(...this.getMenuAllPerms(m1));
      });
      return result;
    },

    isAppAllChecked(appId) {
      const perms = this.getAppAllPerms(appId);
      return perms.length > 0 && perms.every((p) => this.checkedPermIds.indexOf(p.permissionId) > -1);
    },

    isAppIndeterminate(appId) {
      const perms = this.getAppAllPerms(appId);
      const cnt = perms.filter((p) => this.checkedPermIds.indexOf(p.permissionId) > -1).length;
      return cnt > 0 && cnt < perms.length;
    },

    onAppAllChange(appId, checked) {
      const ids = [...this.checkedPermIds];
      this.getAppAllPerms(appId).forEach((p) => {
        const idx = ids.indexOf(p.permissionId);
        if (checked && idx === -1) ids.push(p.permissionId);
        if (!checked && idx > -1) ids.splice(idx, 1);
      });
      this.checkedPermIds = ids;
    },

    isPermVisible(perm) {
      if (!this.searchKeyword) return true;
      const kw = this.searchKeyword.toLowerCase();
      return perm.permissionName.toLowerCase().includes(kw);
    },

    onSelectAll(checked) {
      const ids = [...this.checkedPermIds];
      this.allLeafPerms.forEach((p) => {
        const idx = ids.indexOf(p.permissionId);
        if (checked && idx === -1) ids.push(p.permissionId);
        if (!checked && idx > -1) ids.splice(idx, 1);
      });
      this.checkedPermIds = ids;
    },

    isMenu1NoPerms(menu1) {
      // 兼容：一级菜单可能直接挂载权限点，也可能通过二级菜单挂载
      return this.getMenuAllPerms(menu1).length === 0;
    },
    isMenu1AllChecked(menu1) {
      const perms = this.getMenuAllPerms(menu1);
      return perms.length > 0 && perms.every((p) => this.checkedPermIds.indexOf(p.permissionId) > -1);
    },
    isMenu1Indeterminate(menu1) {
      const perms = this.getMenuAllPerms(menu1);
      const cnt = perms.filter((p) => this.checkedPermIds.indexOf(p.permissionId) > -1).length;
      return cnt > 0 && cnt < perms.length;
    },
    onMenu1Change(menu1, checked) {
      const ids = [...this.checkedPermIds];
      this.getMenuAllPerms(menu1).forEach((p) => {
        const idx = ids.indexOf(p.permissionId);
        if (checked && idx === -1) ids.push(p.permissionId);
        if (!checked && idx > -1) ids.splice(idx, 1);
      });
      this.checkedPermIds = ids;
    },

    isMenu2NoPerms(menu2) {
      // 子菜单可能也没有权限点，与一级菜单统一按实际叶子权限判断。
      return this.getMenuAllPerms(menu2).length === 0;
      // const noRelated = !menu2.relatedPermissionIdList || menu2.relatedPermissionIdList.length === 0;
      // const noMenuList = !menu2.menuList || menu2.menuList.length === 0;
      // return noRelated && noMenuList;
    },
    isMenu2AllChecked(menu2) {
      const perms = this.getMenuAllPerms(menu2);
      return perms.length > 0 && perms.every((p) => this.checkedPermIds.indexOf(p.permissionId) > -1);
    },
    isMenu2Indeterminate(menu2) {
      const perms = this.getMenuAllPerms(menu2);
      const cnt = perms.filter((p) => this.checkedPermIds.indexOf(p.permissionId) > -1).length;
      return cnt > 0 && cnt < perms.length;
    },
    onMenu2Change(menu2, checked) {
      const ids = [...this.checkedPermIds];
      this.getMenuAllPerms(menu2).forEach((p) => {
        const idx = ids.indexOf(p.permissionId);
        if (checked && idx === -1) ids.push(p.permissionId);
        if (!checked && idx > -1) ids.splice(idx, 1);
      });
      this.checkedPermIds = ids;
    },

    onPermChange(perm, checked) {
      const ids = [...this.checkedPermIds];
      const linked = this.codeMap[perm.permissionCode] || [{ permissionId: perm.permissionId }];
      linked.forEach(({ permissionId }) => {
        const idx = ids.indexOf(permissionId);
        if (checked && idx === -1) ids.push(permissionId);
        if (!checked && idx > -1) ids.splice(idx, 1);
      });
      this.checkedPermIds = ids;
    },

    isGroupAllChecked(group) {
      const children = this.flatPermissions(group.relatedPermissionIdList);
      return children.length > 0 && children.every((p) => this.checkedPermIds.indexOf(p.permissionId) > -1);
    },
    isGroupIndeterminate(group) {
      const children = this.flatPermissions(group.relatedPermissionIdList);
      const cnt = children.filter((p) => this.checkedPermIds.indexOf(p.permissionId) > -1).length;
      return cnt > 0 && cnt < children.length;
    },
    onGroupChange(group, checked) {
      const ids = [...this.checkedPermIds];
      this.flatPermissions(group.relatedPermissionIdList).forEach((p) => {
        const idx = ids.indexOf(p.permissionId);
        if (checked && idx === -1) ids.push(p.permissionId);
        if (!checked && idx > -1) ids.splice(idx, 1);
      });
      this.checkedPermIds = ids;
    },

    getLinkedPaths(perm) {
      return (this.codeMap[perm.permissionCode] || []).map((l) => l.path);
    },

    save() {
      this.$refs.Form.validate(async (val) => {
        if (!val) return;
        try {
          if (!this.id) {
            const res = await this.insertRole();
            if (res?.data) await this.savePermission(res.data);
          } else {
            const ok = await this.updateRole(this.id);
            if (ok) await this.savePermission(this.id);
          }
        } catch (e) {
          return;
        }
      });
    },

    async getRole(id) {
      const res = await getRoleApi(id);
      if (res.m === 141) { this.$router.push({ name: "noauth" }); return; }
      if (res.m === 1) {
        this.currentRoleVersion = Number(res.d.version || 0);
        this.formData = {
          role: res.d.roleType,
          groupId: res.d.groupId,
          mallId: res.d.mallId,
          name: res.d.name,
          desc: res.d.desc,
        };
        await this.loadRolePermission(id);
      }
    },

    // 编辑回显：从新接口取角色已关联的 app/菜单/权限点
    async loadRolePermission(roleId) {
      try {
        const res = await getPermissionsByRoleIdApi(roleId);
        const data = (res && res.d && res.d.data) || {};
        this.checkedPermIds = data.relatedPermissionIdList || [];
        const appIds = data.appIds || [];
        // 优先展示仍在导航中的已关联 App，并同步它所属的平台。
        const app = appIds.map((appId) =>
          this.allAppList.find((item) => String(item.appId) === String(appId))
        ).find((item) => item && this.platformList.some((platform) =>
          Number(platform.code) === Number(item.sysId)
        ));
        if (app) {
          const platform = this.platformList.find((item) => Number(item.code) === Number(app.sysId));
          this.activePlatformId = String(platform.id);
          this.rebuildCurrentAppList();
          this.activeTabAppId = app.appId;
        }
        this.ensureActiveApp();
        this.refreshDisplayMenuList();
      } catch (e) {
        this.checkedPermIds = [];
      }
    },

    async insertRole() {
      const res = await insertRoleApi({
        roleType: this.formData.role,
        groupId: this.formData.groupId,
        mallId: this.formData.mallId,
        name: this.formData.name,
        desc: this.formData.desc,
        permissionIds: this.checkedPermIds,
        siteIds: this.getCheckedSiteIds(),
      });
      if (res.d) {
        const newId = (typeof res.d === "object" && res.d.id != null) ? res.d.id : res.d;
        return newId;
      }
      return null;
    },

    async updateRole(id) {
      const res = await updateRoleApi(id, {
        roleType: this.formData.role,
        groupId: this.formData.groupId,
        // mallId: this.formData.mallId,
        name: this.formData.name,
        desc: this.formData.desc,
        permissionIds: this.checkedPermIds,
        siteIds: this.getCheckedSiteIds()
      });
      return !!res.d;
    },

    getCheckedSiteIds() {
      const siteIdSet = new Set();
      Object.keys(this.treeByApp).forEach((appId) => {
        // 与权限勾选使用同一递归入口，包含一级菜单直接挂载的权限组。
        this.getAppAllPerms(appId).forEach((p) => {
          if (this.checkedPermIds.indexOf(p.permissionId) > -1 && p.siteId) {
            siteIdSet.add(p.siteId);
          }
        });
      });
      return [...siteIdSet];
    },

    async savePermission(roleId) {
      // 计算有权限被勾选的 appId 列表
      const checkedAppIds = Object.keys(this.treeByApp).filter((appId) => {
        return this.getAppAllPerms(appId).some((p) => this.checkedPermIds.indexOf(p.permissionId) > -1);
      });
      const payload = {
        roleId,
        appIds: checkedAppIds,
        menuIds: this.menuIds || [],
        relatedPermissionIdList: this.checkedPermIds || [],
      };
      const res = await savePermissionApi(payload);
      if (res.d) {
        this.$message({
          message: "保存成功",
          type: "success",
          duration: 2000,
          onClose: () => this.$router.push({ name: "roleList" }),
        });
      }
    },

    async getGroupList() {
      try {
        const res = await getGroupListApi();
        if (res.d) this.groupIds = res.d;
      } catch (e) { this.groupIds = []; }
    },

    async getMallList() {
      try {
        const res = await getMallListApi();
        if (res.d) this.mallIds = res.d;
      } catch (e) { this.mallIds = []; }
    },
  },
};
</script>

<style lang="scss" scoped>
.role-edit-page:not(.version-page) {
  padding-bottom: calc(90px + env(safe-area-inset-bottom, 0px));
}

.mg-main {
  .border-bot { border-bottom: 1px solid #ccc; }
  .inner-box {
    padding: 20px;
    font-size: 14px;
  }
}

.version-page {
  padding: 0;
  background: #f3f5f8;
}

.version-main {
  margin: 0;
  min-height: calc(100vh - 84px);
  border-radius: 0;
  background: #fff;
}

.version-page-head {
  position: relative;
  display: flex;
  align-items: center;
  justify-content: space-between;
  height: 64px;
  padding: 0 24px;
  border-bottom: 1px solid #e4e7ed;

  h1 {
    position: absolute;
    left: 50%;
    margin: 0;
    transform: translateX(-50%);
    font-size: 18px;
    color: #303133;
  }

  .back-edit {
    color: #409eff;
    cursor: pointer;
  }
}

.version-layout {
  display: flex;
  height: calc(100vh - 148px);
  min-height: 600px;
  background: #f3f5f8;
}

.version-role-content {
  flex: 1;
  min-width: 0;
  padding: 24px;
  overflow: auto;

  > .inner-box {
    margin-bottom: 20px;
    border: 1px solid #e4e7ed;
    border-radius: 8px;
    background: #fff;
  }

  .version-role-name {
    margin: 0 0 22px;
    padding: 0 4px 20px;
    border-bottom: 1px solid #ebeef5;
    font-size: 22px;
    color: #303133;
  }
}

.version-sidebar {
  width: 310px;
  flex: 0 0 310px;
  overflow-y: auto;
  border-left: 1px solid #e4e7ed;
  background: #fff;
}

.version-sidebar-title {
  position: sticky;
  top: 0;
  z-index: 2;
  padding: 18px 22px;
  border-bottom: 1px solid #e4e7ed;
  background: #fff;
  font-size: 16px;
  font-weight: 600;
}

.version-item {
  display: flex;
  flex-direction: column;
  gap: 7px;
  padding: 20px 22px;
  border-left: 3px solid transparent;
  border-bottom: 1px solid #ebeef5;
  color: #606266;
  cursor: pointer;

  strong {
    color: #303133;
  }

  small {
    color: #909399;
  }

  &:hover,
  &.active {
    background: #ecf5ff;
  }

  &.active {
    border-left-color: #409eff;

    strong {
      color: #409eff;
    }
  }
}

.version-list-tip {
  padding: 18px;
  text-align: center;
  color: #909399;
}

.permission-area {
  position: relative;
  padding-top: 20px;
}

.permission-search {
  position: absolute;
  top: 20px;
  right: 20px;
  z-index: 1;
}

::v-deep .el-tabs__nav-wrap::after {
  height: 1px;
}

.app-level-bar {
  display: flex;
  flex-wrap: wrap;
  gap: 8px;
  margin-bottom: 16px;

  .app-tab-item {
    display: inline-flex;
    align-items: center;
    gap: 6px;
    padding: 5px 12px;
    border: 1px solid #dcdfe6;
    border-radius: 4px;
    cursor: pointer;
    background: #fff;
    transition: all 0.2s;
    user-select: none;

    &:hover {
      border-color: #409eff;
      color: #409eff;
    }

    &.is-active {
      border-color: #409eff;
      background: #ecf5ff;
      color: #409eff;
    }

    .app-tab-label {
      font-size: 13px;
    }
  }
}

.permission-table-wrap {
  overflow-x: auto;
}

.permission-table {
  width: 100%;
  border-collapse: collapse;
  font-size: 13px;

  th, td {
    border: 1px solid #e4e7ed;
    padding: 10px 12px;
    vertical-align: top;
  }

  thead th {
    background: #f5f7fa;
    font-weight: 600;
    color: #606266;
  }

  .col-menu1 { width: 180px; }
  .col-menu2 { width: 160px; }
  .col-perm  { min-width: 400px; padding-left: 8px; }

  .menu1-cell {
    background: #fafafa;
    vertical-align: middle;
  }

  .menu2-cell { vertical-align: middle; }
}

.perm-cell {
  // 整体内容区缩进，让权限点视觉上与 col-menu2 形成层级
  // 穿透到 PermGroupNode 子组件内的样式
  ::v-deep .perm-group {
    display: block;
    margin-bottom: 8px;
    margin-left: 10px;
  }
  ::v-deep .perm-group-title {
    margin-bottom: 14px;
    font-weight: 500;
  }
  ::v-deep .perm-group-children {
    padding-left: 16px;
    margin-left: 6px;
    border-left: 1px solid #dcdfe6;
    display: flex;
    flex-wrap: wrap;
    align-items: center;
  }
  ::v-deep .perm-sub-menu-children {
    padding-left: 16px;
    margin-left: 6px;
    border-left: 1px solid #dcdfe6;
  }
  ::v-deep .perm-item {
    display: inline-flex;
    align-items: center;
  }
  .perm-sub-menu-group {
    display: block;
    margin-bottom: 10px;
    padding-left: 10px;
    .perm-sub-menu-title {
      margin-bottom: 4px;
      font-weight: 500;
      color: #303133;
    }
    ::v-deep .perm-sub-menu-perms {
      padding-left: 16px;
      margin-left: 6px;
      border-left: 1px solid #dcdfe6;
      display: flex;
      flex-wrap: wrap;
      align-items: center;

      .perm-item {
        width: auto;
        margin: 10px;
      }
    }
  }
}

.linked-tag {
  margin-left: 4px;
  cursor: pointer;
}

.empty-tip {
  text-align: center;
  color: #999;
  padding: 40px 0;
}

.form-footer {
  position: fixed;
  right: 0;
  bottom: 0;
  left: var(--role-footer-left, 240px);
  z-index: 100;
  padding: 20px 20px calc(20px + env(safe-area-inset-bottom, 0px));
  text-align: center;
  border-top: 1px solid #eee;
  background: #fff;
  box-shadow: 0 -2px 8px rgba(0, 0, 0, 0.04);
  transition: left 0.28s;
}
</style>

<style lang="scss">
.noOneMenu .role-edit-page {
  --role-footer-left: 200px;
}

.hideSidebar .role-edit-page {
  --role-footer-left: 90px;
}

.noOneMenu.hideSidebar .role-edit-page,
.mobile .role-edit-page {
  --role-footer-left: 0px;
}

.withoutAnimation .role-edit-page .form-footer {
  transition: none;
}

.version-entry {
  display: flex;
  width: 136px;
  align-items: center;
  justify-content: center;
  font-size: 16px;
  line-height: 57px;
  font-weight: 400;
  color: #3662e3;
  cursor: pointer;

  .version-entry-icon {
    width: 14px;
    height: 14px;
    padding-top: 2px;
    margin-right: 6px;
    object-fit: contain;
  }
}
</style>
