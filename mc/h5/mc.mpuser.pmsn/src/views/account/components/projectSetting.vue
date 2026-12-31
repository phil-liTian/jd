<template>
  <section>
    <!-- <el-select
      ref="selectref"
      class="select-ref"
      v-model="orgName"
      size="small"
      style="width: 500px"
      multiple
      @focus="showDialog"
      @remove-tag="removeTags"
      v-if="!readonly"
    >
      <el-option
        v-for="(item, index) in orgName"
        :key="index"
        :label="item"
        :value="item"
      >
      </el-option>
    </el-select>-->
    <el-input
      v-if="!readonly"
      ref="selectref"
      v-model="organizeNames"
      clearable
      @focus="showDialog"
      @clear="removeAll"
    />
    <el-button v-else type="text" @click="showDialog">
      <el-tooltip class="item" effect="dark" :content="orgName" placement="top">
        <span>{{ filterNames(orgName) }}</span>
      </el-tooltip>
    </el-button>
    <el-dialog
      title="项目配置"
      :visible.sync="visible"
      width="1000px"
      top="50px"
      class="proj-set"
      :before-close="closeDialog"
      :close-on-click-modal="false"
    >
      <div v-loading="loading" class="d-inner">
        <div class="left-tab">
          <div
            class="tab-item"
            :class="{ active: active == 1 }"
            @click="selectActive(1)"
          >
            <el-badge :value="groupNumber" :max="99" :hidden="groupNumber <= 0">
              <div class="p">集</div>
              <div class="p">团</div>
            </el-badge>
          </div>
          <div
            v-if="userType != 8"
            class="tab-item"
            :class="{ active: active == 2 }"
            @click="selectActive(2)"
          >
            <el-badge
              :value="projectNumber"
              :max="99"
              :hidden="projectNumber <= 0"
            >
              <div class="p">项</div>
              <div class="p">目</div>
            </el-badge>
          </div>
        </div>
        <div class="right-body">
          <section v-show="active == 1">
            <div class="flex-box">
              <div class="flex-item" style="width: 216px">
                <div class="h">集团选择</div>
                <div class="g-box">
                  <el-input
                    v-model="searchData"
                    placeholder="请输入集团名称"
                    prefix-icon="el-icon-search"
                    size="large"
                    style="width: 100%"
                    class="inner-input"
                  />
                  <div class="g-list">
                    <div
                      v-for="(item, index) in groupList"
                      :key="index"
                      class="g-i"
                      :class="{
                        active: groupActive == index,
                        hidden: item.hidden,
                      }"
                      @click="showGroupTree(item.code, index)"
                    >
                      <!-- <el-checkbox
                        v-if="!readonly"
                        @click.native.stop
                        :indeterminate="item.indeterminate"
                        v-model="item.checked"
                        @change="setCheckedGroup($event, index, item.code)"
                      ></el-checkbox>-->
                      <div class="s">
                        {{ item.name }}
                        <i
                          v-if="
                            !readonly && (item.indeterminate || item.checked)
                          "
                          class="el-icon-check inner-i"
                        />
                      </div>
                    </div>
                  </div>
                </div>
              </div>
              <div class="flex-item r">
                <div class="h">{{ groupActiveName }}组织选择</div>
                <div class="g-box">
                  <div class="g-list r-list">
                    <el-tree
                      ref="groupTree"
                      class="group-tree"
                      :data="groupTree"
                      :props="groupPops"
                      node-key="id"
                      :show-checkbox="!readonly"
                      default-expand-all
                      :filter-node-method="filterGroupNode"
                      :check-strictly="true"
                      @check="handleGroupCheck"
                    />
                  </div>
                </div>
              </div>
            </div>
          </section>
          <section v-show="active == 2">
            <div class="flex-box">
              <div class="flex-item r">
                <div class="h">商场选择</div>
                <el-input
                  v-model="searchProjectData"
                  placeholder="请输入项目名称"
                  prefix-icon="el-icon-search"
                  size="large"
                  style="width: 622px"
                  class="inner-input"
                />
                <div class="g-box">
                  <div class="mall-i r-list" style="height: 490px">
                    <el-tree
                      ref="projectTree"
                      class="projectTree"
                      :data="projectTree"
                      :props="projectPops"
                      node-key="projectNodeKey"
                      :show-checkbox="!readonly"
                      :default-expanded-keys="projectTreeValue"
                      :filter-node-method="filterProjectNode"
                      :check-strictly="true"
                      @check="handleProjectCheck"
                      @check-change="handleCheckChangeProject"
                    >
                      <span slot-scope="{ node }" class="custom-tree-node">
                        <span :title="node.label">{{ node.label }}</span>
                      </span>
                    </el-tree>
                  </div>
                </div>
              </div>
            </div>
          </section>
        </div>
      </div>
      <span slot="footer" class="dialog-footer">
        <el-button size="small" @click="closeDialog">取 消</el-button>
        <el-button
          type="primary"
          size="small"
          :disabled="loading"
          @click="submitHandle"
          >确 定</el-button
        >
      </span>
    </el-dialog>
  </section>
</template>

<script>
import {
  getInnerGroupList,
  getInnerGroupProjectList,
  getSingleProjectList,
  getOrgListByIds,
  getProjectByIds,
} from "@/api/organization/organization";

function renderTree(arr, checkedlist) {
  if (!arr || !arr.length) return [];
  const idSet = new Set(arr.map((m) => String(m.id)));
  // 根节点 = 无 parentId, 或 parentId 指向的节点不在本次数据中(孤岛节点, 如"待分配项目"分组)
  // 原实现只认单个 orgType==1 的根, 找不到就整树返回[], 且孤岛子树被整体丢弃 → 选中状态收集不到 → 静默丢失
  let roots = arr.filter((f) => !f.parentId || !idSet.has(String(f.parentId)));
  if (!roots.length) {
    console.warn("[ProjectSetting] 集团树无可用根节点, 原始数据:", arr);
    return [];
  }
  // 集团根节点(orgType==1)排在最前, 保持原有展示顺序
  roots = [
    ...roots.filter((f) => Number(f.orgType) === 1),
    ...roots.filter((f) => Number(f.orgType) !== 1),
  ];
  const list = roots.map((p) => {
    return {
      ...p,
      ...{ children: null, checked: !!checkedlist.some((id) => String(id) === String(p.id)) },
    };
  });
  const roundFunc = (arr1) => {
    arr1.forEach((f1) => {
      const _f = arr
        .filter((f2) => f2.parentId == f1.id)
        .map((m) => {
          const obj = { ...m };
          obj.children = null;
          obj.checked = !!checkedlist.some((id) => String(id) === String(obj.id));
          return obj;
        });
      if (_f.length) {
        _f.push({
          id: "hide",
          name: "",
          children: null,
          code: null,
          checked: false,
        });
      }
      f1.children = _f.length ? _f : null;
      if (f1.children && f1.children.length) {
        roundFunc(f1.children);
      }
    });
  };
  roundFunc(list);
  // list[0].children.push({
  //   id: 'hide',
  //   name: '',
  //   children: null,
  //   code: null,
  //   checked: false
  // })
  return list;
}
function getGroupIds(groupList) {
  const checkedList = groupList.filter((f) => f.checked || f.indeterminate);
  if (!checkedList.length) {
    return {
      ids: [],
      codes: [],
    };
  }
  const ids = [];
  const codes = [];
  const roundFunc = (arr) => {
    if (!arr || !arr.length) return;
    arr.forEach((f) => {
      if (!f) return;
      if (f.checked && isSelectableGroupNode(f)) {
        ids.push(f.id);
        if (f.orgType == 3 && f.code != null) codes.push(f.code);
      }
      roundFunc(f.children);
    });
  };
  // 每个集团的 node 是数组(renderTree 可能返回多个根节点: 集团根 + 孤岛节点),
  // 必须整体展开; 原实现只取 node[0], 会丢弃其余根节点及其全部子孙的选中状态
  checkedList.forEach((g) => roundFunc(g.node));
  return {
    ids: ids,
    codes: codes,
  };
}
function getNamesByIds(ids, groupList) {
  const checkedList = groupList.filter((f) => f.checked || f.indeterminate);
  const names = [];
  checkedList.forEach((f) => {
    const list = [];
    const roundFunc = (arr, group) => {
      if (!arr || !arr.length) return;
      arr.forEach((f) => {
        if (ids.includes(f.id)) {
          list.push({
            id: f.id,
            name: f.name,
            groupName: group.groupName,
            groupId: group.groupId,
          });
        } else {
          roundFunc(f.children, group);
        }
      });
    };
    roundFunc(f.node, { groupName: f.name, groupId: f.id });
    names.push({
      id: f.id,
      name: f.name,
      children: list,
    });
  });
  return names.map((m) => {
    return {
      name: m.children.map((m1) => m1.name).join(";"),
      id: `group-${m.id}`,
    };
  });
}
function findFirstNodes(groups) {
  if (!groups || !groups.length) return [];
  const groupids = groups.map((m) => m.id); // 集团所有选中项id
  const groupsRootNode = groups.filter((f) => !groupids.includes(f.parentId)); // 根节点
  const groupNode = [...new Set(groupsRootNode.map((m) => m.groupId))]; // 根节点id
  const list = [];
  groupNode.forEach((f) => {
    const arr = groupsRootNode.filter((_f) => {
      // _f.groupId == f && ( !_f.parentId && _f.type != 1 ? false : true )
      if (_f.groupId != f) return false;
      const hasType1 = groupsRootNode.find(
        (fd) => fd.groupId == f && fd.type == 1,
      );
      if (!_f.parentId && hasType1 && _f.type != 1) {
        return false;
      }
      return true;
    });
    const rootIds = arr.map((m) => m.id);
    const obj = {
      id: `group-${f}`,
      name: arr.map((m) => m.name).join(";"),
      groupId: f,
      children: groups.filter((g) => g.groupId == f),
    };
    list.push(obj);
  });
  return list;
}
// 递归收集树中所有节点id(含顶层节点自身)
// 注意: 原实现只取第二层children的id, 既不递归也不含顶层,
// 导致单项目树超过两层时, 深层项目回显被过滤掉 → 树上勾不中 → 提交即丢失
function getChildIds(arr) {
  if (!arr || !arr.length) return [];
  const list = [];
  const roundFunc = (nodes) => {
    if (!nodes || !nodes.length) return;
    nodes.forEach((f) => {
      if (f && f.id != null && f.id !== "hide") list.push(f.id);
      roundFunc(f.children);
    });
  };
  roundFunc(arr);
  return list;
}
// Element UI 会对所有节点的 node-key 调用 toString，包括无业务ID的城市分组。
// 渲染键与业务ID分离：有效ID保持原值，空ID分组使用不冲突的临时键。
function normalizeProjectTree(tree) {
  const reservedKeys = new Set(getChildIds(tree).map(String));
  const usedKeys = new Set();
  const walk = (nodes, path) => (nodes || []).filter(Boolean).map((node, index) => {
    const nodePath = `${path}-${index}`;
    let key = node.id;
    if (key == null || key === "" || usedKeys.has(String(key))) {
      key = `__project_group${nodePath}`;
      while (reservedKeys.has(key)) key += "_";
      reservedKeys.add(key);
    }
    usedKeys.add(String(key));
    return {
      ...node,
      projectNodeKey: key,
      ...(Array.isArray(node.children) ? { children: walk(node.children, nodePath) } : {}),
    };
  });
  return walk(tree, "root");
}
// 判断单项目树节点是否为"项目"节点
// 原实现用 groupId != null 区分, 会误杀不挂任何集团的独立/测试项目(groupId 为 null):
// 这类项目在树上能看见、能勾选, 但提交时被过滤掉 → 静默丢失
function uniqueIds(ids) {
  return [...new Set((ids || []).filter((id) => id != null && id !== "").map(String))];
}
function isSelectableGroupNode(node) {
  if (!node || node.id == null || node.id === "" || node.id === "hide") return false;
  return true;
}
// 有子级节点按实际子级数量推导全选/半选，叶级组织和项目均可选择。
function syncTreeSelection(nodes, keys, selectable, keyName) {
  const selected = new Set((keys || []).map(String));
  const checkedKeys = [];
  const walk = (list) => (list || []).reduce((total, node) => {
    const children = walk(node.children);
    const own = selectable(node) && !children.count ? 1 : 0;
    const count = own + children.count;
    const checkedCount = (own && selected.has(String(node[keyName])) ? 1 : 0) + children.checkedCount;
    node.checked = count > 0 && count === checkedCount;
    node.indeterminate = checkedCount > 0 && checkedCount < count;
    if (node.checked) checkedKeys.push(node[keyName]);
    total.count += count;
    total.checkedCount += checkedCount;
    return total;
  }, { count: 0, checkedCount: 0 });
  const result = walk(nodes);
  return { ...result, checkedKeys };
}
function applyTreeSelection(tree, nodes, keyName) {
  if (!tree) return;
  const walk = (list) => (list || []).forEach((data) => {
    const node = tree.getNode(data[keyName]);
    if (node) {
      node.checked = data.checked;
      node.indeterminate = data.indeterminate;
    }
    walk(data.children);
  });
  walk(nodes);
}
function isIndependentGroup(node, nodes) {
  return String(node.type || node.orgType) === "1" &&
    nodes.some((item) => String(item.id) === String(node.id)) &&
    !nodes.some((child) => child.parentId != null && String(child.parentId) === String(node.id));
}
function isSelectableProjectTreeNode(node) {
  return !!node && node.projectNodeKey != null && node.id !== "hide";
}
function isProjectNode(n) {
  if (!n || n.id == null || n.id === "hide") return false;
  if (n.id === "") return false;
  if (n.orgType != null || n.type != null) return String(n.orgType || n.type) === "3";
  if (n.children && n.children.length) return false;
  return !(n.children && n.children.length); // 叶子节点即项目
}
export default {
  name: "ProjectSetting",
  props: {
    orgIdList: {
      // 集团下所有id(所有节点)
      type: Array,
      default: () => [],
    },
    groupIdList: {
      type: Array,
      default: () => [],
    },
    mallIdList: {
      // 所有项目(包括集团下项目)id
      type: Array,
      default: () => [],
    },
    readonly: {
      type: Boolean,
      default: false,
    },
    userType: {
      type: [String, Number],
      default: "",
    },
    orgName: {
      type: String,
      default: "",
    },
    userId: {
      type: [String, Number],
      default: "",
    },
  },
  data() {
    return {
      visible: false,
      organizeList: [],
      organizeOptions: [],
      organizeNames: "",
      active: 1,
      searchData: "",
      groupList: [],
      groupTree: [],
      groupPops: {
        children: "children",
        label: "name",
      },
      groupActive: 0,
      groupActiveName: "",
      groupNumber: 0,
      groupSelectNodes: [],
      searchProjectData: "",
      projectTree: [],
      projectPops: {
        children: "children",
        label: "name",
      },
      projectNumber: 0,
      projectTreeValue: [],
      selectionRequestId: 0,
      // 兜底: 打开弹窗时已选组织的初始快照
      initialOrgNodes: [],
      // 兜底: 已选组织中,集团code不在groupList中的(无法在UI展示)
      unmatchedGroupCodes: [],
      // 集团列表/集团树预加载中,加载未完成时禁止提交(否则选中数据收集不全)
      loading: false,
      // 去重: 记录已加载回显数据对应的 selectionKey,showDialog 时若未变化则跳过重复请求
      orgListLoadedKey: "",
      selectionDataCache: {},
      syncingGroupTree: false,
    };
  },
  computed: {
    selectionKey() {
      return JSON.stringify([this.orgIdList, this.mallIdList, this.groupIdList]);
    },
  },
  watch: {
    selectionKey() {
      if (!this.visible && !this.readonly) {
        this.getOrgnazeList().catch((err) => console.error("[ProjectSetting] 回显失败:", err));
      }
    },
    searchData(val) {
      this.groupList.forEach((f) => {
        if (f.name.indexOf(val) > -1) {
          f.hidden = false;
        } else {
          f.hidden = true;
        }
      });
    },
    searchProjectData(val) {
      this.$refs.projectTree.filter(val);
    },
  },
  // 注意: 本组件由 edit.vue 的 v-if="formData.userType === 6 || 8" 条件渲染,
  // 而 userType 是 loadEditUser 在 await getUserApi 之后才赋值的,
  // 因此组件挂载时 orgIdList/mallIdList/groupIdList 三个 props 已就位,
  // created 里的 getOrgnazeList() 能正确请求并回显「选择组织」名称(organizeNames)。
  created() {
    if (!this.readonly) {
      this.getOrgnazeList().catch((err) => console.error("[ProjectSetting] 回显失败:", err));
    }
  },
  methods: {
    closeDialog() {
      this.visible = false;
      this.groupTree = [];
      this.groupList = [];
      // 重置弹窗态,避免下次打开时残留上一次的兜底数据/选中态
      this.groupActive = 0;
      this.groupActiveName = "";
      this.unmatchedGroupCodes = [];
      this.loading = false;
    },
    async showDialog() {
      !this.readonly && this.$refs.selectref.blur();
      this.visible = true;
      // 必须先拿到已选组织/项目的回显数据(groupSelectNodes、projectTreeValue),
      // 否则集团树与项目树都勾不上,提交时会被当成"用户取消"而丢失
      this.loading = true;
      try {
        if (this.orgListLoadedKey !== this.selectionKey) {
          await this.getOrgnazeList();
        }
        if (this.orgListLoadedKey !== this.selectionKey) {
          throw new Error("组织选择已变化，请关闭后重试");
        }
        await this.$nextTick();
        await Promise.all([this.getGroupList(), this.getProjectList()]);
        this.loading = false;
      } catch (err) {
        console.error("[ProjectSetting] 获取组织信息失败:", err);
        this.$message.error("组织数据加载失败，请关闭后重试");
        // 不允许把加载失败当成用户取消选择后提交。
      }
    },
    async submitHandle() {
      if (this.readonly) {
        this.closeDialog();
        return;
      }
      if (this.loading) {
        this.$message.warning("组织数据加载中，请稍候再提交");
        return;
      }
      const selected = getGroupIds(this.groupList);
      let orgIds = selected.ids;
      let codes = selected.codes;
      const independentNodes = [];
      const collect = (nodes, group) => (nodes || []).forEach((node) => {
        if (node.checked && String(node.orgType)=== "1" && !(node.children || []).some((child) => child.id !== "hide")) independentNodes.push({ ...node, type: 1, groupId: group.code });
        collect(node.children, group);
      });
      this.groupList.forEach((group) => collect(group.node, group));
      const fallbackCodes = uniqueIds([...this.unmatchedGroupCodes, ...this.initialOrgNodes.filter((node) => !this.groupList.some((group) => String(group.code) === String(node.groupId))).map((node) => node.groupId), ...this.groupList.filter((group) => !(group.node || []).length).map((group) => group.code)]);
      const lostNodes = this.initialOrgNodes.filter((node) => fallbackCodes.includes(String(node.groupId)));
      const lostProjects = lostNodes.filter((node) => String(node.type || node.orgType) === "3" && this.mallIdList.some((id) => String(id) === String(node.code)));
      const lostIndependent = lostNodes.filter((node) => node.independentGroup);
      const lostOrganizations = lostNodes.filter((node) => String(node.type || node.orgType) !== "3" &&
        this.orgIdList.some((id) => String(id) === String(node.id)));
      orgIds = uniqueIds([...orgIds, ...lostProjects.map((node) => node.id), ...lostOrganizations.map((node) => node.id), ...lostIndependent.map((node) => node.id)]);
      codes = uniqueIds([...codes, ...lostProjects.map((node) => node.code)]);
      const groupIds = uniqueIds([...independentNodes, ...lostIndependent].map((node) => node.groupId));
      const singleOrganizations = this.$refs.projectTree.getCheckedNodes()
        .filter((node) => isSelectableGroupNode(node) && !isProjectNode(node));
      orgIds = uniqueIds([...orgIds, ...singleOrganizations.map((node) => node.id)]);
      let mallIds = this.$refs.projectTree
        .getCheckedNodes()
        .filter(isProjectNode)
        .map((m) => m.id);
      const mallOptions = this.$refs.projectTree
        .getCheckedNodes()
        .filter(isProjectNode)
        .map((m) => {
          return {
            name: m.name,
            id: `project-${m.id}`,
            value: m.id,
          };
        });
      // 兜底: 原mallIdList中既不在集团codes也不在树勾选里的项目,
      // 若该项目节点在当前项目树中不存在(无法展示/无法取消勾选),则保留,避免静默丢失
      const lostMallIds = this.mallIdList.filter(
        (f) => ![...codes, ...mallIds].includes(f),
      );
      if (lostMallIds.length) {
        // 判断项目节点是否在当前可见的任意树中(单项目树按id匹配,集团树按code匹配)
        // 可见 = 用户有途径勾选/取消它,视为用户主动取消,不合并
        // 注意: id/code 可能是 string 或 number(来源不同),统一转字符串比较
        const isSame = (a, b) => a != null && b != null && String(a) === String(b);
        const nodeExists = (id) => {
          let found = false;
          const roundProject = (arr) => {
            if (!arr || !arr.length) return;
            arr.forEach((n) => {
              if (isProjectNode(n) && isSame(n.id, id)) found = true;
              roundProject(n.children);
            });
          };
          const roundGroup = (arr) => {
            if (!arr || !arr.length) return;
            arr.forEach((n) => {
              if (n.orgType == 3 && isSame(n.code, id)) found = true;
              roundGroup(n.children);
            });
          };
          roundProject(this.projectTree);
          // 集团树(懒加载,已加载的集团里可见即可取消)
          this.groupList.forEach((g) => roundGroup(g.node));
          return found;
        };
        const invisibleMallIds = lostMallIds.filter((f) => !nodeExists(f));
        if (invisibleMallIds.length) {
          console.warn(
            "[ProjectSetting] 兜底合并项目树中不存在的项目mallIds:",
            invisibleMallIds,
          );
          mallIds = [...new Set([...mallIds, ...invisibleMallIds])];
        }
      }
      this.projectTreeValue = mallOptions.map((m) => m.value);

      const groups = await this.getCheckGroups(orgIds); // 获取所有选中节点的信息
      const orgGroups = findFirstNodes(groups); // 筛选所选集团项目根节点(汇总到集团)

      this.organizeOptions = [...orgGroups, ...mallOptions];
      this.organizeList = this.organizeOptions.map((m) => m.id);
      const orgName = this.organizeOptions.map((m) => m.name).join(",");
      this.organizeNames = this.filterNames(orgName);
      const finalMallIds = uniqueIds([...codes, ...mallIds]);
      // 仅在确实有数据未被提交时告警(排查用,正常流程不输出)
      const missOrgIds = this.orgIdList.filter((f) => !orgIds.includes(f));
      const missMallIds = this.mallIdList.filter(
        (f) => !finalMallIds.includes(f),
      );
      if (missOrgIds.length || missMallIds.length) {
        console.warn(
          "[ProjectSetting] 本次提交未包含的原数据(可能为用户主动取消): orgIds:",
          missOrgIds,
          "mallIds:",
          missMallIds,
        );
      }
      this.$emit("saveOrgSelect", {
        orgIds: orgIds,
        mallIds: finalMallIds,
        groupIds,
        orgName: orgName,
      });
      // 刷新初始快照,避免同一页面二次打开弹窗时用旧快照把已取消的数据合并回来
      this.initialOrgNodes = JSON.parse(JSON.stringify(this.groupSelectNodes));
      this.closeDialog();
    },
    removeAll() {
      this.organizeList = [];
      this.organizeOptions = [];
      this.$emit("saveOrgSelect", {
        orgIds: [],
        mallIds: [],
        groupIds: [],
        orgName: "",
      });
      this.$nextTick(() => {
        this.getOrgnazeList().catch((err) => console.error("[ProjectSetting] 回显失败:", err));
      });
    },
    removeTags(val) {
      // this.organizeOptions.splice(this.organizeOptions.findIndex(f => f.id == val), 1)
      // 剩余集团id
      const restGroupIds = this.organizeList
        .filter((f) => f.match("group-"))
        .map((m) => m.slice(6));
      let orgIds = [];
      let mallIds = this.mallIdList;
      this.organizeOptions
        .filter((f) => restGroupIds.includes(String(f.groupId)))
        .forEach((f) => {
          orgIds = orgIds.concat(f.children.map((m) => m.id));
        });
      if (val.match("group-")) {
        // 所有被删的code
        const deleteGroup = this.organizeOptions.find((f) => f.id == val);
        if (!deleteGroup) return;
        const _codes = deleteGroup.children.map((m) => String(m.code));
        mallIds = mallIds.filter((f) => !_codes.includes(String(f)));
      }
      if (val.match("project-")) {
        const _mallid = Number(val.split("project-")[1]);
        if (!_mallid) return;
        mallIds = mallIds.filter((f) => f != _mallid);
      }
      this.organizeOptions.splice(
        this.organizeOptions.findIndex((f) => f.id == val),
        1,
      );
      const orgName = this.organizeOptions.map((m) => m.name).join(";");
      this.$emit("saveOrgSelect", {
        orgIds: orgIds,
        mallIds: mallIds,
        groupIds: this.groupIdList.filter((id) => !val.startsWith("group-") || String(id) !== val.slice(6)),
        orgName: orgName,
      });
      this.$nextTick(() => {
        this.getOrgnazeList().catch((err) => console.error("[ProjectSetting] 回显失败:", err));
      });
    },
    selectActive(value) {
      this.active = value;
    },
    getGroupList() {
      return this.loadSelectionData("groups", () => getInnerGroupList(this.userId))
        .then(async (res) => {
          if (res && res.d && res.d.length) {
            const groupSelectNodes = this.groupSelectNodes;
            const orgIdList = this.orgIdList;
            const allGroupids = [
              ...new Set([...this.groupIdList, ...groupSelectNodes.map((m) => m.groupId)].map(String)),
            ]; // 有被选中节点的集团id
            this.groupList = res.d.map((m) => {
              const obj = m;
              if (orgIdList.some((id) => String(id) === String(m.id))) {
                obj.checked = true;
                obj.indeterminate = false;
                obj.showItem = true;
              } else if (allGroupids.includes(String(m.code))) {
                obj.checked = false;
                obj.indeterminate = true;
                obj.showItem = true;
              } else {
                obj.checked = false;
                obj.indeterminate = false;
                obj.showItem = false;
              }
              obj.active = false;
              obj.hidden = false;
              obj.node = []; // 集团所有节点
              obj.nodeKeys = []; // 集团所有项目id
              obj.nodeCheckedKeys = groupSelectNodes
                .filter((f) => f.groupId == m.code)
                .map((_m) => _m.id); // 集团被选中项目id
              return obj;
            });
            // 查看模式下过滤集团列表
            if (this.readonly) {
              this.groupList = this.groupList.filter((f) => f.showItem);
              if (!this.groupList.length) {
                this.selectActive(2);
              }
            }
            // 首次渲染选中grouplist(没有默认选中第一个)
            const notFoundCodes = allGroupids.filter(
              (f) => this.groupList.findIndex((_f) => String(_f.code) === String(f)) === -1,
            );
            this.unmatchedGroupCodes = notFoundCodes; // 供提交时兜底
            if (notFoundCodes.length) {
              console.warn(
                "[ProjectSetting] 未匹配到的集团codes:",
                notFoundCodes,
              );
            }
            if (allGroupids.length) {
              // 必须等全部集团树加载完成: getGroupIds 依赖 groupList[].node,
              // 未加载完就提交会导致该集团的选中节点全部收集不到
              const tasks = [];
              allGroupids.forEach((f, i) => {
                const index = this.groupList.findIndex((_f) => String(_f.code) === String(f));
                if (index === -1 || !this.groupList[index]) {
                  console.warn("[ProjectSetting] 预加载跳过未匹配集团code:", f);
                  return;
                }
                const show = i === 0;
                tasks.push(
                  this.showGroupTree(
                    this.groupList[index].code,
                    index,
                    undefined,
                    show,
                  ),
                );
              });
              await Promise.all(tasks);
              this.countGroupNumber();
              // 预加载分支只加载数据不切换展示, 需显式展示列表第一个集团,
              // 否则 groupList[0] 不会主动展示(show=i===0 只保证 allGroupids[0] 被展示,
              // 而 allGroupids 顺序是 groupIdList 顺序, 与 groupList 顺序无关)。
              if (this.groupList.length && !this.groupTree.length) {
                await this.showGroupTree(this.groupList[0].code, 0);
              }
            } else if (this.groupList.length) {
              await this.showGroupTree(this.groupList[0].code, 0);
            }
          } else {
            console.warn("[ProjectSetting] getInnerGroupList 未返回集团数据");
          }
        })
        .catch((err) => {
          console.error("[ProjectSetting] 获取集团列表失败:", err);
          throw err;
        });
    },
    // 父节点只作为当前项目批量选择入口，不保存可继承的父级权限。
    handleGroupCheck(data, state) {
      const checked = state.checkedKeys.some((id) => String(id) === String(data.id));
      const keys = new Set(state.checkedKeys.map(String));
      const apply = (node) => {
        if (isSelectableGroupNode(node)) {
          if (checked) keys.add(String(node.id));
          else keys.delete(String(node.id));
        }
        (node.children || []).forEach(apply);
      };
      apply(data);
      this.handleCheckChange([...keys]);
    },
    handleProjectCheck(data, state) {
      const checked = state.checkedKeys.some((id) => String(id) === String(data.projectNodeKey));
      const keys = new Set(state.checkedKeys.map(String));
      const apply = (node) => {
        if (isSelectableProjectTreeNode(node)) {
          if (checked) keys.add(String(node.projectNodeKey));
          else keys.delete(String(node.projectNodeKey));
        }
        (node.children || []).forEach(apply);
      };
      apply(data);
      syncTreeSelection(this.projectTree, [...keys], isSelectableProjectTreeNode, "projectNodeKey");
      applyTreeSelection(this.$refs.projectTree, this.projectTree, "projectNodeKey");
      this.handleCheckChangeProject();
    },
    handleCheckChange(keys) {
      if (this.loading || this.syncingGroupTree) return;
      const currentGroup = this.groupList[this.groupActive];
      if (!this.$refs.groupTree || !currentGroup || !this.groupTree.length) return;
      this.setSyncNodeKeys(Array.isArray(keys) ? keys : this.$refs.groupTree.getCheckedKeys());
      applyTreeSelection(this.$refs.groupTree, currentGroup.node, "id");
      this.clearOtherGroup(this.groupActive);
      this.countGroupNumber();
    },
    initializeGroupTree(index, nodes) {
      const group = this.groupList[index];
      const selectedMalls = this.mallIdList.map(String);
      const keys = nodes.filter((node) => {
        if (String(node.orgType) === "3") return selectedMalls.includes(String(node.code));
        // 有子级父节点由实际子级数量推导，不能通过旧父ID扩选项目。
        return !nodes.some((child) => String(child.parentId) === String(node.id)) &&
          (this.orgIdList.some((id) => String(id) === String(node.id)) ||
            (String(node.orgType) === "1" && this.groupIdList.some((id) => String(id) === String(group.code))));
      }).map((node) => node.id);
      group.node = renderTree(nodes, keys);
      group.nodeKeys = nodes.map((node) => node.id);
      // 非当前集团也须同步子节点状态,确认时才不会丢失预加载的项目。
      const result = syncTreeSelection(group.node, keys, isSelectableGroupNode, "id");
      group.nodeCheckedKeys = result.checkedKeys;
      group.checked = result.count > 0 && result.count === result.checkedCount;
      group.indeterminate = result.checkedCount > 0 && !group.checked;
    },
    async showGroupTree(code, index, isSetCheckedGroup, show) {
      if (!this.groupList[index]) {
        console.warn("[ProjectSetting] showGroupTree 集团不存在, index:", index);
        return;
      }
      // 仅预加载集团树数据,不切换当前展示的集团
      if (show !== undefined && !show) {
        try {
          const res = await this.loadGroupNodes(code);
          if (res && res.d && res.d.length) {
            this.initializeGroupTree(index, res.d);
          } else {
            console.warn("[ProjectSetting] 集团树为空, code:", code);
          }
        } catch (err) {
          console.error("[ProjectSetting] 预加载集团树失败, code:", code, err);
          throw err;
        }
        return;
      }
      this.groupActive = index;
      this.groupActiveName = this.groupList[index].name;
      if ((this.groupList[index].node || []).length) {
        this.groupTree = this.groupList[index].node;
        await this.$nextTick();
        if (isSetCheckedGroup !== undefined) {
          this.setCheckedGroupKeys(
            isSetCheckedGroup,
            this.groupList[index].nodeKeys,
          );
        }
        this.setGroupTreeCheckedKeys(this.groupList[index].nodeCheckedKeys);
        await this.$nextTick();
        this.$refs.groupTree && this.$refs.groupTree.filter("");
        return;
      }
      try {
        const res = await this.loadGroupNodes(code);
        if (!res || !res.d || !res.d.length) {
          console.warn("[ProjectSetting] 集团树为空, code:", code);
          this.groupTree = [];
          return;
        }
        this.initializeGroupTree(index, res.d);
        // 异步返回时用户可能已切到其他集团,避免覆盖当前展示的树
        if (this.groupActive !== index) return;
        this.groupTree = this.groupList[index].node;
        await this.$nextTick();
        if (isSetCheckedGroup !== undefined) {
          this.setCheckedGroupKeys(
            isSetCheckedGroup,
            this.groupList[index].nodeKeys,
          );
        }
        this.setGroupTreeCheckedKeys(this.groupList[index].nodeCheckedKeys);
        this.countGroupNumber();
        await this.$nextTick();
        this.$refs.groupTree && this.$refs.groupTree.filter("");
      } catch (err) {
        console.error("[ProjectSetting] 加载集团树失败, code:", code, err);
        this.loading = true;
        this.$message.error("集团数据加载失败，请关闭后重试");
        throw err;
      }
    },
    setGroupTreeCheckedKeys(keys) {
      if (!this.$refs.groupTree) return;
      this.syncingGroupTree = true;
      this.setSyncNodeKeys(keys || []);
      applyTreeSelection(this.$refs.groupTree, this.groupList[this.groupActive].node, "id");
      this.$nextTick(() => { this.syncingGroupTree = false; });
    },
    setCheckedGroup(val, index, code) {
      // 点击check左侧集团
      this.clearOtherGroup(index);
      this.groupList[index].indeterminate = false;
      if (this.groupActive === index) {
        // 点击当前集团
        this.setCheckedGroupKeys(val, this.groupList[index].nodeKeys);
      } else {
        // 点击其他集团
        this.showGroupTree(code, index, val);
      }
    },
    // 集团账号点击选中集团清空其他选中集团
    clearOtherGroup(index) {
      if (Number(this.userType) !== 8 || this.loading || this.syncingGroupTree) return;
      this.groupList.forEach((f, i) => {
        if (i === index) return;
        if (f.checked || f.indeterminate) {
          f.indeterminate = false;
          f.checked = false;
          f.nodeCheckedKeys = [];
          const clear = (nodes) => (nodes || []).forEach((node) => {
            node.checked = false;
            node.indeterminate = false;
            clear(node.children);
          });
          clear(f.node);
        }
      });
    },
    setCheckedGroupKeys(val, keys) {
      this.setSyncNodeKeys(val ? keys : []);
      applyTreeSelection(this.$refs.groupTree, this.groupList[this.groupActive].node, "id");
      this.countGroupNumber();
    },
    countGroupNumber() {
      const checkedList = this.groupList.filter(
        (f) => f.checked || f.indeterminate,
      );
      this.groupNumber = checkedList.length;
    },
    setSyncNodeKeys(keys) {
      const group = this.groupList[this.groupActive];
      const result = syncTreeSelection(group.node, keys, isSelectableGroupNode, "id");
      group.nodeCheckedKeys = result.checkedKeys;
      group.checked = result.count > 0 && result.count === result.checkedCount;
      group.indeterminate = result.checkedCount > 0 && !group.checked;
    },
    getProjectList() {
      return this.loadSelectionData("single", () => getSingleProjectList(this.userId))
        .then(async (res) => {
          const tree = res && res.d ? res.d : [];
          // 项目页签只使用独立项目接口,不把集团项目补到这里。
          this.projectTree = normalizeProjectTree(tree);
          await this.$nextTick();
          if (this.$refs.projectTree) {
            const keys = [];
            const collect = (nodes) => (nodes || []).forEach((node) => {
              const selectedIds = isProjectNode(node) ? this.mallIdList : this.orgIdList;
              if (node.id != null && selectedIds.some((id) => String(id) === String(node.id))) keys.push(node.projectNodeKey);
              collect(node.children);
            });
            collect(this.projectTree);
            syncTreeSelection(this.projectTree, keys, isSelectableProjectTreeNode, "projectNodeKey");
            applyTreeSelection(this.$refs.projectTree, this.projectTree, "projectNodeKey");
            this.handleCheckChangeProject();
            this.$refs.projectTree.filter("");
          }
        })
        .catch((err) => {
          console.error("[ProjectSetting] 获取单项目列表失败:", err);
          throw err;
        });
    },
    filterProjectNode(value, data) {
      if (!this.readonly) {
        if (!value) return true;
        return data.name.indexOf(value) !== -1;
      } else {
        if (!value) return this.projectTreeValue.some((id) => String(id) === String(data.id));
        return (
          this.projectTreeValue.some((id) => String(id) === String(data.id)) &&
          data.name.indexOf(value) !== -1
        );
      }
    },
    handleCheckChangeProject() {
      if (!this.$refs.projectTree) return;
      const checkedNodes = this.$refs.projectTree.getCheckedNodes();
      this.projectNumber = checkedNodes.filter(isProjectNode).length;
    },
    async getProjectMessage(list) {
      if (!list || !list.length) return [];
      // 按项目id获取名称;集团归属由调用方单独映射,不混入项目页签。
      const result = await getProjectByIds(list);
      if (result && result.d && result.d.length) {
        return result.d.map((m) => ({
          id: `project-${m.id}`,
          name: m.name,
          value: m.id,
        }));
      }
      return [];
    },
    loadSelectionData(key, loader) {
      const cacheKey = `${this.userId}:${key}`;
      if (!this.selectionDataCache[cacheKey]) {
        this.selectionDataCache[cacheKey] = Promise.resolve().then(loader).catch((err) => {
          delete this.selectionDataCache[cacheKey];
          throw err;
        });
      }
      return this.selectionDataCache[cacheKey];
    },
    loadGroupNodes(code) {
      return this.loadSelectionData(`tree:${code}`, () => getInnerGroupProjectList(code, this.userId));
    },
    async getOrgnazeList() {
      const requestId = ++this.selectionRequestId;
      const selectionKey = this.selectionKey;
      // 获取集团
      // console.log(this.orgIdList, this.mallIdList)
      const original = await this.getCheckGroups(this.orgIdList, requestId);
      let groups = original.filter((node) => String(node.type || node.orgType) !== "3" ||
        this.mallIdList.some((id) => String(id) === String(node.code)));
      const candidateCodes = uniqueIds([...this.groupIdList, ...original.map((node) => node.groupId)]);
      const independent = await Promise.all(candidateCodes.map(async (code) => {
        const res = await this.loadGroupNodes(code);
        const nodes = res && res.d || [];
        return nodes.filter((node) => isIndependentGroup(node, nodes) &&
          (this.orgIdList.some((id) => String(id) === String(node.id)) ||
            this.groupIdList.some((id) => String(id) === String(code))))
          .map((node) => ({ ...node, type: 1, groupId: code, independentGroup: true }));
      }));
      groups = [...groups, ...[].concat(...independent)];
      const singleRes = await this.loadSelectionData("single", () => getSingleProjectList(this.userId));
      const singleNodes = [];
      const collectProjects = (nodes) => (nodes || []).forEach((node) => {
        if (isProjectNode(node)) singleNodes.push(node);
        collectProjects(node.children);
      });
      collectProjects(singleRes && singleRes.d);
      const singleIds = uniqueIds(singleNodes.map((node) => node.id));
      const knownMallIds = groups
        .filter((m) => String(m.type) === "3" || String(m.orgType) === "3")
        .map((m) => String(m.code));
      const missingMallIds = this.mallIdList.filter(
        (id) => !knownMallIds.includes(String(id)) && !singleIds.includes(String(id)),
      );
      if (missingMallIds.length) {
        // CDP 账号可能只保存 mallIdList,须从集团树把项目code映射回组织id。
        const groupRes = await this.loadSelectionData("groups", () => getInnerGroupList(this.userId));
        const selectedGroups = this.groupIdList.map(String);
        const matchGroups = async (list, mallIds) => {
          const results = await Promise.all(list.map(async (group) => {
            try {
              const res = await this.loadGroupNodes(group.code);
              return (res && res.d || [])
                .filter((node) => String(node.orgType) === "3" && mallIds.some(
                  (id) => String(id) === String(node.code),
                ))
                .map((node) => ({ ...node, type: 3, groupId: group.code }));
            } catch (err) {
              console.error("[ProjectSetting] 查询项目集团归属失败:", group.code, err);
              return [];
            }
          }));
          return [].concat(...results);
        };
        const availableGroups = groupRes && groupRes.d || [];
        const matched = await matchGroups(availableGroups.filter(
          (group) => selectedGroups.includes(String(group.code)),
        ), missingMallIds);
        const unmatched = missingMallIds.filter((id) => !matched.some(
          (node) => String(node.code) === String(id),
        ));
        // groupIdList 可能未随编辑更新,剩余项目再查其他集团。
        const otherMatched = unmatched.length ? await matchGroups(availableGroups.filter(
          (group) => !selectedGroups.includes(String(group.code)),
        ), unmatched) : [];
        groups = [...groups, ...matched, ...otherMatched];
      }
      if (requestId !== this.selectionRequestId || selectionKey !== this.selectionKey) return;
      groups = Array.from(new Map(groups.map((node) => [`${node.groupId}:${node.id}`, node])).values());
      this.groupSelectNodes = groups;
      // 记录本次回显对应的 selectionKey,showDialog 时若未变化则跳过重复请求
      // 快照初始选中组织节点,供提交时兜底(不可展示集团的数据不被静默丢弃)
      this.initialOrgNodes = JSON.parse(JSON.stringify(this.groupSelectNodes));
      const orgGroups = findFirstNodes(groups); // 筛选所选集团项目根节点(汇总到集团)
      this.groupNumber = orgGroups.length;
      // 已由组织节点回显的项目不重复放入单项目选择器。
      const groupMallIds = groups
        .filter((m) => String(m.type) === "3" || String(m.orgType) === "3")
        .map((m) => String(m.code));
      const projectIds = this.mallIdList.filter(
        (id) => singleIds.includes(String(id)) && !groupMallIds.includes(String(id)),
      );
      const projects = await this.getProjectMessage(projectIds);
      if (requestId !== this.selectionRequestId || selectionKey !== this.selectionKey) return;
      this.orgListLoadedKey = selectionKey;
      this.projectNumber = projectIds.length;
      // 名称详情缺失不能导致可见独立项目默认取消,使用树中的真实id回显。
      this.projectTreeValue = getChildIds(singleRes && singleRes.d).filter(
        (id) => projectIds.some((selected) => String(selected) === String(id)),
      );
      // console.log(projects)
      this.organizeOptions = [...orgGroups, ...projects];
      this.organizeList = this.organizeOptions.map((m) => m.id);
      const orgName = this.organizeOptions.map((m) => m.name).join(",");
      this.organizeNames = this.filterNames(orgName);
    },
    async getCheckGroups(ids, requestId) {
      if (!ids || !ids.length) {
        this.groupSelectNodes = [];
        return [];
      }
      const res = await getOrgListByIds(ids);
      if (requestId != null && requestId !== this.selectionRequestId) return [];
      if (res && res.d && res.d.length) {
        this.groupSelectNodes = res.d;
        return res.d;
      }
      this.groupSelectNodes = [];
      return [];
    },
    filterGroupNode(value, data) {
      if (!this.readonly) return data.id !== "hide" && !data.disabled;
      return data.checked && data.id !== "hide" && !data.disabled;
    },
    filterNames(val) {
      if (!val) return "";
      if (val.length > 16) {
        return val.slice(0, 16) + "...";
      } else {
        return val;
      }
    },
  },
};
</script>

<style lang="scss" scoped>
.proj-set {
  ::v-deep .el-dialog__body {
    padding: 0;
  }
  ::v-deep .el-dialog__footer {
    border-top: 1px solid #eee;
  }
}

.d-inner {
  &::before,
  &::after {
    display: table;
    clear: both;
    content: "";
  }
  .left-tab {
    display: flex;
    border-bottom: 1px solid #e9ecef;
    padding: 20px 20px 15px;
  }
  .tab-item {
    padding: 0px 25px;
    text-align: center;
    cursor: pointer;
    &.active {
      color: #409eff;
    }
    .p {
      display: inline-block;
      line-height: 28px;
      font-size: 18px;
    }
  }
  .right-body {
    padding: 15px 5px;
    height: 100%;
    overflow-y: scroll;
  }
}
.flex-box {
  display: flex;
  padding-bottom: 20px;
  .flex-item {
    margin-left: 20px;
    display: flex;
    flex-direction: column;
    .h {
      line-height: 48px;
      font-size: 16px;
    }
  }
  .r {
    width: 100%;
    margin-right: 20px;
    overflow: hidden;
  }
  .inner-input {
    ::v-deep .el-input__inner {
      border-color: #dcdfe6 !important;
    }
  }
}
.g-box {
  position: relative;
  .g-list {
    padding: 10px;
    border: 1px solid #dcdfe6;
    border-bottom-left-radius: 4px;
    border-bottom-right-radius: 4px;
    margin-top: -2px;
    height: 500px;
    overflow-y: scroll;
  }
  .g-i {
    width: 100%;
    overflow: hidden;
    cursor: pointer;
    margin-bottom: 12px;
    &.active {
      .s {
        color: #409eff;
      }
    }
    &.hidden {
      display: none;
    }
    .s {
      line-height: 28px;
      position: relative;
      padding-right: 20px;
    }
    .inner-i {
      position: absolute;
      right: 0px;
      top: 7px;
      color: #409eff;
      font-weight: bold;
    }
    label {
      float: left;
      line-height: 28px;
    }
  }
  .r-list {
    margin-top: 0px;
    height: 538px;
    overflow-y: scroll;
  }
}
.projectTree {
  ::v-deep .el-tree-node__children .el-tree-node {
    display: block;
    width: 33%;
    float: left;
  }
  ::v-deep .el-tree-node__children {
    line-height: normal;
  }
  ::v-deep .el-tree-node__children .el-tree-node__content {
    padding-right: 28px;
    height: 32px;
    line-height: 32px;
  }
  ::v-deep .el-tree-node {
    white-space: pre-wrap;
  }
  ::v-deep .custom-tree-node {
    white-space: nowrap;
    overflow: hidden;
    text-overflow: ellipsis;
  }
}
.select-ref {
  ::v-deep .el-select__tags-text {
    white-space: nowrap;
    overflow: hidden;
    text-overflow: ellipsis;
    max-width: 280px;
    display: inline-block;
  }
  ::v-deep .el-tag__close.el-icon-close {
    top: -6px;
  }
}
</style>
