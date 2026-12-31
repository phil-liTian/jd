export default {
  plugins: {
    'postcss-preset-env': {
      stage: 1,
      features: {
        'nesting-rules': true,
        'custom-properties': true,
        'custom-media-queries': true
      },
      autoprefixer: {
        grid: true,
        flexbox: 'no-2009'
      },
      browsers: ['> 1%', 'last 2 versions', 'Firefox ESR', 'not dead'],
      preserve: false
    }
  }
}
