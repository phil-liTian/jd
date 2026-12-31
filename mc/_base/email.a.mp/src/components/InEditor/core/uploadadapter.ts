import { uploadImg } from '@/utils/img'

export default class MyUploadAdapter {
  loader: any
  constructor(loader: any) {
    this.loader = loader
  }
  upload() {
    return this.loader.file.then(
      (file: any) =>
        new Promise((resolve) => {
          this.uploadFile(file, resolve)
        })
    )
  }

  uploadFile(file: any, resolve: { (value: unknown): void; (arg0: { default: any }): void }) {
    uploadImg({ file }, { isValid: false }).then((res) => {
      resolve({ default: res.fullPath })
    })
  }
}
