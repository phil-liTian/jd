<template>
    <div class="app-container">
        <div class="mg-box">
            <div class="mg-tit-bar">
                <h1>{{ title }}</h1>
                <!-- <el-link @click="goBack" type="primary">返回</el-link> -->
            </div>
            <slot></slot>
        </div>
    </div>
</template>
<script>
export default {
    data() {
        return {
        }
    },
    mounted() {
        // console.info(this.$route)
        // console.info(this.$router)
    },
    methods: {
        goBack() {
            this.$router.go(-1)
        }
    },
    props: {
        customTitle: {
            type: String,
            default: null
        }
    },
    computed: {
        title() {
            if (this.customTitle) {
                return this.customTitle;
            }
            return this.$route.meta.title
        }
    }
}
</script>