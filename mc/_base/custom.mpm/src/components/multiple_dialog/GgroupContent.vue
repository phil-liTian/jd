<template>
<div>
    <SimplerContent ref="simpler" v-for="item in groupData" :datagk="item.key" :title="item.value" :key="item.key" @selectDataChange="selectDataChange" :CheckSelectData="item.selectData" :source="item.source" :kv="kv">
    </SimplerContent>
</div>
</template>

<script>
import SimplerContent from "@/components/multiple_dialog/SimplerContent.vue"
export default {
    data: function () {
        return {
            groupData: []
        }
    },
    components: {
        SimplerContent
    },
    props: {
        source: {
            type: Array,
            required: true
        },
        kv: {
            type: Object,
            required: true
        },
        CheckSelectData: {
            type: Array,
            required: true
        },
    },
    mounted: function () {
        this.initData()
    },
    methods: {
        selectDataChange(v1, datagk, checkEMIT) {
            let tempselectData = []
            for (let item of this.groupData) {
                if (item.key == datagk) {
                    item.selectData = v1;
                }
                tempselectData.push(...item.selectData)
            }
            if (checkEMIT === true || checkEMIT === undefined) {
                this.$emit("selectDataChange", tempselectData)
            }
        },
        clear() {
            for (let item of this.groupData) {
                item.selectData = [];
            }
            for (let item of this.$refs.simpler) {
                item.clear()
            }

        },
        updateVal() {
            console.info(this.CheckSelectData)
            this.initData()
            for (let item of this.$refs.simpler) {
                item.updateVal()
            }
        },
        initData() {
            this.groupData = []
            this.source.forEach(item => {
                let index = this.groupData.findIndex(x => x.key == item[this.kv.gkey])
                if (index == -1) {
                    this.groupData.push({
                        key: item[this.kv.gkey],
                        value: item[this.kv.gvalue],
                        source: [],
                        selectData: []
                    })
                }
                index = this.groupData.findIndex(x => x.key == item[this.kv.gkey])
                this.groupData[index].source.push(item)
            })
            this.groupData.forEach(item => {
                item.source.forEach(x => {
                    if (this.CheckSelectData.findIndex(k => k[this.kv.key] == x[this.kv.key]) != -1) {
                        item.selectData.push(x)
                        this.selectDataChange(item.selectData, item.key, false)
                    }

                })

            })
        }
    }
}
</script>
