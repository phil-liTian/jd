const ublacklist = {
  fnBlackList(res, errtips) {
    // this.backlog()
    const code = res?.InterceptCode || res?.interceptCode
    const serviceMobile = res?.ServiceMobile || res?.serviceMobile
    if (code === 20 || code === 30) {
      this.blacklist.type = 1
      this.blacklist.isShow = true
    } else if (code === 31) {
      this.blacklist.type = 2
      this.blacklist.isShow = true
    } else {
      setTimeout(() => {
        this.$common.showToast(errtips)
      }, 500)
    }
    if (serviceMobile !== '') {
      this.blacklist.serviceMobile = serviceMobile
    }
  },
  closeblackpop() {
    this.blacklist.isShow = false
  },
  //拨打客服电话
  showphone() {
    this.blacklist.isShowPhoneModal = true
  },
  //关闭电话组件
  closePhoneModal(e) {
    this.blacklist.isShowPhoneModal = false
  },
}
export default ublacklist
