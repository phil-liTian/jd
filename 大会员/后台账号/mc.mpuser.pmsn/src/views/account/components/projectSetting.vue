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
                      @check-change="handleCheckChange"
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
                      node-key="id"
                      :show-checkbox="!readonly"
                      :default-expanded-keys="projectTreeValue"
                      :filter-node-method="filterProjectNode"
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
      ...{ children: null, checked: !!checkedlist.includes(p.id) },
    };
  });
  const roundFunc = (arr1) => {
    arr1.forEach((f1) => {
      const _f = arr
        .filter((f2) => f2.parentId == f1.id)
        .map((m) => {
          const obj = m;
          obj.children = null;
          obj.checked = !!checkedlist.includes(obj.id);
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
      if (f.checked && f.id !== "hide") {
        ids.push(f.id);
        if (f.orgType == 3) {
          codes.push(f.code);
        }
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
// 判断单项目树节点是否为"项目"节点
// 原实现用 groupId != null 区分, 会误杀不挂任何集团的独立/测试项目(groupId 为 null):
// 这类项目在树上能看见、能勾选, 但提交时被过滤掉 → 静默丢失
function isProjectNode(n) {
  if (!n || n.id == null || n.id === "hide") return false;
  if (n.groupId != null) return true;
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
      // 兜底: 打开弹窗时已选组织的初始快照
      initialOrgNodes: [],
      // 兜底: 已选组织中,集团code不在groupList中的(无法在UI展示)
      unmatchedGroupCodes: [],
      // 集团列表/集团树预加载中,加载未完成时禁止提交(否则选中数据收集不全)
      loading: false,
    };
  },
  watch: {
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
  created() {
    if (!this.readonly) {
      this.getOrgnazeList();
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
        await this.getOrgnazeList();
      } catch (err) {
        console.error("[ProjectSetting] 获取已选组织信息失败:", err);
      }
      await this.$nextTick();
      await Promise.all([this.getGroupList(), this.getProjectList()]);
      this.loading = false;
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
      let orgIds = getGroupIds(this.groupList).ids;
      let codes = getGroupIds(this.groupList).codes;
      // 兜底①: 两类集团的选中数据无法参与收集,提交时会被静默丢弃,需用初始快照合并回来
      //   a. unmatchedGroupCodes: 集团不在 groupList 中(innerList 接口未返回/无权限)
      //   b. 集团在 groupList 中但树未加载成功(node 为空),getGroupIds 取不到任何节点
      const unloadedCodes = this.groupList
        .filter((f) => (f.checked || f.indeterminate) && !(f.node || []).length)
        .map((m) => m.code);
      const fallbackCodes = [
        ...new Set([...this.unmatchedGroupCodes, ...unloadedCodes]),
      ];
      if (fallbackCodes.length && this.initialOrgNodes.length) {
        const lostNodes = this.initialOrgNodes.filter((f) =>
          fallbackCodes.includes(f.groupId),
        );
        const lostOrgIds = lostNodes
          .map((m) => m.id)
          .filter((id) => this.orgIdList.includes(id));
        // 注意: getOrgListByIds 返回的节点用 type 标识类型(3=项目), 不是 orgType
        const lostCodes = lostNodes
          .filter((f) => (f.type == 3 || f.orgType == 3) && f.code != null)
          .map((m) => m.code)
          .filter((c) => this.mallIdList.includes(c));
        if (lostOrgIds.length || lostCodes.length) {
          console.warn(
            "[ProjectSetting] 兜底合并不可收集集团的数据: codes:",
            fallbackCodes,
            "orgIds:",
            lostOrgIds,
            "mallIds:",
            lostCodes,
          );
          orgIds = [...new Set([...orgIds, ...lostOrgIds])];
          codes = [...new Set([...codes, ...lostCodes])];
        }
      }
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
              if (isSame(n.id, id)) found = true;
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
      const finalMallIds = [...new Set([...codes, ...mallIds])];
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
        orgName: "",
      });
      this.$nextTick(() => {
        this.getOrgnazeList();
      });
    },
    removeTags(val) {
      // this.organizeOptions.splice(this.organizeOptions.findIndex(f => f.id == val), 1)
      // 剩余集团id
      const restGroupIds = this.organizeList
        .filter((f) => f.match("group-"))
        .map((m) => Number(m.split("group-")[1]));
      let orgIds = [];
      let mallIds = this.mallIdList;
      this.organizeOptions
        .filter((f) => restGroupIds.includes(f.groupId))
        .forEach((f) => {
          orgIds = orgIds.concat(f.children.map((m) => m.id));
        });
      if (val.match("group-")) {
        // 所有被删的code
        const deleteGroup = this.organizeOptions.find((f) => f.id == val);
        if (!deleteGroup) return;
        const _codes = deleteGroup.children.map((m) => m.code);
        mallIds = mallIds.filter((f) => !_codes.includes(f));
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
        orgName: orgName,
      });
      this.$nextTick(() => {
        this.getOrgnazeList();
      });
    },
    selectActive(value) {
      this.active = value;
    },
    getGroupList() {
      return getInnerGroupList(this.userId)
        .then(async (res) => {
          if (res && res.d && res.d.length) {
            const groupSelectNodes = this.groupSelectNodes;
            const orgIdList = this.orgIdList;
            const allGroupids = [
              ...new Set(groupSelectNodes.map((m) => m.groupId)),
            ]; // 有被选中节点的集团id
            this.groupList = res.d.map((m) => {
              const obj = m;
              if (orgIdList.includes(m.id)) {
                obj.checked = true;
                obj.indeterminate = false;
                obj.showItem = true;
              } else if (allGroupids.includes(m.code)) {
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
              (f) => this.groupList.findIndex((_f) => _f.code === f) === -1,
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
                const index = this.groupList.findIndex((_f) => _f.code === f);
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
            } else if (this.groupList.length) {
              await this.showGroupTree(this.groupList[0].code, 0);
            }
          } else {
            console.warn("[ProjectSetting] getInnerGroupList 未返回集团数据");
          }
        })
        .catch((err) => {
          console.error("[ProjectSetting] 获取集团列表失败:", err);
        });
    },
    handleCheckChange() {
      // 设置左侧集团选中状态
      const currentGroup = this.groupList[this.groupActive];
      if (!this.$refs.groupTree || !currentGroup || !this.groupTree.length) {
        return;
      }
      const checkedKeys = this.$refs.groupTree.getCheckedKeys();
      if (
        checkedKeys.includes("hide") &&
        !checkedKeys.includes(currentGroup.id)
      ) {
        this.$refs.groupTree.setCheckedKeys(
          checkedKeys.filter((f) => f !== "hide"),
        );
      }
      const halfCheckedKeys = this.$refs.groupTree.getHalfCheckedKeys();
      const firstNodeKey = this.groupTree[0].id;
      if (checkedKeys.find((f) => f == firstNodeKey)) {
        // 全选
        currentGroup.indeterminate = false;
        currentGroup.checked = true;
      } else if (halfCheckedKeys.find((f) => f == firstNodeKey)) {
        // 半选
        currentGroup.indeterminate = true;
        currentGroup.checked = false;
      } else {
        // 未选
        currentGroup.checked = false;
        currentGroup.indeterminate = false;
      }
      this.clearOtherGroup(this.groupActive);
      // 记录选中项
      currentGroup.nodeCheckedKeys = checkedKeys;
      this.setSyncNodeKeys(checkedKeys);
      this.countGroupNumber();
    },
    async showGroupTree(code, index, isSetCheckedGroup, show) {
      if (!this.groupList[index]) {
        console.warn("[ProjectSetting] showGroupTree 集团不存在, index:", index);
        return;
      }
      // 仅预加载集团树数据,不切换当前展示的集团
      if (show !== undefined && !show) {
        try {
          const res = await getInnerGroupProjectList(code, this.userId);
          if (res && res.d && res.d.length) {
            this.groupList[index].node = renderTree(res.d, this.orgIdList);
            this.groupList[index].nodeKeys = res.d.map((m) => m.id);
          } else {
            console.warn("[ProjectSetting] 集团树为空, code:", code);
          }
        } catch (err) {
          console.error("[ProjectSetting] 预加载集团树失败, code:", code, err);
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
        const res = await getInnerGroupProjectList(code, this.userId);
        if (!res || !res.d || !res.d.length) {
          console.warn("[ProjectSetting] 集团树为空, code:", code);
          this.groupTree = [];
          return;
        }
        this.groupList[index].node = renderTree(res.d, this.orgIdList);
        this.groupList[index].nodeKeys = res.d.map((m) => m.id);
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
      }
    },
    setGroupTreeCheckedKeys(keys) {
      if (!this.$refs.groupTree) return;
      this.$refs.groupTree.setCheckedKeys(keys && keys.length ? keys : []);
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
      if (this.userType !== 8) return;
      this.groupList.forEach((f, i) => {
        if (i === index) return;
        if (f.checked || f.indeterminate) {
          f.indeterminate = false;
          f.checked = false;
          f.nodeCheckedKeys = [];
        }
      });
    },
    setCheckedGroupKeys(val, keys) {
      if (val) {
        this.$refs.groupTree.setCheckedKeys(keys);
        this.groupList[this.groupActive].nodeCheckedKeys = keys;
        this.setSyncNodeKeys(keys);
      } else {
        this.$refs.groupTree.setCheckedKeys([]);
        this.groupList[this.groupActive].nodeCheckedKeys = [];
        this.setSyncNodeKeys([]);
      }
      this.countGroupNumber();
    },
    countGroupNumber() {
      const checkedList = this.groupList.filter(
        (f) => f.checked || f.indeterminate,
      );
      this.groupNumber = checkedList.length;
    },
    setSyncNodeKeys(keys) {
      const roundFunc = (arr) => {
        if (!arr || !arr.length) return;
        arr.forEach((f) => {
          if (keys.includes(f.id)) {
            f.checked = true;
          } else {
            f.checked = false;
          }
          roundFunc(f.children);
        });
      };
      roundFunc(this.groupList[this.groupActive].node);
    },
    getProjectList() {
      return getSingleProjectList(this.userId)
        .then(async (res) => {
          if (res && res.d && res.d.length) {
            this.projectTree = res.d;
            await this.$nextTick();
            if (this.$refs.projectTree) {
              this.$refs.projectTree.setCheckedKeys(
                this.projectTreeValue && this.projectTreeValue.length
                  ? this.projectTreeValue
                  : [],
              );
              this.$refs.projectTree.filter("");
            }
          } else {
            console.warn("[ProjectSetting] 单项目列表为空");
          }
        })
        .catch((err) => {
          console.error("[ProjectSetting] 获取单项目列表失败:", err);
        });
    },
    filterProjectNode(value, data) {
      if (!this.readonly) {
        if (!value) return true;
        return data.name.indexOf(value) !== -1;
      } else {
        if (!value) return this.projectTreeValue.includes(data.id);
        return (
          this.projectTreeValue.includes(data.id) &&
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
      const res = await getSingleProjectList(this.userId);
      if (res && res.d && res.d.length) {
        // id 来源不同可能是 string 或 number, 统一转字符串比较, 避免严格相等全量误过滤
        const pList = getChildIds(res.d).map((m) => String(m));
        const _list = list.filter((f) => pList.includes(String(f)));
        const result = await getProjectByIds(_list);
        if (result && result.d && result.d.length) {
          return result.d.map((m) => {
            return {
              id: `project-${m.id}`,
              name: m.name,
              value: m.id,
            };
          });
        }
        return [];
      }
      return [];
    },
    async getOrgnazeList() {
      // 获取集团
      // console.log(this.orgIdList, this.mallIdList)
      const groups = await this.getCheckGroups(this.orgIdList); // 获取所有选中节点的信息
      // 快照初始选中组织节点,供提交时兜底(不可展示集团的数据不被静默丢弃)
      this.initialOrgNodes = JSON.parse(JSON.stringify(this.groupSelectNodes));
      const orgGroups = findFirstNodes(groups); // 筛选所选集团项目根节点(汇总到集团)
      this.groupNumber = orgGroups.length;
      // 获取单项目
      const projects = await this.getProjectMessage(this.mallIdList);
      this.projectNumber = projects.length;
      this.projectTreeValue = projects.map((m) => m.value);
      // console.log(projects)
      this.organizeOptions = [...orgGroups, ...projects];
      this.organizeList = this.organizeOptions.map((m) => m.id);
      const orgName = this.organizeOptions.map((m) => m.name).join(",");
      this.organizeNames = this.filterNames(orgName);
    },
    async getCheckGroups(ids) {
      if (!ids || !ids.length) {
        this.groupSelectNodes = [];
        return [];
      }
      const res = await getOrgListByIds(ids);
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
