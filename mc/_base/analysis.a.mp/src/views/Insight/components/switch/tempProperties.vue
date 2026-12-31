<template>
  <el-dialog
    class="thmemBottomMenu addtagdialog el-dialog--properties"
    title="添加属性"
    :visible.sync="modelValue"
    width="800px"
    :append-to-body="true"
    @close="handleClose"
    :show-close="false"
  >
    <div class="dialog-body el-dialog--tag-body">
      <!-- <div class="el-scrollbar-col">
        <el-tree
          class="tag-el-tree"
          style="max-width: 400px"
          :data="defaultGroupList"
          node-key="id"
          default-expand-all
          :expand-on-click-node="false"
          :props="{ class: customNodeClass, label: 'groupName' }"
        />
      </div> -->
      <div class="el-scrollbar-col">
        <el-form :model="searchForm" label-width="auto" size="large">
          <el-form-item label="">
            <el-input v-model="searchForm.tagGroupName" placeholder="请输入关键字" clearable icon="el-icon-search" @input="handleInput" />
          </el-form-item>
        </el-form>
        <template v-if="tagsChildren && tagsChildren.length">
          <el-checkbox-group v-model="stagingTag">
            <el-checkbox
              v-for="(item, index) in tagsChildren"
              :key="index"
              :label="item.code"
              :value="item.code"
              :disabled="isActive(item.label, 'active')"
              :checked="isActive(item.label, 'active')"
            >
              {{ item.name }}
            </el-checkbox>
          </el-checkbox-group>
        </template>
      </div>
    </div>
    <div class="dialog-footer">
      <el-button class="cancel" size="small" @click="handleCancel">取 消</el-button>
      <el-button type="primary" size="small" @click="handleSubmit">确 定</el-button>
    </div>
  </el-dialog>
</template>

<script>
import { mapState } from 'vuex'
import _ from 'lodash'
import comJs from '@/components/search/com.js'

export default {
  props: ['modelValue', 'groupData', 'tags'],
  data() {
    return {
      defaultTags: [],
      searchForm: { tagGroupName: '' },
      defaultMapData: {},
      defaultGroupList: [],
      stagingTag: [],
      tagsChildren: [],
      filterTagChildren: [],

      list: [],
    }
  },
  components: {},
  watch: {
    // tags: function(value) {
    //   if (value) {
    //     this.$emit('confirm-map', this.getMapTags(value))
    //   }
    // },
  },
  computed: {
    ...mapState({
      attributeMeta: state => state.attributeMeta,
      grouppreset: state => state.grouppreset,
    }),
  },
  async created() {
    this.init()
    this.defaultTags = this.tags.map(x => x.code)
    this.stagingTag = this.tags.map(x => x.code)
  },
  methods: {
    async init() {},

    getMapTags(value = []) {
      const result = {}
      for (var key in this.defaultMapData) {
        const filterMapData = value.filter(item => this.defaultMapData[key].includes(item))
        if (filterMapData.length) {
          result[key] = filterMapData
        }
      }
      return result
    },
    customNodeClass(data, node) {
      if (data?.isTag) {
        return 'is-tag'
      }
      return null
    },
    isActive(value, type) {
      if (type === 'active') {
        return this.defaultTags.includes(value)
      }
    },

    handleClose() {
      this.searchForm.tagGroupName = ''
      this.$emit('update:modelValue', false)
    },
    handleCancel() {
      this.$emit('update:modelValue', false)
    },
    handleSubmit() {
      this.$emit('update:modelValue', false)
      const filterTag = this.stagingTag.filter(item => !this.defaultTags.includes(item))

      const groups = filterTag.map(x => {
        const findItem = this.filterTagChildren.find(c => c.code == x)
        return {
          code: findItem.code,
          name: findItem.name,
          preset: 'raw_value',
          category: findItem.category,
          dataType: findItem.dataType,
          ranges: [],
        }
      })
      this.$emit('confirm', groups)
    },
    handleInput(e) {
      this.tagsChildren = this.filterTagChildren.filter(item => item.name.match(new RegExp(e, 'gim')))
    },
    getTags(value) {
      this.tagsChildren = JSON.parse(JSON.stringify(value))
      this.filterTagChildren = JSON.parse(JSON.stringify(value))
    },
    getData() {
      this.defaultGroupList = this.groupData
      const properties = this.groupData[0].child[0].properties
      this.getTags(properties)
    },
  },
  mounted() {
    this.getData()
  },
}
</script>

<style lang="scss">
.el-dialog--properties {
  .tag-el-tree {
    .el-tree-node__content:hover {
      background: none !important;
    }
    .is-tag {
      > .el-tree-node__content {
        cursor: not-allowed;
      }
    }
  }
  .is-current:not(.is-tag) {
    > .el-tree-node__content {
      .el-tree-node__label {
        color: var(--el-color-primary);
      }
    }
  }
  .el-dialog__body {
    padding-top: 10px !important;
  }
  .el-form {
    .el-input {
      padding: 0 0 10px;
      .el-input__wrapper {
        border-radius: 20px !important;
      }
    }
  }
  .el-dialog--tag-body {
    display: flex;
    height: 430px;
    .el-scrollbar-col {
      width: 100%;
      min-height: 100%;
      max-height: 400px;
      position: relative;
      overflow: auto;
      // &:first-of-type {
      //   width: 200px;
      // }
      & + .el-scrollbar-col {
        border-left: 1px solid #e8ecf6;
        padding: 0 15px;
        flex-shrink: 0;
        width: calc(100% - 200px);
        .el-scrollbar {
          height: calc(100% - 50px);
        }
      }
    }
    .el-checkbox-group {
      .el-checkbox {
        display: inline-flex;
        width: 33.3%;
        margin-right: 0;
        height: 32px;
        line-height: 32px;
        align-items: center;
        .el-checkbox__label {
          text-overflow: ellipsis;
          overflow: hidden;
          white-space: nowrap;
        }
      }
    }
  }
  .dialog-footer {
    text-align: right;
    margin-top: 0 !important;
  }
}
</style>
