import input from './input'

const inputPlugin = {
  install(app: any, options?: any) {
    app.directive('input', input)
  },
}

export default inputPlugin
