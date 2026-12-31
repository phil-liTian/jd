import { uploadImg } from "../../../utils/img";

export default class MyUploadAdapter {
  constructor(loader) {
    this.loader = loader
  }
  upload() {
    return this.loader.file.then(
      (file) =>
        new Promise((resolve) => {
          this.uploadFile(file, resolve)
        })
    )
  }

  uploadFile(file, resolve) {
    uploadImg({ file }, { isValid: false }).then((res) => {
      console.log(res)
      resolve({ default: res.prev })
    })
  }
}
