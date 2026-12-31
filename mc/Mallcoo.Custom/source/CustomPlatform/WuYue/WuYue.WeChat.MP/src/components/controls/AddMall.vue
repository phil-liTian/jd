<template>
  <div class="addMallAlert">
    <div class="mallBox">
      <div class="mall-title">添加商场</div>
      <div class="mallContent">
        <div class="content_head">
          <el-checkbox :style="{ visibility: keywords != '' ? 'hidden' : 'visible' }" :indeterminate="isIndeterminate" v-model="checkedall" @change="checkAll"
            >全部商场</el-checkbox
          >
          <input v-show="!hideSearch" type="text" v-model="keywords" placeholder="请输入关键字" @keyup="filterKeyword" />
        </div>
        <div class="content_body">
          <!-- <div style="height:400px;overflow:auto;overflow-x:hidden;">
  <a class="item"
            v-for="item of letters"
            :key="item"
             :ref="item" style="display: block;height:30px;font-size: 14px;margin-top: 1px;"
@click="jumper(item)">
{{item}}
             </a>

 <a style="display: block">#</a>
          </div>-->
          <!-- <el-checkbox-group v-model="checkboxmalls" @change="selectMall">
            <el-checkbox v-for="item in new_allMalls" :label="item.id" :key="item.id">{{item.parkPinYIN}}{{item.name}}</el-checkbox>
          </el-checkbox-group>-->
          <div style="height:300px;overflow:auto;overflow-x:hidden;">
            <div v-for="pinGroup in mallGroup" :key="pinGroup.pin">
              <span>{{ pinGroup.pin }}</span>
              <el-checkbox-group v-model="checkboxmalls" @change="selectMall">
                <span>{{ pinGroup.pin }}</span>
                <el-checkbox v-for="item in pinGroup.malls" :label="item.id" :key="item.id">{{ item.name }}</el-checkbox>
              </el-checkbox-group>
            </div>
          </div>
        </div>
        <div class="content_foot">
          <span class="save-btn" @click="save">保存</span>
          <span class="close-btn" @click="cancel">取消</span>
        </div>
      </div>
    </div>
    <span>提交</span>
  </div>
</template>

<script>
export default {
  name: 'AddMall',
  model: {
    prop: '',
  },
  props: ['allMalls', 'selectedMalls', 'hideSearch'],
  data() {
    return {
      keywords: '', //关键字
      checkedall: false, //全选
      isIndeterminate: true, //全选按钮状态
      checkboxmalls: [], //绑定已选
      new_allMalls: [], //显示数据
      new_selectedMalls: [], //选中数据
      mallGroup: [],
      letters: ['A', 'B', 'C', 'D', 'E', 'F', 'G', 'H', 'I', 'J', 'K', 'L', 'M', 'N', 'O', 'P', 'Q', 'R', 'S', 'T', 'U', 'V', 'W', 'X', 'Y', 'Z'],
    }
  },
  watch: {
    allMalls() {
      this.mallGroup = this.groupMallList(this.allMalls)
    },
  },
  methods: {
    CancelCheckAll() {
      this.keywords = ''
      this.checkboxmalls = []
      this.new_selectedMalls = []
      this.new_allMalls = this.allMalls
      this.new_selectedMalls = this.selectedMalls
      this.mallGroup = this.groupMallList(this.allMalls)
      this.isIndeterminate = true
    },
    submitMall: function() {
      this.$emit('exportmall', 'I am child.vue')
    },
    checkValue(e) {
      alert(e)
      let filterlist = []
      this.allMalls.forEach(t => {
        if (t.name.indexOf(keyWordsName) > -1) {
          filterlist.push(t)
        }
      })
      this.new_allMalls = filterlist
    },

    // 全选
    checkAll(val) {
      this.checkboxmalls = val
        ? this.new_allMalls.map(x => {
            return x.id
          })
        : []
      this.new_selectedMalls = val ? this.new_allMalls : []
      this.isIndeterminate = false
    },
    selectMall(e) {
      let list = []
      this.new_allMalls.forEach(element => {
        if (e.indexOf(element.id) > -1) {
          list.push(element)
        }
      })
      this.new_selectedMalls = list

      this.isSelectAll()
    },
    //关键字搜索
    filterKeyword() {
      var keyWordsName = this.keywords //关键字
      if (keyWordsName && keyWordsName.length > 0) {
        let filterlist = []
        this.allMalls.forEach(t => {
          if (t.name.indexOf(keyWordsName) > -1) {
            filterlist.push(t)
          }
        })
        this.new_allMalls = filterlist
        this.mallGroup = this.groupMallList(this.new_allMalls)
      } else {
        this.new_allMalls = this.allMalls
        this.mallGroup = this.groupMallList(this.new_allMalls)
      }
      this.isSelectAll()
    },
    //是否全选
    isSelectAll() {
      this.checkedall = this.new_selectedMalls.length === this.new_allMalls.length
      this.isIndeterminate = this.new_selectedMalls.length > 0 && this.new_selectedMalls.length < this.new_allMalls.length
    },
    save() {
      this.$emit('exportmall', this.new_selectedMalls)
    },
    cancel() {
      this.$emit('exportmall', null)
    },
    groupMallList(mallList) {
      var group = [{ pin: '', malls: [] }]
      for (var i = 0; i < mallList.length; i++) {
        if (mallList[i].pin === null) {
          group[0].malls.push(mallList[i])
        } else if (i === 0 || mallList[i - 1].pin === null || mallList[i - 1].pin[0] !== mallList[i].pin[0]) {
          group.push({ pin: mallList[i].pin[0], malls: [mallList[i]] })
        } else {
          group[group.length - 1].malls.push(mallList[i])
        }
      }
      if (group[0].malls.length == 0) {
        group.splice(0, 1)
      }
      return group
    },
  },
  mounted() {
    //初始让 显示数据等于传来的所有数据，获取选中数据的id作为绑定已选
    this.new_allMalls = this.allMalls
    this.new_selectedMalls = this.selectedMalls
    //this.checkboxmalls = this.selectedMalls.map(x => {
    //return x.id
    //})
    //this.isSelectAll()
    this.mallGroup = this.groupMallList(this.allMalls)

    //debug
    //console.log(this.groupMallList(this.allMalls));
    //console.log(this.allMalls);
  },
}
</script>

<style lang="scss">
.addMallAlert {
  width: 100%;
  height: 100%;
  position: fixed;
  left: 0;
  top: 0;
  z-index: 1992;
  background: rgba(0, 0, 0, 0.4);
  .mallBox {
    width: 1000px;
    position: absolute;
    top: 10%;
    left: 50%;
    margin-left: -500px;
    background: #fff;
    border-radius: 6px;
    .mall-title {
      height: 40px;
      font-size: 16px;
      padding-left: 10px;
      line-height: 40px;
    }
    .mallContent {
      .content_head {
        height: 80px;
        background: #f7fbff;
        padding-left: 20px;
        display: flex;
        align-items: center;
        border-bottom: 1px solid #f2f2f2;
        .el-checkbox {
          margin-right: 100px;
        }
        > input {
          border: 1px solid #ccc;
          border-radius: 4px;
          line-height: 30px;
          padding-left: 5px;
          font-size: 14px;
          outline: 0;
        }
      }
      .content_body {
        padding: 30px 20px;
        .el-checkbox-group {
          .el-checkbox {
            margin-bottom: 20px;
          }
        }
      }
      .content_foot {
        border-top: 1px solid #f2f2f2;
        height: 70px;
        padding-top: 15px;
        text-align: right;
        span {
          display: inline-block;
          width: 100px;
          height: 38px;
          border: 1px solid #3aa0ff;
          border-radius: 20px;
          margin-right: 20px;
          text-align: center;
          line-height: 38px;
          cursor: pointer;
          &.close-btn {
            color: #3aa0ff;
          }
          &.save-btn {
            color: #fff;
            background: #3aa0ff;
          }
        }
      }
    }
  }
}
</style>
