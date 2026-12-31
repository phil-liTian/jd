import input from './input'

const inputPlugin = {
  install(app, options?: any) {
    app.directive('input', input)
  },
}

export default inputPlugin
