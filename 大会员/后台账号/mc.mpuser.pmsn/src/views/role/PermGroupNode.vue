<template>
  <div v-if="nodeVisible" class="perm-group-node" :style="{ display: !node.isGroup ? 'inline' : 'block', width: node.isGroup ? '100%' : '20%' }">
    <!-- 有 menuList：递归渲染子菜单 -->
    <template v-if="node.menuList && node.menuList.length">
      <template>
        <div class="perm-sub-menu-title">{{ node.menuName || node.permissionName }}</div>
        <div class="perm-sub-menu-children">
          <perm-group-node
            v-for="child in node.menuList"
            :key="child.menuId || child.permissionId"
            :node="child"
            :checked-perm-ids="checkedPermIds"
            :code-map="codeMap"
            :search-keyword="searchKeyword"
            :show-all="childShowAll"
            :disabled="disabled"
            @perm-change="$emit('perm-change', $event)"
            @group-change="$emit('group-change', $event)"
          />
        </div>
      </template>
    </template>

    <!-- isGroup === 1：分组节点，显示分组 checkbox + 递归子节点 -->
    <template v-else-if="node.isGroup === 1">
      <div class="perm-group" v-if="nodeVisible">
        <div class="perm-group-title">
          <el-checkbox
            :indeterminate="isGroupIndeterminate"
            :value="isGroupAllChecked"
            :disabled="disabled"
            @change="(v) => $emit('group-change', { group: node, checked: v })"
          >{{ node.permissionName }}</el-checkbox>
        </div>
        <div class="perm-group-children">
          <perm-group-node
            v-for="child in (node.relatedPermissionIdList || [])"
            :key="child.menuId || child.permissionId"
            :node="child"
            :checked-perm-ids="checkedPermIds"
            :code-map="codeMap"
            :search-keyword="searchKeyword"
            :show-all="childShowAll"
            :disabled="disabled"
            @perm-change="$emit('perm-change', $event)"
            @group-change="$emit('group-change', $event)"
          />
        </div>
      </div>
    </template>

    <!-- 普通权限点：直接展示 checkbox -->
    <span
      v-else-if="isPermVisible"
      class="perm-item"
    >
      <el-checkbox
        :value="checkedPermIds.indexOf(node.permissionId) > -1"
        :disabled="disabled"
        @change="(v) => $emit('perm-change', { perm: node, checked: v })"
      >{{ node.permissionName }}
      <el-tooltip
        v-if="node.menuPath"
        effect="dark"
        placement="top"
      >
        <div slot="content">
          联动勾选以下权限：<br>
          <span
            v-for="(path, i) in (node.menuPath || '').split(',')"
            :key="i"
          >{{ path.trim() }}<br></span>
        </div>
        <el-tag size="mini" type="info" class="linked-tag">联动勾选</el-tag>
      </el-tooltip>
    </el-checkbox>
    </span>
  </div>
</template>

<script>
export default {
  name: "PermGroupNode",
  props: {
    node: { type: Object, required: true },
    checkedPermIds: { type: Array, default: () => [] },
    codeMap: { type: Object, default: () => ({}) },
    searchKeyword: { type: String, default: "" },
    showAll: { type: Boolean, default: false },
    disabled: { type: Boolean, default: false },
  },
  computed: {
    // 节点自身名称是否命中关键词（分组节点 / 中间菜单节点也可能命中）
    selfMatch() {
      if (!this.searchKeyword) return false;
      const kw = this.searchKeyword.toLowerCase();
      const name = this.node.permissionName || this.node.menuName || "";
      return name.toLowerCase().includes(kw);
    },
    // 自身命中时，其后代应全部展示
    childShowAll() {
      return this.showAll || this.selfMatch;
    },
    // 分组 / 中间节点是否需要渲染：自身命中或后代中有命中
    nodeVisible() {
      if (!this.searchKeyword || this.showAll) return true;
      const kw = this.searchKeyword.toLowerCase();
      return this.subtreeMatches(this.node, kw);
    },
    isPermVisible() {
      if (!this.searchKeyword || this.showAll) return true;
      const kw = this.searchKeyword.toLowerCase();
      return this.node.permissionName && this.node.permissionName.toLowerCase().includes(kw);
    },
    linkedPaths() {
      return (this.codeMap[this.node.permissionCode] || []).map((l) => l.path);
    },
    flatLeafPerms() {
      return this.flatPermissions(this.node.relatedPermissionIdList);
    },
    isGroupAllChecked() {
      const children = this.flatLeafPerms;
      return children.length > 0 && children.every((p) => this.checkedPermIds.indexOf(p.permissionId) > -1);
    },
    isGroupIndeterminate() {
      const children = this.flatLeafPerms;
      const cnt = children.filter((p) => this.checkedPermIds.indexOf(p.permissionId) > -1).length;
      return cnt > 0 && cnt < children.length;
    },
  },
  methods: {
    // 判断节点自身或其任意后代名称是否命中关键词
    subtreeMatches(node, kw) {
      if (!node) return false;
      const name = node.permissionName || node.menuName || "";
      if (name.toLowerCase().includes(kw)) return true;
      if ((node.menuList || []).some((c) => this.subtreeMatches(c, kw))) return true;
      return (node.relatedPermissionIdList || []).some((c) => this.subtreeMatches(c, kw));
    },
    flatPermissions(permList) {
      if (!permList) return [];
      const result = [];
      permList.forEach((p) => {
        if (p.menuList && p.menuList.length) {
          // 有 menuList 的节点继续递归
          result.push(...this.flatPermissions(p.menuList));
        } else if (p.isGroup === 1) {
          result.push(...this.flatPermissions(p.relatedPermissionIdList));
        } else {
          result.push(p);
        }
      });
      return result;
    },
  },
};
</script>

<style scoped>
.perm-group-node {
  display: block;
}
.perm-sub-menu-children {
  padding-left: 16px;
  margin-left: 6px;
  border-left: 1px solid #dcdfe6;
}
.perm-group {
  display: block;
  margin-bottom: 4px;
}
.perm-group-title {
  margin-bottom: 4px;
  font-weight: 500;
}
.perm-group-children {
  padding-left: 16px;
  margin-left: 6px;
  border-left: 1px solid #dcdfe6;
  display: flex;
  flex-wrap: wrap;
  align-items: center;
}
.perm-item {
  display: inline-block !important;
  margin-bottom: 16px;
  min-width: 20%;
  line-height: 1.4;
}
.perm-item /deep/ .el-checkbox {
  display: inline;
  white-space: normal;
  word-break: break-all;
  margin-right: 0;
}
.perm-item /deep/ .el-checkbox__input {
  vertical-align: middle;
}
.perm-item /deep/ .el-checkbox__label {
  display: inline;
  white-space: normal;
  word-break: break-all;
  line-height: 1.4;
  vertical-align: middle;
}
.perm-item /deep/ .linked-tag {
  margin-left: 6px;
  vertical-align: middle;
}
</style>
