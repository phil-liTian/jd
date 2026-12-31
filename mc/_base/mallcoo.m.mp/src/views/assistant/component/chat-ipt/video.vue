<template>
  <div>
    <easy-camera @close="close" ref="camera" @approve="approve" v-model="picture" mustApprove> </easy-camera>
  </div>
</template>
<script>
import easyCamera from "./camera/index"

export default {
  data() {
    return {
      picture: "",
    }
  },
  components: { easyCamera },
  mounted() {
    this.camera = this.$refs["camera"]
  },
  methods: {
    close() {
      clearTimeout(this.timer)
      this.timer = setTimeout(() => {
        this.$emit("close")
      }, 0)
    },
    approve() {
      clearTimeout(this.timer)
      let file = this.base64ToFile(this.picture)
      this.timer = setTimeout(() => {
        this.$emit("approve", file)
      }, 0)
    },
    base64ToFile(base64String, fileName = "image.png") {
      // 将Base64字符串中的URL和MIME信息分离
      const parts = base64String.split(";base64,")
      const contentType = parts[0].split(":")[1]
      const raw = window.atob(parts[1])
      const rawLength = raw.length
      const uInt8Array = new Uint8Array(rawLength)

      // 将字符转换为Uint8Array
      for (let i = 0; i < rawLength; ++i) {
        uInt8Array[i] = raw.charCodeAt(i)
      }

      // 创建Blob对象
      const blob = new Blob([uInt8Array], { type: contentType })

      // 创建File对象
      const file = new File([blob], fileName, { type: contentType })

      return file
    },
  },
}
</script>
<style lang="scss" scoped>
.close {
  position: fixed;
  bottom: 0;
  left: 0;
  color: #fff;
  z-index: 100;
}
</style>
